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
        public async Task<ActionResult<GetImagesResponseDTO>> GetImages() 
        {
            GetImagesResponseDTO response = await _containerService.GetImagesAsync();
            _logger.LogInformation($"{response.names} sent to user.");
            return Ok(response);
        }
        [HttpPost]
        [Route("start")]
        public async Task<ActionResult<StartImageResponseDTO>> StartImage([FromBody] StartImageRequestDTO request)
        {
            StartImageResponseDTO response = await _containerService.StartImageAsync(request);
            _logger.LogInformation("Created a container for the image {ImageName}", request.imageName);
            return Ok(response);
        }
    }
}
