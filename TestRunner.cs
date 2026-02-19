using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace GCOFeb26Chatbot
{
    public class TestCase
    {
        public int id { get; set; }
        public string type { get; set; } = string.Empty;
        public string q { get; set; } = string.Empty;
        public string target { get; set; } = string.Empty;
    }

    public class TestRunner
    {
        private readonly ChatbotService _chatbot;

        public TestRunner(ChatbotService chatbot)
        {
            _chatbot = chatbot;
        }

        public async Task RunTestSuiteAsync()
        {
            try
            {
                // Load test suite
                string jsonContent = File.ReadAllText("./test_suite.json");
                var testCases = JsonSerializer.Deserialize<List<TestCase>>(jsonContent);

                if (testCases == null)
                {
                    Console.WriteLine("Error: Could not load test cases.");
                    return;
                }

                Console.WriteLine("╔════════════════════════════════════════╗");
                Console.WriteLine("║         Running Test Suite             ║");
                Console.WriteLine("╚════════════════════════════════════════╝\n");

                int passed = 0;
                int failed = 0;

                foreach (var test in testCases)
                {
                    Console.WriteLine($"Test {test.id}: [{test.type}] {test.q}");
                    Console.Write("Bot Response: ");

                    string response = await _chatbot.ProcessQueryAsync(test.q);
                    Console.WriteLine(response);

                    // Simple validation (contains expected keywords)
                    bool isPass = ValidateResponse(response, test.target, test.type);
                    
                    if (isPass)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("✓ PASS");
                        passed++;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"✗ FAIL (Expected: {test.target})");
                        failed++;
                    }
                    Console.ResetColor();
                    Console.WriteLine();
                }

                // Summary
                Console.WriteLine("═══════════════════════════════════════");
                Console.WriteLine($"RESULTS: {passed} passed, {failed} failed out of {testCases.Count} tests");
                Console.WriteLine($"Success Rate: {(passed * 100.0 / testCases.Count):F1}%");
                Console.WriteLine("═══════════════════════════════════════");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error running test suite: {ex.Message}");
            }
        }

        private bool ValidateResponse(string response, string target, string type)
        {
            // Normalize strings for comparison
            string normalizedResponse = response.ToLower().Trim();
            string normalizedTarget = target.ToLower().Trim();

            // For fallback, check exact match
            if (type == "Fallback")
            {
                return normalizedResponse.Contains("i'm sorry") && 
                       normalizedResponse.Contains("cannot answer");
            }

            // For KB and DB, check if target keywords are present
            if (type == "KB")
            {
                // Extract key information from target
                return normalizedResponse.Contains(normalizedTarget) || 
                       ContainsKeyInfo(normalizedResponse, normalizedTarget);
            }

            if (type == "DB")
            {
                // Check for specific patterns
                return normalizedResponse.Contains(normalizedTarget) ||
                       MatchesStockPattern(normalizedResponse, normalizedTarget);
            }

            return false;
        }

        private bool ContainsKeyInfo(string response, string target)
        {
            // Split target into key parts and check if they're in response
            string[] keyParts = target.Split(new[] { ' ', ',', '-' }, 
                StringSplitOptions.RemoveEmptyEntries);
            
            int matchCount = 0;
            foreach (var part in keyParts)
            {
                if (response.Contains(part.ToLower()))
                    matchCount++;
            }

            // If most key parts are present, consider it a match
            return matchCount >= (keyParts.Length / 2);
        }

        private bool MatchesStockPattern(string response, string target)
        {
            // Check for stock availability patterns
            if (target.Contains("yes") && target.Contains("in stock"))
            {
                return response.Contains("yes") || 
                       (response.Contains("in stock") && !response.Contains("out of stock"));
            }

            if (target.Contains("out of stock") || target == "0 / out of stock")
            {
                return response.Contains("out of stock") || 
                       response.Contains("0 in stock") ||
                       response.Contains("not available");
            }

            // For numeric stock counts
            if (int.TryParse(target, out int expectedCount))
            {
                return response.Contains(expectedCount.ToString());
            }

            // For prices
            if (target.StartsWith("£"))
            {
                return response.Contains(target);
            }

            return false;
        }
    }
}
