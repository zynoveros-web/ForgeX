# ForgeX Language Design

> **Status:** proposed language specification, version 0.1.0. The current executable preview implements only a subset. See [IMPLEMENTATION.md](IMPLEMENTATION.md) for the exact boundary.

## 1. Purpose

ForgeX is a proposed strongly typed, compiled, multi-target programming language for desktop, web, mobile, and game development.

Design priorities:
- Strong static typing with local type inference.
- Readable, expression-oriented syntax.
- Explicit error handling.
- Memory/resource safety as a core design constraint.
- A shared language model with target-specific platform adapters.
- Declarative UI and event handling.
- A standard library that favors portable APIs.

## 2. Source files

- .fgx: source code.
- .fgxp: proposed project manifest; format not finalized.
- .fgxt: proposed test source; format not finalized.

## 3. Lexical conventions

- Identifiers are intended to be Unicode-aware; an initial implementation may restrict identifiers to ASCII.
- Strings use double quotes.
- Line comments begin with //.
- Blocks use braces.
- Statement separation and semicolon policy remain design decisions.
- Numeric literals support integer and floating-point forms.

## 4. Proposed reserved words

let, var, fixed, state, fn, return, if, else, match, for, while, loop, break, continue, struct, enum, trait, impl, class, this, self, new, import, export, module, as, public, private, internal, async, await, try, catch, throw, finally, move, ref, mut, spawn, app, window, view, button, text, on_click, on_hover, on_change, on_submit, true, false, null.

The reserved-word set is proposed and may change before a stable release.

## 5. Types

Proposed primitive types: Bool, Int, Int8, Int16, Int32, Int64, UInt, Float32, Float64, Decimal, Char, String.

Proposed compound types: Array<T>, Map<K, V>, Set<T>, Option<T>, Result<T, E>.

The intended compiler rejects incompatible assignments and invalid operations. Type inference must not make the language dynamically typed. The current preview checks only a small set of annotations at runtime; full static checking is not implemented.

## 6. Variables and functions

Proposed syntax:

~~~rust
let name: String = "ForgeX"
var score: Int = 10
fixed release: String = "0.1.0"

fn greet(person: String) -> String {
    return "Hello, " + person
}
~~~

Proposed semantics: let is immutable; var is mutable; fixed is a compile-time constant when evaluable; fn declares a function; return exits the current function.

Only zero-parameter function declarations and current entry-point behavior are implemented in the preview. Parameter and return syntax above is design material.

## 7. Control flow

Proposed syntax:

~~~rust
if score > 5 {
    print("High")
} else {
    print("Low")
}

for item in 0..5 {
    print(item)
}
~~~

Pattern matching is also proposed:

~~~rust
enum State {
    Ready,
    Failed(String)
}

match state {
    State.Ready => print("Ready"),
    State.Failed(message) => print(message)
}
~~~

Loops, ranges, enums, and match are not implemented in the current preview.

## 8. Data types

Proposed syntax:

~~~rust
struct User {
    name: String,
    active: Bool
}

enum ResultState {
    Loading,
    Success,
    Failure(String)
}
~~~

Generics, traits, interfaces, visibility, and method dispatch require formal rules before implementation.

## 9. Errors and async

The intended error model uses explicit result types. Async scheduling, cancellation, task ownership, and interoperability are future specification work.

## 10. Ownership and memory

The design explores ownership and borrowing inspired by Rust. Exact rules for moves, references, lifetimes, interior mutability, and FFI safety are not finalized. ForgeX must not claim memory-safety guarantees until rules are implemented and tested.

## 11. Declarative UI

Proposed syntax:

~~~rust
import std.ui

app "Counter" {
    window {
        title: "ForgeX Counter"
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
~~~

The UI runtime, lifecycle, rendering model, and platform APIs remain design work. This example is not executable in the current preview.

## 12. Target model

| Target | Intended output | Status |
| --- | --- | --- |
| Windows | Native executable / app package | CLI preview and Windows editor prototype only |
| Linux | Native executable / package | CLI build target; validation ongoing |
| macOS | Native application | Planned |
| Web | WebAssembly + browser host | Planned |
| Android | APK / AAB | Termux CLI experiment only; Android app backend planned |
| iOS | iOS app | Planned |
| Games | Native or WebAssembly | Planned |

A shared source language does not imply identical platform APIs or build pipelines.

## 13. Compiler architecture

Proposed pipeline: source loading and diagnostics; lexing; parsing to AST; name/module resolution; type checking; typed HIR; MIR/control-flow representation; optimization; target-specific code generation and linking.

The current implementation is an interpreter preview. A bytecode VM and compiler backends should follow only after language semantics and conformance tests are stable.

## 14. Proposed standard-library namespaces

std.core, std.io, std.string, std.math, std.collections, std.fs, std.path, std.net, std.http, std.async, std.time, std.json, std.crypto, std.test, std.process, std.ui, std.graphics, std.audio, std.input, std.game, std.platform.

These are design targets, not implemented modules.

## 15. Open design questions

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

Before 1.0, breaking changes may occur and must be documented. A stable specification, compatibility guarantees, and migration policy should be established before a stable release.
