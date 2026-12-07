using CustomerApp.AI.Contracts;
using CustomerApp.AI.Workflows.Data;
using CustomerApp.Application.Features.Customers.Queries.SearchCustomers;
using MediatR;
using Microsoft.Agents.AI.Workflows;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerApp.AI.Workflows.Executors
{
    public sealed class GetCustomerExecutor(IMediator mediator) : Executor<CustomerQueryRequest, CustomerWorkflowData>("GetCustomerExecutor")
    {
        public override async ValueTask<CustomerWorkflowData> HandleAsync(CustomerQueryRequest message,  IWorkflowContext context,  CancellationToken cancellationToken = default)
        {
            // Reuse the existing Application query.
            var query = new SearchCustomersQuery( message.CustomerName ?? string.Empty, message.CustomerEmail ?? string.Empty);

            // Execute through MediatR.
            var customers = await mediator.Send(query, cancellationToken);

            // Select the first matching customer.
            var customer = customers?.FirstOrDefault();

            // Return the shared workflow data.
            return new CustomerWorkflowData
            {
                Request = message,
                Customer = customer
            };
        }
    }
}
