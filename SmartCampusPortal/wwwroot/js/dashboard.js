async function loadDashboard() {
    const rows = document.getElementById("recentRows");
    try {
        const [summaryResponse, listResponse] = await Promise.all([
            fetch("/api/ServiceApi/Summary"),
            fetch("/api/ServiceApi")
        ]);
        if (!summaryResponse.ok || !listResponse.ok) throw new Error("API request failed");
        const summary = await summaryResponse.json();
        const requests = await listResponse.json();

        document.getElementById("total").textContent = summary.total;
        document.getElementById("pending").textContent = summary.pending;
        document.getElementById("inprogress").textContent = summary.inProgress;
        document.getElementById("completed").textContent = summary.completed;

        rows.innerHTML = "";
        requests.slice(0, 6).forEach(r => {
            const tr = document.createElement("tr");
            const values = [
                r.studentName, r.serviceType, r.priority, r.status,
                new Date(r.requestDate).toLocaleDateString()
            ];
            values.forEach((value, i) => {
                const td = document.createElement("td");
                td.textContent = value ?? "";
                if (i === 2) {
                    const pill = document.createElement("span");
                    pill.className = "pill " + String(value).toLowerCase();
                    pill.textContent = value;
                    td.textContent = "";
                    td.appendChild(pill);
                }
                if (i === 3) {
                    const pill = document.createElement("span");
                    pill.className = "status-pill";
                    pill.textContent = value;
                    td.textContent = "";
                    td.appendChild(pill);
                }
                tr.appendChild(td);
            });
            rows.appendChild(tr);
        });
        if (requests.length === 0) rows.innerHTML = '<tr><td colspan="5" class="muted">No requests found. Create the first request.</td></tr>';
    } catch (error) {
        rows.innerHTML = '<tr><td colspan="5" class="muted">Could not load dashboard data. Check database setup and API.</td></tr>';
        console.error(error);
    }
}
document.addEventListener("DOMContentLoaded", loadDashboard);
