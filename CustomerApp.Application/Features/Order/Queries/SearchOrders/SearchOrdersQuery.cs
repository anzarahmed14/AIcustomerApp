using CustomerApp.Application.Features.Order.Queries.GetOrderSummary.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerApp.Application.Features.Order.Queries.SearchOrders
{
    public record SearchOrdersQuery(
     string? OrderNo,
     string? CustomerInfo,
     string? ProductInfo,
     string? PaymentMethod
 ) : IRequest<IReadOnlyList<OrderSummaryDto>>;

}
