using CustomerApp.Application.Features.Customers.Dto;
using CustomerApp.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerApp.Application.Features.Customers.Queries.SearchCustomers
{
    public class SearchCustomersQueryHandler : IRequestHandler<SearchCustomersQuery, IReadOnlyList<CustomerDto>?>
    {
        private readonly ICustomerRepository _customerRepository;
        public SearchCustomersQueryHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<IReadOnlyList<CustomerDto>?> Handle(  SearchCustomersQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Name) &&
                string.IsNullOrWhiteSpace(request.Email))
            {
                throw new ArgumentException(
                    "At least one search criteria (Name or Email) is required.");
            }

            var customers = await _customerRepository.FindAllAsync(
                c =>
                    (!string.IsNullOrWhiteSpace(request.Name) &&
                     c.Name.Contains(request.Name)) ||
                    (!string.IsNullOrWhiteSpace(request.Email) &&
                     c.Email == request.Email));

            return customers.Select(c => new CustomerDto
            {
               City=c.City,
               Address = c.Address,
               Name = c.Name,
               Email= c.Email,
               Country=c.Country,
               PostalCode = c.PostalCode,
               Id = c.Id,

                // Map your Customer properties to CustomerDto
            }).ToList();
        }
    }
}
