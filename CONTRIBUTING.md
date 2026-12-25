# Contributing to ForgeX

Thanks for considering a contribution. ForgeX is an early-stage language and toolchain project. Careful engineering, clear experiments, and honest documentation matter more than adding features quickly.

## Before you start

1. Read [the language design](docs/LANGUAGE.md).
2. Read [the implementation status](docs/IMPLEMENTATION.md).
3. Check the [5.0 roadmap](docs/FORGEX-5-ROADMAP.md).
4. Search existing issues and pull requests.

## Good first contributions

- Add a test for a reproducible interpreter bug.
- Improve an error message or source location.
- Add a small example that runs on the current interpreter.
- Improve Termux/Linux setup documentation.
- Review a syntax rule and explain trade-offs.
- Improve CI without weakening existing checks.

## Bug reports

Include the CLI version, OS and architecture, exact command, smallest reproduction, expected and actual behavior, and full error output. For Termux, include Ubuntu PRoot details and dotnet --info. Remove tokens, private paths, and personal information.

## Feature proposals

Explain the problem, who it affects, a small ForgeX code example, expected behavior and edge cases, alternatives, trade-offs, and impact on portability or safety. Large language changes should begin as design discussions.

## Pull requests

- Keep changes focused.
- Add tests for behavior changes and failure cases.
- Update docs/LANGUAGE.md when semantics change.
- Update docs/IMPLEMENTATION.md when implementation status changes.
- Update examples and help text when CLI behavior changes.
- Run CLI build and smoke tests.
- Never describe proposed functionality as shipped.
- Do not include build output, secrets, tokens, or unrelated changes.

## Local validation

~~~bash
dotnet build src/ForgeX.Cli/ForgeX.Cli.csproj -c Release
dotnet run --project tests/ForgeX.SmokeTests/ForgeX.SmokeTests.csproj -c Release
dotnet run --project src/ForgeX.Cli -- run examples/hello/main.fgx
~~~

On Windows, also build the Studio prototype:

~~~powershell
dotnet build src/ForgeX.Studio/ForgeX.Studio.csproj -c Release
~~~

Keep the core independent of UI and operating-system-specific projects. Prefer readable code, actionable diagnostics, deterministic behavior, and tested failure cases.

See [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md).
