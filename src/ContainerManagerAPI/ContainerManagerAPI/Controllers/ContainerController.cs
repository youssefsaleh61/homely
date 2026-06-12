using ContainerManagerAPI.Interfaces;
using ContainerManagerAPI.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ContainerManagerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContainersController : ControllerBase
    {
        IContainerService _containerService;
        ILogger<ContainersController> _logger;
        public ContainersController(IContainerService containerService, ILogger<ContainersController> logger)
        {
            _containerService = containerService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<GetContainersResponse>> GetContainers() 
        {
            GetContainersResponse response = await _containerService.GetContainersAsync();
            _logger.LogInformation($"{response.Containers} sent to user.");
            return Ok(response);
        }
        [HttpPost]
        [Route("create")]
        public async Task<ActionResult<CreateContainerResponse>> CreateContainer([FromBody] CreateContainerRequest request)
        {
            CreateContainerResponse response = await _containerService.CreateContainerAsync(request);
            _logger.LogInformation("Created container from image {ImageName}", request.ImageName);
            return Ok(response);
        }
        [HttpPost]
        [Route("start")]
        public async Task<ActionResult<StartContainerResponse>> StartContainer([FromBody] StartContainerRequest request)
        {
            StartContainerResponse response = await _containerService.StartContainerAsync(request);
            _logger.LogInformation("Started container {ContainerId}", request.ContainerId);
            return Ok(response);
        }
        [HttpPost]
        [Route("stop")]
        public async Task<ActionResult<StopContainerResponse>> StopContainer([FromBody] StopContainerRequest request)
        {
            StopContainerResponse response = await _containerService.StopContainerAsync(request);
            _logger.LogInformation("Stopped container {ContainerId}", request.ContainerId);
            return Ok(response);
        }
        [HttpGet]
        [Route("logs/{containerId}")]
        public async Task ShowContainerLogs(string containerId, CancellationToken ct)
        {
            Response.ContentType = "text/event-stream";
            Response.Headers.CacheControl = "no-cache";
            Response.Headers.Connection = "keep-alive";
            await Response.Body.FlushAsync(ct);
            try
            {
                await _containerService.ShowContainerLogsAsync(new ShowContainerLogsRequest
                {
                    ContainerId = containerId
                }, Response.Body, ct);
            }
            catch (TaskCanceledException)
            {

            }
        }
        [HttpGet]
        [Route("stats/{containerId}")]
        public async Task ShowContainerStats(string containerId, CancellationToken ct)
        {
            Response.ContentType = "text/event-stream";
            Response.Headers.CacheControl = "no-cache";
            Response.Headers.Connection = "keep-alive";
            await Response.Body.FlushAsync(ct);
            try
            {
                await _containerService.ShowContainerStatsAsync(new ShowContainerStatsRequest
                {
                    ContainerId = containerId
                }, Response.Body, ct);
            }
            catch (TaskCanceledException)
            {

            }
        }
    }
}
