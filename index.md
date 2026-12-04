---
title: FSM_API — Behavior, made visible
---

<link rel="stylesheet" href="Documentation/Experience/fsm-api-experience.css">

<div class="fsm-experience">
  <header class="fsm-hero">
    <div class="fsm-kicker">The Singularity Workshop · Behavior Laboratory</div>
    <h1>Behavior isn't magic.<span class="fsm-hero-line">Make it visible.</span></h1>
    <p>Every application is full of things that change: a door opens, an agent reacts, a workflow advances, a connection fails and recovers. FSM_API gives those changes an explicit model — states, conditions, actions, and a heartbeat controlled by your application.</p>
    <div class="fsm-live-badges" aria-label="Live repository and package status">
      <a href="https://github.com/TrentBest/FSM_API/actions/workflows/dotnet.yml"><img src="https://img.shields.io/github/actions/workflow/status/TrentBest/FSM_API/dotnet.yml?branch=development&label=development%20build" alt=".NET development build status"></a>
      <a href="https://github.com/TrentBest/FSM_API/actions/workflows/pages.yml"><img src="https://img.shields.io/github/actions/workflow/status/TrentBest/FSM_API/pages.yml?branch=development&label=Pages%20pipeline" alt="Pages pipeline status"></a>
      <a href="https://www.nuget.org/packages/TheSingularityWorkshop.FSM_API"><img src="https://img.shields.io/nuget/v/TheSingularityWorkshop.FSM_API?label=published%20NuGet" alt="Published NuGet version"></a>
    </div>
    <p class="fsm-note">You are in the Workshop's <strong>Behavior Laboratory</strong>. Follow behavior into its owning implementation and tests, or follow the <a href="https://trentbest.github.io/StoryBuilder/">candidate StoryBuilder Archive passage</a> (current deployment awaits confirmation). For measured workload evidence, inspect the <a href="https://github.com/TrentBest/FSM_API_Benchmark">Performance Laboratory source repository</a>. <a href="build.json">Inspect this publication's exact build identity</a>.</p>
  </header>

  <section class="fsm-proof-strip" aria-label="Current evidence snapshot">
    <article class="fsm-proof"><strong>492 / 492</strong><span>Automated .NET 10 tests passed on development</span><a href="https://github.com/TrentBest/FSM_API/actions/runs/46087840183">Run #1134 · commit f296d4f</a></article>
    <article class="fsm-proof"><strong>6 targets</strong><span>Library compile matrix: .NET 10, .NET 6, .NET Core 3.1, .NET Standard 2.1/2.0, .NET Framework 4.7</span><a href="Documentation/FSM_API_2.0.0_READINESS.md">Compatibility and readiness details</a></article>
    <article class="fsm-proof"><strong>1.0.13</strong><span>Published NuGet release · historical benchmark baseline</span><a href="https://www.nuget.org/packages/TheSingularityWorkshop.FSM_API">Inspect the published package</a></article>
  </section>




  <div class="fsm-section-kicker">01 / Touch the behavior</div>
  <section class="fsm-demo" data-fsm-demo aria-label="Interactive LightSwitch finite state machine demonstration">
    <div class="fsm-demo-head"><span class="fsm-live">Interactive model</span><span class="fsm-status">A tiny machine. A real idea.</span></div>
    <div class="fsm-machine" aria-label="Two-state LightSwitch finite state machine">
      <div class="fsm-state is-active" data-state="Off" aria-current="step">
        <svg viewBox="0 0 64 64" role="img" aria-label="Light bulb switched off"><path d="M22 43c-2-4-8-8-8-17a18 18 0 1 1 36 0c0 9-6 13-8 17H22Z" fill="none" stroke="#59d8ed" stroke-width="3" stroke-linejoin="round"/><path d="M24 49h16M26 55h12M28 43h8" stroke="#59d8ed" stroke-width="3" stroke-linecap="round"/><path d="M25 20l14 14m0-14L25 34" stroke="#a9bdd0" stroke-width="2" stroke-linecap="round"/></svg>
        <strong>OFF</strong><small>Quiet · waiting</small>
      </div>
      <div class="fsm-transition"><span class="fsm-arrow" aria-hidden="true">⇄</span><span>request / condition</span><small>evaluated on tick</small></div>
      <div class="fsm-state" data-state="On" aria-current="false">
        <svg viewBox="0 0 64 64" role="img" aria-label="Light bulb switched on"><path d="M22 43c-2-4-8-8-8-17a18 18 0 1 1 36 0c0 9-6 13-8 17H22Z" fill="none" stroke="#ffbf69" stroke-width="3" stroke-linejoin="round"/><path d="M24 49h16M26 55h12M28 43h8" stroke="#ffbf69" stroke-width="3" stroke-linecap="round"/><path d="M32 1v7M7 26h7m36 0h7M13 8l5 5m28-5-5 5" stroke="#ffbf69" stroke-width="3" stroke-linecap="round"/><path d="M32 15v12" stroke="#ffbf69" stroke-width="3" stroke-linecap="round"/></svg>
        <strong>ON</strong><small>Illuminating · active</small>
      </div>
    </div>
    <div class="fsm-controls" aria-label="LightSwitch controls"><button class="primary" type="button" data-flip>Request ON</button><button type="button" data-step>Advance one tick</button><button type="button" data-reset>Reset</button></div>
    <div class="fsm-readout" aria-live="polite"><div><span>Current state</span><strong data-current>Off</strong></div><div><span>Requested state</span><strong data-requested>Off</strong></div><div><span>Host ticks</span><strong data-tick>0</strong></div></div>
    <div class="fsm-log" data-log role="status">Ready. Request a state change, then advance the host-controlled tick.</div>
  </section>
  <p class="fsm-note">This browser-side teaching model is not the .NET runtime executing in your browser. It demonstrates the documented lifecycle boundary: input can update context, but the host decides when processing advances. A successful transition exits the old state on that tick; entry into the new state is deferred until the next tick. <a href="https://github.com/TrentBest/FSM_API/blob/664e85d3b1f46c9a3763887757dd1825efe8d5f6/FSM_API/FSMHandle.cs#L242">Inspect <code>FSMHandle.Update</code></a> · <a href="https://github.com/TrentBest/FSM_API/blob/664e85d3b1f46c9a3763887757dd1825efe8d5f6/FSM_API/FSM.cs#L403">Inspect <code>FSM.Step</code></a> · <a href="https://github.com/TrentBest/FSM_API/blob/664e85d3b1f46c9a3763887757dd1825efe8d5f6/Tests/FSM_API_Lifecycle_Tests.cs#L41">Read the .NET lifecycle-order test</a>.</p>


  <div class="fsm-section-kicker">01b / Override the path</div>
  <section class="fsm-demo" data-fsm-force-demo aria-label="Interactive forced transition demonstration">
    <div class="fsm-demo-head"><span class="fsm-live">Direct instance control</span><span class="fsm-status">A deliberate escape hatch.</span></div>
    <div class="fsm-machine" aria-label="Forced transition between Idle and Emergency">
      <div class="fsm-state is-active" data-force-state="Idle" aria-current="step"><strong>IDLE</strong><small>Normal operation</small></div>
      <div class="fsm-transition"><span class="fsm-arrow" aria-hidden="true">⇄</span><span>direct command</span><small>conditions bypassed</small></div>
      <div class="fsm-state" data-force-state="Emergency" aria-current="false"><strong>EMERGENCY</strong><small>Immediate override</small></div>
    </div>
    <div class="fsm-controls" aria-label="Forced transition controls"><button class="primary" type="button" data-force-emergency>Force Emergency</button><button type="button" data-force-idle>Force Idle</button></div>
    <div class="fsm-readout"><div><span>Current state</span><strong data-force-current>Idle</strong></div><div><span>Transition rule</span><strong>Bypassed</strong></div><div><span>Target entry</span><strong>Immediate</strong></div></div>
    <div class="fsm-log" data-force-log role="status" aria-live="polite">Ready. A direct TransitionTo call bypasses transition conditions and enters its target immediately.</div>
  </section>
  <p class="fsm-note">This browser-side teaching model illustrates <code>FSMHandle.TransitionTo(string)</code>; it is not the .NET runtime executing in your browser. Unlike a condition-driven tick, a forced transition calls the current state's exit action, commits the target state, and invokes the target's entry action immediately. Use it deliberately: it bypasses the definition's normal transition conditions. <a href="https://github.com/TrentBest/FSM_API/blob/664e85d3b1f46c9a3763887757dd1825efe8d5f6/FSM_API/FSMHandle.cs#L312">Inspect <code>FSMHandle.TransitionTo</code></a> · <a href="https://github.com/TrentBest/FSM_API/blob/664e85d3b1f46c9a3763887757dd1825efe8d5f6/FSM_API/FSM.cs#L692">Inspect forced-transition implementation</a> · <a href="https://github.com/TrentBest/FSM_API/blob/664e85d3b1f46c9a3763887757dd1825efe8d5f6/Tests/FSM_API_Lifecycle_Tests.cs">Read the .NET lifecycle regression tests</a>.</p>

  <div class="fsm-section-kicker">02 / One definition · Many independent lives</div>
  <section class="fsm-instances" data-fsm-instances aria-label="Shared FSM definition with independent instances">
    <div class="fsm-instances-heading">
      <div><h2>One blueprint. Three separate worlds.</h2>
        <p>Define the behavior once. Give each instance its own context and request. The host advances the shared processing group; each instance keeps its own state.</p></div>
      <div class="fsm-blueprint"><span class="fsm-blueprint-label">Shared definition</span><strong>Closed ⇄ Open</strong><small>One transition contract · three independent handles</small></div>
    </div>
    <div class="fsm-instance-grid">
      <article class="fsm-instance" data-instance data-instance-id="gate" aria-label="North gate instance">
        <div class="fsm-instance-top"><span>INSTANCE 01</span><strong>North Gate</strong></div>
        <div class="fsm-instance-state"><span>Current state</span><strong data-instance-state>Closed</strong></div>
        <div class="fsm-instance-state"><span>Context request</span><strong data-instance-request>Closed</strong></div>
        <div class="fsm-instance-state"><span>Instance ticks</span><strong data-instance-ticks>0</strong></div>
        <div class="fsm-instance-actions"><button type="button" data-request-open>Request open</button><button type="button" data-request-close>Request close</button></div>
      </article>
      <article class="fsm-instance" data-instance data-instance-id="lab" aria-label="Research lab instance">
        <div class="fsm-instance-top"><span>INSTANCE 02</span><strong>Research Lab</strong></div>
        <div class="fsm-instance-state"><span>Current state</span><strong data-instance-state>Closed</strong></div>
        <div class="fsm-instance-state"><span>Context request</span><strong data-instance-request>Closed</strong></div>
        <div class="fsm-instance-state"><span>Instance ticks</span><strong data-instance-ticks>0</strong></div>
        <div class="fsm-instance-actions"><button type="button" data-request-open>Request open</button><button type="button" data-request-close>Request close</button></div>
      </article>
      <article class="fsm-instance" data-instance data-instance-id="hangar" aria-label="Hangar bay instance">
        <div class="fsm-instance-top"><span>INSTANCE 03</span><strong>Hangar Bay</strong></div>
        <div class="fsm-instance-state"><span>Current state</span><strong data-instance-state>Closed</strong></div>
        <div class="fsm-instance-state"><span>Context request</span><strong data-instance-request>Closed</strong></div>
        <div class="fsm-instance-state"><span>Instance ticks</span><strong data-instance-ticks>0</strong></div>
        <div class="fsm-instance-actions"><button type="button" data-request-open>Request open</button><button type="button" data-request-close>Request close</button></div>
      </article>
    </div>
    <div class="fsm-group-controls">
      <div><span>Shared host processing group</span><strong>Group ticks: <b data-group-tick>0</b></strong></div>
      <div class="fsm-controls"><button class="primary" type="button" data-instance-step>Advance host tick for all instances</button><button type="button" data-instance-reset>Reset all instances</button></div>
    </div>
    <div class="fsm-log" data-instance-log role="status" aria-live="polite">All three instances are Closed. Change any context request, then let the host advance the group.</div>
  </section>
  <p class="fsm-note">This is a browser-side conceptual teaching model, not the .NET runtime executing in the page and not a benchmark. It illustrates one shared definition with separate instance/context state. A request changes only that instance's context; a host tick processes the group. As in the LightSwitch model, entry into a newly selected state is deferred until the next tick. For the actual .NET contract, inspect <a href="https://github.com/TrentBest/FSM_API/blob/664e85d3b1f46c9a3763887757dd1825efe8d5f6/FSM_API/FSM_API.Create.cs#L134">CreateInstance</a> and the <a href="https://github.com/TrentBest/FSM_API/blob/664e85d3b1f46c9a3763887757dd1825efe8d5f6/Tests/FSM_API_Engine_Tests.cs#L153">shared-definition isolation regression test</a>, which verifies that two handles reference one definition while retaining distinct contexts and independently changing current states.</p>

  <div class="fsm-section-kicker">03 / Put the numbers on the table</div>
  <div class="fsm-bench">
    <table aria-label="Historical FSM_API benchmark results">
      <thead><tr><th>Workload</th><th>Mean / operation</th><th>Allocated</th></tr></thead>
      <tbody>
        <tr><td>1 processing group</td><td><strong>305.1 ns</strong></td><td>360 B</td></tr>
        <tr><td>10 processing groups</td><td><strong>3,115.7 ns</strong></td><td>3,600 B</td></tr>
        <tr><td>50 processing groups</td><td><strong>15,736.6 ns</strong></td><td>18,000 B</td></tr>
      </tbody>
    </table>
    <div class="fsm-bench-foot">BenchmarkDotNet · September 2026 · published FSM_API 1.0.13 · .NET 10 · string-backed Update(group) workload · historical baseline, not a 2.0 measurement.</div>
  </div>
  <p class="fsm-evidence-note">The experiment measures real <code>Update(group)</code> calls through the published 1.0.13 interaction API and varies the number of explicitly updated groups. The observed growth is approximately linear for this workload and range. It is not a universal complexity guarantee or a prediction for every application. <a href="Documentation/Benchmarking.md">Read the benchmark method and interpretation</a> · <a href="https://github.com/TrentBest/FSM_API_Benchmark/blob/9a03649d94fce159970a3b3bb6a2dd5ee4e71161/FSM_Benchmark/FSM_StringGroupIterationBenchmark.cs">Inspect the measured workload</a> · <a href="https://github.com/TrentBest/FSM_API_Benchmark/blob/e74813d2eb891d3e0b70e931f486c516cbe01308/Data/BenchmarkDotNet_FSM_StringGroupIterationBenchmark_20260923_211222.diagsession">Open the profiler session</a>.</p>

  <div class="fsm-truth" aria-label="How to read the evidence">
    <article><h3>Correctness evidence</h3><p>Automated tests check defined behavior and edge cases. The linked run is tied to the exact commit named beside it; it is a recorded CI snapshot, not proof that every later development commit has been fully validated. The build succeeded with 261 warnings and 0 errors, so the project is not presented as warning-free.</p></article>
    <article><h3>Performance evidence</h3><p>Benchmarks measure a specific workload on a specific runtime and environment. The published 1.0.13 figures are useful baseline data; they do not establish 2.0 speedups.</p></article>
  </div>

  <nav class="fsm-paths" aria-label="Explore FSM_API">
    <a class="fsm-path" href="Documentation/User%20Guide/00_Introduction.md"><strong>04 · Understand</strong><span>What finite state machines are, and when they are useful.</span></a>
    <a class="fsm-path" href="Documentation/User%20Guide/03_Getting_Started_CSharp.md"><strong>05 · Build</strong><span>Create behavior in ordinary C# — no game engine required.</span></a>
    <a class="fsm-path" href="Documentation/User%20Guide/01_Core_Concepts.md"><strong>06 · Explore the engine</strong><span>Definitions, instances, contexts, transitions, and lifecycle.</span></a>
    <a class="fsm-path" href="Documentation/Visuals/README.md"><strong>07 · Watch the model</strong><span>GUI.SVG diagrams make ownership, lifecycle, representations, and transition timing visible.</span></a>
    <a class="fsm-path" href="Documentation/Performance/BenchmarkingContract.md"><strong>08 · Measure rigorously</strong><span>Stable benchmark identities, provenance, history, and regression policy.</span></a>
    <a class="fsm-path" href="Documentation/API_TRACEABILITY_2.0.0.md"><strong>09 · Inspect the contract</strong><span>What the concise API exposes, what each runtime implements, and where parity remains open.</span></a>
    <a class="fsm-path" href="Documentation/FSM_API_2.0.0_READINESS.md"><strong>10 · Track readiness</strong><span>Release gates and the evidence still required before 2.0 can ship.</span></a>
    <a class="fsm-path" href="https://github.com/TrentBest/FSM_API/issues"><strong>11 · Participate</strong><span>Ask questions, report problems, propose improvements, and help shape the library.</span></a>
  </nav>
