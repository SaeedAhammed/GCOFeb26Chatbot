using System;
using System.IO;

namespace GCOFeb26Chatbot.Services
{
    public class KnowledgeBaseService
    {
        private string _knowledgeBaseContent = string.Empty;

        public void LoadKnowledgeBase(string filePath = "./knowledge_base.txt")
        {
            try
            {
                if (File.Exists(filePath))
                {
                    _knowledgeBaseContent = File.ReadAllText(filePath);
                    Console.WriteLine("Knowledge base loaded successfully.");
                }
                else
                {
                    Console.WriteLine($"Warning: Knowledge base file not found at {filePath}");
                    _knowledgeBaseContent = string.Empty;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading knowledge base: {ex.Message}");
                _knowledgeBaseContent = string.Empty;
            }
        }

        public string GetKnowledgeBase()
        {
            return _knowledgeBaseContent;
        }
    }
}
