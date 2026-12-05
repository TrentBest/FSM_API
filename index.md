# FSM_API — The Behavior Control Room

<style>
:root{--fsm-void:#070b16;--fsm-panel:#101a2b;--fsm-line:#263d5b;--fsm-cyan:#76e5f2;--fsm-violet:#b7a0ff;--fsm-gold:#f4d18a;--fsm-muted:#a9b8ca;--fsm-white:#f3f7ff}
body{background:radial-gradient(ellipse at 78% 4%,#25365b 0,transparent 38%),radial-gradient(ellipse at 12% 35%,#172d43 0,transparent 42%),var(--fsm-void)!important;color:var(--fsm-white)!important}
#main,.container,.article{background:transparent!important}
#main .container{max-width:1440px}
.fsm-stage{position:relative;isolation:isolate;overflow:hidden;margin:1.2rem 0 2rem;padding:clamp(1.4rem,4vw,4rem);border:1px solid #42607b;border-radius:24px;background:linear-gradient(125deg,rgba(9,17,31,.97),rgba(16,29,49,.94) 55%,rgba(25,22,54,.92));box-shadow:0 24px 90px #0008,inset 0 1px #ffffff16}
.fsm-stage:before{content:"";position:absolute;inset:0;z-index:-1;opacity:.22;background-image:linear-gradient(#79d9ed22 1px,transparent 1px),linear-gradient(90deg,#79d9ed22 1px,transparent 1px);background-size:42px 42px;mask-image:linear-gradient(110deg,black,transparent 85%)}
.fsm-eyebrow{font:700 .72rem/1.4 ui-monospace,monospace;letter-spacing:.24em;text-transform:uppercase;color:var(--fsm-cyan)}
.fsm-title{max-width:900px;margin:.8rem 0 1rem;font-size:clamp(2.8rem,7vw,6.4rem);line-height:.94;letter-spacing:-.055em;font-weight:850;color:#f5f8ff}
.fsm-title span{background:linear-gradient(90deg,#8feaf2,#b9a5ff 62%,#f4d18a);background-clip:text;-webkit-background-clip:text;color:transparent}
.fsm-lede{max-width:760px;font-size:clamp(1.05rem,1.7vw,1.35rem);line-height:1.65;color:#c4d1e2}
.fsm-actions{display:flex;flex-wrap:wrap;gap:.75rem;margin:1.8rem 0}
.fsm-action{display:inline-flex;align-items:center;gap:.55rem;padding:.85rem 1.15rem;border:1px solid #6c9bb4;border-radius:7px;background:#b1f3f014;color:#e9fbff!important;text-decoration:none!important;font-weight:750;letter-spacing:.02em}
.fsm-action.primary{background:linear-gradient(100deg,#7fe6ed,#b8a3ff);border-color:transparent;color:#091323!important}
.fsm-action:hover{transform:translateY(-2px);box-shadow:0 8px 28px #72dce833}
.fsm-meta{display:flex;flex-wrap:wrap;gap:.6rem 1.4rem;margin-top:1.7rem;color:#a9bfd0;font:600 .75rem/1.5 ui-monospace,monospace;letter-spacing:.08em;text-transform:uppercase}
.fsm-meta b{color:#dffbff}
.fsm-live{display:flex;flex-wrap:wrap;align-items:center;gap:.55rem .8rem;margin:1.15rem 0 0;padding:.8rem 1rem;border:1px solid #34516b;border-radius:10px;background:#091321cc}
.fsm-live-label{font:700 .68rem ui-monospace,monospace;letter-spacing:.14em;text-transform:uppercase;color:#a9bfd0}
.fsm-live a{display:inline-flex;align-items:center}
.fsm-live img{height:20px;max-width:100%}
.fsm-connections{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:.8rem;margin:1rem 0}
.fsm-connection{display:block;padding:1rem;border:1px solid #334c68;border-radius:10px;background:#0d1828;color:#e4f6ff!important;text-decoration:none!important}
.fsm-connection strong{display:block;color:#eff8ff}
.fsm-connection small{display:block;margin-top:.35rem;color:#9fb4c9;line-height:1.45}
@media(max-width:850px){.fsm-connections{grid-template-columns:1fr 1fr}}
@media(max-width:560px){.fsm-connections{grid-template-columns:1fr}}
.fsm-visual{margin:2.2rem 0 0;padding:1rem;border:1px solid #34516b;border-radius:16px;background:linear-gradient(140deg,#08111fdd,#101b30dd)}
.fsm-visual svg{display:block;width:100%;height:auto;max-height:390px}
.fsm-grid{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:1rem;margin:1.4rem 0 2.5rem}
.fsm-card{padding:1.2rem 1.25rem;border:1px solid #2b425c;border-radius:13px;background:linear-gradient(145deg,#111d2e,#0b1422);min-height:170px}
.fsm-card .num{font:700 .7rem ui-monospace,monospace;letter-spacing:.15em;color:var(--fsm-cyan)}
.fsm-card h3{margin:.65rem 0 .4rem;color:#f1f6ff;font-size:1.2rem}
.fsm-card p{margin:0;color:#aebfd2;line-height:1.55}
.fsm-section{margin:2.8rem 0}
.fsm-section h2{font-size:clamp(1.7rem,3vw,2.5rem);letter-spacing:-.035em;color:#f3f7ff}
.fsm-section>p{max-width:850px;color:#b9c8d9;line-height:1.7}
.fsm-rail{display:grid;grid-template-columns:1fr 1fr;gap:1rem}
.fsm-runtime{padding:1.2rem;border:1px solid #3b536e;border-radius:12px;background:#101b2b}
.fsm-runtime h3{margin:.2rem 0 .5rem;color:#eaf4ff}
.fsm-runtime p{color:#adbed1;margin:0;line-height:1.55}
.fsm-runtime .tag{font:700 .68rem ui-monospace,monospace;letter-spacing:.12em;color:var(--fsm-gold)}
.fsm-evidence{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:.8rem;margin:1rem 0}
.fsm-evidence a{display:block;padding:1rem;border:1px solid #334c68;border-radius:10px;background:#0d1828;color:#e4f6ff!important;text-decoration:none!important}
.fsm-evidence strong{display:block;font-size:1.05rem}
.fsm-evidence small{display:block;margin-top:.35rem;color:#9fb4c9}
.fsm-details{margin:.7rem 0;border:1px solid #334b66;border-radius:10px;background:#0d1726}
.fsm-details summary{cursor:pointer;padding:1rem;color:#eaf5ff;font-weight:750}
.fsm-details p{padding:0 1rem 1rem;color:#adbed1}
.fsm-foot{margin:3rem 0 1rem;padding:1.2rem 0;border-top:1px solid #2c4058;color:#8fa5bb;font:600 .72rem/1.7 ui-monospace,monospace;letter-spacing:.08em;text-transform:uppercase}
.fsm-pulse{stroke-dasharray:9 12;animation:fsm-flow 16s linear infinite}
@keyframes fsm-flow{to{stroke-dashoffset:-420}}
@media(max-width:850px){.fsm-grid,.fsm-evidence{grid-template-columns:1fr 1fr}.fsm-rail{grid-template-columns:1fr}}
@media(max-width:560px){.fsm-grid,.fsm-evidence{grid-template-columns:1fr}.fsm-stage{padding:1.2rem}.fsm-title{font-size:2.8rem}.fsm-visual{padding:.3rem}}
@media(prefers-reduced-motion:reduce){.fsm-pulse{animation:none}.fsm-action{transition:none}}
</style>

<div class="fsm-stage">
  <div class="fsm-eyebrow">The Singularity Workshop · Foundational Runtime · Host Neutral</div>
  <h1 class="fsm-title">Behavior is<br><span>infrastructure.</span></h1>
  <p class="fsm-lede">FSM_API turns behavior into something you can define, inspect, test, and run. State machines are not decorations inside an application: they are explicit models of how the application changes.</p>
  <div class="fsm-actions">
    <a class="fsm-action primary" href="Documentation/User%20Guide/00_Introduction.md">Enter the field guide ↗</a>
    <a class="fsm-action" href="https://www.nuget.org/packages/TheSingularityWorkshop.FSM_API">Get the published package ↗</a>
    <a class="fsm-action" href="https://github.com/TrentBest/FSM_API">Inspect the source ↗</a>
  </div>
  <div class="fsm-meta"><span><b>01</b> Define</span><span><b>02</b> Instantiate</span><span><b>03</b> Advance</span><span><b>04</b> Observe</span><span>Published line · 1.0.13</span><span>Next API line · 2.0 in development</span></div>
  <div class="fsm-live" aria-label="Live repository evidence">
    <span class="fsm-live-label">Live evidence · development</span>
    <a href="https://github.com/TrentBest/FSM_API/actions/workflows/dotnet.yml"><img src="https://github.com/TrentBest/FSM_API/actions/workflows/dotnet.yml/badge.svg?branch=development" alt="FSM_API development build status"></a>
    <a href="https://github.com/TrentBest/FSM_API/actions/workflows/pages.yml"><img src="https://github.com/TrentBest/FSM_API/actions/workflows/pages.yml/badge.svg?branch=development" alt="FSM_API Pages build status"></a>
    <a href="https://github.com/TrentBest/FSM_API/actions">Inspect workflow evidence ↗</a>
  </div>
  <div class="fsm-visual">
    <div class="fsm-eyebrow">A system made observable</div>
    <svg viewBox="0 0 1100 340" role="img" aria-labelledby="fsm-diagram-title fsm-diagram-desc">
      <title id="fsm-diagram-title">FSM_API behavioral lifecycle</title>
      <desc id="fsm-diagram-desc">A definition creates an instance bound to an application-owned context. The host advances a tick, the machine evaluates transitions, and diagnostics make behavior observable.</desc>
      <defs>
        <linearGradient id="fsm-stroke" x1="0" x2="1"><stop stop-color="#79e7ef"/><stop offset=".55" stop-color="#b9a5ff"/><stop offset="1" stop-color="#f4d18a"/></linearGradient>
        <filter id="fsm-glow"><feGaussianBlur stdDeviation="5" result="b"/><feMerge><feMergeNode in="b"/><feMergeNode in="SourceGraphic"/></feMerge></filter>
      </defs>
      <g fill="none" stroke="#35516e" stroke-width="2">
        <path d="M165 152H255 M345 152H435 M525 152H615 M705 152H795 M885 152H975"/>
        <path d="M840 205V270H300V205" stroke="#53638c" stroke-dasharray="5 8"/>
      </g>
      <path class="fsm-pulse" d="M165 152H975 M840 205V270H300V205" fill="none" stroke="url(#fsm-stroke)" stroke-width="3" filter="url(#fsm-glow)"/>
      <g font-family="ui-monospace,monospace" text-anchor="middle">
        <g transform="translate(105 152)"><rect x="-60" y="-48" width="120" height="96" rx="13" fill="#13263a" stroke="#75dce9"/><text y="-5" fill="#8cecf1" font-size="12">BLUEPRINT</text><text y="17" fill="#eaf5ff" font-size="11">States · Rules</text></g>
        <g transform="translate(285 152)"><rect x="-60" y="-48" width="120" height="96" rx="13" fill="#19223b" stroke="#9f9ce8"/><text y="-5" fill="#c2b6ff" font-size="12">INSTANCE</text><text y="17" fill="#eaf5ff" font-size="11">Live handle</text></g>
        <g transform="translate(465 152)"><rect x="-60" y="-48" width="120" height="96" rx="13" fill="#13263a" stroke="#75dce9"/><text y="-5" fill="#8cecf1" font-size="12">CONTEXT</text><text y="17" fill="#eaf5ff" font-size="11">Your object</text></g>
        <g transform="translate(645 152)"><rect x="-60" y="-48" width="120" height="96" rx="13" fill="#19223b" stroke="#9f9ce8"/><text y="-5" fill="#c2b6ff" font-size="12">HOST TICK</text><text y="17" fill="#eaf5ff" font-size="11">Your schedule</text></g>
        <g transform="translate(825 152)"><rect x="-60" y="-48" width="120" height="96" rx="13" fill="#13263a" stroke="#75dce9"/><text y="-5" fill="#8cecf1" font-size="12">TRANSITION</text><text y="17" fill="#eaf5ff" font-size="11">Guard · Action</text></g>
        <g transform="translate(1035 152)"><rect x="-60" y="-48" width="120" height="96" rx="13" fill="#2b2434" stroke="#f0cb86"/><text y="-5" fill="#f4d18a" font-size="12">DIAGNOSTICS</text><text y="17" fill="#fff0d2" font-size="11">Evidence</text></g>
        <text x="570" y="305" fill="#a8b8d0" font-size="12" letter-spacing="2">OBSERVE · VERIFY · REFINE · REPEAT</text>
      </g>
    </svg>
  </div>
</div>

<div class="fsm-section">
  <div class="fsm-eyebrow">Not a black box</div>
  <h2>Make the moving parts explicit.</h2>
  <p>Your application owns its data and decides when work advances. FSM_API supplies the behavioral model: definitions, live handles, transitions, lifecycle callbacks, and diagnostics. That boundary is the point.</p>
  <div class="fsm-grid">
    <div class="fsm-card"><div class="num">01 / DEFINE</div><h3>Blueprints</h3><p>Describe states, initial conditions, guards, and actions once. Keep behavioral intent separate from the object being controlled.</p></div>
    <div class="fsm-card"><div class="num">02 / BIND</div><h3>Application context</h3><p>Bind independent instances to your own context objects. FSM_API does not take ownership of your domain data or host loop.</p></div>
    <div class="fsm-card"><div class="num">03 / ADVANCE</div><h3>Deterministic lifecycle</h3><p>Choose the update point. Control tick cadence. Make transitions and lifecycle boundaries deliberate and testable.</p></div>
    <div class="fsm-card"><div class="num">04 / ADAPT</div><h3>Runtime definition</h3><p>Redefine behavior while instances are alive, with identity and lifecycle semantics treated as contracts—not assumptions.</p></div>
    <div class="fsm-card"><div class="num">05 / INSPECT</div><h3>Diagnostics</h3><p>Surface invalid states and execution failures through explicit error and diagnostic pathways.</p></div>
    <div class="fsm-card"><div class="num">06 / PROVE</div><h3>Verification</h3><p>Use tests, reproducible benchmarks, and observable traces to support claims about correctness and performance.</p></div>
  </div>
</div>

<div class="fsm-section">
  <div class="fsm-eyebrow">Two representations · one deliberate boundary</div>
  <h2>String and integer runtimes.</h2>
  <p>The 2.0 development line contains distinct string-backed and integer-backed runtime surfaces. They are not silently interchangeable: registries are independent, and conversion belongs at the explicit transfer boundary. Behavioral parity remains a verification obligation.</p>
  <div class="fsm-rail">
    <div class="fsm-runtime"><div class="tag">RUNTIME A</div><h3>String-backed</h3><p>Readable state identities and the established runtime path. The published 1.x package remains the supported release line.</p></div>
    <div class="fsm-runtime"><div class="tag">RUNTIME B</div><h3>Integer-backed</h3><p>Integer identity and array-oriented execution are part of the 2.0 development work. Performance claims wait for reproducible, equivalent benchmarks.</p></div>
  </div>
</div>

<div class="fsm-section">
  <div class="fsm-eyebrow">Evidence before authority</div>
  <h2>Know what is shipped. Know what is still being built.</h2>
  <div class="fsm-evidence">
    <a href="https://www.nuget.org/packages/TheSingularityWorkshop.FSM_API"><strong>1.0.13 · Published</strong><small>Current supported NuGet package</small></a>
    <a href="https://github.com/TrentBest/FSM_API/tree/development"><strong>2.0 · Development</strong><small>Active source; not released</small></a>
    <a href="https://github.com/TrentBest/FSM_API/actions"><strong>Build evidence ↗</strong><small>Inspect the actual workflow runs</small></a>
  </div>
  <p>Build success is not a release authorization. A generated package artifact is not a published package. The development branch is not a promise that every planned capability is complete.</p>
</div>

<div class="fsm-section">
  <div class="fsm-eyebrow">Choose your depth</div>
  <h2>From first transition to runtime internals.</h2>
  <details class="fsm-details"><summary>I'm new to finite-state machines</summary><p>Start with <a href="Documentation/User%20Guide/00_Introduction.md">the introduction</a>, then explore <a href="Documentation/User%20Guide/01_Core_Concepts.md">core concepts</a> and the <a href="Documentation/User%20Guide/10_Non_Coder_Overview.md">non-coder overview</a>.</p></details>
  <details class="fsm-details"><summary>I'm integrating FSM_API into an application</summary><p>Read the <a href="Documentation/User%20Guide/04_FSM_Builder_Deep_Dive.md">builder deep dive</a>, <a href="Documentation/User%20Guide/07_Error_Handling.md">error handling</a>, and <a href="Documentation/ReadMe.md">package quick start</a>.</p></details>
  <details class="fsm-details"><summary>I need to understand performance and evidence</summary><p>Go to <a href="Documentation/Benchmarking.md">benchmarking</a> and the <a href="Documentation/Performance/BenchmarkingContract.md">benchmarking evidence contract</a>. No speedup is claimed without comparable measurements.</p></details>
  <details class="fsm-details"><summary>I need the complete generated API reference</summary><p>Open the <a href="TheSingularityWorkshop.FSM_API.html">namespace and type reference</a>. This is the exhaustive technical index; the experience above is the map into it.</p></details>
</div>

<div class="fsm-section">
  <div class="fsm-eyebrow">Part of a larger instrument panel</div>
  <h2>One Workshop. Distinct instruments.</h2>
  <p>FSM_API is the behavioral foundation—not the whole application, authoring environment, simulation, or delivery system. The Workshop keeps those responsibilities in their owning repositories and connects them through explicit contracts.</p>
  <div class="fsm-connections">
    <a class="fsm-connection" href="https://github.com/TrentBest/AnyApp"><strong>AnyApp</strong><small>Application composition and host experience</small></a>
    <a class="fsm-connection" href="https://github.com/TrentBest/StoryBuilder"><strong>StoryBuilder</strong><small>Authoring, narrative structure, and continuity</small></a>
    <a class="fsm-connection" href="https://github.com/TrentBest/raWWar"><strong>raWWar</strong><small>A demanding simulation and experience proving ground</small></a>
    <a class="fsm-connection" href="https://github.com/TrentBest/TheSingularityWorkshop.CiAi"><strong>CiAi / ADP</strong><small>Evidence-led development and governed delivery</small></a>
  </div>
  <p>These are ecosystem waypoints, not a claim that every link represents a direct package dependency or a completed runtime integration. Follow each instrument's own evidence for its current state.</p>
</div>

<div class="fsm-foot">FSM_API · A foundational behavior system in The Singularity Workshop<br>Built to be inspected. Built to be tested. Built to become infrastructure.</div>
