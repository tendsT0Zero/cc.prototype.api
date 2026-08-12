// Since this file is served from wwwroot by the same API, relative URLs
// hit the API directly — no CORS config needed for this test UI.
const API = "/api";

let agents = [];
let activeCalls = [];
let historyCalls = [];

// ---------- logging ----------

function logLine(tag, message) {
  const el = document.getElementById("event-log");
  const time = new Date().toLocaleTimeString([], { hour12: false });
  const row = document.createElement("div");
  row.className = "log-line";
  row.innerHTML = `
    <span class="log-time">[${time}]</span>
    <span class="log-tag ${tag}">${tag}</span>
    <span class="log-msg"></span>
  `;
  row.querySelector(".log-msg").textContent = message;
  
  // smooth insert
  row.style.opacity = "0";
  row.style.transform = "translateY(-10px)";
  el.prepend(row); // Use prepend since flex-direction is column-reverse
  
  requestAnimationFrame(() => {
    row.style.transition = "all 0.3s ease";
    row.style.opacity = "1";
    row.style.transform = "translateY(0)";
  });
}

document.getElementById("btn-clear-log").addEventListener("click", () => {
  document.getElementById("event-log").innerHTML = "";
});

// ---------- fetch helper ----------

async function api(method, path, body) {
  logLine("http", `${method} ${path}${body ? " " + JSON.stringify(body) : ""}`);
  try {
    const res = await fetch(API + path, {
      method,
      headers: body ? { "Content-Type": "application/json" } : undefined,
      body: body ? JSON.stringify(body) : undefined,
    });
    if (!res.ok) {
      logLine("error", `${res.status} ${method} ${path}`);
      return null;
    }
    if (res.status === 204) return true;
    const data = await res.json();
    logLine("http", `← ${res.status} ${path}`);
    return data;
  } catch (err) {
    logLine("error", `${method} ${path} failed: ${err.message}`);
    return null;
  }
}

// ---------- agents ----------

function agentBadgeClass(status) {
  return status.toLowerCase().replace(/\s+/g, "");
}

function renderAgents() {
  const list = document.getElementById("agent-list");
  const select = document.querySelector('select[name="agentId"]');

  if (agents.length === 0) {
    list.innerHTML = `<div class="empty-state">No agents registered</div>`;
  } else {
    list.innerHTML = agents
      .map(
        (a) => `
      <div class="row">
        <div class="row-main">
          <span class="row-title">
            <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="text-muted"><path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"></path><circle cx="12" cy="7" r="4"></circle></svg>
            ${a.name}
          </span>
          <span class="row-sub">${a.email} · Ext: ${a.extension}</span>
        </div>
        <span class="badge ${agentBadgeClass(a.status)}">${a.status}</span>
        <div class="row-actions">
          <select data-agent-status="${a.id}" style="width: 100px; padding: 4px 8px; font-size: 11px;">
            ${["Offline", "Available", "Busy", "OnBreak"]
              .map(
                (s) =>
                  `<option value="${s}" ${s === a.status ? "selected" : ""}>${s}</option>`,
              )
              .join("")}
          </select>
        </div>
      </div>
    `,
      )
      .join("");

    list.querySelectorAll("select[data-agent-status]").forEach((sel) => {
      sel.addEventListener("change", async (e) => {
        const id = e.target.dataset.agentStatus;
        await api("PUT", `/agents/${id}/status`, { status: e.target.value });
        await refreshAgents();
      });
    });
  }

  select.innerHTML = agents
    .map((a) => `<option value="${a.id}">${a.name} (Ext: ${a.extension})</option>`)
    .join("");
}

async function refreshAgents() {
  const data = await api("GET", "/agents");
  if (data) {
    agents = data;
    renderAgents();
  }
}

document
  .getElementById("form-create-agent")
  .addEventListener("submit", async (e) => {
    e.preventDefault();
    const f = new FormData(e.target);
    const btn = e.target.querySelector('button[type="submit"]');
    const originalText = btn.innerHTML;
    btn.innerHTML = `<svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" class="spin"><line x1="12" y1="2" x2="12" y2="6"></line><line x1="12" y1="18" x2="12" y2="22"></line><line x1="4.93" y1="4.93" x2="7.76" y2="7.76"></line><line x1="16.24" y1="16.24" x2="19.07" y2="19.07"></line><line x1="2" y1="12" x2="6" y2="12"></line><line x1="18" y1="12" x2="22" y2="12"></line><line x1="4.93" y1="19.07" x2="7.76" y2="16.24"></line><line x1="16.24" y1="7.76" x2="19.07" y2="4.93"></line></svg> Adding...`;
    
    await api("POST", "/agents", {
      name: f.get("name"),
      email: f.get("email"),
      extension: f.get("extension"),
    });
    e.target.reset();
    await refreshAgents();
    
    setTimeout(() => { btn.innerHTML = originalText; }, 300);
  });

