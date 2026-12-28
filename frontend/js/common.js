// ---------- shared helpers used by every page ----------
const TOKEN_KEY = "libraryToken";
const USER_KEY = "libraryUser";
const THEME_KEY = "libraryTheme";
const REFRESH_KEY = "libraryRefresh";

const Session = {
  token: () => localStorage.getItem(TOKEN_KEY),
  user() {
    try {
      return JSON.parse(localStorage.getItem(USER_KEY));
    } catch {
      return null;
    }
  },
  refresh: () => localStorage.getItem(REFRESH_KEY),
  save(token, user, refresh) {
    localStorage.setItem(TOKEN_KEY, token);
    localStorage.setItem(USER_KEY, JSON.stringify(user));
    if (refresh) localStorage.setItem(REFRESH_KEY, refresh);
  },
  // used after a refresh: only the tokens change, the cached user (with photo) stays
  saveTokens(token, refresh) {
    localStorage.setItem(TOKEN_KEY, token);
    localStorage.setItem(REFRESH_KEY, refresh);
  },
  clear() {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
    localStorage.removeItem(REFRESH_KEY);
  },
  isLoggedIn: () => !!localStorage.getItem(TOKEN_KEY),
  isAdmin() {
    const u = this.user();
    return !!u && u.role === "Admin";
  },
  isUser() {
    const u = this.user();
    return !!u && u.role === "User";
  },
};

// Keeps the navigation photo in step with the profile photo.
function updateNavAvatar(url) {
  try {
    const raw = localStorage.getItem(USER_KEY);
    if (raw) {
      const u = JSON.parse(raw);
      u.avatarUrl = url || null;
      localStorage.setItem(USER_KEY, JSON.stringify(u));
    }
  } catch {}
  const chip = document.querySelector(".nav-avatar");
  if (chip && url) {
    chip.style.background = `url('${API_BASE}${url}') center / cover no-repeat`;
    chip.textContent = "";
  }
}

// ---------- icons (constant markup only, never user text) ----------
const UI_ICONS = {
  grid: '<rect x="3" y="3" width="7" height="7"/><rect x="14" y="3" width="7" height="7"/><rect x="14" y="14" width="7" height="7"/><rect x="3" y="14" width="7" height="7"/>',
  book: '<path d="M4 19.5A2.5 2.5 0 0 1 6.5 17H20"/><path d="M6.5 2H20v20H6.5A2.5 2.5 0 0 1 4 19.5v-15A2.5 2.5 0 0 1 6.5 2z"/>',
  layers:
    '<polygon points="12 2 2 7 12 12 22 7 12 2"/><polyline points="2 17 12 22 22 17"/><polyline points="2 12 12 17 22 12"/>',
  alert:
    '<path d="M10.29 3.86L1.82 18a2 2 0 0 0 1.71 3h16.94a2 2 0 0 0 1.71-3L13.71 3.86a2 2 0 0 0-3.42 0z"/><line x1="12" y1="9" x2="12" y2="13"/><line x1="12" y1="17" x2="12.01" y2="17"/>',
  tag: '<path d="M20.59 13.41l-7.17 7.17a2 2 0 0 1-2.83 0L2 12V2h10l8.59 8.59a2 2 0 0 1 0 2.82z"/><line x1="7" y1="7" x2="7.01" y2="7"/>',
  user: '<path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"/><circle cx="12" cy="7" r="4"/>',
  logout:
    '<path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"/><polyline points="16 17 21 12 16 7"/><line x1="21" y1="12" x2="9" y2="12"/>',
  sun: '<circle cx="12" cy="12" r="5"/><line x1="12" y1="1" x2="12" y2="3"/><line x1="12" y1="21" x2="12" y2="23"/><line x1="4.22" y1="4.22" x2="5.64" y2="5.64"/><line x1="18.36" y1="18.36" x2="19.78" y2="19.78"/><line x1="1" y1="12" x2="3" y2="12"/><line x1="21" y1="12" x2="23" y2="12"/><line x1="4.22" y1="19.78" x2="5.64" y2="18.36"/><line x1="18.36" y1="5.64" x2="19.78" y2="4.22"/>',
  moon: '<path d="M21 12.79A9 9 0 1 1 11.21 3 7 7 0 0 0 21 12.79z"/>',
  check:
    '<path d="M22 11.08V12a10 10 0 1 1-5.93-9.14"/><polyline points="22 4 12 14.01 9 11.01"/>',
  xcircle:
    '<circle cx="12" cy="12" r="10"/><line x1="15" y1="9" x2="9" y2="15"/><line x1="9" y1="9" x2="15" y2="15"/>',
  info: '<circle cx="12" cy="12" r="10"/><line x1="12" y1="16" x2="12" y2="12"/><line x1="12" y1="8" x2="12.01" y2="8"/>',
  x: '<line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/>',
  menu: '<line x1="3" y1="12" x2="21" y2="12"/><line x1="3" y1="6" x2="21" y2="6"/><line x1="3" y1="18" x2="21" y2="18"/>',
};
function uiIcon(name) {
  const span = document.createElement("span");
  span.innerHTML =
    '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" ' +
    'stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">' +
    UI_ICONS[name] +
    "</svg>";
  return span.firstChild;
}

