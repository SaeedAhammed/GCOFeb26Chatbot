using System;
using System.Threading.Tasks;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

namespace GCOFeb26Chatbot
{
    public class DeploymentTester
    {
        private static readonly string[] CommonDeployments = new[]
        {
            "gpt-4o-mini",
            "gpt-4o",
            "gpt-4",
            "gpt-4-turbo",
            "gpt-35-turbo",
            "gpt-4-32k",
            "gpt-35-turbo-16k"
        };

        public static async Task<string> FindWorkingDeploymentAsync(string endpoint, string apiKey)
        {
            Console.WriteLine("🔍 Testing Azure OpenAI deployments...\n");

            foreach (var deployment in CommonDeployments)
            {
                Console.Write($"Testing '{deployment}'... ");
                
                try
                {
                    var options = new OpenAIClientOptions();
                    options.Endpoint = new Uri(endpoint.TrimEnd('/'));
                    
                    var client = new OpenAIClient(new ApiKeyCredential(apiKey), options);
                    var chatClient = client.GetChatClient(deployment);

                    var messages = new[] { ChatMessage.CreateUserMessage("Hi") };
                    var response = await chatClient.CompleteChatAsync(messages);

                    if (response != null && !string.IsNullOrEmpty(response.Value.Content[0].Text))
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("✓ WORKS!");
                        Console.ResetColor();
                        Console.WriteLine($"   Response: {response.Value.Content[0].Text.Substring(0, Math.Min(50, response.Value.Content[0].Text.Length))}...\n");
                        return deployment;
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"✗ Failed - {ex.Message.Split('\n')[0]}");
                    Console.ResetColor();
                }
            }

            return null;
        }
    }
}
