using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerApp.Application.Features.Order.Services
{
    public static class OrderNumberGenerator
    {
        public static string Generate()
        {
            var date = DateTime.Now.ToString("yyyyMMdd");
            var randomNumber = Random.Shared.Next(100, 1000);

            return $"ORD-{date}-{randomNumber}";
        }
    }
}
