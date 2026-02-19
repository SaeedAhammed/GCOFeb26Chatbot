using GCOFeb26Chatbot.Services;
using System;
using System.Threading.Tasks;

namespace GCOFeb26Chatbot
{
    public class ChatbotService
    {
        private readonly OpenAIService _openAIService;
        private readonly KnowledgeBaseService _knowledgeBaseService;
        private readonly InventoryService _inventoryService;

        public ChatbotService(string azureEndpoint, string azureApiKey, string deploymentName)
        {
            _openAIService = new OpenAIService(azureEndpoint, azureApiKey, deploymentName);
            _knowledgeBaseService = new KnowledgeBaseService();
            _inventoryService = new InventoryService();
        }

        public void Initialize()
        {
            Console.WriteLine("Initializing chatbot...");
            _knowledgeBaseService.LoadKnowledgeBase();
            _inventoryService.InitializeDatabase();
            Console.WriteLine("Chatbot ready!\n");
        }

        public async Task<string> ProcessQueryAsync(string userQuery)
        {
            try
            {
                return await _openAIService.ProcessQueryAsync(userQuery, _inventoryService);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return "I'm sorry, I cannot answer your query at the moment.";
            }
        }
    }
}
