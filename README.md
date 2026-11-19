# .NET Conf 2026 Seoul

.NET Conf 2026 Seoul 키노트 슬라이드와 세션 데모를 담은 저장소입니다.

## 슬라이드와 데모

- [키노트 슬라이드 덱 다운로드](deck/dotNETConf2026-Seoul-Keynote.pptx)
- `demo-01-1/`, `demo-01-2/`: 세션에서 사용하는 코드 데모
- `demo-02/dotnet-cli/`: .NET SDK 비교 및 .NET 10 데모 앱
- `demo-02/dotnet-test/`: .NET 11 테스트 솔루션
- `demo-03/`: 파일 기반 앱 데모

## 개발 환경

- .NET 10 데모를 빌드하려면 .NET SDK 10.x가 필요합니다.
- 테스트 솔루션을 실행하려면 .NET SDK 11.x가 필요합니다.

## 테스트 실행

저장소 루트에서 다음 명령을 실행합니다.

```bash
cd demo-02/dotnet-test
dotnet test KeynoteTests.slnx --configuration Release
```

## .NET 10 데모 빌드

저장소 루트에서 다음 명령을 실행합니다.

```bash
dotnet build demo-02/dotnet-cli/Demo/Demo.csproj --configuration Release
```

## 기여

기여 방법은 [CONTRIBUTING.md](CONTRIBUTING.md)를 참고하세요.

## 라이선스

이 프로젝트는 MIT 라이선스를 따릅니다. 자세한 내용은 [LICENSE](LICENSE)를
참고하세요.
