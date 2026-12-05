$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath $PSScriptRoot

function New-DevSecret {
    $bytes = New-Object byte[] 32
    $generator = [System.Security.Cryptography.RandomNumberGenerator]::Create()

    try {
        $generator.GetBytes($bytes)
        return [Convert]::ToBase64String($bytes)
    }
    finally {
        $generator.Dispose()
    }
}

$envFile = Join-Path $PSScriptRoot '.env'

if (-not (Test-Path -LiteralPath $envFile)) {
    $settings = @(
        "POSTGRES_PASSWORD=$(New-DevSecret)"
        "JWT_SIGNING_KEY=$(New-DevSecret)"
    )

    [System.IO.File]::WriteAllLines($envFile, $settings)
    Write-Host 'Yerel geliştirme ayarları oluşturuldu.'
}

docker compose up --build --watch
exit $LASTEXITCODE

