using CustomerApp.AI.Agents;
using CustomerApp.Api.DTOs.AI;
using Microsoft.Agents.AI;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerApp.Api.Controllers.AI
{
    [Route("api/ai/product")]
    [ApiController]
    public class ProductAgentController : ControllerBase
    {
        private readonly AIAgent _productAgent;

        public ProductAgentController([FromKeyedServices("ProductAgent")] AIAgent productAgent)
        {
            _productAgent = productAgent;
        }

        [HttpPost("chat")]
        public async Task<IActionResult> Chat( [FromBody] ProductAgentRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
                return BadRequest("Message is required.");

            var response = await _productAgent.RunAsync(  request.Message, cancellationToken: cancellationToken);

            return Ok(new ProductAgentResponse
            {
                Message = response.Text
            });
        }
    }
}
