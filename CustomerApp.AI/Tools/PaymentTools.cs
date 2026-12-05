
using CustomerApp.Application.Features.PaymentMethod.Dto;
using CustomerApp.Application.Features.PaymentMethod.Queries.SearchPaymentMethods;
using MediatR;
using Microsoft.Extensions.Logging;
using System.ComponentModel;

namespace CustomerApp.AI.Tools
{
    /// <summary>
    /// Exposes approved Payment Method operations to the AI Agent.
    /// Business logic remains in CustomerApp.Application.
    /// </summary>
    public sealed class PaymentTools
    {
        private readonly IMediator _mediator;
        private readonly ILogger<PaymentTools> _logger;

        public PaymentTools(
            IMediator mediator,
            ILogger<PaymentTools> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        /// <summary>
        /// Searches payment methods by name or payment code.
        /// </summary>
        [Description(
            "Searches available payment methods by payment method name or payment code.")]
        public async Task<IReadOnlyList<PaymentMethodDto>>
            SearchPaymentMethodsAsync(
                [Description("Optional payment method name. Supports partial matching.")]
                string? paymentMethodName,

                [Description("Optional payment method code. Supports exact matching.")]
                string? code,

                CancellationToken cancellationToken = default)
        {
            _logger.LogInformation(
                "AI Tool Executed: {ToolName}",
                nameof(SearchPaymentMethodsAsync));

            var query = new SearchPaymentMethods(   paymentMethodName,  code);

            return await _mediator.Send(query, cancellationToken);
        }
    }
}
