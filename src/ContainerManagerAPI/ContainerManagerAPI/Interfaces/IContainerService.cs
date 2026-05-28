using ContainerManagerAPI.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace ContainerManagerAPI.Interfaces
{
    public interface IContainerService
    {
        Task<StartImageResponseDTO> StartImageAsync(StartImageRequestDTO startImageRequest);
        Task<GetImagesResponseDTO> GetImagesAsync();
    }
}
