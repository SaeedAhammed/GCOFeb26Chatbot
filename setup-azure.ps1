# Azure OpenAI Setup Script for GCO Feb 26 Chatbot
# Run this script to set up your Azure OpenAI credentials

Write-Host "Setting up Azure OpenAI Environment Variables..." -ForegroundColor Cyan

# Azure OpenAI Configuration
$env:AZURE_OPENAI_ENDPOINT="https://greatcodeoff.openai.azure.com/"
$env:AZURE_OPENAI_KEY="YOUR_API_KEY_HERE"  # Replace with actual key
$env:AZURE_OPENAI_DEPLOYMENT="gpt-4o-mini"

Write-Host ""
Write-Host "Environment variables set successfully!" -ForegroundColor Green
Write-Host ""
Write-Host "Azure OpenAI Configuration:" -ForegroundColor Yellow
Write-Host "  Endpoint: $env:AZURE_OPENAI_ENDPOINT"
Write-Host "  Deployment: $env:AZURE_OPENAI_DEPLOYMENT"
$lastEight = $env:AZURE_OPENAI_KEY.Substring([Math]::Max(0, $env:AZURE_OPENAI_KEY.Length - 8))
Write-Host "  API Key: ****$lastEight"

Write-Host ""
Write-Host "Ready to run!" -ForegroundColor Green
Write-Host "  Interactive Mode: dotnet run"
Write-Host "  Test Mode:        dotnet run -- --test"
Write-Host ""
