using ContainerManagerAPI.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace ContainerManagerAPI.Interfaces
{
    public interface IContainerService
    {
        Task<CreateContainerResponse> CreateContainerAsync(CreateContainerRequest request);
        Task<GetContainersResponse> GetContainersAsync();
        Task<StartContainerResponse> StartContainerAsync(StartContainerRequest request);
        Task<StopContainerResponse> StopContainerAsync(StopContainerRequest request);
        Task ShowContainerLogsAsync(ShowContainerLogsRequest request, Stream outputStream, CancellationToken cancellationToken);
        Task ShowContainerStatsAsync(ShowContainerStatsRequest request, Stream outputStream, CancellationToken cancellationToken);
    }
}
