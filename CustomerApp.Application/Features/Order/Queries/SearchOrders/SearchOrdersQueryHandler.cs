using CustomerApp.Application.Features.Order.Queries.GetOrderSummary.Dto;
using CustomerApp.Application.Features.Order.Queries.SearchOrders;
using CustomerApp.Domain.Entities;
using CustomerApp.Application.Interfaces;
using MediatR;


public class SearchOrdersQueryHandler
    : IRequestHandler<SearchOrdersQuery, IReadOnlyList<OrderSummaryDto>>
{
    private readonly IOrderRepository _orderRepository;

    public SearchOrdersQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<IReadOnlyList<OrderSummaryDto>> Handle(
        SearchOrdersQuery request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.OrderNo) &&
            string.IsNullOrWhiteSpace(request.CustomerInfo) &&
            string.IsNullOrWhiteSpace(request.ProductInfo) &&
            string.IsNullOrWhiteSpace(request.PaymentMethod))
        {
            throw new ArgumentException(
                "At least one search parameter is required.");
        }

        var orders = await _orderRepository.FindAllAsync(
            o =>
                (!string.IsNullOrWhiteSpace(request.OrderNo) &&
                 o.OrderNo.Contains(request.OrderNo)) ||

                (!string.IsNullOrWhiteSpace(request.CustomerInfo) &&
                 (o.Customer.Name.Contains(request.CustomerInfo) ||
                  o.Customer.Email.Contains(request.CustomerInfo))) ||

                (!string.IsNullOrWhiteSpace(request.ProductInfo) &&
                 o.OrderDetails.Any(od =>
                     od.Product.Name.Contains(request.ProductInfo))) ||

                (!string.IsNullOrWhiteSpace(request.PaymentMethod) &&
                 o.PaymentMethod.PaymentMethodName.Contains(request.PaymentMethod)),
            cancellationToken);

        return orders.Select(o => new OrderSummaryDto
        {
            OrderId = o.OrderId,
            OrderNo = o.OrderNo,
            OrderDate = o.OrderDate,
            CustomerId = o.CustomerId,
            CustomerName = o.Customer.Name,
            PaymentMethodName = o.PaymentMethod.PaymentMethodName,
            OrderTotal = o.OrderTotal,
            OrderDetails =  o.OrderDetails.Select(od=> new OrderSummaryDetailDto { 
                ProductId = od.ProductId,
                Price = od.Price,
                ProductCode =  od.Product.Code,
                ProductName = od.Product.Name,
                Quantity = od.Quantity,
                Total = od.Total,
            }).ToList()
            
        }).ToList();
    }
}