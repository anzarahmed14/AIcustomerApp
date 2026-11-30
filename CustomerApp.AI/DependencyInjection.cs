using Azure.AI.Projects;
using Azure.Identity;
using CustomerApp.AI.Agents;
using CustomerApp.AI.Configuration;
using CustomerApp.AI.Tools;
using Microsoft.Agents.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerApp.AI
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddCustomerAppAI( this IServiceCollection services, IConfiguration configuration)
        {
            // 1. Configuration
            services.Configure<AzureAIOptions>(options =>
            {
                var section = configuration.GetSection(
                    AzureAIOptions.SectionName);

                options.ApiKey = section["ApiKey"] ?? string.Empty;
                options.Endpoint = section["Endpoint"] ?? string.Empty;
                options.DeploymentName = section["DeploymentName"] ?? string.Empty;

                Console.WriteLine($"ApiKey : {options.ApiKey}");
                Console.WriteLine($"Endpoint :{options.Endpoint}");
                Console.WriteLine($"DeploymentName : {options.DeploymentName}");


            });

            // 3. Product tools
            services.AddScoped<ProductTools>();

            // 4. Product agent
            services.AddScoped<AIAgent>(serviceProvider =>
            {
                var options = serviceProvider
                    .GetRequiredService<IOptions<AzureAIOptions>>()
                    .Value;

                var productTools = serviceProvider.GetRequiredService<ProductTools>();

                return ProductAgent.Create(
                    options.Endpoint,
                    options.ApiKey,
                    options.DeploymentName,
                    productTools);
            });

            return services;
        }
    }
}
