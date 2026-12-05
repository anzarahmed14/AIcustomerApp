using CustomerApp.Application.Features.Customers.Dto;
using CustomerApp.Application.Features.Product.Dto;
using CustomerApp.Application.Interfaces;
using CustomerApp.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerApp.Application.Features.Product.Queries.SearchProducts
{
    public class SearchProductsQueryHandler : IRequestHandler<SearchProductsQuery, IReadOnlyList<ProductDto>?>
    {
        private readonly IProductRepository _productRepository;

        public SearchProductsQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IReadOnlyList<ProductDto>?> Handle(SearchProductsQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Name) && string.IsNullOrWhiteSpace(request.Code))
            {
                throw new ArgumentException(
                   "At least one search criteria (Code or Name) is required.");
            }

            var products = await _productRepository.FindAllAsync(c => (
                !string.IsNullOrWhiteSpace(request.Name) || !string.IsNullOrWhiteSpace(request.Code) 
            ));


            return products.Select(c => new ProductDto
            {
                ProductCode = c.Code,
                ProductPrice = c.Price,
                ProductName = c.Name,
                IsActive = c.IsActive,
                ProductId = c.ProductId,
                // Map your Product properties to ProductDto
            }).ToList();

        }
    }
}
