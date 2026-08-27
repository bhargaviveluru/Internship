const rolesGrid = document.querySelector(".roles-grid");
const addRoleBtn = document.querySelector(".add-role-btn");
const rolePopup = document.getElementById("addRolePopup");
const closeRolePopup = document.getElementById("closeRolePopup");
const roleNameInput = document.getElementById("roleNameInput");
const roleDeptSelect = document.getElementById("roleDeptSelect");
const roleLocSelect = document.getElementById("roleLocSelect");
const deptNewBox = document.getElementById("deptNewBox");
const deptNewInput = document.getElementById("deptNewInput");
const addDeptBtn = document.getElementById("addDeptBtn");
const locNewBox = document.getElementById("locNewBox");
const locNewInput = document.getElementById("locNewInput");
const addLocBtn = document.getElementById("addLocBtn");
const saveRoleBtn = document.getElementById("saveRoleBtn");
document.addEventListener("DOMContentLoaded", () => {
    const rolesGrid = document.querySelector(".roles-grid");
    const employees = JSON.parse(localStorage.getItem("employees") || "[]");
    const roleMaster = JSON.parse(localStorage.getItem("roleMaster") || "[]");
    rolesGrid.innerHTML = "";
    if (roleMaster.length === 0 && employees.length === 0) {
        rolesGrid.innerHTML = `<p style="grid-column:1/-1;text-align:center;">No roles found</p>`;
        return;
    }
    const roleGroups = {};
    employees.forEach(emp => {
        const role = emp.role || "Unknown";

        if (!roleGroups[role]) {
            roleGroups[role] = [];
        }

        roleGroups[role].push(emp);
    });

    roleMaster.forEach(r => {
        if (!roleGroups[r.role]) {

            roleGroups[r.role] = [];
        }

        if (!roleGroups[r.role]._meta) {
            roleGroups[r.role]._meta = {
                department: r.department,
                location: r.location
            };
        }
    });


    Object.keys(roleGroups).forEach(role => {
        const empList = roleGroups[role];
        let department = empList[0]?.department || roleGroups[role]._meta?.department || "N/A";
        let location = empList[0]?.location || roleGroups[role]._meta?.location || "N/A";

        const images = empList.slice(0, 5).map(emp =>
            emp.image ? emp.image : "emp-images/user.png"
        );

        const extra = empList.length > 5 ? `${empList.length - 5}+` : "";

        const card = document.createElement("div");
        card.classList.add("role-card");

        card.innerHTML = `
            <div class="role-top">
                <h3 class="role-card-h3">${role}</h3>
                <img src="roles-img/edit.svg" class="edit-icon">
            </div>

            <div class="role-info">

                <div class="row">
                    <div class="left">
                        <img src="roles-img/team_svgrepo.com.svg">
                        <span>Department</span>
                    </div>
                    <div class="right">${department}</div>
                </div>

                <div class="row">
                    <div class="left">
                        <img src="roles-img/location.svg">
                        <span>Location</span>
                    </div>
                    <div class="right">${location}</div>
                </div>

                <div class="row">
                    <div class="left">
                        <span>Total Employees</span>
                    </div>
                    <div class="right employees">
                        ${images.map(img =>
            `<img src="${img}" class="empi-img">`
        ).join("")}

                        ${extra ? `<span class="extra-count">${extra}</span>` : ""}
                    </div>
                </div>

            </div>

            <div class="view-link">
                <a href="role-details.html?role=${encodeURIComponent(role)}" class="view-link-a">
                    View all Employees →
                </a>
            </div>
        `;

        rolesGrid.appendChild(card);
    });
});

addRoleBtn.addEventListener("click", () => {
    loadDeptLocOptions();
    rolePopup.style.display = "flex";
    document.body.classList.add("no-scroll");
});
closeRolePopup.addEventListener("click", () => {
    rolePopup.style.display = "none";
    document.body.classList.remove("no-scroll")
});
function loadDeptLocOptions() {
    let deptList = JSON.parse(localStorage.getItem("deptList") || "[]");
    let locList = JSON.parse(localStorage.getItem("locationList") || "[]");
    roleDeptSelect.innerHTML = deptList.map(d => `<option value="${d}">${d}</option>`).join("") +
        `<option value="Other">Other</option>`;
    roleLocSelect.innerHTML = locList.map(l => `<option value="${l}">${l}</option>`).join("") +
        `<option value="Other">Other</option>`;
}
roleDeptSelect.addEventListener("change", () => {
    deptNewBox.style.display = roleDeptSelect.value === "Other" ? "block" : "none";
});

