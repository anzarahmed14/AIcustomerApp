using CustomerApp.AI.Contracts;
using CustomerApp.AI.Workflows;
using Microsoft.Agents.AI.Workflows;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerApp.Api.Controllers.AI
{
    [Route("api/ai/workflows/customer-query")]
    [ApiController]
    public class CustomerQueryWorkflowController(CustomerQueryWorkflow customerQueryWorkflow) : ControllerBase
    {
        [HttpPost("run")]
        public async Task<IActionResult> Run([FromBody] CustomerQueryRequest request, CancellationToken cancellationToken)
        {
            // Validate input.
            if (string.IsNullOrWhiteSpace(request.CustomerName) &&
                string.IsNullOrWhiteSpace(request.CustomerEmail))
            {
                return BadRequest(
                    "Provide at least a customer name or email.");
            }

            // Build a fresh workflow for this execution.
            var workflow = customerQueryWorkflow.Build();

            // Execute the workflow.
            await using Run run = await InProcessExecution.RunAsync(
                workflow,
                request,
                cancellationToken: cancellationToken);

            // Extract the final workflow output.
            var result = run.NewEvents
                .OfType<WorkflowOutputEvent>()
                .Select(output => output.Data)
                .OfType<CustomerQueryResult>()
                .FirstOrDefault();

            if (result is null)
            {
                return Problem(
                    title: "Workflow execution failed",
                    detail: "The workflow did not produce a CustomerQueryResult.",
                    statusCode: StatusCodes.Status500InternalServerError);
            }

            return Ok(result);
        }
    }
}
