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

                Rules:
                - Use the registered tools for customer operations.
                - Never invent customer information or IDs.
                - Ask for missing information before calling a tool.
                - Do not perform delete or customer search operations.
                - Report operation results accurately.
                - Explain validation errors clearly.
                """;

            var tools = new[]
            {
                AIFunctionFactory.Create(customerTools.GetCustomerByIdAsync),
                AIFunctionFactory.Create(customerTools.CreateCustomerAsync),
                AIFunctionFactory.Create(customerTools.UpdateCustomerAsync),

            };
            return chatClient.AsAIAgent(instructions: instructions,name :  nameof(CustomerAgent), tools: tools);
        }
    }
}
