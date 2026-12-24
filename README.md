<div align="center">
  <img src="assets/forgex-mark.svg" width="112" height="112" alt="FORGEX mark" />
  <h1>FORGEX</h1>
  <h3>One language. Every platform.</h3>
  <p><strong>A programming language becoming a complete developer toolchain: compiler, runtime, debugger, and desktop studio.</strong></p>
  <img src="https://img.shields.io/badge/status-executable%20preview-0EA5E9?style=for-the-badge" alt="Executable preview" />
  <img src="https://img.shields.io/badge/.NET-11-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 11" />
  <p><a href="#quick-start">Quick start</a> · <a href="docs/LANGUAGE.md">Language design</a> · <a href="docs/IMPLEMENTATION.md">Implementation status</a> · <a href="CONTRIBUTING.md">Contribute</a></p>
</div>

---

**Write it. Run it. Debug it. Build with it.**

ForgeX now has its first executable preview: a lexer, parser, interpreter, command-line interface, project scaffolder, syntax checker, and statement-step debugger foundation.

> Honest status: this is an early interpreter preview with a first Windows Studio prototype under active validation. It is not a production compiler. Native code generation, full static type checking, package management, and desktop/mobile/web/game backends are not shipped yet. See the implementation status document for verified boundaries.

## Quick start

Requirements: .NET 11 SDK.

~~~powershell
git clone https://github.com/zynoveros-web/ForgeX.git
cd ForgeX
dotnet build src/ForgeX.Cli/ForgeX.Cli.csproj -c Release
dotnet run --project src/ForgeX.Cli -- run examples/hello/main.fgx
~~~

## Your first ForgeX program

~~~fgx
fn main() {
    let name: String = "ForgeX"
    println("Hello from " + name)
    if 1 < 2 {
        println("The interpreter is running.")
    }
}
~~~

## CLI

| Command | Action |
|---|---|
| fgx new MyApp | Create a starter project |
| fgx run main.fgx | Execute a source file |
| fgx check main.fgx | Parse and validate source |
| fgx debug main.fgx | Step through statements and inspect variables |
| fgx doctor | Inspect the environment |
| fgx version | Print version |
| fgx help | Show commands |

From a source checkout, prefix commands with dotnet run --project src/ForgeX.Cli --.

## ForgeX Studio (Windows prototype)

The current development branch includes a Windows desktop editor prototype with `.fgx` open/save, drag-and-drop file opening, Run, and a statement/variable debug trace. It is built with Windows Forms and is not yet a stable packaged release. Breakpoints, pause/continue, call-stack navigation, and live variable watches remain future work.

## Debugger foundation

The preview's debug command reports source lines, executed statements, and variable snapshots. Breakpoints, call-stack inspection, watches, and graphical debugging are planned.

## Windows installation

The PowerShell bootstrapper is at scripts/install.ps1. It downloads a published Windows x64 release, adds the CLI to the current user's PATH, and registers the .fgx file association. It intentionally refuses to claim success if no packaged release exists yet. The graphical ForgeX Studio is a later milestone.

## Roadmap

- [x] 0.1 lexer, parser, interpreter, CLI
- [x] 0.1 project scaffolder and statement-step trace
- [ ] 0.2 automated tests and language refinements
- [x] 0.3 ForgeX Studio Windows editor prototype (validation pending)
- [ ] 0.4 integrated debugger with breakpoints and variables
- [ ] 0.5 Windows installer, .fgx association, signed releases
- [ ] 0.6 bytecode/native compiler and package manager
- [ ] 0.7 web, mobile, and game platform adapters
- [ ] 1.0 stable language and toolchain

Milestones are checked only when verified by code and tests.

## Contributing

Read CONTRIBUTING.md and the language specification. ForgeX is being designed in public; focused prototypes, tests, and constructive language-design feedback are welcome.

<div align="center"><strong>FORGEX — Build boldly. Type safely. Reach everywhere.</strong></div>
