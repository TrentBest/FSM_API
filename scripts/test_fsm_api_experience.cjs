const assert = require("node:assert/strict");
const fs = require("node:fs");
const vm = require("node:vm");

const landing = fs.readFileSync("index.md", "utf8");
assert.match(landing, /class="fsm-live-badges"/, "cinematic first viewport must expose live validation badges");
assert.match(landing, /github\/actions\/workflow\/status\/TrentBest\/FSM_API\/dotnet\.yml/, ".NET build/test badge must target the development workflow");
assert.match(landing, /github\/actions\/workflow\/status\/TrentBest\/FSM_API\/pages\.yml/, "Pages artifact badge must target the development workflow");
assert.match(landing, /Sith publication gate[^<]*exactly development \+ master/, "Sith must be described as an exact-branch publication gate");
assert.doesNotMatch(landing, /sith-policy\.yml\?branch=/, "workflow completion must not be presented as Sith compliance");

const listeners = new Map();
const elements = {};
for (const selector of ["[data-current]", "[data-requested]", "[data-tick]", "[data-log]", "[data-flip]", "[data-step]", "[data-reset]"]) {
  elements[selector] = {
    textContent: "",
    attributes: {},
    listeners: {},
    addEventListener(name, callback) { this.listeners[name] = callback; },
    setAttribute(name, value) { this.attributes[name] = value; }
  };
}

const cards = ["Off", "On"].map(state => ({
  dataset: { state },
  attributes: {},
  classes: new Set(),
  classList: {
    toggle(name, enabled) {
      if (enabled) this.owner.classes.add(name);
      else this.owner.classes.delete(name);
    },
    owner: null
  },
  setAttribute(name, value) { this.attributes[name] = value; }
}));
for (const card of cards) card.classList.owner = card;

const root = {
  attributes: {},
  setAttribute(name, value) { this.attributes[name] = value; },
  querySelectorAll(selector) {
    assert.equal(selector, "[data-state]");
    return cards;
  },
  querySelector(selector) {
    assert.ok(elements[selector], "unexpected selector: " + selector);
    return elements[selector];
  }
};

const forceElements = {
  "[data-force-current]": { textContent: "" },
  "[data-force-log]": { textContent: "" },
  "[data-force-emergency]": { listeners: {}, addEventListener(name, callback) { this.listeners[name] = callback; } },
  "[data-force-idle]": { listeners: {}, addEventListener(name, callback) { this.listeners[name] = callback; } }
};
const forceCards = ["Idle", "Emergency"].map(state => ({
  dataset: { forceState: state },
  attributes: {},
  classes: new Set(),
  classList: {
    toggle(name, enabled) {
      if (enabled) this.owner.classes.add(name);
      else this.owner.classes.delete(name);
    },
    owner: null
  },
  setAttribute(name, value) { this.attributes[name] = value; }
}));
for (const card of forceCards) card.classList.owner = card;
const forceRoot = {
  querySelectorAll(selector) {
    assert.equal(selector, "[data-force-state]");
    return forceCards;
  },
  querySelector(selector) {
    assert.ok(forceElements[selector], "unexpected forced-transition selector: " + selector);
    return forceElements[selector];
  }
};

