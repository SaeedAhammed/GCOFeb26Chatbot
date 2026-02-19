$env:AZURE_OPENAI_ENDPOINT="https://greatcodeoff.openai.azure.com/"
$env:AZURE_OPENAI_KEY="YOUR_API_KEY_HERE"  # Replace with actual key

$deployments = @("gpt-4", "gpt-35-turbo", "gpt-4-turbo", "gpt-4o", "gpt-4o-mini")

foreach ($deployment in $deployments) {
    Write-Host "`nTrying deployment: $deployment" -ForegroundColor Cyan
    $env:AZURE_OPENAI_DEPLOYMENT=$deployment
    
    # Run just one test
    Write-Host "You: Hi" -ForegroundColor Yellow
    $result = & dotnet run 2>&1 | Select-String -Pattern "Bot:" -Context 0,0
    
    if ($result -and $result -notlike "*404*" -and $result -notlike "*error*") {
        Write-Host "✓ SUCCESS! Deployment '$deployment' works!" -ForegroundColor Green
        break
    } else {
        Write-Host "✗ Failed with $deployment" -ForegroundColor Red
    }
}
