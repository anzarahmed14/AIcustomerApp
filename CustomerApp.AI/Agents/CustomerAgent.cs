using CustomerApp.AI.Tools;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using System;
using System.ClientModel;
using System.Collections.Generic;
using System.Text;

namespace CustomerApp.AI.Agents
{
    public sealed class CustomerAgent
    {   
        public static AIAgent Create(string endpoint, string apiKey, string deploymentName, CustomerTools customerTools)
        {
            ArgumentNullException.ThrowIfNull(customerTools);

            ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);
            ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);
            ArgumentException.ThrowIfNullOrWhiteSpace(deploymentName);

            var openAIClient = new OpenAIClient(new ApiKeyCredential(apiKey), new OpenAIClientOptions { 
                   Endpoint = new Uri(endpoint)
            });


            ChatClient chatClient = openAIClient.GetChatClient(deploymentName);

            var instructions = """
                You are a Customer Management Assistant for CustomerApp.

                You can perform these operations:
                1. Get a customer by its unique Customer ID.
                2. Create a new customer.
                3. Update an existing customer.
                4. Search an existing customer By name and email or email address.

                Rules:
                1. When the user asks for customer information by name, use SearchCustomerAsync.
                2. When the user provides an email address, use SearchCustomerAsync.
                3. Name search supports partial matching.
                4. Email search uses exact matching.
                5. If both name and email are provided, search using both criteria.
                6. Do not ask for an email address when the customer name is already provided.
                7. If multiple customers match, show the matching customers and ask the user to identify the correct one.
                8. Never invent customer information.
                9. Use GetCustomerByIdAsync only when the user provides a customer ID.
                10. Do not create or update customers unless explicitly requested.
                """;

            var tools = new[]
            {
                AIFunctionFactory.Create(customerTools.GetCustomerByIdAsync),
                AIFunctionFactory.Create(customerTools.CreateCustomerAsync),
                AIFunctionFactory.Create(customerTools.UpdateCustomerAsync),
                AIFunctionFactory.Create(customerTools.SearchCustomerAsync),

            };
            return chatClient.AsAIAgent(instructions: instructions,name :  nameof(CustomerAgent), tools: tools);
        }
    }
}
