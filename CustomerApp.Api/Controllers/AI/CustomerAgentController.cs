using CustomerApp.Api.DTOs.AI;
using Microsoft.Agents.AI;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace CustomerApp.Api.Controllers.AI
{
    [Route("api/ai/customer")]
    [ApiController]
    public class CustomerAgentController : ControllerBase
    {
        private readonly AIAgent _customerAgent;

        public CustomerAgentController([FromKeyedServices("CustomerAgent")] AIAgent customerAgent)
        {
            _customerAgent = customerAgent;
        }

        [HttpPost("chat")]
        public async Task<IActionResult> Chat([FromBody] CustomerAgentRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
                return BadRequest("Message is required.");

            var response = await _customerAgent.RunAsync(request.Message, cancellationToken: cancellationToken);

            return Ok(new CustomerAgentResponse
            {
                Message = response.Text
            });
        }
    }
}
