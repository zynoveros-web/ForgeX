# ForgeX implementation status

Last reviewed: 2026-12-25

> This file describes the development branch's implemented behavior. Roadmap entries and proposed examples are not proof that a feature works.

## Executable preview

Current CLI version: **0.2.0-preview.1**.

Implemented:
- .NET 11 CLI host and shared core library.
- Lexer and parser for the current preview grammar.
- Interpreter with a main() entry point.
- let immutable bindings and var mutable bindings.
- Basic runtime type annotations for Int, Float32, Float64, String, Bool, and Null.
- Numeric arithmetic, comparisons, equality, unary ! and -.
- String concatenation, if/else, print, and println.
- CLI commands: new, run, check, debug, doctor, version, and help.
- Statement-level debug trace with variable snapshots.
- Five dependency-light smoke tests.

## Windows Studio prototype

The development branch contains a Windows Forms editor prototype with .fgx open/save, drag-and-drop, Run, output/error display, and statement/variable trace. It is not a stable IDE. Breakpoints, pause/continue, call-stack navigation, and live variable watches are not implemented.

## Not implemented

- Function parameters, general function calls, and typed return values.
- General lexical scopes and closures.
- Loops, arrays, indexing, structs, enums, generics, and modules.
- Complete static type-checking phase.
- Bytecode VM, native code generation, and optimization.
- Package manager and lockfile.
- Formatter, linter, test discovery, and language server.
- Full debugger controls and complete standard library.
- WebAssembly, native desktop, Android, iOS, and game backends.

## Build and test

Requires the .NET 11 SDK.

~~~bash
dotnet build src/ForgeX.Cli/ForgeX.Cli.csproj -c Release
dotnet run --project tests/ForgeX.SmokeTests/ForgeX.SmokeTests.csproj -c Release
dotnet run --project src/ForgeX.Cli -- run examples/hello/main.fgx
~~~

On Windows:

~~~powershell
dotnet build src/ForgeX.Studio/ForgeX.Studio.csproj -c Release
~~~

## Version policy

The CLI version 0.2.0-preview.1 is the current implementation version. "ForgeX 5.0" names the long-term roadmap initiative; it must not be used as the CLI/compiler release number until the corresponding implementation is delivered.

A feature moves from planned to implemented only when code exists, success and failure cases are tested, documentation matches behavior, and CI or reproducible manual validation confirms it.