const makeClassList = () => {
  const values = new Set();
  return { values, toggle(name, enabled) { if (enabled) values.add(name); else values.delete(name); }, contains(name) { return values.has(name); } };
};
const stationNames = ["lifecycle", "override", "instances", "transfer", "evidence"];
const stations = stationNames.map(name => ({ dataset: { station: name }, hidden: name !== "lifecycle", classes: makeClassList(), classList: null }));
for (const station of stations) station.classList = station.classes;
const stationButtons = stationNames.map((name, index) => ({
  dataset: { stationTarget: name }, attributes: {}, listeners: {}, classes: makeClassList(), classList: null,
  addEventListener(event, callback) { this.listeners[event] = callback; },
  setAttribute(name, value) { this.attributes[name] = value; },
  focus() { this.focused = true; }
}));
for (const button of stationButtons) {
  button.classList = button.classes;
  if (button.dataset.stationTarget === "lifecycle") button.classList.toggle("is-selected", true);
}
const stationRail = { querySelectorAll(selector) { assert.equal(selector, "[data-station-target]"); return stationButtons; } };
let prefersReducedMotion = false;
const cinematicNodes = {
  progress: { textContent: "" },
  heading: { textContent: "" },
  caption: { textContent: "" },
  next: { textContent: "", listeners: {}, focused: false, addEventListener(name, callback) { this.listeners[name] = callback; }, focus() { this.focused = true; } },
  skip: { listeners: {}, addEventListener(name, callback) { this.listeners[name] = callback; } }
};
const makeSceneNode = () => ({
  hidden: false,
  listeners: {},
  focused: false,
  addEventListener(name, callback) { this.listeners[name] = callback; },
  scrollIntoView() {},
  focus() { this.focused = true; },
  querySelector(selector) { return selector === "button" ? stationButtons[0] : null; }
});
const sceneNodes = {
  ".fsm-arrival": makeSceneNode(),
  ".fsm-trust-rail": makeSceneNode(),
  ".fsm-station-rail": stationRail,
  ".fsm-chamber": makeSceneNode(),
  ".fsm-departure": makeSceneNode()
};
const cinematicClasses = new Set();
const cinematic = {
  hidden: false,
  dataset: {},
  classList: {
    add(name) { cinematicClasses.add(name); },
    remove(name) { cinematicClasses.delete(name); }
  },
  querySelector(selector) {
    const map = {
      "[data-cinematic-progress]": cinematicNodes.progress,
      "[data-cinematic-heading]": cinematicNodes.heading,
      "[data-cinematic-caption]": cinematicNodes.caption,
      "[data-cinematic-next]": cinematicNodes.next,
      "[data-cinematic-skip]": cinematicNodes.skip
    };
    assert.ok(map[selector], "unexpected cinematic selector: " + selector);
    return map[selector];
  }
};
const replay = { hidden: true, listeners: {}, addEventListener(name, callback) { this.listeners[name] = callback; } };
let lastScrollBehavior = null;
stationRail.scrollIntoView = options => { lastScrollBehavior = options?.behavior; };
stationRail.querySelector = selector => selector === "button" ? stationButtons[0] : null;
const transferSelectors = [
  "[data-transfer-map]", "[data-transfer-request]", "[data-transfer-commit]", "[data-transfer-reset]",
  "[data-transfer-log]", "[data-transfer-source]", "[data-transfer-target]", "[data-transfer-target-state]",
  "[data-transfer-handle]", "[data-transfer-context]", "[data-transfer-phase]"
];
const transferElements = Object.fromEntries(transferSelectors.map(selector => [selector, {
  textContent: "", disabled: false, listeners: {},
  addEventListener(name, callback) { this.listeners[name] = callback; }
}]));
const transferRoot = {
  querySelector(selector) {
    assert.ok(transferElements[selector], "unexpected transfer selector: " + selector);
    return transferElements[selector];
  }
};
const document = {
  querySelector(selector) {
    if (selector === "[data-fsm-cinematic]") return cinematic;
    if (selector === "[data-cinematic-replay]") return replay;
    if (sceneNodes[selector]) return sceneNodes[selector];
    if (selector === "[data-fsm-demo]") return root;
    if (selector === "[data-fsm-force-demo]") return forceRoot;
    if (selector === "[data-fsm-instances]") return null;
    if (selector === "[data-fsm-transfer]") return transferRoot;
    if (selector === "[data-station-nav]") return stationRail;
    assert.fail("unexpected document selector: " + selector);
  },
  querySelectorAll(selector) {
    if (selector === "[data-station]") return stations;
    assert.fail("unexpected document querySelectorAll: " + selector);
  }
};

const source = fs.readFileSync("Documentation/Experience/fsm-api-experience.js", "utf8");
vm.runInNewContext(source, { document, window: { matchMedia: () => ({ matches: prefersReducedMotion }) } }, { filename: "fsm-api-experience.js" });

