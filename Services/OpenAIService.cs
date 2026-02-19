using OpenAI;
using OpenAI.Chat;
using System;
using System.Collections.Generic;
using System.ClientModel;
using System.Text.Json;
using System.Threading.Tasks;

namespace GCOFeb26Chatbot.Services
{
    public class OpenAIService
    {
        private readonly ChatClient _chatClient;
        private readonly List<ChatMessage> _conversationHistory;
        private const string FALLBACK_MESSAGE = "I'm sorry, I cannot answer your query at the moment.";

        public OpenAIService(string endpoint, string apiKey, string deploymentName)
        {
            // Configure OpenAI client for Azure endpoint
            var options = new OpenAIClientOptions();
            options.Endpoint = new Uri(endpoint.TrimEnd('/'));
            
            var client = new OpenAIClient(new ApiKeyCredential(apiKey), options);
            _chatClient = client.GetChatClient(deploymentName);
            _conversationHistory = new List<ChatMessage>();
            InitializeSystemPrompt();
        }

        private void InitializeSystemPrompt()
        {
            string systemPrompt = @"You are a helpful assistant for TechGear UK, a clothing retailer.

Your responsibilities:
1. Answer company information questions using the knowledge base provided
2. For inventory questions (product availability, stock count, or price), you MUST use the query_inventory function
3. For any question outside company info or inventory, respond EXACTLY with: 'I'm sorry, I cannot answer your query at the moment.'

Company Information (Knowledge Base):
- Location: 124 High Street, London, EC1A 1BB
- Office Hours: Monday to Friday, 09:00 - 18:00. Saturday, 10:00 - 16:00.
- Delivery Policy: Standard delivery takes 3-5 working days. Next-day delivery is available for £5.99.
- Returns: Items can be returned within 30 days of purchase with a valid receipt.
- Contact: support@techgear.co.uk or 020 7946 0000

Important formatting rules:
- Always use UK English spelling
- Display all prices in GBP with £ symbol (e.g., £5.99, £25.00)
- For availability queries: respond 'Yes (X in stock)' if in stock, or '0 / Out of stock' if not
- For stock count queries: respond with just the number
- Be concise and direct in your responses";

            _conversationHistory.Add(ChatMessage.CreateSystemMessage(systemPrompt));
        }

        public async Task<string> ProcessQueryAsync(string userQuery, InventoryService inventoryService)
        {
            try
            {
                // Add user message to history
                _conversationHistory.Add(ChatMessage.CreateUserMessage(userQuery));

                // Define the function tool
                ChatTool inventoryTool = ChatTool.CreateFunctionTool(
                    functionName: "query_inventory",
                    functionDescription: "Query the inventory database for product information including availability, stock count, and pricing",
                    functionParameters: BinaryData.FromString(@"
                    {
                        ""type"": ""object"",
                        ""properties"": {
                            ""product_name"": {
                                ""type"": ""string"",
                                ""description"": ""The name of the product (e.g., 'Waterproof Commuter Jacket', 'Tech-Knit Hoodie', 'Dry-Fit Running Tee')""
                            },
                            ""size"": {
                                ""type"": ""string"",
                                ""description"": ""The size of the product (S, M, L, XL). Optional for price queries."",
                                ""enum"": [""S"", ""M"", ""L"", ""XL""]
                            },
                            ""query_type"": {
                                ""type"": ""string"",
                                ""enum"": [""availability"", ""stock"", ""price""],
                                ""description"": ""Type of query: 'availability' (check if in stock), 'stock' (get count), 'price' (get price)""
                            }
                        },
                        ""required"": [""product_name"", ""query_type""]
                    }")
                );

                ChatCompletionOptions options = new()
                {
                    Tools = { inventoryTool }
                };

                // Get response from OpenAI
                ChatCompletion completion = await _chatClient.CompleteChatAsync(_conversationHistory, options);

                // Check if function was called
                if (completion.FinishReason == ChatFinishReason.ToolCalls)
                {
                    // Add assistant's response to history
                    _conversationHistory.Add(ChatMessage.CreateAssistantMessage(completion));

                    foreach (ChatToolCall toolCall in completion.ToolCalls)
                    {
                        if (toolCall.FunctionName == "query_inventory")
                        {
                            // Parse function arguments
                            var args = JsonSerializer.Deserialize<InventoryQueryArgs>(toolCall.FunctionArguments);

                            if (args == null)
                                continue;

                            // Execute the function
                            string functionResult = ExecuteInventoryQuery(args, inventoryService);

                            // Add function result to conversation
                            _conversationHistory.Add(ChatMessage.CreateToolMessage(toolCall.Id, functionResult));
                        }
                    }

                    // Get final response with function result
                    ChatCompletion finalCompletion = await _chatClient.CompleteChatAsync(_conversationHistory, options);
                    _conversationHistory.Add(ChatMessage.CreateAssistantMessage(finalCompletion));
                    
                    return finalCompletion.Content[0].Text;
                }
                else
                {
                    // No function call - direct response
                    _conversationHistory.Add(ChatMessage.CreateAssistantMessage(completion));
                    return completion.Content[0].Text;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing query: {ex.Message}");
                return FALLBACK_MESSAGE;
            }
        }

        private string ExecuteInventoryQuery(InventoryQueryArgs args, InventoryService inventoryService)
        {
            return args.QueryType.ToLower() switch
            {
                "availability" => inventoryService.CheckAvailability(args.ProductName, args.Size ?? ""),
                "stock" => inventoryService.GetStockCount(args.ProductName, args.Size ?? ""),
                "price" => inventoryService.GetPrice(args.ProductName),
                _ => "Invalid query type"
            };
        }
    }

    public class InventoryQueryArgs
    {
        public string ProductName { get; set; } = string.Empty;
        public string? Size { get; set; }
        public string QueryType { get; set; } = string.Empty;
    }
}