</div>

<script defer src="Documentation/Experience/fsm-api-experience.js"></script>

## The idea behind the machine

An FSM is not the object it controls. Your application owns its data and decides when the machine gets to run. FSM_API supplies the reusable behavior model: a definition of states and transitions, plus independent instances bound to application-owned contexts.

That separation is the point. A door, a document, a network connection, a simulation entity, and a background process can all have different data while sharing a clear model for how behavior changes.

## The implementation boundary

The 2.0 API is under development on `development`; it is **not the published NuGet API**. The published package remains version **1.0.13**. The concise facade exposes Create, Interact, Transfer, and Error, but the string-backed and integer-backed runtimes are independent registries and do not have complete feature or diagnostic parity. Definition transfer is explicit; it does not move live instances.

See the [public API contract](Documentation/FSM_API_2.0.0_PUBLIC_API_CONTRACT.md) and [source-backed API traceability map](Documentation/API_TRACEABILITY_2.0.0.md). The docs distinguish implemented behavior from remaining verification and release gates.

## The Workshop connection

FSM_API is deliberately a small, framework-independent behavior layer. It is not a monolithic application framework, and the projects around it are not required dependencies. They demonstrate why a reusable behavior substrate matters.

<section class="fsm-ecosystem" aria-label="Related Singularity Workshop projects">
  <p class="fsm-ecosystem-intro">Pick the problem that interests you. Each project has its own scope, source, and place to participate. These are neighboring applications and experiments—not dependencies required to use FSM_API.</p>
  <div class="fsm-ecosystem-grid">
    <article class="fsm-ecosystem-card"><strong>FSM_COS · Composition</strong><span>Assembles capabilities around FSM and context primitives. Explore how a behavior foundation fits into a larger compute architecture.</span><div class="fsm-ecosystem-actions"><a href="https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS">Explore source ↗</a><a href="https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/issues">Contribute ↗</a></div></article>
    <article class="fsm-ecosystem-card"><strong>SingularityBot · Strategy AI</strong><span>A StarCraft II strategy system exploring stateful match, player, and unit behavior. Its foundation is in progress; it is not presented as ladder-ready.</span><div class="fsm-ecosystem-actions"><a href="https://github.com/TrentBest/TheSingularityWorkshop.SingularityBot">Explore source ↗</a><a href="https://github.com/TrentBest/TheSingularityWorkshop.SingularityBot/issues">Contribute ↗</a></div></article>
    <article class="fsm-ecosystem-card"><strong>Renderer · Observation</strong><span>An independent rendering stack exploring Event Horizons and observer-relative computational detail.</span><div class="fsm-ecosystem-actions"><a href="https://github.com/TrentBest/TheSingularityWorkshop.Renderer">Explore source ↗</a><a href="https://github.com/TrentBest/TheSingularityWorkshop.Renderer/issues">Contribute ↗</a></div></article>
    <article class="fsm-ecosystem-card"><strong>WebPage · Experience</strong><span>The Workshop's public-facing web surface and experimental proving ground—where technology should become something visitors can experience.</span><div class="fsm-ecosystem-actions"><a href="https://github.com/TrentBest/WebPage">Explore source ↗</a><a href="https://github.com/TrentBest/WebPage/issues">Contribute ↗</a></div></article>
  </div>
