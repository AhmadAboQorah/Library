const msg = document.getElementById("msg");
const listBox = document.getElementById("list");
const pager = document.getElementById("pager");

let currentPage = 1;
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
  currentPage = page;
  try {
    // User: GET /api/loans/my      Admin: GET /api/loans/overdue
    const url = Session.isAdmin() ? "/api/loans/overdue" : "/api/loans/my";
    const result = await api(`${url}?page=${page}&pageSize=${PAGE_SIZE}`);
    renderLoans(result.items);
    renderPager(result);
  } catch (err) {
    showMessage(msg, err.message);
  }
}

function renderPager(r) {
  pager.replaceChildren();
  if (r.totalPages <= 1) return;
  pager.append(
    el(
      "button",
      {
        class: "small secondary",
        disabled: !r.hasPrevious,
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
        disabled: !r.hasNext,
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
    await api(`/api/loans/${loan.id}/return`, { method: "PUT" });
    showMessage(msg, `"${loan.bookTitle}" returned. Thank you!`, "success");
    loadLoans(currentPage);
  } catch (err) {
    showMessage(msg, err.message);
  }
}
