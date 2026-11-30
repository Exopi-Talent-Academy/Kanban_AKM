$previousEnvironment = $env:ASPNETCORE_ENVIRONMENT

try {
    $env:ASPNETCORE_ENVIRONMENT = "Development"

    dotnet run `
        --project .\src\Kanban_AKM.Web `
        -- `
        --seed-test-data

    if ($LASTEXITCODE -ne 0) {
        throw "Test data seeding failed with exit code $LASTEXITCODE."
    }
}
finally {
    if ($null -eq $previousEnvironment) {
        Remove-Item Env:ASPNETCORE_ENVIRONMENT -ErrorAction SilentlyContinue
    }
    else {
        $env:ASPNETCORE_ENVIRONMENT = $previousEnvironment
    }
}