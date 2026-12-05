using CustomerApp.Application.Features.Customers.Dto;
using CustomerApp.Application.Features.PaymentMethod.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerApp.Application.Features.PaymentMethod.Queries.SearchPaymentMethods
{
 
    public sealed record SearchPaymentMethods(string PaymentMethodName, string Code) : IRequest<IReadOnlyList<PaymentMethodDto>>;
}
