using ContainerManagerAPI.Helpers;
using ContainerManagerAPI.Interfaces;
using ContainerManagerAPI.Models.DTOs;
using Docker.DotNet;
using Docker.DotNet.Models;
using System.Formats.Asn1;
using System.Runtime.CompilerServices;
using System.Text;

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
    }
}
