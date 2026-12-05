using CustomerApp.Application.Features.Customers.Dto;
using CustomerApp.Application.Features.PaymentMethod.Dto;
using CustomerApp.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerApp.Application.Features.PaymentMethod.Queries.SearchPaymentMethods
{
    public class SearchPaymentMethodsHandler : IRequestHandler<SearchPaymentMethods, IReadOnlyList<PaymentMethodDto>?>
    {
        private readonly IPaymentMethodRepository _paymentMethodRepository;

        public SearchPaymentMethodsHandler(IPaymentMethodRepository paymentMethodRepository)
        {
            _paymentMethodRepository = paymentMethodRepository;
        }

        public async Task<IReadOnlyList<PaymentMethodDto>?> Handle(SearchPaymentMethods request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.PaymentMethodName) &&
                string.IsNullOrWhiteSpace(request.Code))
            {
                throw new ArgumentException(
                    "At least one search criteria (PaymentMethodName or Code) is required.");
            }

            var paymentMethods = await _paymentMethodRepository.FindAllAsync(
                c =>
                    (!string.IsNullOrWhiteSpace(request.Code) &&
                     c.Code.Contains(request.Code)) ||
                    (!string.IsNullOrWhiteSpace(request.PaymentMethodName) &&
                     c.PaymentMethodName == request.PaymentMethodName));

            return paymentMethods.Select(c => new PaymentMethodDto
            {
                Code = c.Code,
                PaymentMethodName = c.PaymentMethodName,
                PaymentId = c.PaymentId,
                IsActive = c.IsActive,
              

                // Map your Customer properties to CustomerDto
            }).ToList();

        }
    }
}
