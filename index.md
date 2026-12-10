---
title: FSM_API — Behavior Control Room
---

<link rel="stylesheet" href="Documentation/Experience/fsm-api-pages-lab.css">

<div class="fsm-experience fsm-foundry" data-fsm-foundry>
  <section class="fsm-cinematic" data-fsm-cinematic aria-labelledby="fsm-cinematic-title">
    <div class="fsm-cinematic-stage" aria-hidden="true">
      <div class="fsm-cinematic-orbit orbit-one"></div><div class="fsm-cinematic-orbit orbit-two"></div>
      <div class="fsm-cinematic-core"><span>FSM</span><i></i></div>
      <div class="fsm-cinematic-node node-off">OFF</div><div class="fsm-cinematic-node node-on">ON</div>
      <div class="fsm-cinematic-pulse"></div>
    </div>
    <div class="fsm-cinematic-copy">
      <div class="fsm-kicker">Workshop arrival · Systems wing</div>
      <div class="fsm-cinematic-progress" data-cinematic-progress>01 / 05 · ARRIVAL</div>
      <h1 id="fsm-cinematic-title" data-cinematic-heading>Behavior is a journey through states.</h1>
      <p data-cinematic-caption aria-live="polite">A finite state machine gives a system a defined set of states and the rules that govern how it moves between them.</p>
      <div class="fsm-cinematic-controls">
        <button class="primary" type="button" data-cinematic-next>Continue the story</button>
        <button type="button" data-cinematic-skip>Skip · Enter Control Room</button>
      </div>
      <p class="fsm-cinematic-sound-note">Silent cinematic · captions carry the full story · no autoplay audio</p>
      <div class="fsm-live-badges" aria-label="Live repository validation signals">
        <a href="https://github.com/TrentBest/FSM_API/actions/workflows/dotnet.yml"><img src="https://img.shields.io/github/actions/workflow/status/TrentBest/FSM_API/dotnet.yml?branch=development&amp;label=.NET%20build%20%26%20tests&amp;logo=github" alt=".NET build and test workflow status"></a>
        <a href="https://github.com/TrentBest/FSM_API/actions/workflows/pages.yml"><img src="https://img.shields.io/github/actions/workflow/status/TrentBest/FSM_API/pages.yml?branch=development&amp;label=Pages%20artifact&amp;logo=github" alt="Pages artifact workflow status"></a>
        <a class="fsm-live-policy-note" href="Documentation/BRANCH_RECONCILIATION.md">Sith publication gate · exactly development + master ↗</a>
      </div>
    </div>
  </section>
  <button class="fsm-cinematic-replay" type="button" data-cinematic-replay hidden>Replay the arrival sequence ↺</button>

  <header class="fsm-arrival">
    <div class="fsm-kicker">The Singularity Workshop · Systems Wing</div>
    <div class="fsm-arrival-mark" aria-hidden="true">FSM</div>
    <h1>The Behavior Control Room</h1>
    <p class="fsm-arrival-subtitle">FSM_API · Behavior Control Room</p>
    <p class="fsm-arrival-lede">Behavior is not a black box. Enter a living model, change its conditions, and watch the lifecycle unfold one deliberate host tick at a time.</p>
    <div class="fsm-arrival-meta">
      <span><i aria-hidden="true"></i> Interactive teaching environment</span>
      <span>FSM_API · .NET 10 development line</span>
      <a href="build.json">Inspect this artifact's exact build identity ↗</a>
      <a href="Documentation/Experience/four-realms-atlas.html">Enter the Four Realms atlas ↗</a>
    </div>
  </header>

  <section class="fsm-trust-rail" aria-label="Evidence and release boundaries">
    <article class="fsm-trust-card">
      <span>ARTIFACT IDENTITY</span>
      <strong>Exact source, not a floating claim</strong>
      <a href="build.json">Inspect source SHA and build run ↗</a>
    </article>
    <article class="fsm-trust-card">
      <span>VALIDATION</span>
      <strong>Build evidence lives in Actions</strong>
      <a href="https://github.com/TrentBest/FSM_API/actions/workflows/dotnet.yml">Inspect .NET build and test workflow ↗</a>
    </article>
    <article class="fsm-trust-card">
      <span>PUBLICATION BOUNDARY</span>
      <strong>Pages artifact ≠ NuGet release</strong>
      <small>A validated Pages artifact is not proof of deployment; NuGet publication is a separate release action.</small>
    </article>
  </section>

  <nav class="fsm-station-rail" data-station-nav aria-label="Laboratory stations">
    <button type="button" class="is-selected" data-station-target="lifecycle" aria-pressed="true"><span>01</span> Lifecycle</button>
    <button type="button" data-station-target="override" aria-pressed="false"><span>02</span> Override</button>
    <button type="button" data-station-target="instances" aria-pressed="false"><span>03</span> Shared definition</button>
    <button type="button" data-station-target="transfer" aria-pressed="false"><span>04</span> Definition transfer</button>
    <button type="button" data-station-target="evidence" aria-pressed="false"><span>05</span> Evidence hatch</button>
  </nav>

  <main class="fsm-chamber">
    <section class="fsm-station is-active" data-station="lifecycle" aria-labelledby="fsm-lifecycle-title">
      <header class="fsm-station-heading">
        <div><div class="fsm-kicker">Station 01 · Host-controlled behavior</div><h2 id="fsm-lifecycle-title">The lifecycle instrument</h2><p>Record an input, then pulse the host. The machine changes only when its owner advances processing.</p></div>
        <div class="fsm-station-glyph" aria-hidden="true">↻</div>
      </header>
      <section class="fsm-demo fsm-demo-instrument" data-fsm-demo aria-label="Interactive LightSwitch finite state machine">
        <div class="fsm-instrument-top"><span class="fsm-live">Model ready</span><span class="fsm-status">LightSwitch · two states · one condition</span></div>
        <div class="fsm-machine" aria-label="Off and On states">
          <div class="fsm-state is-active" data-state="Off" aria-current="step"><strong>OFF</strong><small>Quiet · waiting</small></div>
          <div class="fsm-transition"><span class="fsm-arrow" aria-hidden="true">⇄</span><span>condition</span><small>evaluated on tick</small></div>
          <div class="fsm-state" data-state="On" aria-current="false"><strong>ON</strong><small>Illuminating · active</small></div>
        </div>
        <div class="fsm-control-deck">
          <div class="fsm-controls"><button class="primary" type="button" data-flip>Request ON</button><button type="button" data-step>Pulse host tick <span aria-hidden="true">↗</span></button><button type="button" data-reset>Reset instrument</button></div>
          <div class="fsm-readout" aria-live="polite"><div><span>Current state</span><strong data-current>Off</strong></div><div><span>Context request</span><strong data-requested>Off</strong></div><div><span>Host pulses</span><strong data-tick>0</strong></div></div>
        </div>
        <div class="fsm-log" data-log role="status">Ready. Change the context request, then pulse the host.</div>
      </section>
      <p class="fsm-boundary-note">This is a browser-side teaching model, not the .NET runtime executing in your browser and not a benchmark. It demonstrates host-controlled processing and deferred entry into a newly selected state.</p>
    </section>

    <section class="fsm-station" data-station="override" aria-labelledby="fsm-override-title" hidden>
      <header class="fsm-station-heading"><div><div class="fsm-kicker">Station 02 · Direct instance control</div><h2 id="fsm-override-title">The override lever</h2><p>Compare ordinary condition evaluation with an explicit forced transition. The command bypasses transition conditions.</p></div><div class="fsm-station-glyph" aria-hidden="true">⇥</div></header>
      <section class="fsm-demo" data-fsm-force-demo aria-label="Forced transition demonstration">
        <div class="fsm-instrument-top"><span class="fsm-live">Direct control</span><span class="fsm-status">FSMHandle.TransitionTo</span></div>
        <div class="fsm-machine"><div class="fsm-state is-active" data-force-state="Idle" aria-current="step"><strong>IDLE</strong><small>Normal operation</small></div><div class="fsm-transition"><span class="fsm-arrow" aria-hidden="true">⇢</span><span>direct command</span><small>conditions bypassed</small></div><div class="fsm-state" data-force-state="Emergency" aria-current="false"><strong>EMERGENCY</strong><small>Immediate override</small></div></div>
        <div class="fsm-controls"><button class="primary" type="button" data-force-emergency>Force Emergency</button><button type="button" data-force-idle>Return to Idle</button></div>
        <div class="fsm-readout"><div><span>Current state</span><strong data-force-current>Idle</strong></div><div><span>Transition rule</span><strong>Bypassed</strong></div><div><span>Target entry</span><strong>Immediate</strong></div></div>
        <div class="fsm-log" data-force-log role="status" aria-live="polite">Ready. A direct TransitionTo call enters its target immediately.</div>
      </section>
      <p class="fsm-boundary-note">The browser model illustrates the documented contract; it is not the .NET runtime executing here. The actual implementation and regression tests are linked in the Evidence Hatch.</p>
    </section>

    <section class="fsm-station" data-station="instances" aria-labelledby="fsm-instances-title" hidden>
      <header class="fsm-station-heading"><div><div class="fsm-kicker">Station 03 · Definition and instance separation</div><h2 id="fsm-instances-title">One blueprint. Independent lives.</h2><p>One definition describes the behavior. Each instance retains its own context and current state.</p></div><div class="fsm-station-glyph" aria-hidden="true">⌘</div></header>
      <section class="fsm-instances" data-fsm-instances aria-label="Shared definition with independent instances">
        <div class="fsm-blueprint"><span class="fsm-blueprint-label">Shared definition</span><strong>Closed ⇄ Open</strong><small>One transition contract · three independent handles</small></div>
        <div class="fsm-instance-grid">
          <article class="fsm-instance" data-instance data-instance-id="gate"><div class="fsm-instance-top"><span>INSTANCE 01</span><strong>North Gate</strong></div><div class="fsm-instance-state"><span>Current state</span><strong data-instance-state>Closed</strong></div><div class="fsm-instance-state"><span>Context request</span><strong data-instance-request>Closed</strong></div><div class="fsm-instance-state"><span>Instance ticks</span><strong data-instance-ticks>0</strong></div><div class="fsm-instance-actions"><button type="button" data-request-open>Request open</button><button type="button" data-request-close>Request close</button></div></article>
          <article class="fsm-instance" data-instance data-instance-id="lab"><div class="fsm-instance-top"><span>INSTANCE 02</span><strong>Research Lab</strong></div><div class="fsm-instance-state"><span>Current state</span><strong data-instance-state>Closed</strong></div><div class="fsm-instance-state"><span>Context request</span><strong data-instance-request>Closed</strong></div><div class="fsm-instance-state"><span>Instance ticks</span><strong data-instance-ticks>0</strong></div><div class="fsm-instance-actions"><button type="button" data-request-open>Request open</button><button type="button" data-request-close>Request close</button></div></article>
          <article class="fsm-instance" data-instance data-instance-id="hangar"><div class="fsm-instance-top"><span>INSTANCE 03</span><strong>Hangar Bay</strong></div><div class="fsm-instance-state"><span>Current state</span><strong data-instance-state>Closed</strong></div><div class="fsm-instance-state"><span>Context request</span><strong data-instance-request>Closed</strong></div><div class="fsm-instance-state"><span>Instance ticks</span><strong data-instance-ticks>0</strong></div><div class="fsm-instance-actions"><button type="button" data-request-open>Request open</button><button type="button" data-request-close>Request close</button></div></article>
        </div>
        <div class="fsm-group-controls"><div><span>Shared host processing group</span><strong>Group ticks: <b data-group-tick>0</b></strong></div><div class="fsm-controls"><button class="primary" type="button" data-instance-step>Pulse all instances</button><button type="button" data-instance-reset>Reset group</button></div></div>
        <div class="fsm-log" data-instance-log role="status" aria-live="polite">All instances are Closed. Change any context request, then pulse the shared host.</div>
      </section>
      <p class="fsm-boundary-note">A browser-side conceptual model, not live .NET execution and not benchmark evidence. A context request affects only its instance; the shared host pulse processes each independent handle.</p>
    </section>

    <section class="fsm-station" data-station="transfer" aria-labelledby="fsm-transfer-title" hidden>
      <header class="fsm-station-heading"><div><div class="fsm-kicker">Station 04 · Explicit definition transfer</div><h2 id="fsm-transfer-title">Move the behavior. Keep the living instance.</h2><p>A live handle can move to another definition only when the caller names the destination and maps its current state.</p></div><div class="fsm-station-glyph" aria-hidden="true">⇢</div></header>
      <section class="fsm-demo" data-fsm-transfer aria-label="Explicit integer definition transfer teaching model">
        <div class="fsm-transfer-flow">
          <article class="fsm-transfer-node"><span>SOURCE DEFINITION</span><strong data-transfer-source>Seedling FSM · #12</strong><small>State <b data-transfer-source-state>10 · Resting</b></small><small>Processing group <b data-transfer-source-group>3 · Organism</b></small></article>
          <div class="fsm-transfer-bridge"><span>EXPLICIT MAP</span><strong data-transfer-map-label>10 → 100</strong><small>caller supplied</small></div>
          <article class="fsm-transfer-node"><span>DESTINATION DEFINITION</span><strong data-transfer-target>Mature Plant FSM · #24</strong><small>State <b data-transfer-target-state>100 · Growing</b></small><small>Processing group <b data-transfer-target-group>7 · Growth</b></small></article>
        </div>
        <div class="fsm-transfer-identity">
          <div><span>HANDLE IDENTITY</span><strong data-transfer-handle>H-17 · unchanged</strong></div>
          <div><span>CALLER CONTEXT</span><strong data-transfer-context>Seedling #17 · unchanged</strong></div>
          <div><span>DESTINATION CADENCE</span><strong data-transfer-phase>Phase 1 / 2 · retained</strong></div>
        </div>
        <div class="fsm-controls fsm-transfer-controls">
          <button type="button" data-transfer-map>Confirm mapping 10 → 100</button>
          <button type="button" class="primary" data-transfer-request disabled>Queue transfer</button>
          <button type="button" data-transfer-commit disabled>Commit tick boundary</button>
          <button type="button" data-transfer-reset>Reset model</button>
        </div>
        <div class="fsm-log" data-transfer-log role="status" aria-live="polite">Confirm the explicit state mapping, queue the request, then commit it at the host's structural-mutation boundary.</div>
      </section>
      <p class="fsm-boundary-note">Browser-side teaching model only. The implementation preserves the handle, context, and entry bookkeeping; it does not replay Exit or Enter. The destination definition's processing group, rate, and existing cadence phase govern later updates. This is definition transfer—not per-handle scheduling reassignment.</p>
    </section>

    <section class="fsm-station fsm-evidence-station" data-station="evidence" aria-labelledby="fsm-evidence-title" hidden>
      <header class="fsm-station-heading"><div><div class="fsm-kicker">Station 05 · Source-backed verification</div><h2 id="fsm-evidence-title">The Evidence Hatch</h2><p>Leave the teaching model and inspect the implementation, regression coverage, build provenance, and historical measurements.</p></div><div class="fsm-station-glyph" aria-hidden="true">⌕</div></header>
      <div class="fsm-evidence-grid">
        <a class="fsm-evidence-card" href="https://github.com/TrentBest/FSM_API/blob/development/FSM_API/FSMHandle.cs"><span>IMPLEMENTATION</span><strong>FSMHandle.Update</strong><small>Host-driven lifecycle processing</small></a>
        <a class="fsm-evidence-card" href="https://github.com/TrentBest/FSM_API/blob/development/FSM_API/FSMHandle.cs"><span>IMPLEMENTATION</span><strong>FSMHandle.TransitionTo</strong><small>Direct forced-transition path</small></a>
        <a class="fsm-evidence-card" href="https://github.com/TrentBest/FSM_API/blob/development/Tests/FSM_API_Lifecycle_Tests.cs"><span>REGRESSION TESTS</span><strong>Lifecycle ordering</strong><small>Entry, update, exit, and forced transition behavior</small></a>
        <a class="fsm-evidence-card" href="https://github.com/TrentBest/FSM_API/blob/development/Tests/FSM_API_Engine_Tests.cs#L153"><span>REGRESSION TESTS</span><strong>Instance isolation</strong><small>Shared definition, independent state and context</small></a>
        <a class="fsm-evidence-card" href="https://github.com/TrentBest/FSM_API/blob/development/FSM_API/IntegerBacked/FSMRuntime.cs"><span>IMPLEMENTATION</span><strong>Integer definition transfer</strong><small>Explicit destination and state mapping · FIFO commit</small></a>
        <a class="fsm-evidence-card" href="https://github.com/TrentBest/FSM_API/blob/development/Tests/IntegerBacked/FSMRuntime_InstanceTransfer_Tests.cs"><span>REGRESSION TESTS</span><strong>Transfer contract</strong><small>Identity, mapping, cadence phase, and mutation ordering</small></a>
        <a class="fsm-evidence-card" href="https://github.com/TrentBest/FSM_API/actions/workflows/dotnet.yml"><span>CONTINUOUS INTEGRATION</span><strong>.NET 10 build and tests</strong><small>Inspect the current development workflow</small></a>
        <a class="fsm-evidence-card" href="build.json"><span>ARTIFACT PROVENANCE</span><strong>This Pages build artifact</strong><small>Exact source SHA, workflow run, and generator identity</small></a>
      </div>
      <div class="fsm-historical">
        <div class="fsm-kicker">Historical measurement · published package 1.0.13</div>
        <h3>Measured workload, not a promise</h3>
        <div class="fsm-bench"><table aria-label="Historical FSM_API benchmark results"><thead><tr><th>Processing groups</th><th>Mean / operation</th><th>Allocated</th></tr></thead><tbody><tr><td>1</td><td>305.1 ns</td><td>360 B</td></tr><tr><td>10</td><td>3,115.7 ns</td><td>3,600 B</td></tr><tr><td>50</td><td>15,736.6 ns</td><td>18,000 B</td></tr></tbody></table><div class="fsm-bench-foot">BenchmarkDotNet · September 2026 · .NET 10 · string-backed Update(group) workload. Historical 1.0.13 baseline only; not a 2.0 measurement.</div></div>
        <p>Read the <a href="Documentation/Benchmarking.md">benchmark method and interpretation</a>, the <a href="Documentation/API_TRACEABILITY_2.0.0.md">source-backed API traceability map</a>, and the <a href="Documentation/FSM_API_2.0.0_READINESS.md">2.0 readiness gates</a>.</p>
      </div>
    </section>
  </main>

  <footer class="fsm-departure">
    <div><div class="fsm-kicker">Paired flagship · Behavior made visible</div><h2>Give behavior a form. Give that form an instrument.</h2><p><strong>FSM_API is the behavior engine.</strong> It owns state-machine primitives, lifecycle semantics, and runtime evidence. <strong>GUI is the semantic instrument</strong> through which behavior becomes visible and operable—without taking ownership of FSM runtime semantics or domain truth.</p><p>Continue into the <a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI">GUI Semantic Observatory ↗</a> to explore the presentation layer, or return to the <a href="https://github.com/TrentBest/StoryBuilder">StoryBuilder Workshop map ↗</a>.</p></div>
    <nav aria-label="Workshop destinations"><a href="https://github.com/TrentBest/TheSingularityWorkshop.GUI">GUI · Semantic Observatory ↗</a><a href="https://github.com/TrentBest/FSM_API_Benchmark">Performance Laboratory ↗</a><a href="https://github.com/TrentBest/FSM_API">FSM_API source ↗</a></nav>
  </footer>
</div>

<script defer src="Documentation/Experience/fsm-api-experience.js"></script>
