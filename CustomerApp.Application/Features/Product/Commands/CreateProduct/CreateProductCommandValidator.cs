using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerApp.Application.Features.Product.Commands.CreateProduct
{
    public class CreateProductCommandValidator:AbstractValidator<CreateProductCommand>
    {
        public CreateProductCommandValidator()
        {
            RuleFor(x=>x.ProductName).NotEmpty().WithMessage("Product name is required");
            RuleFor(x => x.ProductPrice).GreaterThan(0).WithMessage("Product price greater than zero");
            RuleFor(x => x.ProductCode).NotEmpty().WithMessage("Product code is required");

        }
    }
}