// Verify the repository-specific cinematic: all five beats, skip, replay, and focus handoff.
assert.equal(cinematic.hidden, false, "cinematic should be the initial arrival surface");
assert.equal(cinematic.dataset.beat, "1");
assert.match(cinematicNodes.progress.textContent, /01 \/ 05/);
assert.match(cinematicNodes.heading.textContent, /journey through states/);
assert.ok(sceneNodes[".fsm-arrival"].hidden, "Control Room content must remain behind the opening");
for (let beat = 2; beat <= 5; beat += 1) {
  cinematicNodes.next.listeners.click();
  assert.ok(cinematicNodes.caption.textContent.length > 40, "each cinematic beat must carry a complete caption");
}
assert.equal(cinematic.dataset.beat, "5");
assert.match(cinematicNodes.next.textContent, /Enter the Control Room/);
cinematicNodes.next.listeners.click();
assert.equal(cinematic.hidden, true, "final beat should enter the Control Room");
assert.equal(replay.hidden, false, "replay should become available after entry");
assert.ok(Object.values(sceneNodes).every(node => !node.hidden), "entry should reveal the destination");
assert.equal(stationButtons[0].focused, true, "entry should focus the first station");
assert.equal(lastScrollBehavior, "smooth", "normal-motion entry should use smooth scrolling");
replay.listeners.click();
assert.equal(cinematic.hidden, false, "replay should restore the cinematic");
assert.equal(replay.hidden, true, "replay control should hide during the opening");
assert.ok(Object.values(sceneNodes).every(node => node.hidden), "replay should conceal the destination");
assert.equal(cinematicNodes.next.focused, true, "replay should focus the next cinematic control");
cinematicNodes.skip.listeners.click();
assert.equal(cinematic.hidden, true, "skip should enter the destination immediately");
assert.equal(replay.hidden, false, "skip should preserve replay access");
console.log("PASS: five-beat cinematic, skip, replay, reduced-motion-aware entry, and focus handoff.");

const click = selector => {
  const callback = elements[selector].listeners.click;
  assert.equal(typeof callback, "function", "missing click handler: " + selector);
  callback();
};

assert.equal(elements["[data-current]"].textContent, "Off");
assert.equal(elements["[data-requested]"].textContent, "Off");
assert.equal(elements["[data-tick]"].textContent, "0");
assert.equal(root.attributes["data-host-pulse"], "0", "initial host pulse phase should be idle");
assert.ok(cards[0].classes.has("is-active"));
assert.ok(!cards[1].classes.has("is-active"));
assert.equal(stations[0].hidden, false, "lifecycle station should be initially visible");
assert.equal(stations[1].hidden, true, "other stations should begin hidden");
assert.equal(stationButtons[0].attributes["aria-pressed"], "true");
stationButtons[4].listeners.click();
assert.equal(stations[0].hidden, true, "leaving a station should hide it");
assert.equal(stations[4].hidden, false, "selected evidence station should be visible");
assert.equal(stationButtons[4].attributes["aria-pressed"], "true");
stationButtons[0].listeners.click();
assert.equal(stations[0].hidden, false, "returning to lifecycle should restore the station");

// Verify the station rail's documented keyboard navigation and focus handoff.
const keydown = (index, key) => {
  let prevented = false;
  stationButtons[index].listeners.keydown({ key, preventDefault() { prevented = true; } });
  assert.equal(prevented, true, key + " should be handled by the station rail");
};
keydown(0, "ArrowRight");
assert.equal(stations[0].hidden, true, "ArrowRight should leave the current station");
assert.equal(stations[1].hidden, false, "ArrowRight should select the next station");
assert.equal(stationButtons[1].attributes["aria-pressed"], "true");
assert.equal(stationButtons[1].focused, true, "ArrowRight should move focus to the selected station");
keydown(1, "ArrowLeft");
assert.equal(stations[0].hidden, false, "ArrowLeft should return to the previous station");
assert.equal(stationButtons[0].focused, true, "ArrowLeft should move focus to the selected station");
keydown(0, "End");
assert.equal(stations[4].hidden, false, "End should select the final station");
assert.equal(stationButtons[4].attributes["aria-pressed"], "true");
assert.equal(stationButtons[4].focused, true, "End should move focus to the final station");
keydown(4, "Home");
assert.equal(stations[0].hidden, false, "Home should select the first station");
const transferClick = selector => {
  const node = transferElements[selector];
  assert.equal(node.disabled, false, "transfer control should be enabled: " + selector);
  assert.equal(typeof node.listeners.click, "function", "missing transfer handler: " + selector);
  node.listeners.click();
};
assert.equal(transferElements["[data-transfer-request]"].disabled, true, "transfer requires an explicit mapping");
transferClick("[data-transfer-map]");
assert.equal(transferElements["[data-transfer-request]"].disabled, false);
transferClick("[data-transfer-request]");
assert.equal(transferElements["[data-transfer-commit]"].disabled, false, "queued transfer waits for the structural boundary");
assert.match(transferElements["[data-transfer-log]"].textContent, /queued FIFO/);
transferClick("[data-transfer-commit]");
assert.match(transferElements["[data-transfer-target]"].textContent, /ACTIVE/);
assert.equal(transferElements["[data-transfer-handle]"].textContent, "H-17 · unchanged");
assert.equal(transferElements["[data-transfer-context]"].textContent, "Seedling #17 · unchanged");
assert.match(transferElements["[data-transfer-phase]"].textContent, /retained/);
assert.match(transferElements["[data-transfer-log]"].textContent, /no Exit or Enter is replayed/);
transferClick("[data-transfer-reset]");
assert.equal(transferElements["[data-transfer-request]"].disabled, true);
assert.match(transferElements["[data-transfer-log]"].textContent, /Confirm the explicit state mapping/);
console.log("PASS: explicit integer definition mapping, FIFO commit, stable handle/context, preserved lifecycle bookkeeping, and destination cadence phase.");
assert.equal(stationButtons[0].attributes["aria-pressed"], "true");
assert.equal(stationButtons[0].focused, true, "Home should move focus to the first station");