roleLocSelect.addEventListener("change", () => {
    locNewBox.style.display = roleLocSelect.value === "Other" ? "block" : "none";
});

addDeptBtn.addEventListener("click", () => {
    const val = deptNewInput.value.trim();
    if (!val) return;
    let list = JSON.parse(localStorage.getItem("deptList") || "[]");
    if (!list.includes(val)) list.push(val);
    localStorage.setItem("deptList", JSON.stringify(list));
    loadDeptLocOptions();
    roleDeptSelect.value = val;
    deptNewBox.style.display = "none";
});
addLocBtn.addEventListener("click", () => {
    const val = locNewInput.value.trim();
    if (!val) return;
    let list = JSON.parse(localStorage.getItem("locationList") || "[]");
    if (!list.includes(val)) list.push(val);
    localStorage.setItem("locationList", JSON.stringify(list));
    loadDeptLocOptions();
    roleLocSelect.value = val;
    locNewBox.style.display = "none";
});
saveRoleBtn.addEventListener("click", () => {

    let roleName = roleNameInput.value.trim();
    let dept = roleDeptSelect.value;
    let loc = roleLocSelect.value;

    if (dept === "Other") dept = deptNewInput.value.trim();
    if (loc === "Other") loc = locNewInput.value.trim();

    if (!roleName || !dept || !loc) {
        alert("Fill all fields!");
        return;
    }

    let deptList = JSON.parse(localStorage.getItem("deptList") || "[]");
    if (!deptList.includes(dept)) deptList.push(dept);
    localStorage.setItem("deptList", JSON.stringify(deptList));
    let locList = JSON.parse(localStorage.getItem("locationList") || "[]");
    if (!locList.includes(loc)) locList.push(loc);
    localStorage.setItem("locationList", JSON.stringify(locList));
    let rolesByDept = JSON.parse(localStorage.getItem("rolesByDept") || "{}");
    if (!rolesByDept[dept]) rolesByDept[dept] = [];
    if (!rolesByDept[dept].includes(roleName)) rolesByDept[dept].push(roleName);
    localStorage.setItem("rolesByDept", JSON.stringify(rolesByDept));
    location.reload();
});
saveRoleBtn.addEventListener("click", () => {
    let roleName = roleNameInput.value.trim();
    let dept = roleDeptSelect.value;
    let loc = roleLocSelect.value;
    if (dept === "Other") dept = deptNewInput.value.trim();
    if (loc === "Other") loc = locNewInput.value.trim();
    if (!roleName || !dept || !loc) {
        alert("Please fill all fields!");
        return;
    }
    let deptList = JSON.parse(localStorage.getItem("deptList") || "[]");
    if (!deptList.includes(dept)) deptList.push(dept);
    localStorage.setItem("deptList", JSON.stringify(deptList));
    let locList = JSON.parse(localStorage.getItem("locationList") || "[]");
    if (!locList.includes(loc)) locList.push(loc);
    localStorage.setItem("locationList", JSON.stringify(locList));
    let rolesByDept = JSON.parse(localStorage.getItem("rolesByDept") || "{}");
    if (!rolesByDept[dept]) rolesByDept[dept] = [];
    if (!rolesByDept[dept].includes(roleName)) {
        rolesByDept[dept].push(roleName);
    }
    localStorage.setItem("rolesByDept", JSON.stringify(rolesByDept));
    let rm = JSON.parse(localStorage.getItem("roleMaster") || "[]");
    let exists = rm.some(r => r.role === roleName);
    if (!exists) {
        rm.push({
            role: roleName,
            department: dept,
            location: loc
        });
    }

    localStorage.setItem("roleMaster", JSON.stringify(rm));
    rolePopup.style.display = "none";
    document.body.classList.remove("no-scroll");
    showToast("Role added successfully!");

    location.reload();
});
function showToast(message) {
    const toast = document.getElementById("toast");
    toast.innerText = message;
    toast.className = "toast show";
    setTimeout(() => {
        toast.className = toast.className.replace("show", "");
    }, 3000);
}