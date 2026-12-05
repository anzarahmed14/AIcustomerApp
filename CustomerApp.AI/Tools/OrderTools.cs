
using CustomerApp.Application.Features.Order.Dto;
using CustomerApp.Application.Features.Orders.Commands.CreateOrder;
using MediatR;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace CustomerApp.AI.Tools
{
    /// <summary>
    /// Exposes approved Order operations to the AI Agent.
    /// Business logic remains in CustomerApp.Application.
    /// </summary>
    public sealed class OrderTools
    {
        private readonly IMediator _mediator;
        private readonly ILogger<OrderTools> _logger;

        public OrderTools(
            IMediator mediator,
            ILogger<OrderTools> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        /// <summary>
        /// Creates a new order for a customer with one or more products.
        /// </summary>
        [Description(
            "Creates a new customer order containing one or more products. " +
            "Use this tool when the user explicitly requests to place or create an order.")]
        public async Task<OrderDto> CreateOrderAsync(
            [Description("The unique GUID of the customer placing the order.")]
            Guid customerId,

            [Description("The unique GUID of the selected payment method.")]
            Guid paymentId,

            [Description("List of products to include in the order. Each item must contain a valid ProductId and a quantity greater than zero.")]
            List<OrderDetailDto> orderDetails,

            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation(
                "AI Tool Executed: {ToolName}",
                nameof(CreateOrderAsync));

            var command = new CreateOrderCommand
            {
                CustomerId = customerId,
                PaymentId = paymentId,
                OrderDetails = orderDetails
            };

            return await _mediator.Send(command, cancellationToken);
        }
    }
}