click("[data-flip]");
assert.equal(elements["[data-current]"].textContent, "Off", "request must not transition before the host tick");
assert.equal(elements["[data-requested]"].textContent, "On");
assert.match(elements["[data-log]"].textContent, /has not advanced/);

click("[data-step]");
assert.equal(elements["[data-current]"].textContent, "On");
assert.equal(elements["[data-tick]"].textContent, "1");
assert.equal(root.attributes["data-host-pulse"], "1", "first host tick should activate the pulse conduit");
const firstTickTrace = elements["[data-log]"].textContent;
const orderedPhases = [
  "onEnter(Off)",
  "onUpdate(Off)",
  "evaluate Any-State transitions",
  "evaluate current-state transition condition",
  "condition matched: Off → On",
  "onExit(Off)",
  "commit CurrentState = On",
  "onEnter(On) waits for the next tick"
];
let previousPhase = -1;
for (const phase of orderedPhases) {
  const nextPhase = firstTickTrace.indexOf(phase);
  assert.ok(nextPhase > previousPhase, "lifecycle phase out of order or missing: " + phase + " in " + firstTickTrace);
  previousPhase = nextPhase;
}
assert.ok(cards[1].classes.has("is-active"));

click("[data-step]");
assert.equal(elements["[data-tick]"].textContent, "2");
assert.equal(root.attributes["data-host-pulse"], "0", "second host tick should alternate the pulse phase");
assert.match(elements["[data-log]"].textContent, /onEnter\(On\)/);
assert.match(elements["[data-log]"].textContent, /onUpdate\(On\)/);

click("[data-flip]");
assert.equal(elements["[data-current]"].textContent, "On");
assert.equal(elements["[data-requested]"].textContent, "Off");
click("[data-step]");
assert.equal(elements["[data-current]"].textContent, "Off");
assert.equal(elements["[data-tick]"].textContent, "3");

click("[data-reset]");
assert.equal(elements["[data-current]"].textContent, "Off");
assert.equal(elements["[data-requested]"].textContent, "Off");
assert.equal(elements["[data-tick]"].textContent, "0");
assert.equal(root.attributes["data-host-pulse"], "0", "reset should return the pulse conduit to idle");
assert.match(elements["[data-log]"].textContent, /Reset to the initial state/);

console.log("PASS: LightSwitch experience requests, host ticks, deferred entry, reverse transition, and reset.");

