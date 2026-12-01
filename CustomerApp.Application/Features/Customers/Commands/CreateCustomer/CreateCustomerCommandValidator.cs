using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerApp.Application.Features.Customers.Commands.CreateCustomer
{
    public class CreateCustomerCommandValidator: AbstractValidator<CreateCustomerCommand>
    {
        public CreateCustomerCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Customer name is require");
            RuleFor(x => x.Email).NotEmpty().WithMessage("Customer email is require");
            RuleFor(x => x.Address).NotEmpty().WithMessage("Customer address is require");
        }
    }
}