// ---------- light / dark theme ----------
// Anyone can switch it. The choice is remembered; without a choice the page follows the system.
const Theme = {
  saved() {
    try {
      return localStorage.getItem(THEME_KEY);
    } catch {
      return null;
    }
  },
  system() {
    return window.matchMedia &&
      matchMedia("(prefers-color-scheme: dark)").matches
      ? "dark"
      : "light";
  },
  current() {
    return this.saved() || this.system();
  },
  apply(t) {
    document.documentElement.setAttribute("data-theme", t);
  },
  set(t) {
    try {
      localStorage.setItem(THEME_KEY, t);
    } catch {}
    this.apply(t);
    syncThemeButtons();
  },
  toggle() {
    this.set(this.current() === "dark" ? "light" : "dark");
  },
};
Theme.apply(Theme.current());
if (window.matchMedia) {
  matchMedia("(prefers-color-scheme: dark)").addEventListener("change", () => {
    if (!Theme.saved()) {
      Theme.apply(Theme.current());
      syncThemeButtons();
    }
  });
}
function syncThemeButtons() {
  const dark = Theme.current() === "dark";
  document.querySelectorAll(".theme-toggle").forEach((b) => {
    b.setAttribute("aria-checked", String(dark));
    b.title = dark ? "Switch to light mode" : "Switch to dark mode";
  });
}
function themeButton(compact) {
  const b = el(
    "button",
    {
      type: "button",
      class: "theme-toggle" + (compact ? " compact" : ""),
      role: "switch",
      onclick: () => Theme.toggle(),
    },
    el("span", { class: "tt-icon tt-sun" }, uiIcon("sun")),
    el("span", { class: "tt-icon tt-moon" }, uiIcon("moon")),
    compact ? null : el("span", { class: "tt-label" }, "Dark mode"),
    compact
      ? null
      : el("span", { class: "tt-switch", "aria-hidden": "true" }, el("i")),
  );
  return b;
}

// ---------- toasts: every message and error appears here ----------
const TOAST_TITLES = {
  error: "Error",
  success: "Done",
  warning: "Warning",
  info: "Notice",
};
const TOAST_ICONS = {
  error: "xcircle",
  success: "check",
  warning: "alert",
  info: "info",
};
const TOAST_MS = { error: 8000, warning: 7000, success: 4500, info: 5000 };

