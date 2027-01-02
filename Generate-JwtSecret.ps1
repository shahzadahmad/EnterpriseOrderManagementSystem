
# ============================================================
# Generate and Configure JWT Secret Key
# Project: EnterpriseOrderManagementSystem
# Storage: .NET User Secrets
# Algorithm: Cryptographically Secure RNG
# Key Size: 64 Bytes (512 Bits)
# ============================================================

$ErrorActionPreference = "Stop"

#region Configuration

$projectPath = Join-Path $PSScriptRoot `
    "src\EnterpriseOrderManagementSystem.Api"

$projectFile = Join-Path $projectPath `
    "EnterpriseOrderManagementSystem.Api.csproj"

$secretName = "Authentication:Jwt:SecretKey"

#endregion

try {

    #region Validate Project

    Write-Host "`n[1/6] Checking API project..." -ForegroundColor Cyan

    if (-not (Test-Path $projectFile)) {
        throw "API project file not found: $projectFile"
    }

    Write-Host "API project found." -ForegroundColor Green

    #endregion

    #region Initialize User Secrets

    Write-Host "`n[2/6] Checking User Secrets configuration..." -ForegroundColor Cyan

    $projectContent = Get-Content $projectFile -Raw

    if ($projectContent -notmatch '<UserSecretsId>') {

        Write-Host "Initializing User Secrets..."

        $output = & dotnet user-secrets init --project $projectFile 2>&1

        if ($LASTEXITCODE -ne 0) {
            throw "User Secrets initialization failed: $output"
        }
    }

    Write-Host "User Secrets initialized." -ForegroundColor Green

    #endregion

    #region Check Existing Secret

    Write-Host "`n[3/6] Checking existing JWT secret..." -ForegroundColor Cyan

    $existingSecrets = & dotnet user-secrets list --project $projectFile 2>&1

    if ($LASTEXITCODE -ne 0) {
        throw "Unable to read User Secrets: $existingSecrets"
    }

    $existingSecret = $existingSecrets |
        Where-Object {
            $_ -match "^$([regex]::Escape($secretName))\s*="
        }

    if ($existingSecret) {

        Write-Host "JWT secret already exists." -ForegroundColor Yellow
        Write-Host "No changes have been made." -ForegroundColor Yellow

        throw "Existing secret detected. Remove it manually only if you intend to rotate the JWT signing key."
    }

    Write-Host "No existing JWT secret found." -ForegroundColor Green

    #endregion

    #region Generate Secret

    Write-Host "`n[4/6] Generating secure JWT secret..." -ForegroundColor Cyan

    $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()

    try {

        $bytes = New-Object byte[] 64

        $rng.GetBytes($bytes)

        $secret = [Convert]::ToBase64String($bytes)

    }
    finally {
        $rng.Dispose()
    }

    #endregion

    #region Verify Secret

    $decodedBytes = [Convert]::FromBase64String($secret)

    if ($decodedBytes.Length -ne 64) {
        throw "JWT secret verification failed."
    }

    Write-Host "Secret generated and verified." -ForegroundColor Green
    Write-Host "Key size: 64 bytes (512 bits)."

    #endregion

    #region Save Secret

    Write-Host "`n[5/6] Saving JWT secret to User Secrets..." -ForegroundColor Cyan

    $output = & dotnet user-secrets set $secretName $secret `
        --project $projectFile 2>&1

    if ($LASTEXITCODE -ne 0) {
        throw "Failed to save JWT secret: $output"
    }

    Write-Host "JWT secret saved successfully." -ForegroundColor Green

    #endregion

    #region Verify Stored Secret

    Write-Host "`n[6/6] Verifying stored secret..." -ForegroundColor Cyan

    $savedSecrets = & dotnet user-secrets list --project $projectFile 2>&1

    if ($LASTEXITCODE -ne 0) {
        throw "Unable to verify stored JWT secret: $savedSecrets"
    }

    $savedEntry = $savedSecrets |
        Where-Object {
            $_ -match "^$([regex]::Escape($secretName))\s*="
        } |
        Select-Object -First 1

    if (-not $savedEntry) {
        throw "JWT secret was not found after saving."
    }

    $savedValue = ($savedEntry -split '=', 2)[1].Trim()

    if ($savedValue -cne $secret) {
        throw "Stored JWT secret does not match the generated secret."
    }

    Write-Host "Stored secret verification: PASSED" -ForegroundColor Green

    #endregion

    Write-Host "`n============================================" -ForegroundColor Green
    Write-Host " JWT SECRET CONFIGURATION SUCCESSFUL" -ForegroundColor Green
    Write-Host "============================================" -ForegroundColor Green

    Write-Host "Storage: .NET User Secrets"
    Write-Host "Configuration: $secretName"
    Write-Host "Key Size: 512 bits"
    Write-Host "Secret value: Not displayed"

}
catch {

    Write-Host "`n============================================" -ForegroundColor Red
    Write-Host " JWT SECRET CONFIGURATION FAILED" -ForegroundColor Red
    Write-Host "============================================" -ForegroundColor Red

    Write-Host "`nError Details:" -ForegroundColor Yellow
    Write-Host $_.Exception.Message -ForegroundColor Red

}
finally {

    Write-Host "`nPress Enter to close this script..." -ForegroundColor Cyan
    Read-Host

}