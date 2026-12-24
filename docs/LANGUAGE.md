# FORGEX Language Design

> **Status:** proposed specification, version 0.1.0. This document describes intended semantics; it is not evidence of a working compiler.

## 1. Purpose

FORGEX is a proposed strongly typed, compiled, multi-target programming language for desktop, web, mobile, and game development.

Design priorities:

- Strong static typing with local type inference.
- Readable, expression-oriented syntax.
- Explicit error handling.
- Memory/resource safety as a core design constraint.
- A shared language model with target-specific platform adapters.
- Declarative UI and event handling.
- A standard library that favors portable APIs.

## 2. Source files

- `.fgx`: source code.
- `.fgxp`: project manifest (format to be finalized).
- `.fgxt`: test source (format to be finalized).

## 3. Lexical conventions

- Identifiers are Unicode-aware; the initial implementation may restrict identifiers to ASCII for simplicity.
- Strings use double quotes.
- Line comments begin with `//`.
- Blocks use braces.
- Statements and declarations are separated by line breaks or unambiguous grammar boundaries; semicolon policy remains an open design decision.
- Numeric literals support integer and floating-point forms.

## 4. Reserved words (proposed)

`let`, `var`, `fixed`, `state`, `fn`, `return`, `if`, `else`, `match`, `for`, `while`, `loop`, `break`, `continue`, `struct`, `enum`, `trait`, `impl`, `class`, `this`, `self`, `new`, `import`, `export`, `module`, `as`, `public`, `private`, `internal`, `async`, `await`, `try`, `catch`, `throw`, `finally`, `move`, `ref`, `mut`, `spawn`, `app`, `window`, `view`, `button`, `text`, `on_click`, `on_hover`, `on_change`, `on_submit`, `true`, `false`, `null`.

The exact reserved-word set may change before 1.0.

## 5. Types

Proposed primitive types:

- `Bool`
- `Int`, `Int8`, `Int16`, `Int32`, `Int64`
- `UInt`
- `Float32`, `Float64`
- `Decimal`
- `Char`
- `String`

Proposed compound types:

- `Array<T>`
- `Map<K, V>`
- `Set<T>`
- `Option<T>`
- `Result<T, E>`

The compiler should reject incompatible assignments and invalid operations. Type inference may infer a type, but must not make the language dynamically typed.

## 6. Variables and functions

```rust
let name: String = "FORGEX"
var score: Int = 10
fixed release: String = "0.1.0"

fn greet(person: String) -> String {
    return "Hello, " + person
}
```

Proposed semantics:

- `let`: immutable binding.
- `var`: mutable binding.
- `fixed`: compile-time constant when the initializer is compile-time evaluable.
- `fn`: function declaration.
- `return`: returns from the current function.

## 7. Control flow

```rust
if score > 5 {
    print("High")
} else {
    print("Low")
}

for item in 0..5 {
    print(item)
}
```

Pattern matching:

```rust
enum State {
    Ready,
    Failed(String)
}

match state {
    State.Ready => print("Ready"),
    State.Failed(message) => print(message)
}
```

## 8. Data types

```rust
struct User {
    name: String,
    active: Bool
}

enum ResultState {
    Loading,
    Success,
    Failure(String)
}
```

Generics, traits, interfaces, visibility, and method dispatch require formal rules before implementation.

## 9. Errors and async

The intended error model uses explicit result types:

```rust
fn parse_score(input: String) -> Result<Int, ParseError> {
    // Implementation to be defined by the standard library.
}
```

Asynchronous functions are proposed as:

```rust
async fn load_profile() -> Result<String, Error> {
    let response = await network.get("/profile")
    return Ok(response.text())
}
```

Cancellation, scheduling, task ownership, and exception interoperability remain specification work.

## 10. Ownership and memory

The design explores ownership and borrowing inspired by Rust. The exact rules for moves, shared references, mutable references, lifetimes, interior mutability, and FFI safety are not yet finalized. No memory-safety guarantee should be claimed until the rules are implemented and tested.

## 11. Declarative UI

Proposed syntax:

```rust
import std.ui

app "Counter" {
    window {
        title: "FORGEX Counter"
        size: (500, 350)

        state count: Int = 0

        view {
            text("Count: {count}")

            button("Increase") {
                on_click {
                    count = count + 1
                }
            }
        }
    }
}
```

Intended behavior:

1. The compiler type-checks state and event-handler bodies.
2. The UI runtime creates the component tree.
3. The platform adapter maps components to host UI primitives.
4. Events are dispatched to compiled handlers.
5. State changes schedule dependent UI updates.

The exact component lifecycle, threading model, rendering model, and platform APIs remain to be specified.

## 12. Target model

| Target | Intended output | Notes |
| --- | --- | --- |
| Windows | Native executable / app package | Native host adapter |
| Linux | Native executable / package | Native host adapter |
| macOS | Native application | Native host adapter |
| Web | WebAssembly + browser host | Browser APIs through explicit bindings |
| Android | APK / AAB | Android host and lifecycle adapter |
| iOS | iOS app | Apple toolchain and lifecycle adapter |
| Games | Native or WebAssembly | Graphics, input, audio, asset adapters |

A shared source language does not imply identical platform APIs or identical build pipelines.

## 13. Compiler architecture

Proposed pipeline:

1. Source loading and diagnostics.
2. Lexing into tokens.
3. Parsing into an AST.
4. Name and module resolution.
5. Type checking and semantic analysis.
6. Lowering to typed HIR.
7. Lowering to MIR / control-flow representation.
8. Optimization.
9. Target-specific code generation and linking.

Initial implementation should favor a small interpreter or bytecode VM so syntax and semantics can be tested before multiple backends are attempted. Native and WebAssembly backends can follow once the intermediate representation stabilizes.

## 14. Standard library namespaces (proposed)

- `std.core`
- `std.io`
- `std.string`
- `std.math`
- `std.collections`
- `std.fs`
- `std.path`
- `std.net`
- `std.http`
- `std.async`
- `std.time`
- `std.json`
- `std.crypto`
- `std.test`
- `std.process`
- `std.ui`
- `std.graphics`
- `std.audio`
- `std.input`
- `std.game`
- `std.platform`

These namespaces are design targets, not implemented modules.

## 15. Open design questions

The project should resolve these through documented proposals and prototypes:

- Exact grammar and operator precedence.
- Semicolon and newline rules.
- Ownership, borrowing, and lifetime semantics.
- Generic constraints and trait coherence.
- Async execution and cancellation.
- UI layout, styling, rendering, and lifecycle semantics.
- Native FFI and unsafe boundaries.
- Package manifest and lockfile formats.
- ABI and cross-module compatibility.
- Debug information and source maps.

## 16. Compatibility policy

Before 1.0, breaking changes may occur and must be documented. A stable language specification, compatibility guarantees, and migration policy should be established before declaring 1.0.
