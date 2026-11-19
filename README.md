# .NET Conf 2026 Seoul

Keynote presentation and .NET demos for .NET Conf 2026 Seoul.

## Repository contents

- `deck/` - keynote presentation deck.
- `demo-01/` through `demo-04/` - source code and demos used in the session.
- `demo-02/dotnet-test/` - .NET 11 test solution.
- `demo-03/Demo/` - .NET 10 demo application.

## Requirements

- .NET SDK 10.0.404 for the .NET 10 demo.
- .NET SDK 11.0.100 for the test solution.

The repository includes `global.json` SDK-selection examples under `demo-02`
and `demo-03`; the CI workflow installs the SDK versions listed above.

## Run the tests

From the repository root:

```sh
dotnet test demo-02/dotnet-test/KeynoteTests.slnx --configuration Release
```

## Build the .NET 10 demo

```sh
dotnet build demo-03/Demo/Demo.csproj --configuration Release
```

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md) for contribution guidelines.

## License

This project is licensed under the MIT License. See [LICENSE](LICENSE).
