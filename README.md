<div align="center">
  <img src="assets/forgex-mark.svg" width="112" height="112" alt="FORGEX mark" />

  # FORGEX

  ### One language. Every platform.

  **A strongly typed, compiled-language project exploring one expressive way to build desktop apps, web experiences, mobile software, and games.**

  <p>
    <a href="#-the-vision">The vision</a> ·
    <a href="#-language-preview">Language preview</a> ·
    <a href="docs/LANGUAGE.md">Language design</a> ·
    <a href="#-roadmap">Roadmap</a> ·
    <a href="CONTRIBUTING.md">Contribute</a>
  </p>

  <img src="https://img.shields.io/badge/status-early%20design%20stage-0EA5E9?style=for-the-badge" alt="Early design stage" />
  <img src="https://img.shields.io/badge/language-specification-in%20progress-8B5CF6?style=for-the-badge" alt="Specification in progress" />
  <img src="https://img.shields.io/badge/license-not%20selected-yet-64748B?style=for-the-badge" alt="License not selected yet" />
</div>

---

> **What if one programming language could take you from a tiny button to a complete game — without making every platform feel like a different world?**

FORGEX is an ambitious language-design project built around that question.

The goal is a modern, strongly typed language with a coherent developer experience across **desktop, web, mobile, and games**. The project is being designed in the open: syntax, compiler architecture, runtime, standard library, and tooling will evolve through documented decisions and working prototypes.

> [!IMPORTANT]
> **Honest project status:** FORGEX is currently at the language-design / early foundation stage. The syntax below is a proposed design preview, not a claim that a production compiler, runtime, or platform backends already exist. The roadmap tracks what still needs to be implemented.

## ✦ The vision

| One language | One coherent model |
| --- | --- |
| **Strong static typing** | Catch type mistakes before the program runs. |
| **Modern syntax** | Expressive code with readable structure and less ceremony. |
| **Multi-target compilation** | A shared language foundation with platform-specific backends. |
| **Declarative UI** | Describe interfaces and connect them to typed state and events. |
| **Game development** | Make graphics, input, audio, and scenes first-class design goals. |
| **Safety by design** | Explore ownership, explicit errors, and controlled platform access. |

### The four target worlds

- **Desktop:** native applications for Windows, Linux, and macOS.
- **Web:** browser applications using WebAssembly and web-platform integration.
- **Mobile:** Android and iOS applications through dedicated platform adapters.
- **Games:** 2D/3D rendering, input, audio, assets, and scene systems.

These are project goals, not currently shipped targets. Each requires real backend work and platform testing.

## ⚡ Language preview

A FORGEX program is intended to use the `.fgx` extension.

### A first program

```rust
import std.io

fn main() {
    let message: String = "Hello, FORGEX!"
    io.println(message)
}
```

### A typed function

```rust
fn calculate_total(price: Float64, quantity: Int) -> Float64 {
    return price * quantity
}
```

### A reactive button

```rust
import std.ui

app "Counter" {
    window {
        title: "My FORGEX App"
        size: (500, 350)

        state count: Int = 0

        view {
            alignment: center
            spacing: 16

            text("Count: {count}")

            button("Increase") {
                on_click {
                    count = count + 1
                }
            }

            button("Reset") {
                on_click {
                    count = 0
                }
            }
        }
    }
}
```

The UI example illustrates the intended language experience. It becomes executable only after the parser, type checker, UI runtime, and platform adapter are implemented.

## 🧠 What we're building

| Area | Direction |
| --- | --- |
| **Language front end** | Lexer, parser, AST, name resolution, diagnostics |
| **Type system** | Static typing, inference, generics, enums, traits |
| **Safety model** | Ownership and borrowing, explicit error handling |
| **Compiler** | Typed intermediate representations and optimization |
| **Backends** | Native compilation and WebAssembly |
| **Runtime** | Memory/resource model, tasks, events, I/O |
| **Standard library** | Core, collections, math, files, networking, UI, graphics |
| **Developer tools** | Formatter, linter, test runner, package manager, language server |

For the full design notes and proposed grammar, see **[the language specification](docs/LANGUAGE.md)**.

## 🏗️ Architecture direction

The intended compiler pipeline:

```text
.fgx source
    │
    ▼
 Lexer → Tokens → Parser → AST
                         │
                         ▼
              Name + Type Analysis
                         │
                         ▼
                  Typed HIR / MIR
                         │
                         ▼
                    Optimizer
                         │
             ┌───────────┴───────────┐
             ▼                       ▼
       Native backend          WebAssembly backend
             │                       │
             ▼                       ▼
       Native targets           Browser host
```

The exact implementation choices will be validated with small, testable milestones rather than assumed up front.

## 🗺️ Roadmap

- [ ] **0.1 — Language foundation:** token model, lexer, parser, AST, source diagnostics.
- [ ] **0.2 — Core language:** variables, functions, expressions, control flow, modules.
- [ ] **0.3 — Static semantics:** type checking, inference, structs, enums, generics.
- [ ] **0.4 — First execution:** interpreter or bytecode runtime and standard core library.
- [ ] **0.5 — Native compilation:** typed IR, native backend, executable examples.
- [ ] **0.6 — Developer experience:** formatter, tests, language server, debugger foundations.
- [ ] **0.7 — UI prototype:** typed events, reactive state, first desktop adapter.
- [ ] **0.8 — Web prototype:** WebAssembly output and browser host.
- [ ] **0.9 — Mobile and game experiments:** platform adapters and graphics prototypes.
- [ ] **1.0 — Stability:** compatibility guarantees, documentation, packaging, and release process.

Milestones will be marked complete only when code and tests demonstrate the capability.

## 📁 Repository map

```text
ForgeX/
├── assets/                 # Project branding
├── docs/
│   └── LANGUAGE.md         # Language design and specification
├── examples/
│   └── counter/
│       └── main.fgx       # Proposed UI syntax example
├── README.md
└── CONTRIBUTING.md
```

As implementation grows, compiler, runtime, backend, standard-library, and tooling crates will be added with clear boundaries.

## 🤝 Help shape FORGEX

FORGEX is being designed in public. Useful contributions include:

- Reviewing syntax and language ergonomics.
- Challenging type-system and ownership decisions.
- Prototyping lexer/parser components.
- Writing grammar and conformance tests.
- Exploring compiler backends and runtime design.
- Improving examples and documentation.

Start with **[CONTRIBUTING.md](CONTRIBUTING.md)**. If you have a proposal, open an issue with the problem, alternatives, and trade-offs — not just a feature name.

## 🔭 Follow the build

If the idea interests you, **⭐ star the repository** to follow its progress, watch for milestone updates, or open an issue with a thoughtful proposal.

**FORGEX — Build boldly. Type safely. Reach everywhere.**

---

<div align="center">
  <sub>Designed in the open by <a href="https://github.com/zynoveros-web">zynoveros-web</a>.</sub>
</div>
