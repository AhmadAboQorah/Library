// Dashboard: the page every user lands on after login.
// Members see their own loans; admins see the state of the library.
(function () {
  if (!requireLogin()) return;
  renderNav("dashboard");

  const root = document.getElementById("dash");
  const msg = document.getElementById("msg");
  const me = Session.user();
  const isAdmin = Session.isAdmin();

  // ---------- small helpers ----------
  const DAY = 86400000;

  // whole days from today to the given date (negative = in the past)
  function daysFromToday(iso) {
    const d = new Date(iso);
    const t = new Date();
    d.setHours(0, 0, 0, 0);
    t.setHours(0, 0, 0, 0);
    return Math.round((d - t) / DAY);
  }
  function plural(n, word) {
    return n + " " + word + (n === 1 ? "" : "s");
  }
  // a different welcome for each part of the day
  function greetingFor(first) {
    const h = new Date().getHours();
    if (h >= 5 && h < 12)
      return {
        title: `Good morning, ${first}`,
        sub: "A fresh day and a fresh chapter. What will you read today?",
      };
    if (h >= 12 && h < 17)
      return {
        title: `Good afternoon, ${first}`,
        sub: "Here is where your reading stands today.",
      };
    if (h >= 17 && h < 21)
      return {
        title: `Good evening, ${first}`,
        sub: "Time to wind down with a good book.",
      };
    if (h >= 21)
      return {
        title: `Winding down, ${first}?`,
        sub: "One more chapter before bed sounds right.",
      };
    return {
      title: `Still up, ${first}?`,
      sub: "The library never sleeps, but you should. Keep it short tonight.",
    };
  }
  function hueOf(name) {
    let h = 0;
    for (const ch of name) h = (h * 31 + ch.charCodeAt(0)) % 360;
    return h;
  }
  function initials(name) {
    return name
      .split(" ")
      .filter(Boolean)
      .slice(0, 2)
      .map((w) => w[0])
      .join("")
      .toUpperCase();
  }
  // the API is paged ({ items, totalCount, ... }); accept a plain array as well
  function itemsOf(r) {
    return Array.isArray(r) ? r : (r && r.items) || [];
  }
  function totalOf(r) {
    return Array.isArray(r) ? r.length : (r && r.totalCount) || 0;
  }

  // inline icons: constant markup only, never user text
  const ICONS = {
    book: '<path d="M4 19.5A2.5 2.5 0 0 1 6.5 17H20"/><path d="M6.5 2H20v20H6.5A2.5 2.5 0 0 1 4 19.5v-15A2.5 2.5 0 0 1 6.5 2z"/>',
    layers:
      '<polygon points="12 2 2 7 12 12 22 7 12 2"/><polyline points="2 17 12 22 22 17"/><polyline points="2 12 12 17 22 12"/>',
    clock:
      '<circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/>',
    alert:
      '<path d="M10.29 3.86L1.82 18a2 2 0 0 0 1.71 3h16.94a2 2 0 0 0 1.71-3L13.71 3.86a2 2 0 0 0-3.42 0z"/><line x1="12" y1="9" x2="12" y2="13"/><line x1="12" y1="17" x2="12.01" y2="17"/>',
    check:
      '<path d="M22 11.08V12a10 10 0 1 1-5.93-9.14"/><polyline points="22 4 12 14.01 9 11.01"/>',
    user: '<path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"/><circle cx="12" cy="7" r="4"/>',
    users:
      '<path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M23 21v-2a4 4 0 0 0-3-3.87"/><path d="M16 3.13a4 4 0 0 1 0 7.75"/>',
    tag: '<path d="M20.59 13.41l-7.17 7.17a2 2 0 0 1-2.83 0L2 12V2h10l8.59 8.59a2 2 0 0 1 0 2.82z"/><line x1="7" y1="7" x2="7.01" y2="7"/>',
    search:
      '<circle cx="11" cy="11" r="8"/><line x1="21" y1="21" x2="16.65" y2="16.65"/>',
    arrow:
      '<line x1="5" y1="12" x2="19" y2="12"/><polyline points="12 5 19 12 12 19"/>',
  };
  function icon(name) {
    const span = document.createElement("span");
    span.innerHTML =
      '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" ' +
      'stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">' +
      ICONS[name] +
      "</svg>";
    return span.firstChild;
  }
  function iconBox(name) {
    return el("span", { class: "kpi-icon" }, icon(name));
  }

  // ---------- building blocks ----------
  function avatar(user) {
    const a = el("div", { class: "avatar" });
    if (user.avatarUrl) {
      a.style.background = `url("${API_BASE}${user.avatarUrl}") center / cover no-repeat`;
    } else {
      a.style.background = `hsl(${hueOf(user.fullName)},55%,42%)`;
      a.textContent = initials(user.fullName);
    }
    return a;
  }

  function hero(user, subtitle) {
    const first = user.fullName.split(" ")[0];
    const hello = greetingFor(first);
    const actions = isAdmin
      ? [
          el(
            "a",
            { href: "admin.html", class: "dash-btn primary" },
            icon("tag"),
            "Authors & categories",
          ),
          el(
            "a",
            { href: "books.html", class: "dash-btn ghost" },
            icon("book"),
            "Books",
          ),
        ]
      : [
          el(
            "a",
            { href: "books.html", class: "dash-btn primary" },
            icon("search"),
            "Browse books",
          ),
          el(
            "a",
            { href: "loans.html", class: "dash-btn ghost" },
            icon("layers"),
            "My loans",
          ),
        ];
    return el(
      "section",
      { class: "dash-hero" },
      avatar(user),
      el(
        "div",
        { class: "dash-hero-text" },
        el("h1", {}, hello.title),
        el("p", {}, subtitle || hello.sub),
      ),
      el("div", { class: "dash-hero-actions" }, actions),
    );
  }

  function kpi(tone, iconName, value, label, href) {
    const body = [
      iconBox(iconName),
      el(
        "div",
        {},
        el("div", { class: "kpi-n" }, value),
        el("div", { class: "kpi-l" }, label),
      ),
    ];
    return href
      ? el("a", { href, class: "kpi " + tone }, body)
      : el("div", { class: "kpi " + tone }, body);
  }

  function card(title, linkText, linkHref, ...content) {
    return el(
      "section",
      { class: "card" },
      el(
        "div",
        { class: "card-head" },
        el("h3", {}, title),
        linkText ? el("a", { href: linkHref }, linkText) : null,
      ),
      content.flat(Infinity),
    );
  }

  function failed(text) {
    return el("div", { class: "empty" }, text);
  }

  // due-date chip for an unreturned loan
  function dueChip(dueIso) {
    const d = daysFromToday(dueIso);
    if (d < 0)
      return el("span", { class: "chip bad" }, plural(-d, "day") + " overdue");
    if (d === 0) return el("span", { class: "chip warn" }, "Due today");
    if (d <= 2)
      return el("span", { class: "chip warn" }, "Due in " + plural(d, "day"));
    return el("span", { class: "chip ok" }, "Due in " + plural(d, "day"));
  }

  function statusChip(l) {
    const cls =
      l.status === "Overdue" ? "bad" : l.status === "Active" ? "ok" : "";
    return el("span", { class: "chip " + cls }, l.status);
  }

  function action(iconName, title, hint, href) {
    return el(
      "a",
      { href, class: "action" },
      iconBox(iconName),
      el("span", {}, title, el("small", {}, hint)),
      el("span", { class: "go" }, icon("arrow")),
    );
  }

  // ---------- member widgets ----------
  function activeLoansCard(result) {
    if (!result)
      return card(
        "Currently borrowed",
        null,
        null,
        failed("Could not load your loans."),
      );
    const open = itemsOf(result)
      .filter((l) => !l.returnDate)
      .sort((a, b) => new Date(a.dueDate) - new Date(b.dueDate));

    if (open.length === 0) {
      return card(
        "Currently borrowed",
        "Browse books",
        "books.html",
        el(
          "div",
          { class: "empty" },
          "Nothing borrowed right now. Find your next read.",
        ),
      );
    }
    return card(
      "Currently borrowed",
      "View all",
      "loans.html",
      open
        .slice(0, 5)
        .map((l) =>
          el(
            "div",
            { class: "dash-row" },
            el(
              "div",
              {},
              el("div", { class: "dash-title" }, l.bookTitle),
              el("div", { class: "dash-sub" }, "Due " + fmtDate(l.dueDate)),
            ),
            dueChip(l.dueDate),
          ),
        ),
    );
  }

  function overviewCard(p) {
    if (!p)
      return card(
        "Loan overview",
        null,
        null,
        failed("Could not load your statistics."),
      );
    const parts = [
      { label: "Active", n: Math.max(p.activeLoans, 0), color: "#16a34a" },
      { label: "Overdue", n: p.overdueLoans, color: "#dc2626" },
      { label: "Returned", n: p.returnedLoans, color: "#94a3b8" },
    ];
    const total = parts.reduce((s, x) => s + x.n, 0);

    const donut = el("div", {
      class: "donut",
      role: "img",
      "aria-label": `${total} loans in total`,
    });
    if (total > 0) {
      let at = 0;
      const stops = parts.map((x) => {
        const from = (at / total) * 100;
        at += x.n;
        return `${x.color} ${from}% ${(at / total) * 100}%`;
      });
      donut.style.background = `conic-gradient(${stops.join(",")})`;
    }
    donut.append(
      el(
        "div",
        { class: "donut-center" },
        el("b", {}, String(total)),
        el("span", {}, total === 1 ? "loan" : "loans"),
      ),
    );

    const legend = el(
      "ul",
      { class: "legend" },
      parts.map((x) => {
        const dot = el("i");
        dot.style.background = x.color;
        return el("li", {}, dot, x.label, el("b", {}, String(x.n)));
      }),
    );
    return card(
      "Loan overview",
      null,
      null,
      el("div", { class: "donut-wrap" }, donut, legend),
    );
  }

  function recentCard(p) {
    if (!p)
      return card(
        "Recent activity",
        null,
        null,
        failed("Could not load recent activity."),
      );
    if (p.recentLoans.length === 0) {
      return card(
        "Recent activity",
        null,
        null,
        el("div", { class: "empty" }, "Your loan history will appear here."),
      );
    }
    return card(
      "Recent activity",
      "Full history",
      "loans.html",
      p.recentLoans.map((l) =>
        el(
          "div",
          { class: "dash-row" },
          el(
            "div",
            {},
            el("div", { class: "dash-title" }, l.bookTitle),
            el(
              "div",
              { class: "dash-sub" },
              `Borrowed ${fmtDate(l.loanDate)} · ` +
                (l.returnDate
                  ? "Returned " + fmtDate(l.returnDate)
                  : "Due " + fmtDate(l.dueDate)),
            ),
          ),
          statusChip(l),
        ),
      ),
    );
  }

  function memberActions(bookCount) {
    return card(
      "Quick actions",
      null,
      null,
      el(
        "div",
        { class: "actions" },
        action(
          "search",
          "Browse books",
          bookCount != null
            ? `${bookCount} titles in the library`
            : "Search the catalogue",
          "books.html",
        ),
        action(
          "layers",
          "My loans",
          "Return books and see due dates",
          "loans.html",
        ),
        action(
          "user",
          "My profile",
          "Photo, name and password",
          "profile.html",
        ),
      ),
    );
  }

  // ---------- admin widgets ----------
  function overdueTable(result) {
    if (!result)
      return card(
        "Overdue loans",
        null,
        null,
        failed("Could not load overdue loans."),
      );
    const rows = itemsOf(result);
    if (rows.length === 0) {
      return card(
        "Overdue loans",
        null,
        null,
        el(
          "div",
          { class: "empty" },
          "No overdue loans. Everything is on time.",
        ),
      );
    }
    const table = el(
      "table",
      {},
      el(
        "thead",
        {},
        el(
          "tr",
          {},
          ["Book", "Member", "Due", "Late by", "Fee"].map((h) =>
            el("th", {}, h),
          ),
        ),
      ),
      el(
        "tbody",
        {},
        rows
          .slice(0, 8)
          .map((l) =>
            el(
              "tr",
              {},
              el("td", {}, l.bookTitle),
              el("td", {}, l.userName),
              el("td", {}, fmtDate(l.dueDate)),
              el(
                "td",
                {},
                el(
                  "span",
                  { class: "chip bad" },
                  plural(Math.max(-daysFromToday(l.dueDate), 1), "day"),
                ),
              ),
              el(
                "td",
                {},
                Number(l.lateFee) > 0 ? Number(l.lateFee).toFixed(2) : "—",
              ),
            ),
          ),
      ),
    );
    return card(
      "Overdue loans",
      "View all",
      "loans.html",
      el("div", { class: "table-scroll" }, table),
    );
  }

  function adminActions() {
    return card(
      "Quick actions",
      null,
      null,
      el(
        "div",
        { class: "actions" },
        action(
          "tag",
          "Authors & categories",
          "Add, edit and remove",
          "admin.html",
        ),
        action(
          "book",
          "Books",
          "Browse and manage the catalogue",
          "books.html",
        ),
        action(
          "alert",
          "Overdue loans",
          "Follow up with members",
          "loans.html",
        ),
      ),
    );
  }

  // ---------- page ----------
  // each call may fail on its own; a failed widget shows a note, the rest still render
  const ok = (r) => (r.status === "fulfilled" ? r.value : null);
  const count = (path) => api(path + "?pageSize=1").then(totalOf);

  async function load() {
    root.replaceChildren(
      hero(
        me,
        new Date().toLocaleDateString(undefined, {
          weekday: "long",
          day: "numeric",
          month: "long",
          year: "numeric",
        }),
      ),
    );
    root.append(
      el("div", { class: "skeleton" }),
      el("div", { class: "skeleton" }),
      el("div", { class: "skeleton" }),
    );

    if (isAdmin) {
      const [profile, books, authors, categories, overdue] = (
        await Promise.allSettled([
          api("/api/users/me"),
          count("/api/books"),
          count("/api/authors"),
          count("/api/categories"),
          api("/api/loans/overdue?pageSize=8"),
        ])
      ).map(ok);
      renderAdmin(profile, books, authors, categories, overdue);
    } else {
      const [profile, loans, books] = (
        await Promise.allSettled([
          api("/api/users/me"),
          api("/api/loans/my?pageSize=50"),
          count("/api/books"),
        ])
      ).map(ok);
      renderMember(profile, loans, books);
    }
  }

  function renderMember(p, loans, books) {
    const user = p ? { ...me, ...p } : me;
    const parts = [];

    const overdueNow = p ? p.overdueLoans : 0;
    parts.push(
      hero(
        user,
        overdueNow > 0
          ? `You have ${plural(overdueNow, "overdue loan")}. Please return ${overdueNow === 1 ? "it" : "them"} soon.`
          : null,
      ),
    );

    if (overdueNow > 0) {
      parts.push(
        el(
          "div",
          { class: "dash-alert", role: "alert" },
          icon("alert"),
          `${plural(overdueNow, "book")} past the due date.`,
          el("a", { href: "loans.html" }, "Return now"),
        ),
      );
    }

    parts.push(
      el(
        "section",
        { class: "kpis" },
        kpi("", "layers", p ? p.totalLoans : "–", "Total loans", "loans.html"),
        kpi("ok", "clock", p ? p.activeLoans : "–", "Active now", "loans.html"),
        kpi(
          overdueNow > 0 ? "bad" : "gray",
          "alert",
          p ? p.overdueLoans : "–",
          "Overdue",
          "loans.html",
        ),
        kpi(
          "gray",
          "check",
          p ? p.returnedLoans : "–",
          "Returned",
          "loans.html",
        ),
      ),
      el(
        "div",
        { class: "dash-grid" },
        activeLoansCard(loans),
        el(
          "div",
          { class: "dash-stack" },
          overviewCard(p),
          memberActions(books),
        ),
      ),
      recentCard(p),
    );
    root.replaceChildren(...parts);
  }

  function renderAdmin(p, books, authors, categories, overdue) {
    const user = p ? { ...me, ...p } : me;
    const overdueTotal = overdue ? totalOf(overdue) : null;
    const parts = [hero(user, "Library overview for administrators.")];
    if (overdueTotal > 0) {
      parts.push(
        el(
          "div",
          { class: "dash-alert", role: "alert" },
          icon("alert"),
          `${plural(overdueTotal, "loan")} past the due date.`,
          el("a", { href: "loans.html" }, "Review"),
        ),
      );
    }
    parts.push(
      el(
        "section",
        { class: "kpis" },
        kpi("", "book", books ?? "–", "Books", "books.html"),
        kpi("", "users", authors ?? "–", "Authors", "admin.html"),
        kpi("gray", "tag", categories ?? "–", "Categories", "admin.html"),
        kpi(
          overdueTotal > 0 ? "bad" : "ok",
          "alert",
          overdueTotal ?? "–",
          "Overdue loans",
          "loans.html",
        ),
      ),
      el("div", { class: "dash-grid" }, overdueTable(overdue), adminActions()),
    );
    root.replaceChildren(...parts);
  }

  load().catch((err) => showMessage(msg, err.message));
})();
