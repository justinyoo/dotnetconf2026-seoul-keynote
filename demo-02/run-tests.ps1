$demoDirectory = Join-Path $PSScriptRoot 'dotnet-test'
$solutionPath = Join-Path $demoDirectory 'KeynoteTests.slnx'
$resultsDirectory = Join-Path $demoDirectory 'results'

# global.json이 지정한 SDK를 사용하도록 테스트 프로젝트 디렉터리에서 실행합니다.
Push-Location -LiteralPath $demoDirectory
try {
    # 1. 같은 이름의 TRX 파일을 모듈별 폴더에 저장합니다.
    dotnet test --solution $solutionPath --no-build -e DEMO_MODE=normal `
        --results-directory $resultsDirectory --results-directory-layout per-module `
        --report-trx --report-trx-filename demo.trx --no-progress

    Get-ChildItem -LiteralPath $resultsDirectory -Recurse -File -Filter demo.trx |
        Sort-Object -Property FullName |
        Select-Object -ExpandProperty FullName

    & {
        # 아래 두 실행의 0이 아닌 종료 코드는 의도한 결과입니다.
        $PSNativeCommandUseErrorActionPreference = $false

        # 2. 15초 걸리는 테스트를 넣고, 전체 실행을 3초로 제한합니다.
        dotnet test --solution $solutionPath --no-build -e DEMO_MODE=timeout `
            --timeout 3s --no-progress
        "Exit code: $LASTEXITCODE (expected: 3)"

        # 3. 테스트 하나를 의도적으로 실패시켜 조기 중단을 보여줍니다.
        dotnet test --solution $solutionPath --no-build -e DEMO_MODE=fail `
            --maximum-failed-tests 1 --no-progress
        "Exit code: $LASTEXITCODE (expected: 13)"
    }
}
finally {
    Pop-Location
}