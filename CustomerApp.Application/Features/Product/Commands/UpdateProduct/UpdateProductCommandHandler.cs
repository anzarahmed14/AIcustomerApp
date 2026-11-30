using CustomerApp.Application.Features.Product.Dto;
using CustomerApp.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductEntity = CustomerApp.Domain.Entities.Product;

namespace CustomerApp.Application.Features.Product.Commands.UpdateProduct
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, ProductDto>
    {
        private readonly IProductRepository _productRepository;
        public UpdateProductCommandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<ProductDto> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {

            // 1. Retrieve existing product
            var product = await _productRepository.GetByIdAsync(request.ProductId);

            // 2. Check whether product exists
            if (product == null)
            {
                throw new KeyNotFoundException($"Product with ID '{request.ProductId}' was not found.");
            }

            // 3. Update existing entity
            product.Name = request.ProductName;
            product.Price = request.ProductPrice;
            product.Code = request.ProductCode;
            product.IsActive = request.IsActive;



            await _productRepository.UpdateAsync(product);
            return new ProductDto
            {
                ProductId = request.ProductId,
                ProductName = request.ProductName,
                ProductPrice = request.ProductPrice,
                ProductCode = request.ProductCode,
                IsActive = request.IsActive,
            };
        }
    }
}
