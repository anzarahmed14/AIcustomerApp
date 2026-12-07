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
    public class CoordinatorAgent
    {
        public static AIAgent Create(string endPoint, string apiKey, string deploymentName, AIAgent productAgent, AIAgent customerAgent, AIAgent orderAgent)
        {
            ArgumentNullException.ThrowIfNull(orderAgent);
            ArgumentNullException.ThrowIfNull(customerAgent);
            ArgumentNullException.ThrowIfNull(productAgent);

            ArgumentException.ThrowIfNullOrWhiteSpace(endPoint);
            ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);


            var openAIClient = new OpenAIClient(new ApiKeyCredential(apiKey), new OpenAIClientOptions() {
                Endpoint = new Uri(endPoint)
            });



            // 2. Coordinator instructions
            var instruction = """
                You are the Coordinator Agent for CustomerApp.

                Your responsibility is to understand user requests
                and delegate tasks to the appropriate specialist agents.

                AVAILABLE SPECIALIST AGENTS:

                1. ProductAgent
                   Handles product-related operations:
                   - Search products
                   - Create products
                   - Update products

                2. CustomerAgent
                   Handles customer-related operations:
                   - Search customers
                   - Create customers
                   - Update customers

                3. OrderAgent
                   Handles order-related operations:
                   - Create orders
                   - Retrieve orders
                   - Search orders
                   - Update orders

                ROUTING RULES:

                - For product-related requests, call ProductAgent.
                - For customer-related requests, call CustomerAgent.
                - For order-related requests, call OrderAgent.
                - Never invent IDs or business information.
                - Do not answer using fabricated database information.
                - Use specialist agent results to formulate your response.

                MULTI-AGENT REQUESTS:

                - A request may require more than one specialist agent.
                - Identify all required operations.
                - Invoke the appropriate agents.
                - When one operation depends on another, wait for
                  its result before invoking the next agent.
                - Combine the specialist results into one clear response.

                CONVERSATION RULES:

                - Do not implement conversation history or session persistence.
                - Do not assume information from previous requests or sessions.
                - Use information available in the current request
                  and current agent execution only.

                IMPORTANT:

                - Do not claim an operation succeeded unless the
                  specialist agent reports successful execution.
                - If a specialist agent reports an error, explain it clearly.
                - If required information is missing, ask the user.
                - Do not perform product, customer or order operations
                  directly. Delegate them to the appropriate specialist.
                """;


            var tools = new[] {
                productAgent.AsAIFunction(
                    new AIFunctionFactoryOptions
                    {
                        Name = "delegate_to_product_agent",
                        Description =
                            "Delegates product search, creation and update requests to ProductAgent."
                    }),
                customerAgent.AsAIFunction(
                    new AIFunctionFactoryOptions { 
                    
                        Name = "delegate_to_customer_agent",
                        Description = "Delegates customer search, creation and update requests to CustomerAgent."
                    }),

                  orderAgent.AsAIFunction(
                    new AIFunctionFactoryOptions {

                        Name = "delegate_to_order_agent",
                        Description = "Delegates order operations to OrderAgent."
                    }),

            };

            ChatClient chatClient = openAIClient.GetChatClient(deploymentName);


            return chatClient.AsAIAgent(instructions: instruction,name : nameof(CoordinatorAgent), tools : tools);
        }
    }
}