</section>

## An application beyond the library

FSM_API is useful on its own. It can also serve as a behavior foundation inside larger systems. CiAi is one neighboring Workshop experiment: evidence-aware AI-assisted development with explicit policy and human authorization boundaries. It is not an FSM_API dependency.

  <section class="fsm-ciai-bridge" data-ciai-cta aria-labelledby="fsm-ciai-title">
    <div class="fsm-section-kicker">A WORKING APPLICATION OF THE BIGGER IDEA</div>
    <div class="fsm-ciai-layout">
      <div>
        <p class="fsm-ciai-kicker">The next door · The Workshop's first paid-product direction</p>
        <h2 id="fsm-ciai-title">What if your development pipeline could think — without being allowed to improvise authority?</h2>
        <p>CiAi explores evidence-aware AI-assisted development. CI remains the source of truth; observations are tied to exact commits and workflow attempts; policy gates consequential actions; people retain authorization. The model can help do the work without granting itself permission to publish or release.</p>
        <p class="fsm-ciai-bridge-note">FSM_API is a general-purpose behavior foundation. This is an invitation to explore a neighboring Workshop application, not a claim that CiAi is a required FSM_API dependency.</p>
        <div class="fsm-ciai-actions">
          <a class="fsm-cta" href="https://trentbest.github.io/TheSingularityWorkshop.CiAi/">Explore the CiAi experience <span aria-hidden="true">↗</span></a>
          <a class="fsm-secondary-link" href="https://github.com/TrentBest/TheSingularityWorkshop.CiAi">Inspect CiAi source</a>
          <a class="fsm-secondary-link" href="https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues">Find a way to contribute</a>
        </div>
      </div>
      <div class="fsm-ciai-signal" aria-hidden="true">
        <span class="signal-node">OBSERVE</span><i></i><span class="signal-node">VERIFY</span><i></i><span class="signal-node">AUTHORIZE</span>
        <small>Evidence → policy → human decision</small>
      </div>
    </div>
  </section>

## The next experiment

Start with the [C# getting-started guide](Documentation/User%20Guide/03_Getting_Started_CSharp.md), inspect the [generated API reference](https://trentbest.github.io/FSM_API/TheSingularityWorkshop.FSM_API.html), then follow the code and tests behind any behavior that matters to your application.

<sub>The interactive model is a teaching aid. Source code, tests, benchmark provenance, and generated API reference remain authoritative.</sub>
