using Azure.AI.Projects;
using Azure.Identity;
using CustomerApp.AI.Agents;
using CustomerApp.AI.Configuration;
using CustomerApp.AI.Tools;
using CustomerApp.AI.Workflows;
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


            });

            // 3. Product tools
            services.AddScoped<ProductTools>();
       

            // 4. Product agent
            // Register Product Agent
            services.AddKeyedScoped<AIAgent>("ProductAgent", (serviceProvider, key) =>
            {
                var options = serviceProvider
                    .GetRequiredService<IOptions<AzureAIOptions>>()
                    .Value;

                var productTools = serviceProvider
                    .GetRequiredService<ProductTools>();

                return ProductAgent.Create(
                    options.Endpoint,
                    options.ApiKey,
                    options.DeploymentName,
                    productTools);
            });
            services.AddScoped<CustomerTools>();
            // Register Customer Agent
            services.AddKeyedScoped<AIAgent>("CustomerAgent", (serviceProvider, key) =>
            {
                var options = serviceProvider
                    .GetRequiredService<IOptions<AzureAIOptions>>()
                    .Value;

                var customerTools = serviceProvider
                    .GetRequiredService<CustomerTools>();

                return CustomerAgent.Create(
                    options.Endpoint,
                    options.ApiKey,
                    options.DeploymentName,
                    customerTools);
            });
            services.AddScoped<PaymentTools>();
            services.AddScoped<OrderTools>();

            services.AddKeyedScoped<AIAgent>("OrderAgent", (serviceProvider, key) =>
            {
                var options = serviceProvider
                    .GetRequiredService<IOptions<AzureAIOptions>>()
                    .Value;

                var orderTools = serviceProvider
                    .GetRequiredService<OrderTools>();

                var customerTools = serviceProvider
                .GetRequiredService<CustomerTools>();


                var productTools = serviceProvider
                .GetRequiredService<ProductTools>();

                var paymentTools = serviceProvider
               .GetRequiredService<PaymentTools>();

                return OrderAgent.Create(
                    options.Endpoint,
                    options.ApiKey,
                    options.DeploymentName,
                    orderTools, customerTools, productTools, paymentTools);
            });

            // Register Coordinator Agent
            services.AddKeyedScoped<AIAgent>("CoordinatorAgent",
                (serviceProvider, key) =>
                {
                    var options = serviceProvider
                        .GetRequiredService<IOptions<AzureAIOptions>>()
                        .Value;

                    // Resolve existing specialist agents
                    var productAgent = serviceProvider
                        .GetRequiredKeyedService<AIAgent>("ProductAgent");

                    var customerAgent = serviceProvider
                        .GetRequiredKeyedService<AIAgent>("CustomerAgent");

                    var orderAgent = serviceProvider
                        .GetRequiredKeyedService<AIAgent>("OrderAgent");

                    return CoordinatorAgent.Create(
                        options.Endpoint,
                        options.ApiKey,
                        options.DeploymentName,
                        productAgent,
                        customerAgent,
                        orderAgent);
                });
            // Register customer query workflow
            services.AddScoped<CustomerQueryWorkflow>();

            return services;
        }
    }
}
