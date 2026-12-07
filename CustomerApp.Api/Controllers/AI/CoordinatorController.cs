using Azure;
using CustomerApp.Api.DTOs.AI;
using Microsoft.Agents.AI;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerApp.Api.Controllers.AI
{
    [Route("api/ai/[controller]")]
    [ApiController]
    public class CoordinatorController : ControllerBase
    {
        private readonly AIAgent _coordinatorAgent;

        public CoordinatorController(
            [FromKeyedServices("CoordinatorAgent")]
            AIAgent coordinatorAgent)
        {
            _coordinatorAgent = coordinatorAgent;
        }

        [HttpGet("test")]
        public async Task<IActionResult> Get() {

            return Ok(new
            {
                message = "Coordinator Agent Are Working"
            });
        }

        [HttpPost("chat")]
        public async Task<IActionResult> Chat(
            [FromBody] CoordinatorRequest request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest(new
                {
                    message = "Message is required."
                });
            }

            var response = await _coordinatorAgent.RunAsync(
                request.Message,
                cancellationToken: cancellationToken);

            return Ok(new
            {
                message = response.ToString()
            });
        }
    }
}
