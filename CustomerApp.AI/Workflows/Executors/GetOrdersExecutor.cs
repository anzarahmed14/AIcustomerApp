using CustomerApp.AI.Workflows.Data;
using CustomerApp.Application.Features.Order.Queries.SearchOrders;
using MediatR;
using Microsoft.Agents.AI.Workflows;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerApp.AI.Workflows.Executors
{
    public sealed class GetOrdersExecutor(IMediator mediator)   : Executor<CustomerWorkflowData, CustomerWorkflowData>("GetOrdersExecutor")
    {
        public override async ValueTask<CustomerWorkflowData> HandleAsync(   CustomerWorkflowData data,  IWorkflowContext context, CancellationToken cancellationToken = default)
        {
            // Defensive check: no customer means there are no orders to retrieve.
            if (data.Customer is null)
            {
                return data;
            }

            // Prefer email because customer names may not be unique.
            var customerInfo = !string.IsNullOrWhiteSpace(data.Customer.Email)
                ? data.Customer.Email
                : data.Customer.Name;

            // Reuse the existing Application query.
            var query = new SearchOrdersQuery(
                OrderNo: null,
                CustomerInfo: customerInfo,
                ProductInfo: null,
                PaymentMethod: null);

            var orders = await mediator.Send(query, cancellationToken);

            // Preserve the existing workflow data and add the retrieved orders.
            return data with
            {
                Orders = orders
            };
        }
    }
}
