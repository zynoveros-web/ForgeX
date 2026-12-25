<div align="center">
<img src="assets/forgex-mark.svg" width="104" alt="ForgeX mark"/>
<h1>FORGEX</h1>
<h3>One language. A universe to build.</h3>
<p><strong>A programming language and developer toolchain being built in public.</strong></p>
<p><a href="docs/FORGEX-5-ROADMAP.md">5.0 Roadmap</a> · <a href="docs/LANGUAGE.md">Language design</a> · <a href="docs/IMPLEMENTATION.md">What works today</a> · <a href="docs/TERMUX.md">Termux guide</a> · <a href="CONTRIBUTING.md">Contribute</a></p>
<img src="https://img.shields.io/badge/status-early%20executable%20preview-0EA5E9?style=for-the-badge"/>
<img src="https://img.shields.io/badge/runtime-.NET%2011-512BD4?style=for-the-badge&logo=dotnet"/>
<img src="https://img.shields.io/badge/targets-Windows%20%7C%20Linux%20%7C%20Termux-16A34A?style=for-the-badge"/>
</div>

---

**ForgeX is being built from the ground up: one language, one coherent toolchain, and a long-term ambition to reach desktop, web, mobile, and games.**

ForgeX is an experimental programming-language project. This development branch contains an executable interpreter preview, a command-line tool, smoke tests, and a Windows desktop editor prototype. The wider compiler, type system, runtime, and platform targets are being developed in stages.

> [!IMPORTANT]
> **ForgeX 5.0 is the long-term development initiative, not a shipped compiler release.** The executable CLI currently identifies itself as **0.2.0-preview.1**. This README distinguishes working features from future goals.

## The vision

| Area | Direction |
| --- | --- |
| Language | Readable syntax, strong static typing, explicit semantics |
| Compiler | Lexer, parser, semantic analysis, typed IR, backends |
| Runtime | Predictable execution and portable core APIs |
| Developer tools | CLI, formatter, test runner, debugger, language server |
| Desktop | Windows, Linux, macOS adapters |
| Web | WebAssembly and browser integration |
| Mobile | Android and iOS adapters |
| Games | Graphics, input, audio, assets, scene APIs |

These are goals, not claims of current support. A target becomes supported only after implementation and tests exist.

## Try the executable preview

Requirements: .NET 11 SDK and Git.

~~~bash
git clone https://github.com/zynoveros-web/ForgeX.git
cd ForgeX
dotnet build src/ForgeX.Cli/ForgeX.Cli.csproj -c Release
dotnet run --project src/ForgeX.Cli -- run examples/hello/main.fgx
~~~

Create a project:

~~~bash
dotnet run --project src/ForgeX.Cli -- new HelloForgeX
cd HelloForgeX
dotnet run --project ../ForgeX/src/ForgeX.Cli -- run main.fgx
~~~

## CLI commands

| Command | Purpose |
| --- | --- |
| fgx new <name> | Create a starter project |
| fgx run <file.fgx> | Execute a source file |
| fgx check <file.fgx> | Parse and validate source |
| fgx debug <file.fgx> | Step through statements and inspect variable snapshots |
| fgx doctor | Display environment information |
| fgx version | Display CLI version |
| fgx help | Show commands |

The current preview supports a small language subset: main(), let, var, basic type annotations, strings, booleans, numeric expressions, assignments, if/else, print, and println. Function parameters, general function calls, loops, arrays, modules, and a complete static type checker are not implemented yet.

## Android and Termux

The CLI can be built and used on Android ARM64 through Termux + Ubuntu PRoot. The Windows Forms Studio is not available inside Termux; only the CLI/interpreter is targeted.

~~~bash
pkg update && pkg upgrade -y
pkg install git proot-distro -y
git clone https://github.com/zynoveros-web/ForgeX.git
cd ForgeX
bash scripts/install-termux.sh
~~~

Then:

~~~bash
proot-distro login ubuntu
cd /root/ForgeX
dotnet run --project src/ForgeX.Cli -- run examples/hello/main.fgx
~~~

Read [the complete Termux guide](docs/TERMUX.md). This setup is experimental and still needs validation on physical devices.

## Windows Studio

The development branch contains a Windows Forms editor prototype with .fgx open/save, drag-and-drop, Run, and statement/variable trace. It is Windows-only and is not yet a stable IDE. Interactive breakpoints, pause/continue, call-stack navigation, and live watches are not implemented.

## Compiler direction

~~~text
.fgx source
    |
    v
 Lexer -> Parser -> AST
                    |
                    v
          Semantic analysis
                    |
                    v
            Typed IR / MIR
                    |
          +---------+---------+
          |                   |
          v                   v
      Native              WebAssembly
      targets               host
~~~

This is the intended architecture. The current executable preview implements the lexer, parser, and interpreter portions only.

## ForgeX 5.0 initiative

1. **Language core:** functions, parameters, return values, loops, arrays, lexical scopes.
2. **Static semantics:** name resolution, type checking, inference, diagnostics.
3. **Runtime:** stable execution model and portable standard library.
4. **Developer experience:** formatter, tests, debugger, language-server foundation.
5. **Portability:** repeatable Windows/Linux builds and experimental Termux workflow.
6. **Compiler foundations:** bytecode VM and stable intermediate representation.
7. **Platform experiments:** web, mobile, desktop, and game adapters.

See the [ForgeX 5.0 roadmap](docs/FORGEX-5-ROADMAP.md). Milestones are marked complete only when code and tests prove they work.

## Repository map

~~~text
ForgeX/
├── .github/              # CI and community templates
├── assets/               # Project identity
├── docs/                 # Language, implementation, roadmap, Termux
├── examples/             # .fgx examples
├── scripts/              # Install and maintenance scripts
├── src/
│   ├── ForgeX.Core/      # Lexer, parser, interpreter
│   ├── ForgeX.Cli/        # fgx command-line interface
│   └── ForgeX.Studio/    # Windows editor prototype
└── tests/                # Smoke tests
~~~

## Contributing

Start with [CONTRIBUTING.md](CONTRIBUTING.md). Focused, tested code, reproducible bug reports, and thoughtful language-design reviews are welcome.

## Status and licensing

- Experimental preview; breaking changes are expected.
- No production compiler or stable ABI is promised.
- Windows Studio is a prototype.
- Web, mobile, game, package-manager, and native-code-generation targets are roadmap work.
- Check for a LICENSE file before redistributing or incorporating ForgeX. A public repository is not automatically licensed for reuse.

⭐ Star the repository to follow progress. Open an issue with a reproducible bug or a thoughtful proposal.

**FORGEX — Build boldly. Type safely. Reach everywhere.**
