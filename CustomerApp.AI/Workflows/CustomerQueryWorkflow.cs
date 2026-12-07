using CustomerApp.AI.Workflows.Data;
using CustomerApp.AI.Workflows.Executors;
using MediatR;
using Microsoft.Agents.AI.Workflows;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerApp.AI.Workflows
{
    public sealed class CustomerQueryWorkflow(IMediator mediator)
    {
        public Workflow Build()
        {
            // Create workflow executors.
            var getCustomerExecutor = new GetCustomerExecutor(mediator);
            var getOrdersExecutor = new GetOrdersExecutor(mediator);
            var aggregateCustomerExecutor = new AggregateCustomerExecutor();

            // Set the first executor as the workflow starting point.
            var builder = new WorkflowBuilder(getCustomerExecutor);

            // Customer found: retrieve orders.
            builder.AddEdge<CustomerWorkflowData>(
                getCustomerExecutor,
                getOrdersExecutor,
                data => data?.Customer is not null);

            // Customer not found: go directly to aggregation.
            builder.AddEdge<CustomerWorkflowData>(
                getCustomerExecutor,
                aggregateCustomerExecutor,
                data => data?.Customer is null);

            // After retrieving orders, aggregate the result.
            builder.AddEdge(
                getOrdersExecutor,
                aggregateCustomerExecutor);

            // Expose the aggregator's result as workflow output.
            return builder
                .WithOutputFrom(aggregateCustomerExecutor)
                .Build();
        }
    }
}