const groupElements = {
  "[data-group-tick]": { textContent: "0" },
  "[data-instance-log]": { textContent: "" },
  "[data-instance-step]": { listeners: {}, addEventListener(name, callback) { this.listeners[name] = callback; } },
  "[data-instance-reset]": { listeners: {}, addEventListener(name, callback) { this.listeners[name] = callback; } }
};
const makeInstance = (id, name) => {
  const nodes = {
    ".fsm-instance-top strong": { textContent: name },
    "[data-instance-state]": { textContent: "" },
    "[data-instance-request]": { textContent: "" },
    "[data-instance-ticks]": { textContent: "" },
    "[data-request-open]": { listeners: {}, addEventListener(event, callback) { this.listeners[event] = callback; } },
    "[data-request-close]": { listeners: {}, addEventListener(event, callback) { this.listeners[event] = callback; } }
  };
  return {
    dataset: { instanceId: id, currentState: "" },
    classes: new Set(),
    classList: { toggle(name, enabled) { if (enabled) this.owner.classes.add(name); else this.owner.classes.delete(name); }, owner: null },
    querySelector(selector) { assert.ok(nodes[selector], "unexpected instance selector: " + selector); return nodes[selector]; },
    nodes
  };
};
const groupCards = [
  makeInstance("gate", "North Gate"),
  makeInstance("lab", "Research Lab"),
  makeInstance("hangar", "Hangar Bay")
];
for (const card of groupCards) card.classList.owner = card;
const groupRoot = {
  querySelectorAll(selector) { assert.equal(selector, "[data-instance]"); return groupCards; },
  querySelector(selector) { assert.ok(groupElements[selector], "unexpected group selector: " + selector); return groupElements[selector]; }
};
const originalQuerySelector = document.querySelector;
document.querySelector = selector => {
  if (selector === "[data-fsm-instances]") return groupRoot;
  return originalQuerySelector(selector);
};
prefersReducedMotion = true;
lastScrollBehavior = null;
vm.runInNewContext(source, { document, window: { matchMedia: () => ({ matches: prefersReducedMotion }) } }, { filename: "fsm-api-experience.js" });
assert.ok(!cinematicClasses.has("is-beat-changing"), "reduced-motion preference must suppress cinematic scene animation");
cinematicNodes.skip.listeners.click();
assert.equal(lastScrollBehavior, "auto", "reduced-motion entry must avoid smooth scrolling");
const groupClick = selector => {
  const callback = groupElements[selector].listeners.click;
  assert.equal(typeof callback, "function", "missing group click handler: " + selector);
  callback();
};
const instanceClick = (index, selector) => {
  const callback = groupCards[index].nodes[selector].listeners.click;
  assert.equal(typeof callback, "function", "missing instance click handler: " + selector);
  callback();
};
assert.equal(groupElements["[data-group-tick]"].textContent, "0");
assert.deepEqual(groupCards.map(card => card.nodes["[data-instance-state]"].textContent), ["Closed", "Closed", "Closed"]);
instanceClick(0, "[data-request-open]");
instanceClick(2, "[data-request-open]");
assert.deepEqual(groupCards.map(card => card.nodes["[data-instance-state]"].textContent), ["Closed", "Closed", "Closed"], "requests must not advance any instance");
assert.deepEqual(groupCards.map(card => card.nodes["[data-instance-request]"].textContent), ["Open", "Closed", "Open"], "each context request must remain independent");
groupClick("[data-instance-step]");
assert.equal(groupElements["[data-group-tick]"].textContent, "1");
assert.deepEqual(groupCards.map(card => card.nodes["[data-instance-state]"].textContent), ["Open", "Closed", "Open"], "one host tick processes all independent instances");
assert.deepEqual(groupCards.map(card => card.nodes["[data-instance-ticks]"].textContent), ["1", "1", "1"]);
assert.match(groupElements["[data-instance-log]"].textContent, /North Gate: onEnter\(Closed\)/);
assert.match(groupElements["[data-instance-log]"].textContent, /Research Lab: onEnter\(Closed\).*no condition matched/);
assert.match(groupElements["[data-instance-log]"].textContent, /Hangar Bay:.*condition matched: Closed → Open.*onExit\(Closed\).*commit CurrentState = Open.*onEnter\(Open\) waits for next tick/);
instanceClick(0, "[data-request-close]");
groupClick("[data-instance-step]");
assert.deepEqual(groupCards.map(card => card.nodes["[data-instance-state]"].textContent), ["Closed", "Closed", "Open"], "changing one context must not change the other instances' requests");
groupClick("[data-instance-reset]");
assert.equal(groupElements["[data-group-tick]"].textContent, "0");
assert.deepEqual(groupCards.map(card => card.nodes["[data-instance-state]"].textContent), ["Closed", "Closed", "Closed"]);
assert.deepEqual(groupCards.map(card => card.nodes["[data-instance-ticks]"].textContent), ["0", "0", "0"]);
console.log("PASS: shared definition, independent instance contexts, shared host ticks, deferred entry, and reset.");


