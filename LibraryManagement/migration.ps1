param (
    [Parameter(Mandatory = $true)]
    [string]$MigrationName
)

Write-Host "Running Entity Framework Core migration: $MigrationName" -ForegroundColor Cyan

# Step 1: Add migration
dotnet ef migrations add $MigrationName
if ($LASTEXITCODE -ne 0) {
    Write-Host "Migration creation failed." -ForegroundColor Red
    exit $LASTEXITCODE
}

# Step 2: Update database
dotnet ef database update
if ($LASTEXITCODE -ne 0) {
    Write-Host "Database update failed." -ForegroundColor Red
    exit $LASTEXITCODE
}

Write-Host "Migration '$MigrationName' added and database updated successfully!" -ForegroundColor Green
