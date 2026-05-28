using ContainerManagerAPI.Interfaces;
using ContainerManagerAPI.Models.DTOs;
using Docker.DotNet;
using Docker.DotNet.Models;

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

        public async Task<StartImageResponseDTO> StartImageAsync(StartImageRequestDTO request)
        {
            var container = await _client.Containers.CreateContainerAsync(new CreateContainerParameters
            {
                Image = request.imageName
            });

            var name = await _client.Containers.InspectContainerAsync(container.ID);


            return new StartImageResponseDTO { imageID = name.Name };
        }
        public async Task<GetImagesResponseDTO> GetImagesAsync()
        {
            List<ImagesListResponse> imageList = (await _client.Images.ListImagesAsync(new ImagesListParameters())).ToList();
            var imageNames = imageList.Select(image => image.RepoTags.ToList()).ToList();
            GetImagesResponseDTO response = new GetImagesResponseDTO
            {
                names = imageNames
            };
            
            return response;
        }
    }
}
