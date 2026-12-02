using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerApp.Application.Features.Customers.Dto
{
    public sealed class SearchCustomersRequest
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
    }
}
