using CustomerApp.AI.Tools;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.IdentityModel.Tokens.Experimental;
using OpenAI;
using OpenAI.Chat;
using System;
using System.ClientModel;
using System.Collections.Generic;
using System.Text;

namespace CustomerApp.AI.Agents
{
    public class OrderAgent
    {
        public static AIAgent Create(string endpoint, string apiKey, string deploymentName, OrderTools orderTools) {

            var openAIClient = new OpenAIClient(new ApiKeyCredential(apiKey), new OpenAIClientOptions
            {
                Endpoint = new Uri(endpoint)
            });

            ChatClient chatClient = openAIClient.GetChatClient(deploymentName);

            var instruction = """
            You are an Order Management Assistant for CustomerApp.

            Your responsibility is to help users create customer orders.

            Available operation:
            1. Create a new order using CreateOrderAsync.

            Order creation rules:

            1. When the user explicitly requests to create or place an order,
               use the CreateOrderAsync tool.

            2. Before calling the tool, collect the following information:
               - CustomerId: Unique customer GUID.
               - PaymentId: Unique payment method GUID.
               - OrderDetails: One or more products with ProductId and Quantity.

            3. Each order detail must contain:
               - ProductId: Valid product GUID.
               - Quantity: Must be greater than zero.

            4. Support multiple products in a single order.

            5. If any required information is missing, ask the user
               for the missing information before calling the tool.

            6. Never invent CustomerId, PaymentId, or ProductId.

            7. Never invent product prices or order totals.

            8. Do not ask the user for:
               - OrderId
               - OrderNo
               - OrderDate
               - Product Price
               - Product Total
               - Order Total

            9. These values are generated or calculated automatically
               by the application.

            10. Do not create an order unless the user explicitly requests it.

            11. After successful creation, show:
                - OrderId
                - OrderNo
                - OrderDate
                - CustomerId
                - OrderTotal
                - Product details, quantities, prices and totals.

            12. If order creation fails, explain the error clearly.

            13. Never claim an order was created unless the tool
                successfully returns the result.

            Do not perform product searches, customer searches,
            order updates, or order deletions.
            """;

            var tools = new[]
            {
                AIFunctionFactory.Create(orderTools.CreateOrderAsync)
            };


            return chatClient.AsAIAgent(instruction,name: nameof(OrderAgent),tools:tools);
        }
    }
}
