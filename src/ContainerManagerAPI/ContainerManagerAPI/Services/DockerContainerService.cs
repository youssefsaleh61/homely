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

        public async Task<ContainerManagerAPI.Models.DTOs.CreateContainerResponse> CreateContainerAsync(CreateContainerRequest request)
        {
            var container = await _client.Containers.CreateContainerAsync(new CreateContainerParameters
            {
                Image = request.ImageName
            });

            var name = await _client.Containers.InspectContainerAsync(container.ID);


            return new ContainerManagerAPI.Models.DTOs.CreateContainerResponse { ContainerId = name.ID };
        }
        public async Task<GetContainersResponse> GetContainersAsync()
        {
            List<ContainerListResponse> containerList = (await _client.Containers.ListContainersAsync(new ContainersListParameters { All = true })).ToList();
            var containerNames = containerList.Select(container => container.Names.Select(name => name.TrimStart('/')).ToList()).ToList();
            GetContainersResponse response = new GetContainersResponse
            {
                Containers = containerNames
            };
            
            return response;
        }

        public async Task<StartContainerResponse> StartContainerAsync(StartContainerRequest request)
        {
            var result = await _client.Containers.StartContainerAsync(request.ContainerId, new ContainerStartParameters { } );
            StartContainerResponse response = new StartContainerResponse
            {
                Success = result
            };
            return response;
        }
        public async Task<StopContainerResponse> StopContainerAsync(StopContainerRequest request)
        {
            var result = await _client.Containers.StopContainerAsync(request.ContainerId, new ContainerStopParameters { });
            StopContainerResponse response = new StopContainerResponse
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
                        byte[] sseBytes = Encoding.UTF8.GetBytes($"{jsonPayload.TrimEnd('\r', '\n')}\n\n");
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
