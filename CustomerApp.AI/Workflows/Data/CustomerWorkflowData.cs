using CustomerApp.AI.Contracts;
using CustomerApp.Application.Features.Customers.Dto;
using CustomerApp.Application.Features.Order.Queries.GetOrderSummary.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerApp.AI.Workflows.Data
{
    public sealed record CustomerWorkflowData
    {
        public required CustomerQueryRequest Request { get; init; }

        public CustomerDto? Customer { get; init; }

        public IReadOnlyList<OrderSummaryDto> Orders { get; init; } = Array.Empty<OrderSummaryDto>();
    }
}
