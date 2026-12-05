using CustomerApp.Api.DTOs.AI;
using Microsoft.Agents.AI;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerApp.Api.Controllers.AI
{
    [Route("api/ai/order")]
    [ApiController]
    public class OrderAgentController : ControllerBase
    {
        private readonly AIAgent _orderAgent;
        public OrderAgentController([FromKeyedServices("OrderAgent")]AIAgent orderAgent)
        {
            _orderAgent = orderAgent;
        }
        [HttpPost("chat")]
        public async Task<IActionResult> Chat([FromBody] OrderAgentRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest("Message is required");
            }

            var response = await _orderAgent.RunAsync(request.Message, cancellationToken :cancellationToken);

            return Ok(new
            {
                Message = response.Text
            });

        }
    }
}
