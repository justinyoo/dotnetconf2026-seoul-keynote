foreach ($sdkDir in @('sdk10', 'sdk11')) {
    $sdkNumber = $sdkDir -replace '^sdk', ''
    Push-Location "./$sdkDir"

    Write-Host "`n=== .NET SDK $sdkNumber ($sdkDir) ==="
    Write-Host "SDK version:"
    dotnet --version

    Write-Host "`nMeasuring dotnet --help startup time (10 runs):"
    foreach ($run in 1..10) {
        $elapsed = (Measure-Command { dotnet --help | Out-Null }).TotalMilliseconds
        Write-Host ("  Run {0}: {1:F0} ms" -f $run, $elapsed)
    }

    Write-Host "`nRestoring Demo/Demo.csproj:"
    dotnet restore ../Demo/Demo.csproj --disable-build-servers

    Write-Host "`nMeasuring Release build time (10 runs, --no-restore):"
    foreach ($run in 1..10) {
        $elapsed = (Measure-Command {
            dotnet build ../Demo/Demo.csproj -c Release --no-restore | Out-Null
        }).TotalMilliseconds
        Write-Host ("  Run {0}: {1:F0} ms" -f $run, $elapsed)
    }

    Pop-Location
}