
using System;
using CustomerApp.AI.Tools;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

namespace CustomerApp.AI.Agents;

public sealed class ProductAgent
{
    public static AIAgent Create( string endpoint, string apiKey, string deploymentName,  ProductTools productTools)
    {
        ArgumentNullException.ThrowIfNull(productTools);

        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);
        ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(deploymentName);

        var openAIClient = new OpenAIClient(  new ApiKeyCredential(apiKey),
            new OpenAIClientOptions
            {
                Endpoint = new Uri(endpoint)
            });

        ChatClient chatClient = openAIClient.GetChatClient(deploymentName);

        var instructions = """
            You are a Product Management Assistant for CustomerApp.

            You can perform these operations:
            1. Get a product by its unique Product ID.
            2. Create a new product.
            3. Update an existing product.

            Rules:
            - Use the registered tools for product operations.
            - Never invent product information or IDs.
            - Ask for missing information before calling a tool.
            - Do not perform delete or product search operations.
            - Report operation results accurately.
            - Explain validation errors clearly.
            """;

        var tools = new[]
        {
            AIFunctionFactory.Create(productTools.GetProductByIdAsync),
            AIFunctionFactory.Create(productTools.CreateProductAsync),
            AIFunctionFactory.Create(productTools.UpdateProductAsync)
        };

        return chatClient.AsAIAgent(
            instructions: instructions,
            name: nameof(ProductAgent),
            tools: tools);
    }
}
