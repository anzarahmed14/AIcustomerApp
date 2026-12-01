using CustomerApp.Application.Features.Customers.Dto;
using CustomerApp.Application.Interfaces;
using CustomerApp.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerApp.Application.Features.Customers.Commands.UpdateCustomer
{
    public class UpdateCustomerCommandHandler: IRequestHandler<UpdateCustomerCommand,  CustomerDto>
    {
        private readonly ICustomerRepository _customerRepository;

        public UpdateCustomerCommandHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<CustomerDto> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
        {
           
            var customer = await _customerRepository.GetByIdAsync(request.Id);

            // 2. Check whether customer exists
            if (customer == null)
            {
                throw new KeyNotFoundException($"Product with ID '{request.Id}' was not found.");
            }
            customer.Id = request.Id;
            customer.Name = request.Name;
            customer.Email = request.Email;
            customer.Address = request.Address;
            customer.City = request.City;
            customer.PostalCode = request.PostalCode;
            customer.Country = request.Country;
         


            await _customerRepository.UpdateAsync(customer);

            return new CustomerDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Email = customer.Email,
                Address = customer.Address,
                City = customer.City,
                Country = customer.Country
            };
        }
    }
}
