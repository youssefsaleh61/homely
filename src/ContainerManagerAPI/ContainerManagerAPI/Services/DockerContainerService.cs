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
        ILogger<DockerContainerService> _logger;
        DockerClient _client;
        public DockerContainerService(ILogger<DockerContainerService> logger)
        {
            DockerClientConfiguration dockerClientConfiguration = new DockerClientConfiguration();
            _client = dockerClientConfiguration.CreateClient();
            _logger = logger;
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
            _logger.LogInformation("User is attempting to read logs of container {ContainerId}", request.ContainerId);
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
            _logger.LogInformation("User is attempting to read stats of container {ContainerId}", request.ContainerId);
            // A semaphore ensures only one thread writes to the network stream at a time
            var semaphore = new SemaphoreSlim(1, 1);

            var sseWriter = new SseStreamWriter(responseStream, ct);

            var dockerProgress = new Progress<ContainerStatsResponse>(async stats =>
            {
                try
                {
                    // If this throws due to cancellation, finally block is NOT executed
                    await semaphore.WaitAsync(ct);

                    try
                    {
                        // 1. Serialize the data
                        string jsonPayload = JsonSerializer.Serialize(new ShowContainerStatsResponse().MapToBasicStats(stats));
                        byte[] sseBytes = Encoding.UTF8.GetBytes($"data: {jsonPayload.TrimEnd('\r', '\n')}\n\n");
                        await sseWriter.WriteAsync(sseBytes, 0, sseBytes.Length, ct);
                        _logger.LogInformation(jsonPayload);
                    }
                    finally
                    {
                        semaphore.Release();
                    }
                }
                catch (Exception)
                {
                    // Catching disconnections or cancellations inside the event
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
