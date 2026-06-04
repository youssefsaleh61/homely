using ContainerManagerAPI.Interfaces;
using ContainerManagerAPI.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ContainerManagerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContainerController : ControllerBase
    {
        IContainerService _containerService;
        ILogger<ContainerController> _logger;
        public ContainerController(IContainerService containerService, ILogger<ContainerController> logger)
        {
            _containerService = containerService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<GetImagesResponse>> GetImages() 
        {
            GetImagesResponse response = await _containerService.GetImagesAsync();
            _logger.LogInformation($"{response.Names} sent to user.");
            return Ok(response);
        }
        [HttpPost]
        [Route("create")]
        public async Task<ActionResult<CreateImageResponse>> CreateImage([FromBody] CreateImageRequest request)
        {
            CreateImageResponse response = await _containerService.CreateImageAsync(request);
            _logger.LogInformation("Created a container for the image {ImageName}", request.ImageName);
            return Ok(response);
        }
        [HttpPost]
        [Route("start")]
        public async Task<ActionResult<StartImageResponse>> StartImage([FromBody] StartImageRequest request)
        {
            StartImageResponse response = await _containerService.StartImageAsync(request);
            _logger.LogInformation("Started container {ContainerName}", request.ContainerId);
            return Ok(response);
        }
        [HttpPost]
        [Route("stop")]
        public async Task<ActionResult<StopImageResponse>> StopImage([FromBody] StopImageRequest request)
        {
            StopImageResponse response = await _containerService.StopImageAsync(request);
            _logger.LogInformation("Stopped container {ContainerName}", request.ContainerId);
            return Ok(response);
        }
        [HttpGet]
        [Route("logs/{request}")]
        public async Task ShowContainerLogs(string request, CancellationToken ct)
        {
            Response.ContentType = "text/event-stream";
            Response.Headers.CacheControl = "no-cache";
            Response.Headers.Connection = "keep-alive";
            await Response.Body.FlushAsync(ct);
            try
            {
                await _containerService.ShowContainerLogsAsync(new ShowContainerLogsRequest
                {
                    ContainerId = request
                }, Response.Body, ct);
            }
            catch (TaskCanceledException)
            {

            }
        }
        [HttpGet]
        [Route("stats/{request}")]
        public async Task ShowContainerStats(string request, CancellationToken ct)
        {
            Response.ContentType = "text/event-stream";
            Response.Headers.CacheControl = "no-cache";
            Response.Headers.Connection = "keep-alive";
            await Response.Body.FlushAsync(ct);
            try
            {
                await _containerService.ShowContainerStatsAsync(new ShowContainerStatsRequest
                {
                    ContainerId = request
                }, Response.Body, ct);
            }
            catch (TaskCanceledException)
            {

            }
        }
    }
}
