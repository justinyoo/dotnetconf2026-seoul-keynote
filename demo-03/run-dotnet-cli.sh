#!/usr/bin/env bash
set -e

measure_ms() (
    export LC_ALL=C
    TIMEFORMAT='%3R'

    local elapsed
    # 명령의 에러 출력은 터미널에 남기고, time의 출력만 수집합니다.
    { elapsed=$( { time "$@" >/dev/null 2>&3; } 2>&1 ); } 3>&2

    awk -v seconds="$elapsed" 'BEGIN { printf "%.0f ms\n", seconds * 1000 }'
)

for sdk_dir in sdk10 sdk11; do
    (
        cd "$sdk_dir"
        printf '\n=== .NET SDK %s (%s) ===\n' "${sdk_dir#sdk}" "$sdk_dir"
        printf 'SDK version:\n'
        dotnet --version

        printf '\nMeasuring dotnet --help startup time (10 runs):\n'
        for run in 1 2 3 4 5 6 7 8 9 10; do
            printf '  Run %s: ' "$run"
            measure_ms dotnet --help
        done

        printf '\nRestoring Demo/Demo.csproj:\n'
        dotnet restore ../Demo/Demo.csproj --disable-build-servers

        printf '\nMeasuring Release build time (10 runs, --no-restore):\n'
        for run in 1 2 3 4 5 6 7 8 9 10; do
            printf '  Run %s: ' "$run"
            measure_ms dotnet build ../Demo/Demo.csproj -c Release --no-restore
        done
    )
done