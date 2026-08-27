document.addEventListener("DOMContentLoaded", () => {
    const container = document.querySelector(".employees-grid");
    container.innerHTML = "";  
    const params = new URLSearchParams(window.location.search);
    const selectedRole = params.get("role");
    if (!selectedRole) {
        container.innerHTML = `<p style="grid-column:1/-1;text-align:center;">Role not found</p>`;
        return;
    }
    const employees = JSON.parse(localStorage.getItem("employees") || "[]");
    const filtered = employees.filter(emp => emp.role === selectedRole);
    if (filtered.length === 0) {
        container.innerHTML = `
            <p style="grid-column:1/-1;text-align:center;">
                No employees found for <b>${selectedRole}</b>
            </p>`;
        return;
    }
    filtered.forEach(emp => {

        const imageSrc = emp.image ? emp.image : "emp-images/user.png";

        const card = document.createElement("div");
        card.classList.add("emp-card");
        card.innerHTML = `
            <div class="emp-header">
                <img src="${imageSrc}" class="emp-img">

                <div>
                    <div class="emp-header-h4">${emp.name} ${emp.lastname}</div>
                    <div class="role">${emp.role}</div>
                </div>
            </div>

            <div class="emp-info">

                <div class="info-row">
                    <img src="role-emp-img/people.svg">
                    <span>${emp.empNo}</span>
                </div>

                <div class="info-row">
                    <img src="role-emp-img/email-1_svgrepo.com.svg">
                    <span>${emp.email}</span>
                </div>

                <div class="info-row">
                    <img src="role-emp-img/team_svgrepo.com.svg">
                    <span>${emp.department}</span>
                </div>

                <div class="info-row">
                    <img src="role-emp-img/location.svg">
                    <span>${emp.location}</span>
                </div>

            </div>

            <div class="view-link">View →</div>
        `;

        container.appendChild(card);
    });

});