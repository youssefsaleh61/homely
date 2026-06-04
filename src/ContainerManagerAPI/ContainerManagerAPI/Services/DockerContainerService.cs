using ContainerManagerAPI.Helpers;
using ContainerManagerAPI.Interfaces;
using ContainerManagerAPI.Models.DTOs;
using Docker.DotNet;
using Docker.DotNet.Models;
using System.Formats.Asn1;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Unicode;

namespace ContainerManagerAPI.Services
{
    public class DockerContainerService : IContainerService
    {
        DockerClient _client;
        public DockerContainerService()
        {
            DockerClientConfiguration dockerClientConfiguration = new DockerClientConfiguration();
            _client = dockerClientConfiguration.CreateClient();
        }

        public async Task<CreateImageResponse> CreateImageAsync(CreateImageRequest request)
        {
            var container = await _client.Containers.CreateContainerAsync(new CreateContainerParameters
            {
                Image = request.ImageName
            });

            var name = await _client.Containers.InspectContainerAsync(container.ID);


            return new CreateImageResponse { ImageId = name.Name };
        }
        public async Task<GetImagesResponse> GetImagesAsync()
        {
            List<ImagesListResponse> imageList = (await _client.Images.ListImagesAsync(new ImagesListParameters())).ToList();
            var imageNames = imageList.Select(image => image.RepoTags.ToList()).ToList();
            GetImagesResponse response = new GetImagesResponse
            {
                Names = imageNames
            };
            
            return response;
        }

        public async Task<StartImageResponse> StartImageAsync(StartImageRequest request)
        {
            var result = await _client.Containers.StartContainerAsync(request.ContainerId, new ContainerStartParameters { } );
            StartImageResponse response = new StartImageResponse
            {
                Success = result
            };
            return response;
        }
        public async Task<StopImageResponse> StopImageAsync(StopImageRequest request)
        {
            var result = await _client.Containers.StopContainerAsync(request.ContainerId, new ContainerStopParameters { });
            StopImageResponse response = new StopImageResponse
            {
                Success = result
            };
            return response;
        }
        public async Task ShowContainerLogsAsync(ShowContainerLogsRequest request, Stream outputStream, CancellationToken cancellationToken)
        {
            var result = await _client.Containers.GetContainerLogsAsync(request.ContainerId, false, new ContainerLogsParameters
            {
                Follow = true,
                ShowStdout = true,
                ShowStderr = true,
                Tail = "20"
            }, cancellationToken);
            var sseWriter = new SseStreamWriter(outputStream, cancellationToken);
            await result.CopyOutputToAsync(Stream.Null, sseWriter, sseWriter, cancellationToken);
        }
        public async Task ShowContainerStatsAsync(ShowContainerStatsRequest request, Stream responseStream, CancellationToken ct)
        {
            // A semaphore ensures only one thread writes to the network stream at a time
            var semaphore = new SemaphoreSlim(1, 1);

            var dockerProgress = new Progress<ContainerStatsResponse>(async stats =>
            {
                try
                {
                    // Wait our turn to write to the stream
                    await semaphore.WaitAsync(ct);

                    // 1. Serialize the data
                    string jsonPayload = JsonSerializer.Serialize(new ShowContainerStatsResponse().MapToBasicStats(stats));

                    // 2. Format as an SSE message
                    string sseMessage = $"data: {jsonPayload}\n\n";
                    byte[] messageBytes = Encoding.UTF8.GetBytes(sseMessage);

                    // 3. Write and flush to the client
                    await responseStream.WriteAsync(messageBytes, ct);
                    await responseStream.FlushAsync(ct);
                }
                catch (Exception)
                {
                    // Catching disconnections or cancellations inside the event
                }
                finally
                {
                    semaphore.Release();
                }
            });

            try
            {
                // This keeps the connection open and pushes updates to dockerProgress until 'ct' is canceled
                await _client.Containers.GetContainerStatsAsync(
                    request.ContainerId,
                    new ContainerStatsParameters { Stream = true },
                    dockerProgress,
                    ct
                );
            }
            catch (OperationCanceledException)
            {
                // Normal exit when user disconnects
            }
        }

    }
}
