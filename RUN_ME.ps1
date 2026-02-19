# 🚀 FINAL STEPS - Run These Commands

## Step 1: Close the Running Chatbot
# Open Task Manager (Ctrl+Shift+Esc) and end "GCOFeb26Chatbot.exe"
# OR run this:
Get-Process | Where-Object {$_.ProcessName -like "*GCO*"} | Stop-Process -Force

## Step 2: Build
cd C:\Users\VadulapalliS\source\repos\GCOFeb26Chatbot
dotnet build

## Step 3: Run Interactive Mode
dotnet run

## Step 4: Or Run Tests
dotnet run -- --test

# ========================================
# CREDENTIALS ARE NOW HARDCODED IN Program.cs
# ========================================
# Endpoint: https://greatcodeoff.openai.azure.com/
# Deployment: gpt-4o-mini (Line 18 in Program.cs)
# API Key: (already set)
#
# TO CHANGE DEPLOYMENT NAME:
# Edit Program.cs Line 18:
#   string? deploymentName = "gpt-4";  // Change here
#
# Common names to try:
# - gpt-4
# - gpt-35-turbo  
# - gpt-4-turbo
# ========================================
