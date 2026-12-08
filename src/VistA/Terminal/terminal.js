"use strict";

const bridge = window.chrome.webview;
const container = document.getElementById("terminal");
const inputEncoder = new TextEncoder();
let active = null;

function resetTerminal() {
  const previous = active;
  active = null;
  if (previous) {
    previous.observer.disconnect();
    previous.terminal.dispose();
    container.replaceChildren();
  }
}

function startTerminal(id) {
  resetTerminal();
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
  const session = { id, terminal, ready: false, connected: false, ending: false };
  active = session;
  terminal.loadAddon(fit);
  terminal.open(container);
  terminal.parser.registerOscHandler(52, () => true);

  terminal.onData((data) => {
    if (active !== session || !session.connected || session.ending) {
      return;
    }
    const bytes = inputEncoder.encode(data);
    if (bytes.length <= 24560) {
      bridge.postMessage(`input|${id}|${btoa(String.fromCharCode(...bytes))}`);
    }
  });

  terminal.onResize(({ cols, rows }) => {
    if (active === session && session.ready && !session.ending) {
      bridge.postMessage(`resize|${id}|${cols}|${rows}`);
    }
  });

  session.observer = new ResizeObserver(() => {
    if (active === session && !session.ending) {
      fit.fit();
    }
  });
  session.observer.observe(container);

  document.fonts.ready.then(() => {
    if (active !== session || session.ending) {
      return;
    }
    fit.fit();
    session.ready = true;
    terminal.focus();
    bridge.postMessage(`ready|${id}|${terminal.cols}|${terminal.rows}`);
  });
}

bridge.addEventListener("message", ({ data }) => {
  if (typeof data !== "string") {
    return;
  }
  const [action, id, payload] = data.split("|", 3);
  if (action === "start" && id) {
    startTerminal(id);
    return;
  }

  const session = active;
  if (!session || session.id !== id) {
    return;
  }
  if (action === "reset") {
    resetTerminal();
    return;
  }
  if (action === "end") {
    session.ending = true;
    session.terminal.options.disableStdin = true;
    return;
  }
  if (action !== "output" || !payload) {
    return;
  }

  if (!session.connected && !session.ending) {
    session.connected = true;
    session.terminal.options.disableStdin = false;
  }
  const bytes = Uint8Array.from(atob(payload), (character) => character.charCodeAt(0));
  session.terminal.write(bytes, () => {
    if (active === session) {
      bridge.postMessage(`consumed|${id}`);
    }
  });
});

bridge.postMessage("loaded");
