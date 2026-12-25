# ForgeX 5.0 — Product and engineering roadmap

> Forward-looking roadmap, not a release announcement. The current executable CLI is 0.2.0-preview.1. The 5.0 label describes the long-term development initiative.

## Product goal

Build a coherent programming language and toolchain for desktop, web, mobile, and games. Prioritize a reliable language core before expanding into platform-specific features.

## Principles

1. Correctness before breadth: tests cover success and failure cases.
2. Portable core: language semantics do not depend on a UI or operating system.
3. Honest status: proposed, implemented, experimental, and stable are distinct.
4. Small releases: ship focused, verifiable milestones.
5. Useful diagnostics: errors identify source locations and explain the problem.
6. Reproducible builds: CI builds the CLI and runs tests.

## 5.0-A — Language core

- [ ] Function parameters and typed return values
- [ ] Function calls and recursion
- [ ] Lexical scopes and local variables
- [ ] while, for, break, and continue
- [ ] Arrays, indexing, bounds diagnostics
- [ ] Operator and expression conformance tests

Exit criteria: every construct has positive and negative tests; examples run in CI.

## 5.0-B — Static semantics

- [ ] Separate semantic-analysis phase
- [ ] Name resolution before execution
- [ ] Static type checking and local inference
- [ ] Function signatures and return-type validation
- [ ] Consistent diagnostic codes and source spans

Exit criteria: invalid programs fail during fgx check, before execution.

## 5.0-C — Runtime and standard library

- [ ] Stable runtime value model
- [ ] Core strings and collections
- [ ] Math and numeric conversion rules
- [ ] File/path APIs with explicit error results
- [ ] JSON support
- [ ] Time and process APIs behind portable interfaces

## 5.0-D — Developer experience

- [ ] fgx fmt formatter
- [ ] fgx test project test runner
- [ ] Improved fgx doctor
- [ ] Debugger breakpoints and continue/step controls
- [ ] Variable watches and call-stack inspection
- [ ] Language-server protocol foundation
- [ ] VS Code language tooling

## 5.0-E — Portability

- [x] CLI targets modern .NET
- [x] Windows and Linux CI build jobs exist in the development workflow
- [ ] Clean Windows installation validation
- [ ] Clean Linux installation validation
- [ ] Android ARM64 Termux + Ubuntu PRoot validation on a physical device
- [ ] Document supported architectures and runtime requirements

## 5.0-F — Compiler foundations

- [ ] Bytecode instruction set and verifier
- [ ] Virtual machine
- [ ] Stable intermediate representation
- [ ] Debug metadata and source mapping
- [ ] Optimization passes backed by tests

## 5.0-G — Platform experiments

- [ ] WebAssembly proof of concept and browser host
- [ ] Desktop adapter experiment
- [ ] Android adapter experiment
- [ ] 2D game loop, input, and rendering experiment
- [ ] Asset and audio pipeline research

## Release policy

Preview versions may break. A roadmap checkbox is not a feature claim. A platform is supported only after runtime behavior is tested. Stable 5.0.0 should be considered only after the language specification, compatibility policy, diagnostics, test suite, and release process are mature.

Use [IMPLEMENTATION.md](IMPLEMENTATION.md) as the source of truth for what works today.
