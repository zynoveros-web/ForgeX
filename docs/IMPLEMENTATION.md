# ForgeX implementation status

## Executable preview 0.1.0

The first implementation milestone adds a .NET 11 command-line host, lexer, parser, interpreter, main() entry point, variables, basic type annotations, arithmetic and comparison expressions, if/else, print/println, project scaffolding, syntax checking, and statement-level debug tracing with variable snapshots.

Example:

~~~fgx
fn main() {
    let name: String = "ForgeX"
    println("Hello from " + name)
    if 1 < 2 {
        println("The interpreter is running.")
    }
}
~~~

## Commands

- fgx new MyApp
- fgx run main.fgx
- fgx check main.fgx
- fgx debug main.fgx
- fgx doctor
- fgx version
- fgx help

## Explicit limitations

This is an interpreter preview, not yet a native-code compiler. Type annotations are checked during execution, not by a complete static type checker. The current debugger traces statements and variable snapshots; it does not yet provide breakpoints, call-stack navigation, or a graphical debugger.

The Windows Studio prototype is now in the development branch: editor, `.fgx` open/save, Run, and statement/variable trace. It still requires successful Windows CI and packaged-install testing. Breakpoints, pause/continue, call-stack navigation, watches, package manager, native code generation, module system, full standard library, and web/mobile/game targets are not included yet.

## Build from source

Requires the .NET 11 SDK.

~~~powershell
dotnet build src/ForgeX.Cli/ForgeX.Cli.csproj -c Release
dotnet run --project src/ForgeX.Cli -- help
dotnet run --project src/ForgeX.Cli -- run examples/hello/main.fgx
~~~

Publish a self-contained Windows x64 CLI:

~~~powershell
dotnet publish src/ForgeX.Cli/ForgeX.Cli.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o artifacts/win-x64
~~~
