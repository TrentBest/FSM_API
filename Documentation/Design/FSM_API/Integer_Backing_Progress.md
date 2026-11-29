![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg)

# Integer-backed FSM implementation — current status

**Scope:** the integer-backed runtime is part of the 2.0 development implementation. It is not an isolated feature branch and it is not a separate NuGet package.

The integer runtime lives under [`FSM_API/IntegerBacked`](https://github.com/TrentBest/FSM_API/tree/development/FSM_API/IntegerBacked), with its tests under [`Tests/IntegerBacked`](https://github.com/TrentBest/FSM_API/tree/development/Tests/IntegerBacked). The string-backed and integer-backed runtimes have independent registries and identity models. They share the public `FsmApi` concept but do not share live handles or silently translate one runtime into the other.

<p align="center">
  <img src="../../Visuals/fsm-api-representations.svg" alt="GUI.SVG diagram showing independent string-backed and integer-backed runtimes connected by explicit definition transfer" width="100%" />
</p>

## What is implemented

- Integer FSM and state identifiers with direct-indexed runtime storage.
- Integer-backed builder, definition, handle, timer, transition, and runtime surfaces.
- Integer-backed instance creation, processing-group updates, update-all, definition lookup, unregister, and explicit instance destruction.
- Explicit definition conversion through `FsmApi.Transfer.ToInteger` and `FsmApi.Transfer.ToString`; live instances are not transferred.
- Deterministic dense state-ID assignment for compiler-generated mappings, with explicit reverse mappings for readable state names.
- Bounds checks for direct-array FSM/state identifiers. The supported maximum index is **1,048,575** inclusive.

## Verification evidence and limits

- Development workflow [#1134](https://github.com/TrentBest/FSM_API/actions/runs/46087840183), exact commit [`f296d4f93115bdf528699e2c0ca64b753be9850b`](https://github.com/TrentBest/FSM_API/commit/f296d4f93115bdf528699e2c0ca64b753be9850b): **492 passed, 0 failed, 0 skipped** on .NET 10. The six library target frameworks were compile-validated; runtime tests ran on .NET 10 only. This is a commit-specific result, not a test result for every later commit.
- Pages PR validation on [#49 head `aad39eb`](https://github.com/TrentBest/FSM_API/commit/aad39ebddd554e59809b53150d44afd65f5f183e), .NET run [#1173](https://github.com/TrentBest/FSM_API/actions/runs/46318528767): **493 passed, 0 failed, 0 skipped**. This validates that PR head, not the current development head.
- The latest PR Pages run [#112](https://github.com/TrentBest/FSM_API/actions/runs/46318529085) validated both browser teaching models, 334 local documentation links, DocFX generation, and 76 generated HTML files. The PR deployment job was skipped.
- No 2.0 performance claim is made. The published 1.0.13 BenchmarkDotNet baseline is historical evidence for the 1.x package, not a measurement of the 2.0 candidate.

## Remaining gates

1. Complete trace-based parity for lifecycle, transition precedence, process rates, invalidation, mutation, movement, destruction, and callback exceptions.
2. Resolve or explicitly preserve differences in error counters, threshold cleanup timing, getter ownership, reset scope, and diagnostic-subscriber failure behavior.
3. Complete identity and persistence/versioning contracts; runtime-local integer IDs must not be represented as durable storage or wire identities without a versioned mapping contract.
4. Produce reproducible paired benchmarks for equivalent string/integer workloads, including dense and sparse identity patterns, allocations, and scaling.
5. Complete public API XML documentation, compile-tested examples, and implementation-linked visual explanations.
6. Complete release-candidate package metadata, compatibility-consumer tests, branch reconciliation, and owner review.

## Release boundary

The shipping project still carries package version **1.0.13**. The 2.0 development API is not published. The exact-two-branch policy is currently non-compliant: the live inventory contains 25 branches, including `development` and `master`. No branch cleanup, merge to `master`, NuGet publication, or release is implied by this status page.

See the [2.0 public API contract](../../FSM_API_2.0.0_PUBLIC_API_CONTRACT.md), [API traceability map](../../API_TRACEABILITY_2.0.0.md), and [release readiness gates](../../FSM_API_2.0.0_READINESS.md). These documents are the source of truth for the remaining work; no percentage is published until the evidence can support a defensible weighted estimate.
