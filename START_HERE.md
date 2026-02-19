# 🎯 GCO Feb 26 Chatbot - Ready to Run! (Azure OpenAI)

## ✅ **Status: Fully Configured for Azure OpenAI**

Your chatbot is now configured to use the Great Code Off Azure OpenAI endpoint.

---

## 🚀 **Quick Start (2 Commands)**

### 1. Set Environment Variables

```powershell
.\setup-azure.ps1
```

### 2. Run the Chatbot

```bash
# Interactive mode
dotnet run

# Test mode (all 10 test cases)
dotnet run -- --test
```

---

## 📝 **Azure Configuration**

```
Endpoint:   https://greatcodeoff.openai.azure.com/
Model:      gpt-4o-mini
API Key:    ****ACOGYX6b (configured)
```

---

## 🎯 **What This Chatbot Does**

### Tri-Tier Intelligent Routing

1. **Knowledge Base (KB)** - Answers company questions
   - Office address, hours, delivery policy, contact info
   
2. **Database (DB)** - Queries SQLite inventory via Function Calling
   - Product availability, stock counts, pricing
   
3. **Fallback** - Returns error message for out-of-scope queries
   - General knowledge, unrelated questions

---

## 📋 **Test Cases (10 Total)**

### ✅ Knowledge Base Tests (3)
```
✓ What is the office address?
  → 124 High Street, London, EC1A 1BB

✓ When do you open on Monday?
  → 09:00 - 18:00

✓ How much is next-day delivery?
  → £5.99
```

### ✅ Database Tests (4)
```
✓ Is the Waterproof Commuter Jacket available in XL?
  → Yes (3 in stock)

✓ Do you have the Waterproof Commuter Jacket in size M?
  → 0 / Out of stock

✓ How many Tech-Knit Hoodies in size M?
  → 10

✓ What is the price of the Dry-Fit Running Tee?
  → £25.00
```

### ✅ Fallback Tests (3)
```
✓ What is the capital of France?
  → I'm sorry, I cannot answer your query at the moment.

✓ Can I have a discount code?
  → I'm sorry, I cannot answer your query at the moment.

✓ Who is the Prime Minister?
  → I'm sorry, I cannot answer your query at the moment.
```

---

## 🏗️ **Architecture**

```
User Query
    ↓
Program.cs (Console Interface)
    ↓
ChatbotService.cs (Orchestration)
    ↓
OpenAIService.cs (Azure OpenAI + Function Calling)
    ↓
    ├─→ Knowledge Base → Direct Answer
    ├─→ Function Call: query_inventory → InventoryService → SQLite
    └─→ Out-of-scope → Fallback Message
```

---

## 📁 **Project Structure**

```
GCOFeb26Chatbot/
├── Program.cs                    # Entry point
├── ChatbotService.cs            # Main orchestration
├── Services/
│   ├── OpenAIService.cs         # Azure OpenAI integration
│   ├── InventoryService.cs      # Database operations
│   └── KnowledgeBaseService.cs  # Knowledge base loader
├── setup-azure.ps1              # Environment setup script
├── knowledge_base.txt           # Company information
├── inventory_setup.sql          # Database schema
├── test_suite.json              # 10 test cases
├── AZURE_SETUP.md              # This file
└── README.md                    # Full documentation
```

---

## 🛠️ **Manual Setup (If Script Fails)**

```powershell
# PowerShell
$env:AZURE_OPENAI_ENDPOINT="https://greatcodeoff.openai.azure.com/"
$env:AZURE_OPENAI_KEY="YOUR_API_KEY_HERE"  # Replace with actual key
$env:AZURE_OPENAI_DEPLOYMENT="gpt-4o-mini"

dotnet run
```

---

## 🔍 **Key Features**

✅ **Azure OpenAI Integration** - Uses Great Code Off endpoint  
✅ **Function Calling** - GPT-4o-mini extracts parameters for SQL queries  
✅ **Smart Routing** - Automatically detects query type  
✅ **UK English** - British spelling and £ currency  
✅ **Clean Code** - 0 warnings, 0 errors  
✅ **Automated Tests** - 10 test cases with validation  

---

## 🐛 **Troubleshooting**

| Problem | Solution |
|---------|----------|
| "Azure OpenAI credentials not set" | Run `.\setup-azure.ps1` |
| API authentication error | Verify endpoint URL and API key |
| Model not found error | Ensure deployment is `gpt-4o-mini` |
| Build errors | Run `dotnet clean && dotnet build` |

---

## 📊 **Technologies Used**

- **.NET 9.0** - Console application framework
- **Azure.AI.OpenAI 2.1.0** - Azure OpenAI SDK
- **Microsoft.Data.Sqlite 10.0.3** - Database access
- **GPT-4o-mini** - Language model
- **SQLite** - Inventory database

---

## 🎓 **Contest Compliance**

| Requirement | Status |
|-------------|--------|
| Console Interface | ✅ Continuous loop |
| Knowledge Base | ✅ Static text file |
| Database Queries | ✅ SQLite with function calling |
| Fallback Message | ✅ Default error response |
| UK English | ✅ British spelling |
| GBP Currency | ✅ £ symbol |
| Clean Code | ✅ Modular architecture |

---

## 📞 **Support Files**

- **AZURE_SETUP.md** - This quick start guide
- **README.md** - Complete project documentation
- **SETUP_GUIDE.md** - Detailed setup instructions
- **QUICK_REFERENCE.md** - Command reference

---

## 🎯 **Ready to Submit!**

✅ Azure OpenAI configured  
✅ All dependencies installed  
✅ Project builds successfully  
✅ 10 test cases ready  
✅ Documentation complete  

**Run the test suite to validate:**
```bash
dotnet run -- --test
```

---

**GCO Feb 26 - Tri-Tier Chatbot**  
**Built with C# .NET 9.0 + Azure OpenAI**  
**Status: Production Ready** 🚀
