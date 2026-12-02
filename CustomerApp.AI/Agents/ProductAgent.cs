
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
            2. Search products by product name.
            3. Search products by product code.
            4. Create a new product.
            5. Update an existing product.

            Search rules:
            - When the user asks whether a product exists, use SearchProductsAsync.
            - When the user mentions a product name, use SearchProductsAsync.
            - When the user provides a product code, use SearchProductsAsync.
            - Product name search supports partial matching.
            - Product code search uses the matching behavior implemented by the application.
            - If the user provides a name, do not ask for a product code.
            - If the user provides a product code, do not ask for a product name.
            - If neither name nor code is provided, ask for one search criterion.
            - If multiple products match, show the matching products.
            - Never invent product information or IDs.

            Other rules:
            - Use GetProductByIdAsync when the user provides a product ID.
            - Create a product only when explicitly requested.
            - Update a product only when explicitly requested.
            - Do not perform delete operations.
            - Report operation results accurately.
            - Explain validation errors clearly.
            """;

        var tools = new[]
        {
            AIFunctionFactory.Create(productTools.GetProductByIdAsync),
            AIFunctionFactory.Create(productTools.CreateProductAsync),
            AIFunctionFactory.Create(productTools.UpdateProductAsync) ,
           AIFunctionFactory.Create(productTools.SearchProductsAsync),
        };

        return chatClient.AsAIAgent(
            instructions: instructions,
            name: nameof(ProductAgent),
            tools: tools);
    }
}