document
  .querySelector('[data-action="refresh-agents"]')
  .addEventListener("click", refreshAgents);

// ---------- calls ----------

function agentName(id) {
  const a = agents.find((x) => x.id === id);
  return a ? a.name : "—";
}

function callBadgeClass(status) {
  return status.toLowerCase();
}

function renderCallRow(call, { showActions }) {
  const contact = call.crmContactId
    ? `crm: ${call.crmContactId.slice(0, 8)}…`
    : "No CRM Match";
  const who = call.direction === "Inbound" ? call.fromNumber : call.toNumber;
  const dirIcon = call.direction === "Inbound" 
    ? `<svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" class="text-blue"><polyline points="15 10 20 15 20 20"></polyline><path d="M4 4v7a2 2 0 0 0 2 2h14"></path></svg>`
    : `<svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" class="text-purple"><polyline points="9 14 4 9 4 4"></polyline><path d="M20 20v-7a2 2 0 0 0-2-2H4"></path></svg>`;

  const actions = !showActions
    ? ""
    : `
    <div class="row-actions">
      ${call.status === "Ringing" ? `<button class="btn-xs answer" data-call-answer="${call.id}">Answer</button>` : ""}
      ${call.status === "Answered" ? `<button class="btn-xs hold" data-call-hold="${call.id}">Hold</button>` : ""}
      ${call.status === "OnHold" ? `<button class="btn-xs answer" data-call-answer="${call.id}">Resume</button>` : ""}
      ${["Answered", "OnHold"].includes(call.status) ? `<button class="btn-xs transfer" data-call-transfer="${call.id}">Transfer</button>` : ""}
      ${call.status !== "Ended" ? `<button class="btn-xs end" data-call-end="${call.id}">End</button>` : ""}
    </div>
  `;

  return `
    <div class="row">
      <div class="row-main">
        <span class="row-title">${dirIcon} ${who}</span>
        <span class="row-sub">ID: ${call.id.slice(0, 8)} · ${contact}${call.agentId ? " · Agent: " + agentName(call.agentId) : ""}</span>
      </div>
      <span class="badge ${callBadgeClass(call.status)}">${call.status}</span>
      ${actions}
    </div>
  `;
}

function renderCalls() {
  const activeEl = document.getElementById("active-call-list");
  const historyEl = document.getElementById("history-call-list");

  activeEl.innerHTML = activeCalls.length
    ? activeCalls.map((c) => renderCallRow(c, { showActions: true })).join("")
    : `<div class="empty-state">No active calls currently</div>`;

  historyEl.innerHTML = historyCalls.length
    ? historyCalls.map((c) => renderCallRow(c, { showActions: false })).join("")
    : `<div class="empty-state">No call history available</div>`;

  activeEl.querySelectorAll("[data-call-answer]").forEach((btn) => {
    btn.addEventListener("click", async () => {
      const agentId = document.querySelector('select[name="agentId"]').value;
      if (!agentId) {
        alert("Please add and select an agent first.");
        return;
      }
      await api("POST", `/calls/${btn.dataset.callAnswer}/answer`, { agentId });
      await refreshCalls();
    });
  });
  activeEl.querySelectorAll("[data-call-hold]").forEach((btn) => {
    btn.addEventListener("click", async () => {
      await api("POST", `/calls/${btn.dataset.callHold}/hold`);
      await refreshCalls();
    });
  });
  activeEl.querySelectorAll("[data-call-transfer]").forEach((btn) => {
    btn.addEventListener("click", async () => {
      const ext = prompt("Transfer to extension (e.g., 102):", "102");
      if (!ext) return;
      await api("POST", `/calls/${btn.dataset.callTransfer}/transfer`, {
        targetExtension: ext,
      });
      await refreshCalls();
    });
  });
  activeEl.querySelectorAll("[data-call-end]").forEach((btn) => {
    btn.addEventListener("click", async () => {
      const notes = prompt("Call notes (optional):", "") || null;
      await api("POST", `/calls/${btn.dataset.callEnd}/end`, { notes });
      await refreshCalls();
      await refreshReports();
    });
  });
}

async function refreshCalls() {
  const [active, history] = await Promise.all([
    api("GET", "/calls/active"),
    api("GET", "/calls/history"),
  ]);
  if (active) activeCalls = active;
  if (history) historyCalls = history;
  renderCalls();
}

document
  .querySelector('[data-action="refresh-calls"]')
  .addEventListener("click", (e) => {
    e.currentTarget.style.transform = "rotate(180deg)";
    setTimeout(() => { e.currentTarget.style.transform = "none"; }, 300);
    refreshCalls();
  });