function toast(text, type = "error") {
  text = String(text || "").trim();
  if (!text) return null;
  if (!TOAST_ICONS[type]) type = "info";

  let box = document.getElementById("toasts");
  if (!box) {
    box = el("div", {
      id: "toasts",
      "aria-live": "polite",
      "aria-atomic": "false",
    });
    document.body.append(box);
  }
  const key = type + "|" + text;
  for (const t of [...box.children]) if (t.dataset.key === key) t.remove();
  while (box.children.length >= 4) box.firstElementChild.remove();

  const bar = el("span", { class: "toast-bar" });
  bar.style.animationDuration = TOAST_MS[type] + "ms";
  const node = el(
    "div",
    {
      class: "toast " + type,
      role: type === "error" || type === "warning" ? "alert" : "status",
    },
    el("span", { class: "toast-icon" }, uiIcon(TOAST_ICONS[type])),
    el(
      "div",
      { class: "toast-body" },
      el("strong", {}, TOAST_TITLES[type]),
      el("span", {}, text),
    ),
    el(
      "button",
      {
        type: "button",
        class: "toast-close",
        "aria-label": "Dismiss",
        onclick: () => close(),
      },
      uiIcon("x"),
    ),
    bar,
  );
  node.dataset.key = key;

  function close() {
    if (!node.isConnected || node.classList.contains("leaving")) return;
    node.classList.add("leaving");
    setTimeout(() => node.remove(), 180);
  }
  if (
    window.matchMedia &&
    matchMedia("(prefers-reduced-motion: reduce)").matches
  ) {
    setTimeout(close, TOAST_MS[type]);
  } else {
    bar.addEventListener("animationend", close); // hovering pauses the bar, so it pauses the timer too
  }
  box.append(node);
  return node;
}

// Messages that pages build by hand (.msg boxes, jQuery pages) are turned into toasts as well.
new MutationObserver((records) => {
  for (const r of records) {
    for (const n of r.addedNodes) {
      if (n.nodeType !== 1) continue;
      const found = n.matches(".msg") ? [n] : [...n.querySelectorAll(".msg")];
      for (const m of found) {
        const type = m.classList.contains("success")
          ? "success"
          : m.classList.contains("warning")
            ? "warning"
            : "error";
        const text = m.textContent;
        m.remove();
        toast(text, type);
      }
    }
  }
}).observe(document.body, { childList: true, subtree: true });

// Anything unexpected also ends up as a message instead of a silent failure.
window.addEventListener("unhandledrejection", (e) => {
  const m = e.reason && e.reason.message;
  toast(m || "Something went wrong. Please try again.", "error");
});
window.addEventListener("error", (e) => {
  if (e.target && e.target !== window) return; // failed images/scripts are not page errors
  console.error(e.error || e.message);
  toast("Something went wrong on this page. Try refreshing it.", "error");
});

class ApiError extends Error {
  constructor(message, status) {
    super(message);
    this.status = status;
  }
}

// Turns whatever the API returned into one readable sentence.
// The API now answers every error with ProblemDetails (title / detail / errors).
function extractMessage(data, status) {
  if (data) {
    if (data.message) return data.message; // old { message } format (kept as a fallback)
    if (data.errors) return Object.values(data.errors).flat().join(" "); // validation: all messages together
    if (data.detail) return data.detail; // business / not found / forbidden ...
    if (data.title) return data.title;
  }
  if (status === 401) return "Please log in first.";
  if (status === 403) return "You don't have permission to do this.";
  if (status === 404) return "Not found.";
  return "Something went wrong (" + status + ").";
}

// Asks the API for a new token pair. Only ONE refresh runs at a time: if three requests
// get 401 together, they all wait for the same refresh. (The old refresh token is revoked
// after its first use, so a second refresh with it would look like theft to the server.)
let refreshing = null;
function refreshSession() {
  if (!refreshing) {
    refreshing = (async () => {
      const rt = Session.refresh();
      if (!rt) return false;
      try {
        const res = await fetch(API_BASE + "/api/auth/refresh", {
          method: "POST",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({ refreshToken: rt }),
        });
        if (!res.ok) return false;
        const data = await res.json();
        Session.saveTokens(data.token, data.refreshToken);
        return true;
      } catch {
        return false;
      }
    })().finally(() => {
      refreshing = null;
    });
  }
  return refreshing;
}

