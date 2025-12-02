param(
    [Parameter(Mandatory=$true)]
    [string]$Day,
    
    [Parameter(Mandatory=$true)]
    [string]$SessionCookie
)

$year = 2025
$dayPadded = $Day.PadLeft(2, '0')
$url = "https://adventofcode.com/$year/day/$Day/input"
$outputFile = "Input\Day$dayPadded.txt"

# Create Input directory if it doesn't exist
if (-not (Test-Path "Input")) {
    New-Item -ItemType Directory -Path "Input" | Out-Null
}

try {
    $cookieValue = "session=$SessionCookie"
    $headers = @{
        "Cookie" = $cookieValue
        "User-Agent" = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36"
    }
    
    Write-Host "Fetching input for Day $Day from $url..."
    $response = Invoke-WebRequest -Uri $url -Headers $headers -UseBasicParsing
    
    # Save to file (trim trailing newlines)
    $content = $response.Content.TrimEnd()
    $content | Out-File -FilePath $outputFile -Encoding utf8 -NoNewline
    
    Write-Host "Input saved to $outputFile"
    Write-Host "Content length: $($content.Length) characters"
    Write-Host "Lines: $($content.Split([Environment]::NewLine).Count)"
} catch {
    $statusCode = $_.Exception.Response.StatusCode.value__
    Write-Host "Failed to fetch input: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "HTTP Status: $statusCode" -ForegroundColor Red
    if ($statusCode -eq 404) {
        Write-Host "Day $Day may not be unlocked yet, or the URL is incorrect." -ForegroundColor Yellow
    } elseif ($statusCode -eq 400) {
        Write-Host "Invalid session cookie or request." -ForegroundColor Yellow
    }
    exit 1
}

