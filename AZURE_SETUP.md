# 🚀 Azure OpenAI Quick Start Guide

## ⚡ Super Quick Setup (3 Steps)

### Step 1: Run the Setup Script

```powershell
.\setup-azure.ps1
```

This automatically sets:
- `AZURE_OPENAI_ENDPOINT` = https://greatcodeoff.openai.azure.com/
- `AZURE_OPENAI_KEY` = (your provided key)
- `AZURE_OPENAI_DEPLOYMENT` = gpt-4o-mini

### Step 2: Run the Chatbot

**Interactive Mode:**
```bash
dotnet run
```

**Test Mode (All 10 test cases):**
```bash
dotnet run -- --test
```

### Step 3: Test It!

Try these queries:
```
What is the office address?
Is the Waterproof Commuter Jacket available in XL?
What is the capital of France?
```

---

## 🔧 Manual Setup (Alternative)

If you prefer to set variables manually:

```powershell
# PowerShell
$env:AZURE_OPENAI_ENDPOINT="https://greatcodeoff.openai.azure.com/"
$env:AZURE_OPENAI_KEY="YOUR_API_KEY_HERE"  # Replace with actual key
$env:AZURE_OPENAI_DEPLOYMENT="gpt-4o-mini"
```

```cmd
# CMD
set AZURE_OPENAI_ENDPOINT=https://greatcodeoff.openai.azure.com/
set AZURE_OPENAI_KEY=YOUR_API_KEY_HERE
set AZURE_OPENAI_DEPLOYMENT=gpt-4o-mini
```

---

## 📋 Azure Configuration Details

| Variable | Value |
|----------|-------|
| **Endpoint** | https://greatcodeoff.openai.azure.com/ |
| **Model** | gpt-4o-mini |
| **API Version** | 2025-01-01-preview (auto-handled) |

---

## 🎯 Expected Behavior

### Knowledge Base Test
```
You: What is the office address?
Bot: Our office is located at 124 High Street, London, EC1A 1BB.
```

### Database Test (Function Calling)
```
You: Is the Waterproof Commuter Jacket available in XL?
Bot: Yes (3 in stock)
```

### Fallback Test
```
You: What is the capital of France?
Bot: I'm sorry, I cannot answer your query at the moment.
```

---

## 🐛 Troubleshooting

### Issue: "Azure OpenAI credentials not set"
**Solution**: Run `.\setup-azure.ps1` or set variables manually

### Issue: Authentication error
**Solution**: Verify your API key hasn't expired or been revoked

### Issue: Model not found
**Solution**: Ensure deployment name is exactly `gpt-4o-mini`

---

## 📊 Test Suite Results

Run the automated test suite:
```bash
dotnet run -- --test
```

Expected output: **10/10 tests passing** ✅
- 3 Knowledge Base tests
- 4 Database tests  
- 3 Fallback tests

---

## 🔗 Additional Resources

- **Full Documentation**: See `README.md`
- **Detailed Setup**: See `SETUP_GUIDE.md`
- **Quick Reference**: See `QUICK_REFERENCE.md`

---

**Azure OpenAI Endpoint**: Great Code Off Feb 26  
**Ready to run!** 🚀
