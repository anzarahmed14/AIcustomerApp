using CustomerApp.Application.Features.Customers.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerApp.Application.Features.Customers.Queries.SearchCustomers
{
    public sealed record SearchCustomersQuery(string Name, string Email) :   IRequest<IReadOnlyList<CustomerDto>>;
    
}
