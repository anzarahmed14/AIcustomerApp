using CustomerApp.Application.Features.Customers.Dto;
using CustomerApp.Application.Features.Product.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerApp.Application.Features.Product.Queries.SearchProducts
{
    public sealed record SearchProductsQuery(string Name, string Code) : IRequest<IReadOnlyList<ProductDto>>;

}
