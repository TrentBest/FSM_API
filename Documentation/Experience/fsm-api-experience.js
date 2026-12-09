(() => {
  "use strict";
  const root = document.querySelector("[data-fsm-demo]");
  if (!root) return;
  const cards = [...root.querySelectorAll("[data-state]")];
  const current = root.querySelector("[data-current]");
  const requested = root.querySelector("[data-requested]");
  const tick = root.querySelector("[data-tick]");
  const log = root.querySelector("[data-log]");
  const flip = root.querySelector("[data-flip]");
  const step = root.querySelector("[data-step]");
  const reset = root.querySelector("[data-reset]");
  const initial = { state: "Off", requested: "Off", tick: 0, entryPending: true };
  let model = { ...initial };
  function render(message) {
    // Alternate the host-pulse phase so the transition conduit visibly responds to each tick.
    root.setAttribute("data-host-pulse", String(model.tick % 2));
    cards.forEach(card => {
      const active = card.dataset.state === model.state;
      card.classList.toggle("is-active", active);
      card.setAttribute("aria-current", active ? "step" : "false");
    });
    current.textContent = model.state;
    requested.textContent = model.requested;
    tick.textContent = String(model.tick);
    log.textContent = message;
    flip.textContent = model.requested === "Off" ? "Request ON" : "Request OFF";
    flip.setAttribute("aria-label", model.requested === "Off" ? "Request transition to On" : "Request transition to Off");
  }
  flip.addEventListener("click", () => {
    model.requested = model.requested === "Off" ? "On" : "Off";
    render("Input recorded in context. The machine has not advanced; the host still controls the next tick.");
  });
  step.addEventListener("click", () => {
    model.tick += 1;
    const phases = [];
    if (model.entryPending) { phases.push("onEnter(" + model.state + ")"); model.entryPending = false; }
    phases.push("onUpdate(" + model.state + ")");
    phases.push("evaluate Any-State transitions (none configured)");
    phases.push("evaluate current-state transition condition");
    if (model.requested !== model.state) {
      const previous = model.state;
      phases.push("condition matched: " + previous + " → " + model.requested);
      phases.push("onExit(" + previous + ")");
      model.state = model.requested;
      model.entryPending = true;
      phases.push("commit CurrentState = " + model.state);
      phases.push("onEnter(" + model.state + ") waits for the next tick");
    } else phases.push("no condition matched; remain in " + model.state);
    render("Tick " + model.tick + " · " + phases.join(" → "));
  });
  reset.addEventListener("click", () => {
    model = { ...initial };
    render("Reset to the initial state. The initial entry action runs on the next host tick.");
  });
  render("Ready. Request a state change, then advance the host-controlled tick.");


  // A separate teaching model for FSMHandle.TransitionTo(string).
  const forceRoot = document.querySelector("[data-fsm-force-demo]");
  if (forceRoot) {
    const forceCards = [...forceRoot.querySelectorAll("[data-force-state]")];
    const forceCurrent = forceRoot.querySelector("[data-force-current]");
    const forceLog = forceRoot.querySelector("[data-force-log]");
    const forceToEmergency = forceRoot.querySelector("[data-force-emergency]");
    const forceToIdle = forceRoot.querySelector("[data-force-idle]");
    let forceState = "Idle";

    function renderForced(message) {
      forceCards.forEach(card => {
        const active = card.dataset.forceState === forceState;
        card.classList.toggle("is-active", active);
        card.setAttribute("aria-current", active ? "step" : "false");
      });
      forceCurrent.textContent = forceState;
      forceLog.textContent = message;
    }

    function forceTransition(target) {
      const previous = forceState;
      const phases = ["onExit(" + previous + ")", "commit CurrentState = " + target, "onEnter(" + target + ") immediately"];
      forceState = target;
      renderForced("FSMHandle.TransitionTo(\"" + target + "\") · " + phases.join(" → "));
    }

    forceToEmergency.addEventListener("click", () => forceTransition("Emergency"));
    forceToIdle.addEventListener("click", () => forceTransition("Idle"));
    renderForced("Ready. A direct TransitionTo call bypasses transition conditions and enters its target immediately.");
  }

  
  // A separate conceptual model: one definition, independent instances, one host-driven group.
  const groupRoot = document.querySelector("[data-fsm-instances]");
  if (groupRoot) {
    const instanceCards = [...groupRoot.querySelectorAll("[data-instance]")];
    const groupTick = groupRoot.querySelector("[data-group-tick]");
    const groupLog = groupRoot.querySelector("[data-instance-log]");
    const groupStep = groupRoot.querySelector("[data-instance-step]");
    const groupReset = groupRoot.querySelector("[data-instance-reset]");
    const instances = instanceCards.map(card => ({
      card,
      id: card.dataset.instanceId,
      name: card.querySelector(".fsm-instance-top strong").textContent,
      stateNode: card.querySelector("[data-instance-state]"),
      requestNode: card.querySelector("[data-instance-request]"),
      ticksNode: card.querySelector("[data-instance-ticks]"),
      state: "Closed",
      requested: "Closed",
      ticks: 0,
      entryPending: true
    }));
    let sharedTicks = 0;

    function renderGroup(message) {
      for (const instance of instances) {
        instance.stateNode.textContent = instance.state;
        instance.requestNode.textContent = instance.requested;
        instance.ticksNode.textContent = String(instance.ticks);
        instance.card.classList.toggle("is-open", instance.state === "Open");
        instance.card.dataset.currentState = instance.state;
      }
      groupTick.textContent = String(sharedTicks);
      groupLog.textContent = message;
    }

    for (const instance of instances) {
      instance.card.querySelector("[data-request-open]").addEventListener("click", () => {
        instance.requested = "Open";
        renderGroup(instance.name + " context now requests Open. No instance has advanced; the host still owns the tick.");
      });
      instance.card.querySelector("[data-request-close]").addEventListener("click", () => {
        instance.requested = "Closed";
        renderGroup(instance.name + " context now requests Closed. No instance has advanced; the host still owns the tick.");
      });
    }

    groupStep.addEventListener("click", () => {
      sharedTicks += 1;
      const traces = instances.map(instance => {
        instance.ticks += 1;
        const phases = [];
        if (instance.entryPending) {
          phases.push("onEnter(" + instance.state + ")");
          instance.entryPending = false;
        }
        phases.push("onUpdate(" + instance.state + ")");
        phases.push("evaluate Any-State transitions (none configured)");
        phases.push("evaluate current-state transition condition");
        if (instance.requested !== instance.state) {
          const previous = instance.state;
          phases.push("condition matched: " + previous + " → " + instance.requested);
          phases.push("onExit(" + previous + ")");
          instance.state = instance.requested;
          instance.entryPending = true;
          phases.push("commit CurrentState = " + instance.state);
          phases.push("onEnter(" + instance.state + ") waits for next tick");
        } else {
          phases.push("no condition matched");
        }
        return instance.name + ": " + phases.join(" → ");
      });
      renderGroup("Shared host tick " + sharedTicks + " · " + traces.join("  |  "));
    });

    groupReset.addEventListener("click", () => {
      sharedTicks = 0;
      for (const instance of instances) {
        instance.state = "Closed";
        instance.requested = "Closed";
        instance.ticks = 0;
        instance.entryPending = true;
      }
      renderGroup("All instances reset independently. Their initial entry actions run on the next shared host tick.");
    });

    renderGroup("Three independent instances are ready. Change any context request, then advance the shared processing group.");
  }


  // A browser teaching model for explicit integer definition transfer.
  const transferRoot = document.querySelector("[data-fsm-transfer]");
  if (transferRoot) {
    const transfer = selector => transferRoot.querySelector(selector);
    const mapButton = transfer("[data-transfer-map]");
    const requestButton = transfer("[data-transfer-request]");
    const commitButton = transfer("[data-transfer-commit]");
    const resetButton = transfer("[data-transfer-reset]");
    const logNode = transfer("[data-transfer-log]");
    const sourceNode = transfer("[data-transfer-source]");
    const targetNode = transfer("[data-transfer-target]");
    const targetStateNode = transfer("[data-transfer-target-state]");
    const handleNode = transfer("[data-transfer-handle]");
    const contextNode = transfer("[data-transfer-context]");
    const phaseNode = transfer("[data-transfer-phase]");
    let mappingConfirmed = false;
    let queued = false;
    let transferred = false;

    function renderTransfer(message) {
      requestButton.disabled = !mappingConfirmed || queued || transferred;
      commitButton.disabled = !queued;
      mapButton.disabled = mappingConfirmed || queued || transferred;
      sourceNode.textContent = transferred ? "Seedling FSM · #12 · source" : "Seedling FSM · #12";
      targetNode.textContent = transferred ? "Mature Plant FSM · #24 · ACTIVE" : "Mature Plant FSM · #24";
      targetStateNode.textContent = transferred ? "100 · Growing · ACTIVE" : "100 · Growing";
      handleNode.textContent = "H-17 · unchanged";
      contextNode.textContent = "Seedling #17 · unchanged";
      phaseNode.textContent = "Phase 1 / 2 · retained";
      logNode.textContent = message;
    }

    mapButton.addEventListener("click", () => {
      mappingConfirmed = true;
      renderTransfer("Explicit mapping confirmed: source state 10 maps to destination state 100. Equal numeric IDs are never assumed to be compatible.");
    });
    requestButton.addEventListener("click", () => {
      if (!mappingConfirmed || transferred) return;
      queued = true;
      renderTransfer("Transfer requested. It is queued FIFO; the live handle continues the current tick and cannot be processed twice in that tick.");
    });
    commitButton.addEventListener("click", () => {
      if (!queued || transferred) return;
      queued = false;
      transferred = true;
      renderTransfer("End-of-tick commit: rebind H-17 from FSM #12 / state 10 to FSM #24 / state 100. Context and entry bookkeeping survive; no Exit or Enter is replayed. Destination group/rate and its existing cadence phase now govern later updates.");
    });
    resetButton.addEventListener("click", () => {
      mappingConfirmed = false;
      queued = false;
      transferred = false;
      renderTransfer("Reset. Confirm the explicit state mapping, queue the request, then commit it at the host's structural-mutation boundary.");
    });
    renderTransfer("Confirm the explicit state mapping, queue the request, then commit it at the host's structural-mutation boundary.");
  }

  // The laboratory is a set of instrument stations, not a document that must be scrolled.
  const stationRail = document.querySelector("[data-station-nav]");
  if (stationRail) {
    const stationButtons = [...stationRail.querySelectorAll("[data-station-target]")];
    const stations = [...document.querySelectorAll("[data-station]")];
    function selectStation(name, moveFocus) {
      for (const station of stations) {
        const selected = station.dataset.station === name;
        station.hidden = !selected;
        station.classList.toggle("is-active", selected);
      }
      for (const button of stationButtons) {
        const selected = button.dataset.stationTarget === name;
        button.classList.toggle("is-selected", selected);
        button.setAttribute("aria-pressed", selected ? "true" : "false");
        if (selected && moveFocus) button.focus();
      }
    }
    for (const button of stationButtons) {
      button.addEventListener("click", () => selectStation(button.dataset.stationTarget, false));
      button.addEventListener("keydown", event => {
        if (!["ArrowLeft", "ArrowRight", "Home", "End"].includes(event.key)) return;
        event.preventDefault();
        const currentIndex = stationButtons.indexOf(button);
        const nextIndex = event.key === "Home" ? 0
          : event.key === "End" ? stationButtons.length - 1
          : (currentIndex + (event.key === "ArrowRight" ? 1 : -1) + stationButtons.length) % stationButtons.length;
        const next = stationButtons[nextIndex];
        selectStation(next.dataset.stationTarget, true);
      });
    }
    const initial = stationButtons.find(button => button.classList.contains("is-selected")) || stationButtons[0];
    if (initial) selectStation(initial.dataset.stationTarget, false);
  }


  // Repository-specific five-beat cinematic. It is user-paced, silent, skippable, and replayable.
  const cinematic = document.querySelector("[data-fsm-cinematic]");
  if (cinematic) {
    const beats = [
      {name:"01 / 05 · ARRIVAL",title:"Behavior is a journey through states.",caption:"A finite state machine gives a system a defined set of states and the rules that govern how it moves between them."},
      {name:"02 / 05 · PURPOSE",title:"Make change explicit. Make it observable.",caption:"FSM_API provides the state-machine primitives and lifecycle semantics that let applications coordinate behavior deliberately instead of hiding it in scattered conditionals."},
      {name:"03 / 05 · COMPOSITION",title:"One definition. Many independent lives.",caption:"A shared definition can describe behavior while each machine instance owns its own state and context. The host decides when processing advances."},
      {name:"04 / 05 · PROOF",title:"A tick is a boundary you can inspect.",caption:"In the Control Room, request a change, pulse the host, inspect lifecycle order, compare a direct override, and advance independent instances. These browser stations are labelled teaching models; source and regression tests remain the implementation evidence."},
      {name:"05 / 05 · HANDOFF",title:"Take the controls.",caption:"Enter the Behavior Control Room. Explore lifecycle processing, direct transitions, independent instances, and the evidence hatch—then continue to GUI to see how behavior can become a human-facing instrument."}
    ];
    const progress = cinematic.querySelector("[data-cinematic-progress]");
    const heading = cinematic.querySelector("[data-cinematic-heading]");
    const caption = cinematic.querySelector("[data-cinematic-caption]");
    const next = cinematic.querySelector("[data-cinematic-next]");
    const skip = cinematic.querySelector("[data-cinematic-skip]");
    const replay = document.querySelector("[data-cinematic-replay]");
    if (!progress || !heading || !caption || !next || !skip || !replay) return;
    const arrival = document.querySelector(".fsm-arrival");
    const trust = document.querySelector(".fsm-trust-rail");
    const stations = document.querySelector(".fsm-station-rail");
    const chamber = document.querySelector(".fsm-chamber");
    const departure = document.querySelector(".fsm-departure");
    let index = 0;
    function showBeat() {
      const beat = beats[index];
      cinematic.dataset.beat = String(index + 1);
      progress.textContent = beat.name;
      heading.textContent = beat.title;
      caption.textContent = beat.caption;
      next.textContent = index === beats.length - 1 ? "Enter the Control Room" : "Continue the story";
      cinematic.classList.remove("is-beat-changing");
      if (!window.matchMedia("(prefers-reduced-motion: reduce)").matches) {
        void cinematic.offsetWidth;
        cinematic.classList.add("is-beat-changing");
      }
    }
    function enterExperience() {
      cinematic.hidden = true;
      replay.hidden = false;
      [arrival,trust,stations,chamber,departure].forEach(node => { if (node) node.hidden = false; });
      if (stations) stations.scrollIntoView({behavior:window.matchMedia("(prefers-reduced-motion: reduce)").matches ? "auto" : "smooth",block:"start"});
      if (stations) stations.querySelector("button")?.focus({preventScroll:true});
    }
    function replayExperience() {
      index = 0;
      [arrival,trust,stations,chamber,departure].forEach(node => { if (node) node.hidden = true; });
      cinematic.hidden = false;
      replay.hidden = true;
      showBeat();
      next.focus();
    }
    next.addEventListener("click", () => { if (index === beats.length - 1) enterExperience(); else { index += 1; showBeat(); } });
    skip.addEventListener("click", enterExperience);
    replay.addEventListener("click", replayExperience);
    [arrival,trust,stations,chamber,departure].forEach(node => { if (node) node.hidden = true; });
    showBeat();
  }

})();
