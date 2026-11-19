# Contributing to dotnetconf2026-seoul

Thank you for your interest in contributing! Please read this guide before
submitting issues or pull requests.

## Code of Conduct

This project adheres to the [Contributor Covenant Code of Conduct](CODE_OF_CONDUCT.md).
By participating, you are expected to uphold this code.

## Getting Started

1. Make sure you have access to the private repository.
2. Clone the repository:
   ```sh
   git clone https://github.com/justinyoo/dotnetconf2026-seoul.git
   cd dotnetconf2026-seoul
   ```
3. Create a branch:
   ```sh
   git checkout -b feat/my-feature
   ```
4. Install the .NET SDK versions used by the projects:
   - .NET SDK 10.0.404 to build the .NET 10 demo
   - .NET SDK 11.0.100 to run the .NET 11 test suite
5. Make your changes.
6. Run the test suite from the repository root:
   ```sh
   dotnet test demo-02/dotnet-test/KeynoteTests.slnx --configuration Release
   ```
7. Build the .NET 10 demo:
   ```sh
   dotnet build demo-03/Demo/Demo.csproj --configuration Release
   ```

## Pull Request Process

1. Update documentation for any new features
2. Add or update tests for your changes
3. Ensure CI passes
4. Reference the related issue: `Closes #123`
5. Maintainers will review within a few business days

## Commit Convention

This project uses [Conventional Commits](https://www.conventionalcommits.org/):

- `feat:` new feature
- `fix:` bug fix
- `docs:` documentation only
- `chore:` maintenance, dependencies
- `test:` adding or updating tests
- `refactor:` code restructure without behavior change

## Reporting Bugs

Use the [bug report template](.github/ISSUE_TEMPLATE/bug_report.yml).
Include steps to reproduce, expected behavior, and your environment details.

## Requesting Features

Use the [feature request template](.github/ISSUE_TEMPLATE/feature_request.yml).
Describe the problem, your proposed solution, and any alternatives considered.