// Every request goes through here: Fetch + async/await + Authorization header
async function api(
  path,
  { method = "GET", body, protectedCall = true, retried = false } = {},
) {
  const headers = {};
  if (body !== undefined) headers["Content-Type"] = "application/json";
  const token = Session.token();
  if (token) headers["Authorization"] = "Bearer " + token;

  let res;
  try {
    res = await fetch(API_BASE + path, {
      method,
      headers,
      body: body !== undefined ? JSON.stringify(body) : undefined,
    });
  } catch {
    throw new ApiError("Cannot reach the server. Is the API running?", 0);
  }

  // expired token -> try ONE refresh, then repeat the original request once.
  // if that fails too -> back to the login page
  if (res.status === 401 && protectedCall && token) {
    if (!retried && (await refreshSession())) {
      return api(path, { method, body, protectedCall, retried: true });
    }
    Session.clear();
    location.href = "index.html?expired=1";
    throw new ApiError("Session expired.", 401);
  }

  if (res.status === 204) return null;
  let data = null;
  try {
    data = await res.json();
  } catch {
    /* empty body */
  }
  if (!res.ok) throw new ApiError(extractMessage(data, res.status), res.status);
  return data;
}

// ---------- tiny DOM helper: el("div", {class:"x", onclick:fn}, child1, "text") ----------
function el(tag, props = {}, ...children) {
  const node = document.createElement(tag);
  for (const [k, v] of Object.entries(props)) {
    if (k === "class") node.className = v;
    else if (k.startsWith("on")) node.addEventListener(k.slice(2), v);
    else if (v !== undefined && v !== null && v !== false)
      node.setAttribute(k, v === true ? "" : v);
  }
  for (const c of children.flat()) {
    if (c === null || c === undefined || c === false) continue;
    node.append(c.nodeType ? c : document.createTextNode(String(c)));
  }
  return node;
}

// Every message the pages show goes through here and appears as a toast.
// (The container is only cleared, so old calls like showMessage(msg, "") still work.)
function showMessage(container, text, type = "error") {
  if (container) container.replaceChildren();
  if (!text) return;
  toast(text, type);
}

function fmtDate(iso) {
  if (!iso) return "—";
  return new Date(iso).toLocaleDateString();
}

async function logout() {
  const rt = Session.refresh();
  try {
    // revoke the refresh token on the server, so it cannot be used again
    if (rt)
      await fetch(API_BASE + "/api/auth/logout", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ refreshToken: rt }),
      });
  } catch {
    /* even if the server is unreachable, the user is logged out locally */
  }
  Session.clear();
  location.href = "index.html";
}

// ---------- navigation (sidebar when logged in, slim top bar otherwise) ----------
let navDocHandlers = null;
let navMenu = null;

function navHue(name) {
  let h = 0;
  for (const ch of name) h = (h * 31 + ch.charCodeAt(0)) % 360;
  return h;
}

function navInitials(name) {
  return name
    .split(" ")
    .filter(Boolean)
    .slice(0, 2)
    .map((w) => w[0])
    .join("")
    .toUpperCase();
}

function setDrawer(open) {
  document.body.classList.toggle("nav-open", open);
}

