using CustomerApp.AI.Contracts;
using CustomerApp.AI.Workflows.Data;
using Microsoft.Agents.AI.Workflows;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerApp.AI.Workflows.Executors
{
    public sealed class AggregateCustomerExecutor(): Executor<CustomerWorkflowData, CustomerQueryResult>("AggregateCustomerExecutor")
    {
        public override ValueTask<CustomerQueryResult> HandleAsync(  CustomerWorkflowData data,IWorkflowContext context,CancellationToken cancellationToken = default)
        {
            // Customer was not found.
            if (data.Customer is null)
            {
                var notFoundResult = new CustomerQueryResult
                {
                    Success = false,
                    Message = "Customer not found.",
                    Customer = null,
                    Orders = Array.Empty<
                        CustomerApp.Application.Features.Order.Queries.GetOrderSummary.Dto.OrderSummaryDto>()
                };

                return ValueTask.FromResult(notFoundResult);
            }

            // Customer was found. Return customer and order information.
            var result = new CustomerQueryResult
            {
                Success = true,
                Message = data.Orders.Count > 0
                    ? "Customer and orders retrieved successfully."
                    : "Customer found, but no orders were found.",
                Customer = data.Customer,
                Orders = data.Orders
            };

            return ValueTask.FromResult(result);
        }
    }
}