document.querySelectorAll(".tab").forEach((tab) => {
  tab.addEventListener("click", () => {
    document.querySelectorAll(".tab").forEach((t) => t.classList.remove("active"));
    tab.classList.add("active");
    
    const inboundForm = document.getElementById("form-inbound");
    const outboundForm = document.getElementById("form-outbound");
    
    if(tab.dataset.tab === "inbound") {
      outboundForm.classList.add("hidden");
      inboundForm.classList.remove("hidden");
    } else {
      inboundForm.classList.add("hidden");
      outboundForm.classList.remove("hidden");
    }
  });
});

document
  .getElementById("form-inbound")
  .addEventListener("submit", async (e) => {
    e.preventDefault();
    const f = new FormData(e.target);
    await api("POST", "/calls/inbound", {
      fromNumber: f.get("fromNumber"),
      toNumber: f.get("toNumber"),
    });
    await refreshCalls();
  });

document
  .getElementById("form-outbound")
  .addEventListener("submit", async (e) => {
    e.preventDefault();
    const f = new FormData(e.target);
    if (!f.get("agentId")) {
      alert("Please add and select an agent first.");
      return;
    }
    await api("POST", "/calls/outbound", {
      fromNumber: f.get("fromNumber"),
      toNumber: f.get("toNumber"),
      agentId: f.get("agentId"),
    });
    await refreshCalls();
  });

// ---------- CRM ----------

document.getElementById("form-crm").addEventListener("submit", async (e) => {
  e.preventDefault();
  const f = new FormData(e.target);
  const phone = f.get("phone");
  const el = document.getElementById("crm-result");
  
  // loading state
  el.innerHTML = `<div class="empty-state">Searching...</div>`;
  
  const contact = await api("GET", `/crm/lookup?phone=${encodeURIComponent(phone)}`);
  
  if (!contact) {
    el.innerHTML = `<div class="empty-state text-red">No match for ${phone}</div>`;
    return;
  }
  el.innerHTML = `
    <div class="kv-row"><span class="k">Name</span><span class="v">${contact.name}</span></div>
    <div class="kv-row"><span class="k">Company</span><span class="v">${contact.company}</span></div>
    <div class="kv-row"><span class="k">Phone</span><span class="v">${contact.phone}</span></div>
    <div class="kv-row"><span class="k">Last Interaction</span><span class="v text-dim">${contact.lastInteractionSummary || "—"}</span></div>
  `;
});

// ---------- reports ----------

async function refreshReports() {
  const data = await api("GET", "/reports/summary");
  if (!data) return;
  const flat = {
    activeCalls: data.activeCalls,
    completedCalls: data.completedCalls,
    missedCalls: data.missedCalls,
    averageHandleTimeSeconds: data.averageHandleTimeSeconds,
    inbound: data.inboundVsOutbound.inbound,
    outbound: data.inboundVsOutbound.outbound,
  };
  document.querySelectorAll("[data-key]").forEach((el) => {
    // Animate number change if changed
    if(el.textContent !== String(flat[el.dataset.key]) && el.textContent !== "–") {
       el.style.transform = "scale(1.2)";
       setTimeout(() => { el.style.transform = "scale(1)"; }, 200);
    }
    el.textContent = flat[el.dataset.key];
  });
}

document
  .querySelector('[data-action="refresh-reports"]')
  .addEventListener("click", (e) => {
    e.currentTarget.style.transform = "rotate(180deg)";
    setTimeout(() => { e.currentTarget.style.transform = "none"; }, 300);
    refreshReports();
  });

document
  .querySelector('[data-action="refresh-agents"]')
  .addEventListener("click", (e) => {
    e.currentTarget.style.transform = "rotate(180deg)";
    setTimeout(() => { e.currentTarget.style.transform = "none"; }, 300);
  });

// ---------- SignalR presence ----------

function connectPresenceHub() {
  const connection = new signalR.HubConnectionBuilder()
    .withUrl("/hubs/presence")
    .withAutomaticReconnect()
    .build();

  connection.on("agentStatusChanged", (payload) => {
    logLine("event", `Agent '${payload.name}' is now ${payload.status}`);
    refreshAgents();
  });

  connection.onreconnecting(() => setConnDot(false));
  connection.onclose(() => setConnDot(false));

  connection
    .start()
    .then(() => {
      setConnDot(true);
      logLine("event", "Connected to Presence Hub (Real-time)");
    })
    .catch((err) => {
      setConnDot(false);
      logLine("error", `SignalR connection failed: ${err.message}`);
    });
}

function setConnDot(on) {
  const dot = document.getElementById("conn-dot");
  if(dot) dot.classList.toggle("on", on);
  const label = document.getElementById("conn-label");
  if(label) label.textContent = on ? "Live Sync" : "Disconnected";
}

// Add global spin animation for loading buttons
const style = document.createElement('style');
style.innerHTML = `
@keyframes spin { 100% { transform: rotate(360deg); } }
.spin { animation: spin 2s linear infinite; }
`;
document.head.appendChild(style);

// ---------- boot ----------

(async function init() {
  await refreshAgents();
  await refreshCalls();
  await refreshReports();
  connectPresenceHub();
})();
