using CustomerApp.Application.Features.Order.Dto;
using CustomerApp.Application.Features.Order.Services;
using CustomerApp.Application.Interfaces;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

using OrderEntity = CustomerApp.Domain.Entities.Order;

namespace CustomerApp.Application.Features.Orders.Commands.CreateOrder
{
    public class CreateOrderCommandHandler
        : IRequestHandler<CreateOrderCommand, OrderDto>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;

        public CreateOrderCommandHandler(  IOrderRepository orderRepository, IProductRepository productRepository)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
        }

        public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            decimal orderTotal = 0;


            if (request.OrderDetails == null ||  request.OrderDetails.Count==0)  {
                throw new ArgumentException("At least one product is required to create an order.");
            }

            var order = new OrderEntity
            {
                OrderId = Guid.NewGuid(),
                CustomerId = request.CustomerId,
                PaymentId = request.PaymentId,
                OrderDate = DateTime.Now,
                OrderNo = OrderNumberGenerator.Generate(),
                OrderTotal = 0
            };

            

            foreach (var item in request.OrderDetails)
            {
                if (item.Quantity <= 0)
                {
                    throw new ArgumentException( "Product quantity must be greater than zero.");
                }

                // Retrieve actual product from database
                var product = await _productRepository.GetByIdAsync( item.ProductId);

                if (product == null) {
                    throw new ArgumentException(   $"Product not found: {item.ProductId}");
                }

                decimal detailTotal = item.Quantity * product.Price; 

                order.OrderDetails.Add(new Domain.Entities.OrderDetail
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = product.Price,
                    Total = detailTotal
                });
                orderTotal += detailTotal;
            }

            order.OrderTotal = orderTotal;



          var savedOrder = await _orderRepository.AddAsync(order);

            // Return response
            return new OrderDto
            {
                OrderId = savedOrder.OrderId,
                CustomerId = savedOrder.CustomerId,
                PaymentId = savedOrder.PaymentId,
                OrderDate = savedOrder.OrderDate,
                OrderNo = savedOrder.OrderNo,
                OrderTotal = savedOrder.OrderTotal,

                OrderDetails = savedOrder.OrderDetails.Select(item =>
                 new OrderDetailDto
                 {
                     OrderId = item.OrderId,
                     ProductId = item.ProductId,
                     Quantity = item.Quantity,
                     Price = item.Price,
                     Total = item.Total
                 }).ToList()
            };
        }
    }
}

