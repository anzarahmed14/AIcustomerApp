using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerApp.Application.Features.Product.Commands.UpdateProduct
{
    public class UpdateProductCommandValidator:AbstractValidator<UpdateProductCommand>
    {
        public UpdateProductCommandValidator()
        {
            RuleFor(x => x.ProductId)
              .NotEmpty()
              .WithMessage("Product ID is required.");
            RuleFor(x => x.ProductName).NotEmpty().WithMessage("Product name is required");
            RuleFor(x => x.ProductPrice).GreaterThan(0).WithMessage("Product price greater than zero");
            RuleFor(x => x.ProductCode).NotEmpty().WithMessage("Product code is required");
        }
    }
}