function renderNav(active) {
  if (navDocHandlers) {
    document.removeEventListener("click", navDocHandlers.click);
    document.removeEventListener("keydown", navDocHandlers.key);
    navDocHandlers = null;
  }

  const loggedIn = Session.isLoggedIn();
  const nav = document.getElementById("nav");
  nav.replaceChildren();
  nav.className = "nav " + (loggedIn ? "sidebar" : "topbar");
  document.body.classList.toggle("has-sidebar", loggedIn);
  setDrawer(false);

  const link = (href, text, key, ic) =>
    el(
      "a",
      {
        href,
        class: "nav-link" + (key === active ? " active" : ""),
        "aria-current": key === active ? "page" : null,
      },
      ic ? el("span", { class: "nav-ic" }, uiIcon(ic)) : null,
      el("span", {}, text),
    );

  const brand = el(
    "a",
    { href: loggedIn ? "dashboard.html" : "index.html", class: "brand" },
    el("span", { class: "brand-mark" }, uiIcon("book")),
    el("span", { class: "brand-name" }, "Library"),
  );

  if (!loggedIn) {
    nav.append(
      brand,
      el("span", { class: "spacer" }),
      themeButton(true),
      link("index.html", "Login / Register", "login"),
    );
  } else {
    const links = el(
      "div",
      { class: "nav-links" },
      el("div", { class: "nav-section" }, "Menu"),
      link("dashboard.html", "Dashboard", "dashboard", "grid"),
      link("books.html", "Books", "books", "book"),
    );
    if (Session.isUser())
      links.append(link("loans.html", "My loans", "loans", "layers"));
    if (Session.isAdmin()) {
      links.append(
        el("div", { class: "nav-section" }, "Administration"),
        link("loans.html", "Overdue loans", "loans", "alert"),
        link("admin.html", "Authors & categories", "admin", "tag"),
      );
    }
    nav.append(
      brand,
      links,
      el("span", { class: "spacer" }),
      themeButton(false),
      userMenu(active),
    );
  }

  // phone: a slim bar with a menu button, and the sidebar slides in over the page
  let bar = document.getElementById("mobileBar");
  if (!bar) {
    bar = el(
      "div",
      { id: "mobileBar" },
      el(
        "button",
        {
          type: "button",
          class: "mb-btn",
          "aria-label": "Open menu",
          onclick: () => setDrawer(true),
        },
        uiIcon("menu"),
      ),
      el("span", { class: "mb-title" }, "Library"),
    );
    const overlay = el("div", {
      id: "navOverlay",
      onclick: () => setDrawer(false),
    });
    document.body.append(bar, overlay);
  }
  bar.hidden = !loggedIn;

  navDocHandlers = {
    click: (e) => {
      if (navMenu && !navMenu.wrap.contains(e.target)) navMenu.close();
    },
    key: (e) => {
      if (e.key !== "Escape") return;
      setDrawer(false);
      if (navMenu) navMenu.close();
    },
  };
  document.addEventListener("click", navDocHandlers.click);
  document.addEventListener("keydown", navDocHandlers.key);
  syncThemeButtons();

  // The login response has no photo, so ask the server once and remember the answer.
  const cur = Session.user();
  if (loggedIn && cur && cur.avatarUrl === undefined) {
    api("/api/users/me")
      .then((p) => updateNavAvatar((p && p.avatarUrl) || null))
      .catch(() => {});
  }
}

function userMenu(active) {
  const u = Session.user();

  const trigger = el(
    "button",
    {
      type: "button",
      class: "user-chip" + (active === "profile" ? " active" : ""),
      "aria-haspopup": "true",
      "aria-expanded": "false",
    },
    el(
      "span",
      {
        class: "nav-avatar",
        style: u.avatarUrl
          ? `background:url('${API_BASE}${u.avatarUrl}') center/cover no-repeat`
          : `background:hsl(${navHue(u.fullName)},55%,42%)`,
      },
      u.avatarUrl ? "" : navInitials(u.fullName),
    ),
    el(
      "span",
      { class: "user-text" },
      el("span", { class: "user-name" }, u.fullName),
      el("span", { class: "user-role" }, u.role),
    ),
    el("span", { class: "caret" }, "▴"),
  );

  const menu = el(
    "div",
    { class: "user-menu", hidden: true },
    el(
      "div",
      { class: "user-menu-head" },
      el("strong", {}, u.fullName),
      el("div", { class: "muted" }, u.email || ""),
    ),
    el(
      "a",
      { href: "profile.html", class: "menu-item" },
      uiIcon("user"),
      "My profile",
    ),
    el(
      "button",
      { type: "button", class: "menu-item danger-item", onclick: logout },
      uiIcon("logout"),
      "Logout",
    ),
  );

  const wrap = el("div", { class: "user-menu-wrap" }, trigger, menu);

  const setOpen = (open) => {
    menu.hidden = !open;
    trigger.setAttribute("aria-expanded", String(open));
  };
  trigger.addEventListener("click", (e) => {
    e.stopPropagation();
    setOpen(menu.hidden);
  });

  navMenu = { wrap, close: () => setOpen(false) }; // renderNav closes it on outside click / Escape
  return wrap;
}

// Pages that need a logged-in user call this first
function requireLogin(role) {
  if (!Session.isLoggedIn() || (role && Session.user().role !== role)) {
    location.href = "index.html";
    return false;
  }
  return true;
}
