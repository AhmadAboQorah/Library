const msg = document.getElementById("msg");
const listBox = document.getElementById("list");
const pager = document.getElementById("pager");
const PAGE_SIZE = 10;

if (requireLogin()) {
  renderNav("loans");
  const admin = Session.isAdmin();
  document.getElementById("title").textContent = admin
    ? "Overdue loans"
    : "My loans";
  loadLoans();
}

async function loadLoans(page = 1) {
  try {
    // User: GET /api/loans/my      Admin: GET /api/loans/overdue
    // The API returns a paged object: { items: [...], page, totalPages, totalCount, ... }
    const base = Session.isAdmin() ? "/api/loans/overdue" : "/api/loans/my";
    const result = await api(`${base}?page=${page}&pageSize=${PAGE_SIZE}`);
    renderLoans(Array.isArray(result) ? result : result.items || []);
    renderPager(result);
  } catch (err) {
    showMessage(msg, err.message);
  }
}

function renderPager(r) {
  if (!pager) return;
  pager.replaceChildren();
  if (!r || !(r.totalPages > 1)) return;
  pager.append(
    el(
      "button",
      {
        class: "small secondary",
        disabled: r.page <= 1,
        onclick: () => loadLoans(r.page - 1),
      },
      "Previous",
    ),
    el(
      "span",
      { class: "muted" },
      ` Page ${r.page} of ${r.totalPages} (${r.totalCount} loans) `,
    ),
    el(
      "button",
      {
        class: "small secondary",
        disabled: r.page >= r.totalPages,
        onclick: () => loadLoans(r.page + 1),
      },
      "Next",
    ),
  );
}

function statusBadge(l) {
  const cls =
    l.status === "Returned" ? "gray" : l.status === "Overdue" ? "bad" : "ok";
  return el("span", { class: "badge " + cls }, l.status);
}

// late fee cell: "—" when there is no fee, red badge when there is one
function feeCell(l) {
  const fee = Number(l.lateFee || 0);
  if (fee <= 0) return el("td", {}, "—");
  return el("td", {}, el("span", { class: "badge bad" }, fee.toFixed(2)));
}

function renderLoans(loans) {
  listBox.replaceChildren();
  if (loans.length === 0) {
    listBox.append(
      el(
        "div",
        { class: "empty" },
        Session.isAdmin() ? "No overdue loans 🎉" : "You have no loans yet.",
      ),
    );
    return;
  }

  const admin = Session.isAdmin();
  const headers = [
    "Book",
    ...(admin ? ["Member"] : []),
    "Borrowed",
    "Due",
    "Returned",
    "Status",
    "Late fee",
    ...(admin ? [] : [""]),
  ];
  const table = el(
    "table",
    {},
    el(
      "thead",
      {},
      el(
        "tr",
        {},
        headers.map((h) => el("th", {}, h)),
      ),
    ),
  );
  const body = el("tbody");

  for (const l of loans) {
    const row = el(
      "tr",
      {},
      el("td", {}, l.bookTitle),
      admin ? el("td", {}, l.userName) : null,
      el("td", {}, fmtDate(l.loanDate)),
      el("td", {}, fmtDate(l.dueDate)),
      el("td", {}, fmtDate(l.returnDate)),
      el("td", {}, statusBadge(l)),
      feeCell(l),
    );
    if (!admin) {
      row.append(
        el(
          "td",
          {},
          l.returnDate
            ? ""
            : el(
                "button",
                { class: "small", onclick: () => returnBook(l) },
                "Return",
              ),
        ),
      );
    }
    body.append(row);
  }
  table.append(body);
  listBox.append(table);
}

async function returnBook(loan) {
  try {
    const returned = await api(`/api/loans/${loan.id}/return`, {
      method: "PUT",
    });
    const fee = Number((returned && returned.lateFee) || 0);
    if (fee > 0)
      showMessage(
        msg,
        `"${loan.bookTitle}" returned late. Late fee: ${fee.toFixed(2)}.`,
        "warning",
      );
    else
      showMessage(msg, `"${loan.bookTitle}" returned. Thank you!`, "success");
    loadLoans();
  } catch (err) {
    showMessage(msg, err.message);
  }
}
