using ContainerManagerAPI.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace ContainerManagerAPI.Interfaces
{
    public interface IContainerService
    {
        Task<CreateImageResponse> CreateImageAsync(CreateImageRequest request);
        Task<GetImagesResponse> GetImagesAsync();
        Task<StartImageResponse> StartImageAsync(StartImageRequest request);
        Task<StopImageResponse> StopImageAsync(StopImageRequest request);
        Task ShowContainerLogsAsync(ShowContainerLogsRequest request, Stream outputStream, CancellationToken cancellationToken);
        Task ShowContainerStatsAsync(ShowContainerStatsRequest request, Stream outputStream, CancellationToken cancellationToken);
    }
}
