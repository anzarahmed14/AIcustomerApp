using CustomerApp.Application.Features.Order.Dto;
using CustomerApp.Application.Interfaces;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

using OrderEntity = CustomerApp.Domain.Entities.Order;

namespace CustomerApp.Application.Features.Orders.Commands.UpdateOrder
{
    public class UpdateOrderCommandHandler : IRequestHandler<UpdateOrderCommand, OrderDto>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        public UpdateOrderCommandHandler(IOrderRepository orderRepository, IProductRepository productRepository)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
        }

        public async Task<OrderDto> Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
        {


            var order = await _orderRepository.GetByIdAsync(request.OrderId);

            if (order == null) {
                throw new ArgumentException(     $"Order not found: {request.OrderId}");
            }

            if (request.OrderDetails ==  null || request.OrderDetails.Count == 0)
            {
                throw new ArgumentException($"Atleast one product require to update the order");
            }

            if (request.CustomerId.HasValue)
            {
                order.CustomerId = request.CustomerId.Value;
            }

            if (request.PaymentId.HasValue)
            {
                order.PaymentId = request.PaymentId.Value;
            }

            // Step 4: Replace existing order details
            order.OrderDetails.Clear();

            decimal orderTotal = 0;

            foreach (var item in request.OrderDetails)
            {
                if (item.Quantity <= 0) {
                    throw new ArgumentException($"Product quantity must be greater than zero.");
                }

                // Retrieve actual product price from database
                var product = await _productRepository.GetByIdAsync(
                    item.ProductId);

                if (product == null)
                {
                    throw new ArgumentException(  $"Product not found: {item.ProductId}");
                }

                decimal detailTotal = item.Quantity * product.Price;

                order.OrderDetails.Add(
                new Domain.Entities.OrderDetail
                {
                    OrderId = order.OrderId,
                    ProductId = product.ProductId,
                    Quantity = item.Quantity,
                    Price = product.Price,
                    Total = detailTotal
                });

                orderTotal += detailTotal;

            }
            order.OrderTotal = orderTotal;
            await _orderRepository.UpdateAsync(order);

            // Step 7: Return updated order
            return new OrderDto
            {
                OrderId = order.OrderId,
                CustomerId = order.CustomerId,
                PaymentId = order.PaymentId,
                OrderDate = order.OrderDate,
                OrderNo = order.OrderNo,
                OrderTotal = order.OrderTotal,

                OrderDetails = order.OrderDetails.Select(item =>
                    new OrderDetailDto
                    {
                        OrderId = item.OrderId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Price = item.Price,
                        Total = item.Total
                    }).ToList()
            };

            //var order = new OrderEntity
            //{
            //    OrderId = request.OrderId,
            //    CustomerId = request.CustomerId,
            //    PaymentId = request.PaymentId,
            //    OrderDate = request.OrderDate,
            //    OrderNo = request.OrderNo,
            //    OrderTotal = request.OrderTotal
            //};

            //await _orderRepository.UpdateAsync(order);

            //return new OrderDto
            //{
            //    OrderId = request.OrderId,
            //    CustomerId = request.CustomerId,
            //    PaymentId = request.PaymentId,
            //    OrderDate = request.OrderDate,
            //    OrderNo = request.OrderNo,
            //    OrderTotal = request.OrderTotal,
            //    OrderDetails = order.OrderDetails.Select(od => new OrderDetailDto
            //    {
            //        ProductId = od.ProductId,
            //        Quantity = od.Quantity,
            //        Price = od.Price,

            //    }).ToList()
            //};
        }
    }
}

