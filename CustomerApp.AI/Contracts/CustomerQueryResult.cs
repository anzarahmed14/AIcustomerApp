using CustomerApp.Application.Features.Customers.Dto;
using CustomerApp.Application.Features.Order.Queries.GetOrderSummary.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerApp.AI.Contracts
{
    public sealed record CustomerQueryResult
    {
        public bool Success { get; init; }

        public string Message { get; init; } = string.Empty;

        public CustomerDto? Customer { get; init; }

        public IReadOnlyList<OrderSummaryDto> Orders { get; init; } = Array.Empty<OrderSummaryDto>();
    }
}
