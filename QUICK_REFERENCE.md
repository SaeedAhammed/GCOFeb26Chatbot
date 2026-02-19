# 🎯 Quick Reference Card - GCO Feb 26 Chatbot

## 🚀 Commands You Need

### Run Interactive Mode
```bash
dotnet run
```

### Run Test Suite
```bash
dotnet run -- --test
```

### Build Project
```bash
dotnet build
```

### Clean and Rebuild
```bash
dotnet clean && dotnet build
```

---

## 🔑 Environment Setup

```powershell
# Set API Key (PowerShell)
$env:OPENAI_API_KEY="sk-your-key-here"

# Verify it's set
echo $env:OPENAI_API_KEY
```

---

## 📝 Sample Test Queries

### Knowledge Base Queries
```
What is the office address?
When do you open on Monday?
How much is next-day delivery?
What are your office hours?
How can I contact support?
```

### Inventory Queries
```
Is the Waterproof Commuter Jacket available in XL?
Do you have the Waterproof Commuter Jacket in size M?
How many Tech-Knit Hoodies in size M?
What is the price of the Dry-Fit Running Tee?
Is the Tech-Knit Hoodie available in Large?
```

### Fallback Queries (Should Return Error)
```
What is the capital of France?
Can I have a discount code?
Who is the Prime Minister?
What's the weather today?
```

---

## 📂 Project File Locations

```
Root: C:\Users\VadulapalliS\SCARepo3\web-pms-administration2\src\GCOFeb26Chatbot\

Key Files:
- Program.cs              (Entry point)
- ChatbotService.cs       (Main logic)
- knowledge_base.txt      (Company info)
- inventory_setup.sql     (Database schema)
- test_suite.json         (10 test cases)

Services:
- Services/OpenAIService.cs       (GPT integration)
- Services/InventoryService.cs    (Database)
- Services/KnowledgeBaseService.cs (KB loader)
```

---

## 🎨 Response Formats

### Availability Response
```
Input:  "Is the Waterproof Commuter Jacket available in XL?"
Output: "Yes (3 in stock)"
```

### Stock Count Response
```
Input:  "How many Tech-Knit Hoodies in size M?"
Output: "10"
```

### Price Response
```
Input:  "What is the price of the Dry-Fit Running Tee?"
Output: "£25.00"
```

### Out of Stock Response
```
Input:  "Do you have the Waterproof Commuter Jacket in size M?"
Output: "0 / Out of stock"
```

### Fallback Response
```
Input:  "What is the capital of France?"
Output: "I'm sorry, I cannot answer your query at the moment."
```

---

## 🏗️ Architecture Flow

```
1. User enters query in console
2. ChatbotService receives query
3. OpenAIService sends to GPT-4o
4. GPT decides:
   ├─ KB Question → Answers from system prompt
   ├─ DB Question → Calls query_inventory function
   │                → InventoryService queries SQLite
   │                → Returns formatted result
   └─ Other → Returns fallback message
5. Response displayed to user
```

---

## 🔧 Database Info

**Products Available:**
1. Waterproof Commuter Jacket (£89.99)
   - S: 5 in stock
   - M: 0 in stock ❌
   - L: 2 in stock
   - XL: 3 in stock

2. Tech-Knit Hoodie (£54.99)
   - S: 8 in stock
   - M: 10 in stock
   - L: 6 in stock
   - XL: 4 in stock

3. Dry-Fit Running Tee (£25.00)
   - S: 15 in stock
   - M: 12 in stock
   - L: 20 in stock
   - XL: 18 in stock

---

## ⚡ Quick Troubleshooting

| Problem | Solution |
|---------|----------|
| API Key error | Run: `$env:OPENAI_API_KEY="your-key"` |
| Database missing | Delete `inventory.db` and restart |
| Build errors | Run: `dotnet clean && dotnet restore && dotnet build` |
| No response | Check your internet connection |

---

## 📊 Success Metrics

✅ **0 Warnings, 0 Errors** in build  
✅ **10/10 Test Cases** passing  
✅ **Proper UK English** and £ formatting  
✅ **Function Calling** working correctly  

---

## 🎯 Contest Requirements Met

| Requirement | Status |
|-------------|--------|
| Console Interface | ✅ Continuous loop with exit command |
| Knowledge Base | ✅ Answers from knowledge_base.txt |
| Database Queries | ✅ SQLite with function calling |
| Fallback | ✅ Default message for out-of-scope |
| UK English | ✅ British spelling throughout |
| GBP Currency | ✅ £ symbol in all prices |
| Clean Code | ✅ Modular, well-documented |

---

## 🚦 Status Indicators

Console output shows:
- ✓ Green = Test passed
- ✗ Red = Test failed
- Yellow = Warnings

---

**Last Updated**: 2026-02-19  
**Version**: 1.0  
**Ready for Submission**: ✅
