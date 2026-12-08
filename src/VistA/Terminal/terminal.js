"use strict";

const bridge = window.chrome.webview;
const terminal = new Terminal({
  cursorBlink: true,
  disableStdin: true,
  fontFamily: "Consolas, 'Cascadia Mono', monospace",
  fontSize: 16,
  fontWeight: "normal",
  linkHandler: { activate: () => {} },
  screenReaderMode: true,
  scrollback: 1000,
  theme: {
    background: "#111923",
    foreground: "#ecf2f8",
    cursor: "#f5ad78",
    selectionBackground: "#35526d"
  }
});
const fit = new FitAddon.FitAddon();
const container = document.getElementById("terminal");
const inputEncoder = new TextEncoder();
let ready = false;
let connected = false;
let ended = false;

terminal.loadAddon(fit);
terminal.open(container);
terminal.parser.registerOscHandler(52, () => true);

terminal.onData((data) => {
  if (!connected || ended) {
    return;
  }

  const bytes = inputEncoder.encode(data);
  if (bytes.length <= 24570) {
    bridge.postMessage("input|" + btoa(String.fromCharCode(...bytes)));
  }
});

terminal.onResize(({ cols, rows }) => {
  if (ready && !ended) {
    bridge.postMessage(`resize|${cols}|${rows}`);
  }
});

bridge.addEventListener("message", ({ data }) => {
  if (data === "end") {
    ended = true;
    terminal.options.disableStdin = true;
    return;
  }
  if (ended || typeof data !== "string" || !data.startsWith("output|")) {
    return;
  }

  if (!connected) {
    connected = true;
    terminal.options.disableStdin = false;
  }
  const bytes = Uint8Array.from(atob(data.slice(7)), (character) => character.charCodeAt(0));
  terminal.write(bytes, () => bridge.postMessage("output-consumed"));
});

const resizeObserver = new ResizeObserver(() => {
  if (!ended) {
    fit.fit();
  }
});
resizeObserver.observe(container);

document.fonts.ready.then(() => {
  fit.fit();
  ready = true;
  terminal.focus();
  bridge.postMessage(`ready|${terminal.cols}|${terminal.rows}`);
});
