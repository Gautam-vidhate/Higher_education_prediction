# Create and populate higher_edu database on LocalDB
# Usage: Run in PowerShell (Administrator if needed)
# If sqlcmd is installed: will use sqlcmd. Otherwise tries Invoke-Sqlcmd (SqlServer module).

$scriptPath = Join-Path $PSScriptRoot "..\Database\data.sql"
if (-Not (Test-Path $scriptPath)) { Write-Error "Cannot find data.sql at $scriptPath"; exit 1 }

# Create the database using sqlcmd or Create Database via Invoke-Sqlcmd
$instance = "(localdb)\\MSSQLLocalDB"

function Run-SqlScriptWithSqlCmd($instance, $script) {
    $sqlcmd = Get-Command sqlcmd -ErrorAction SilentlyContinue
    if ($null -eq $sqlcmd) { return $false }
    Write-Host "Running script with sqlcmd against $instance"
    & sqlcmd -S $instance -i $script
    return $LASTEXITCODE -eq 0
}

function Run-SqlScriptWithInvoke($instance, $script) {
    $invoke = Get-Command Invoke-Sqlcmd -ErrorAction SilentlyContinue
    if ($null -eq $invoke) { return $false }
    Write-Host "Running script with Invoke-Sqlcmd against $instance"
    Invoke-Sqlcmd -ServerInstance $instance -InputFile $script
    return $true
}

# Try sqlcmd first
if (Run-SqlScriptWithSqlCmd $instance $scriptPath) { Write-Host "Script executed with sqlcmd."; exit 0 }

# Try Invoke-Sqlcmd
if (Run-SqlScriptWithInvoke $instance $scriptPath) { Write-Host "Script executed with Invoke-Sqlcmd."; exit 0 }

Write-Host "Could not find sqlcmd or Invoke-Sqlcmd."
Write-Host "Install SQL Server command-line tools (sqlcmd) or the SqlServer PowerShell module: https://learn.microsoft.com/sql/tools/sqlcmd-utility"
Write-Host "Or open the file Database\data.sql in SSMS and run it against (localdb)\\MSSQLLocalDB."
exit 1
