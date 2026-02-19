using System;
using System.Threading.Tasks;

namespace GCOFeb26Chatbot
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║     TechGear UK Chatbot (GCO Feb 26)   ║");
            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.WriteLine();

            // HARDCODED Azure OpenAI credentials
            string? azureEndpoint = "https://greatcodeoff.openai.azure.com/";
            string? azureApiKey = Environment.GetEnvironmentVariable("AZURE_OPENAI_KEY") ?? "YOUR_API_KEY_HERE";  // Set via environment variable
            
            // AUTO-DETECT working deployment
            Console.WriteLine("🔍 Finding working Azure OpenAI deployment...\n");
            string? deploymentName = await DeploymentTester.FindWorkingDeploymentAsync(azureEndpoint, azureApiKey);
            
            if (string.IsNullOrEmpty(deploymentName))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ ERROR: No working deployment found!");
                Console.WriteLine("Please contact contest organizers for the correct deployment name.");
                Console.ResetColor();
                return;
            }
            
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✓ Using deployment: {deploymentName}\n");
            Console.ResetColor();

            // Initialize chatbot
            var chatbot = new ChatbotService(azureEndpoint, azureApiKey, deploymentName);
            chatbot.Initialize();

            // Check if test mode
            if (args.Length > 0 && args[0] == "--test")
            {
                var testRunner = new TestRunner(chatbot);
                await testRunner.RunTestSuiteAsync();
                return;
            }

            Console.WriteLine("Type your questions below. Enter 'exit' or 'quit' to end.");
            Console.WriteLine("Tip: Run with --test flag to run the test suite\n");

            // Main conversation loop
            while (true)
            {
                Console.Write("You: ");
                string? userInput = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(userInput))
                    continue;

                if (userInput.ToLower() is "exit" or "quit")
                {
                    Console.WriteLine("\nThank you for using TechGear UK Chatbot. Goodbye!");
                    break;
                }

                Console.Write("Bot: ");
                string response = await chatbot.ProcessQueryAsync(userInput);
                Console.WriteLine(response);
                Console.WriteLine();
            }
        }
    }
}