const forceClick = selector => {
  const callback = forceElements[selector].listeners.click;
  assert.equal(typeof callback, "function", "missing forced-transition handler: " + selector);
  callback();
};
assert.equal(forceElements["[data-force-current]"].textContent, "Idle");
assert.ok(forceCards[0].classes.has("is-active"));
assert.ok(!forceCards[1].classes.has("is-active"));
forceClick("[data-force-emergency]");
assert.equal(forceElements["[data-force-current]"].textContent, "Emergency");
assert.ok(forceCards[1].classes.has("is-active"));
const forcedTrace = forceElements["[data-force-log]"].textContent;
const forcedPhases = ["onExit(Idle)", "commit CurrentState = Emergency", "onEnter(Emergency) immediately"];
let priorForcedPhase = -1;
for (const phase of forcedPhases) {
  const nextForcedPhase = forcedTrace.indexOf(phase);
  assert.ok(nextForcedPhase > priorForcedPhase, "forced-transition phase out of order or missing: " + phase);
  priorForcedPhase = nextForcedPhase;
}
assert.match(forcedTrace, /TransitionTo\("Emergency"\)/);
forceClick("[data-force-idle]");
assert.equal(forceElements["[data-force-current]"].textContent, "Idle");
assert.ok(forceCards[0].classes.has("is-active"));
assert.match(forceElements["[data-force-log]"].textContent, /onExit\(Emergency\).*commit CurrentState = Idle.*onEnter\(Idle\) immediately/);
forceClick("[data-force-idle]");
assert.equal(forceElements["[data-force-current]"].textContent, "Idle");
assert.match(forceElements["[data-force-log]"].textContent, /onExit\(Idle\).*commit CurrentState = Idle.*onEnter\(Idle\) immediately/, "same-state forced transition must run the full lifecycle");
console.log("PASS: forced TransitionTo bypasses condition evaluation and runs exit/commit/entry for different-state and same-state targets.");


// Keep the rendered landing scene wired to its actual visual stylesheet.
const landingPage = fs.readFileSync("index.md", "utf8");
const stylesheetPath = "Documentation/Experience/fsm-api-pages-lab.css";
assert.ok(landingPage.includes('<link rel="stylesheet" href="' + stylesheetPath + '">'), "landing page must declare its experience stylesheet");
assert.ok(fs.existsSync(stylesheetPath), "landing page stylesheet must exist: " + stylesheetPath);
const stylesheet = fs.readFileSync(stylesheetPath, "utf8");
assert.ok(landingPage.includes("<h1>The Behavior Control Room</h1>"), "landing page should present the Behavior Control Room identity");
assert.match(landingPage, /FSM_API · Behavior Control Room/, "landing page should retain the technical destination identity");
assert.ok(landingPage.includes('href="build.json"'), "landing page should expose exact artifact provenance");
for (const trustLabel of ["ARTIFACT IDENTITY", "VALIDATION", "PUBLICATION BOUNDARY", "Pages artifact ≠ NuGet release"]) {
  assert.ok(landingPage.includes(trustLabel), "trust rail is missing: " + trustLabel);
}
for (const selector of [".fsm-foundry", ".fsm-arrival", ".fsm-station-rail", ".fsm-chamber", ".fsm-station", ".fsm-boundary-note", "body:has(.fsm-foundry)", "body:has(.fsm-foundry) #wrapper > header", "body:has(.fsm-foundry) #wrapper > footer"]) {
  assert.ok(stylesheet.includes(selector), "landing page stylesheet is missing required scene selector: " + selector);
}
assert.ok(landingPage.includes('<script defer src="Documentation/Experience/fsm-api-experience.js"></script>'), "landing page must load the tested experience controller");
console.log("PASS: landing page references an existing stylesheet with all required Behavior Control Room scene styles and the tested controller.");
