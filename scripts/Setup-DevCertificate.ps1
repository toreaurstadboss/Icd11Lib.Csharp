[CmdletBinding()]
param(
    [switch] $Reset
)

$ErrorActionPreference = "Stop"

if ($Reset)
{
    dotnet dev-certs https --clean
}

dotnet dev-certs https --trust
dotnet dev-certs https --check --trust

Write-Host "The ASP.NET Core HTTPS development certificate is trusted."
Write-Host "Restart the API and Chrome before testing https://localhost:9130."
