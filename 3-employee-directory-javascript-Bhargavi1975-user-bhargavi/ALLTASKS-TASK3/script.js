const saveBtn = document.getElementById("saveBtn");
const tableBody = document.getElementById("employeeTableBody");
const addBtn = document.getElementById("addEmployeeBtn");
const popup = document.getElementById("popup");
const cancelBtn = document.getElementById("cancelBtn");
const closeIcon = document.getElementById("closeIcon");
const form = document.getElementById("employeeForm");
const confirmPopup = document.getElementById("confirmPopup");
const confirmYes = document.getElementById("confirmYes");
const confirmNo = document.getElementById("confirmNo");
const formclose = document.getElementById("formclose");
const deleteBtn = document.getElementById("deleteBtn");
const applyBtn = document.querySelector(".apply-btn");
const resetBtn = document.querySelector(".reset-btn");
const exportBtn = document.querySelector(".export-btn");
const cancelDelete = document.getElementById("cancelDelete");
const deleteModal = document.getElementById("deleteModal");

let touchedFields = {};
const storedData = JSON.parse(localStorage.getItem("employees") || "[]");
renderTable(storedData);
updateFilterCounts(storedData);
const formTitle = document.getElementById("formTitler");
let isEditMode = false;
let imageChanged = false;
let editIndex = null;
const empNoInput = Empelement("empNo");
const confirmDelete = document.getElementById("confirmDelete");
if (!localStorage.getItem("employees")) {
  localStorage.setItem("employees", JSON.stringify([]));
}

function renderTable(data) {
  const tableBody = document.getElementById("employeeTableBody");
  tableBody.innerHTML = "";
  if (data.length === 0) {
    tableBody.innerHTML = `
                <tr>
                    <td colspan="9" style="text-align:center;">No Employees Found!</td>
                </tr>
            `;
    return;
  }
  data.forEach((emp, index) => {
    const row = `
            <tr data-index="${index}">
                <td>
                    <input type="checkbox" class="row-checkbox" data-id="${emp.empNo}">
                </td>
                <td class="user-cell">
                    ${
                      emp.image
                        ? `<img src="${emp.image}" />`
                        : `<div class="avatar-circle">${getInitials(emp.name, emp.lastname)}</div>`
                    }

                    <div>
                        <div title="${emp.name} ${emp.lastname}">
                         ${emp.name} <span>${emp.lastname}</span>
                        </div>
                        <div title="${emp.email}">${emp.email}</div>
                    </div>
                </td>
 
                <td title="${emp.location || "N/A"}">${emp.location || "N/A"}</td>
                <td title="${emp.department || "N/A"}">${emp.department || "N/A"}</td>
                <td title="${emp.role || "N/A"}">${emp.role || "N/A"}</td>
                <td title="${emp.empNo}">${emp.empNo}</td>
 
                <td title="${emp.status || "N/A"}">
                    <span class="status ${emp.status?.toLowerCase()}">${emp.status || "N/A"}</span>
                </td>
 
                <td title="${emp.joinDate}">${emp.joinDate}</td>
 
                <td class="menu">
                    <img src="emp-images/dots.webp" class="menu-dots">
 
                    <div class="menu-options" style="display:none;">
                        <p class="edit">Edit</p>
                        <p class="view">View</p>
                        <p class="delete-row">Delete</p>
                    </div>
                </td>

            </tr>`;
    tableBody.innerHTML += row;
  });
}
function Empelement(id) {
  return document.getElementById(id);
}
function clearFormErrors() {
  const ids = [
    "nameError",
    "lastnameError",
    "emailError",
    "empNoDuplicateError",
    "dateError",
    "imageError",
  ];
  ids.forEach((i) => {
    const el = Empelement(i);
    if (el) el.innerText = "";
  });
}
addBtn.addEventListener("click", () => {
  isEditMode = false;
  editIndex = null;
  originalData = {};
  imageChanged = false;
  touchedFields = {};
  if (typeof resetFormCompletely === "function") {
    resetFormCompletely();
  } else {
    form.reset();
    clearFormErrors();
    Empelement("image").value = "";
  }
  const newEmpId = generateUniqueEmpNo();
  Empelement("empNo").value = newEmpId;
  Empelement("empNo").disabled = true;
  saveBtn.innerText = "Save";
  formTitle.innerText = "Add Employee";
  checkFormValidity();
  popup.style.display = "flex";
  document.body.classList.add("no-scroll");
});
function openEditForm(index) {
  const employees = JSON.parse(localStorage.getItem("employees") || "[]");
  const emp = employees[index];
  if (!emp) return;
  isEditMode = true;
  editIndex = index;
  originalData = { ...emp };
  imageChanged = false;
  touchedFields = {};
  clearFormErrors();
  Empelement("name").value = emp.name || "";
  Empelement("lastname").value = emp.lastname || "";
  Empelement("email").value = emp.email || "";
  Empelement("location").value = emp.location || "";
  Empelement("department").value = emp.department || "";
  Empelement("role").value = emp.role || "";
  Empelement("status").value = emp.status || "";
  Empelement("empNo").value = emp.empNo || "";
  Empelement("joinDate").value = emp.joinDate || "";
  Empelement("image").value = "";
  Empelement("empNo").disabled = true;
  saveBtn.innerText = "Update";
  saveBtn.disabled = true;
  formTitle.innerText = "Edit Employee";
  popup.style.display = "flex";
  document.body.classList.add("no-scroll");
}
document.addEventListener("click", (e) => {
  const target = e.target;
  if (!target) return;
  if (target.classList.contains("edit")) {
    const row = target.closest("tr");
    if (!row) return;
    openEditForm(Number(row.dataset.index));
  }
});
form.querySelectorAll("input:not(#image), select").forEach((el) => {
  el.addEventListener("blur", () => {
    touchedFields[el.id] = true;
    checkFormValidity();
  });
  el.addEventListener("input", () => {
    checkFormValidity();
  });
});
Empelement("image").addEventListener("change", function () {
  const input = this;
  const file = input.files?.[0];
  if (!file) {
    Empelement("imageError").innerText = "";
    return;
  }
  const allowedTypes = /\.(jpg|png|webp|jpeg)$/i;
  const maxSize = 5 * 1024 * 1024;
  if (!allowedTypes.test(file.name)) {
    Empelement("imageError").innerText =
      "Only JPG, PNG, or WEBP images are allowed";
    input.value = "";
    return;
  }
  if (file.size > maxSize) {
    Empelement("imageError").innerText = "Image size must be 5MB or less";
    input.value = "";
    return;
  }
  Empelement("imageError").innerText = "";
  if (isEditMode) {
    imageChanged = true;
  }
  checkFormValidity();
});
empNoInput.addEventListener("input", () => {
  touchedFields.empNo = true;
  checkFormValidity();
});
empNoInput.addEventListener("blur", () => {
  touchedFields.empNo = true;
  checkFormValidity();
});
function checkFormValidity(forceAll = false) {
  const name = Empelement("name").value.trim();
  const lastname = Empelement("lastname").value.trim();
  const email = Empelement("email").value.trim();
  const empNo = Empelement("empNo").value.trim();
  const joinDate = Empelement("joinDate").value;
  const employees = JSON.parse(localStorage.getItem("employees") || "[]");
  const gmailPattern = /^[a-zA-Z0-9._%+-]+@gmail\.(com|in)$/;
  Empelement("name").addEventListener("input", () => {
    const name = Empelement("name").value;
    let errorMsg = "";
    if (!name) {
      errorMsg = "This field is required";
    } else if (name.length > 20) {
      errorMsg = "Max 20 characters allowed";
    } else if (!/^[A-Za-z ]*$/.test(name)) {
      errorMsg = "Only alphabets allowed";
    } else if (/^\s{2,}/.test(name)) {
      errorMsg = "Cannot start with multiple spaces";
    } else if (/ {2,}/.test(name)) {
      errorMsg = "Only one space allowed";
    }
    Empelement("nameError").innerText = errorMsg;
  });
  Empelement("lastname").addEventListener("input", () => {
    const lastname = Empelement("lastname").value;
    let errorMsg = "";
    if (!lastname) {
      errorMsg = "This field is required";
    } else if (lastname.length > 20) {
      errorMsg = "Max 20 characters allowed";
    } else if (!/^[A-Za-z ]*$/.test(lastname)) {
      errorMsg = "Only alphabets allowed";
    } else if (/^\s{2,}/.test(lastname)) {
      errorMsg = "Cannot start with multiple spaces";
    } else if (/ {2,}/.test(lastname)) {
      errorMsg = "Only one space allowed";
    }
    Empelement("lastnameError").innerText = errorMsg;
  });
  Empelement("emailError").innerText =
    (touchedFields.email || forceAll) && !email
      ? "This field is required"
      : email && !gmailPattern.test(email)
        ? "Invalid email format"
        : !isEditMode && employees.some((e) => e.email === email)
          ? "Email already exists"
          : "";
  Empelement("empNoDuplicateError").innerText =
    (touchedFields.empNo || forceAll) && !empNo
      ? "This field is required"
      : (touchedFields.empNo || forceAll) && !/^\d+$/.test(empNo)
        ? "Only numbers allowed"
        : (touchedFields.empNo || forceAll) && empNo.length > 8
          ? "Max 8 digits allowed"
          : !isEditMode &&
              (touchedFields.empNo || forceAll) &&
              employees.some((e) => String(e.empNo) === empNo)
            ? "EmpNo already exists"
            : "";
  Empelement("dateError").innerText =
    (touchedFields.joinDate || forceAll) && !joinDate
      ? "This field is required"
      : "";
  const isValid =
    !Empelement("nameError").innerText &&
    !Empelement("lastnameError").innerText &&
    !Empelement("emailError").innerText &&
    !Empelement("empNoDuplicateError").innerText &&
    !Empelement("dateError").innerText &&
    !Empelement("imageError").innerText;
  let changed = true;
  const allRequiredFilled =
    name !== "" &&
    lastname !== "" &&
    email !== "" &&
    empNo !== "" &&
    joinDate !== "";
  if (isEditMode) {
    changed =
      name !== originalData.name ||
      lastname !== originalData.lastname ||
      email !== originalData.email ||
      joinDate !== originalData.joinDate ||
      Empelement("location").value !== (originalData.location ?? "") ||
      Empelement("department").value !== (originalData.department ?? "") ||
      Empelement("role").value !== (originalData.role ?? "") ||
      Empelement("status").value !== (originalData.status ?? "") ||
      imageChanged;
  }
  saveBtn.disabled = !(
    isValid &&
    allRequiredFilled &&
    (!isEditMode || changed)
  );
  return isValid;
}
form.addEventListener("submit", (e) => {
  e.preventDefault();
  checkFormValidity(true);
  if (saveBtn.disabled) return;
  const file = Empelement("image").files[0];
  if (!file) return saveEmployee(null);
  const reader = new FileReader();
  reader.onload = () => saveEmployee(reader.result);
  reader.readAsDataURL(file);
});

function resolveOtherValue(selectId, inputId) {
  const select = document.getElementById(selectId);
  const input = document.getElementById(inputId);

  if (!select) return "";

  if (select.value === "Other") {
    const typed = (input?.value || "").trim();
    if (typed) {
      addOptionBeforeOther(select, typed);
      return typed;
    }
    return "";
  }

  return select.value.trim();
}

function saveEmployee(imageData) {
  let employees = JSON.parse(localStorage.getItem("employees") || "[]");
  let oldImage = "";

  if (isEditMode && editIndex !== null) {
    oldImage = employees[editIndex]?.image || "";
  }

  const finalLocation = resolveOtherValue("location", "locationNewValue");
  const finalDept = resolveOtherValue("department", "deptNewValue");
  const finalRole = resolveOtherValue("role", "roleNewValue");

  if (finalDept) {
    loadRolesForDepartment(finalDept);
  }
  const employeeObj = {
    name: Empelement("name").value.trim(),
    lastname: Empelement("lastname").value.trim(),
    email: Empelement("email").value.trim(),
    location: finalLocation || "",
    department: finalDept || "",
    role: finalRole || "",
    empNo: isEditMode ? originalData.empNo : generateUniqueEmpNo(),
    status: Empelement("status").value,
    joinDate: Empelement("joinDate").value,
    image: imageData !== null ? imageData : oldImage,
  };

  const wasEdit = isEditMode;
  if (!isEditMode) {
    employees.push(employeeObj);
  } else {
    employees[editIndex] = employeeObj;
  }
  localStorage.setItem("employees", JSON.stringify(employees));
  if (finalLocation) {
    let locList = JSON.parse(localStorage.getItem("locationList") || "[]");
    if (!locList.includes(finalLocation)) locList.push(finalLocation);
    localStorage.setItem("locationList", JSON.stringify(locList));
  }
  if (finalDept) {
    let deptList = JSON.parse(localStorage.getItem("deptList") || "[]");
    if (!deptList.includes(finalDept)) deptList.push(finalDept);
    localStorage.setItem("deptList", JSON.stringify(deptList));
  }
  if (finalRole) {
    if (!rolesByDept[finalDept]) rolesByDept[finalDept] = [];
    if (!rolesByDept[finalDept].includes(finalRole)) {
      rolesByDept[finalDept].push(finalRole);
    }
    localStorage.setItem("rolesByDept", JSON.stringify(rolesByDept));
  }
  renderTable(employees);
  updateFilterCounts();
  popup.style.display = "none";
  showToast(
    wasEdit ? "Employee updated successfully" : "Employee added successfully",
  );
  form.reset();
  isEditMode = false;
  editIndex = null;
  originalData = {};
  imageChanged = false;
  clearFormErrors();
  saveBtn.innerText = "Save";
  saveBtn.disabled = true;
}
cancelBtn?.addEventListener("click", () => {
  if (confirmPopup) {
    confirmPopup.style.display = "flex";
  }
});
closeIcon?.addEventListener("click", () => {
  if (confirmPopup) {
    confirmPopup.style.display = "flex";
    document.body.classList.remove("no-scroll");
  }
});
confirmYes?.addEventListener("click", () => {
  if (confirmPopup && popup) {
    confirmPopup.style.display = "none";
    popup.style.display = "none";
    document.body.classList.remove("no-scroll");
    resetFormCompletely();
  }
});
confirmNo?.addEventListener("click", () => {
  if (confirmPopup) {
    confirmPopup.style.display = "none";
    document.body.classList.remove("no-scroll");
  }
});
formclose?.addEventListener("click", () => {
  if (confirmPopup) {
    confirmPopup.style.display = "none";
  }
});
let tempNewValues = {
  location: null,
  department: null,
  role: null,
};
function resetFormCompletely() {
  document.getElementById("employeeForm").reset();
  document.getElementById("nameError").innerText = "";
  document.getElementById("lastnameError").innerText = "";
  document.getElementById("emailError").innerText = "";
  document.getElementById("empNoDuplicateError").innerText = "";
  document.getElementById("dateError").innerText = "";
  document.getElementById("imageError").innerText = "";
  document.getElementById("image").value = "";
  touchedFields = {};
  tempNewValues.location = null;
  tempNewValues.department = null;
  tempNewValues.role = null;
}
document.getElementById("empNoDuplicateError").innerText = "";
document.getElementById("dateError").innerText = "";
document.getElementById("imageError").innerText = "";
const deptSelect = document.getElementById("department");
const roleSelect = document.getElementById("role");
function loadRolesForDepartment(dept) {
  roleSelect.innerHTML = `<option value="" disabled selected>--select role--</option>`;

  if (!rolesByDept[dept]) {
    rolesByDept[dept] = [];
  }
  rolesByDept[dept].forEach((role) => {
    const option = document.createElement("option");
    option.value = role;
    option.textContent = role;
    roleSelect.appendChild(option);
  });
  const other = document.createElement("option");
  other.value = "Other";
  other.textContent = "Other";
  roleSelect.appendChild(other);
}

deptSelect.addEventListener("change", () => {
  loadRolesForDepartment(deptSelect.value);
});

function ensureFilterOptionsExist(dropdownId, values) {
  const dropdown = document.getElementById(dropdownId);
  if (!dropdown) return;

  values.forEach((val) => {
    const exists = [
      ...dropdown.querySelectorAll("input[type='checkbox']"),
    ].some((cb) => cb.value === val);

    if (!exists) {
      const label = document.createElement("label");

      const checkbox = document.createElement("input");
      checkbox.type = "checkbox";
      checkbox.value = val;
      const text = document.createTextNode(` ${val} (0)`);
      label.appendChild(checkbox);
      label.appendChild(text);
      dropdown.appendChild(label);
      if (dropdownId === "locationDropdown") {
        handleDropdown("locationDropdown", "locationText", "Location");
      }
      if (dropdownId === "deptDropdown") {
        handleDropdown("deptDropdown", "deptText", "Department");
      }
      if (dropdownId === "statusDropdown") {
        handleDropdown("statusDropdown", "statusText", "Status");
      }
    }
  });
}
function updateFilterCounts(data) {
  let employees = Array.isArray(data)
    ? data
    : JSON.parse(localStorage.getItem("employees") || "[]");
  let statusCounts = { Active: 0, Inactive: 0, "N/A": 0 };
  employees.forEach((emp) => {
    let status = emp.status || "N/A";
    if (statusCounts[status] !== undefined) {
      statusCounts[status]++;
    }
  });

  document
    .querySelectorAll("#statusDropdown input[type=checkbox]")
    .forEach((cb) => {
      let count = statusCounts[cb.value] || 0;
      cb.nextSibling.textContent = ` ${cb.value} (${count})`;
      cb.disabled = count === 0;

      let deptCounts = {};
      employees.forEach((emp) => {
        let dept = emp.department || "N/A";
        deptCounts[dept] = (deptCounts[dept] || 0) + 1;
      });

      document
        .querySelectorAll("#deptDropdown input[type=checkbox]")
        .forEach((cb) => {
          let count = deptCounts[cb.value] || 0;
          cb.nextSibling.textContent = ` ${cb.value} (${count})`;
          cb.disabled = count === 0;
        });

      let locCounts = {};
      employees.forEach((emp) => {
        let loc = emp.location || "N/A";
        locCounts[loc] = (locCounts[loc] || 0) + 1;
      });

      document
        .querySelectorAll("#locationDropdown input[type=checkbox]")
        .forEach((cb) => {
          let count = locCounts[cb.value] || 0;
          cb.nextSibling.textContent = ` ${cb.value} (${count})`;
          cb.disabled = count === 0;
        });
    });
}
function getInitials(first, last) {
  if (last && last.trim() !== "") {
    return (first[0] + last[0]).toUpperCase();
  }

  return first.substring(0, 2).toUpperCase();
}
document.addEventListener("click", function (e) {
  const target = e.target;
  if (target.classList.contains("menu-dots")) {
    e.stopPropagation();
    document.querySelectorAll(".menu-options").forEach((menu) => {
      menu.style.display = "none";
    });
    const menu = target.nextElementSibling;
    if (menu) {
      menu.style.display = "block";
    }
  } else if (!target.closest(".menu-options")) {
    document.querySelectorAll(".menu-options").forEach((menu) => {
      menu.style.display = "none";
    });
  }
});
if (saveBtn) {
  saveBtn.innerText = "Save";
}

function generateUniqueEmpNo() {
  let employees = JSON.parse(localStorage.getItem("employees") || "[]");
  let existingIds = employees
    .map((emp) => parseInt(emp.empNo, 10))
    .filter((id) => !isNaN(id));
  let newId;
  do {
    newId = Math.floor(10000 + Math.random() * 90000); // random 5-digit number
  } while (existingIds.includes(newId));

  return newId.toString();
}
function updateDeleteState() {
  const checked = document.querySelectorAll(".row-checkbox:checked");
  if (checked.length > 0) {
    deleteBtn.disabled = false;
    deleteBtn.classList.add("active");
  } else {
    deleteBtn.disabled = true;
    deleteBtn.classList.remove("active");
  }
}
if (tableBody) {
  tableBody.addEventListener("change", (e) => {
    const target = e.target;
    if (target.classList.contains("row-checkbox")) {
      updateDeleteState();
    }
  });
}
function showToast(message, type = "success") {
  const toast = document.getElementById("toast");
  if (!toast) return;
  toast.innerText = message;
  toast.style.backgroundColor = type === "success" ? "#28a745" : "#dc3545";
  toast.classList.add("show");
  setTimeout(() => {
    toast.classList.remove("show");
  }, 3000);
}
const deleteText = document.getElementById("deleteText");
const defaultDeleteMessage =
  "Are you sure to delete this employee? This process can't be undone.";
const selectAll = document.getElementById("selectAll");
selectAll?.addEventListener("change", () => {
  const checkboxes = document.querySelectorAll(".row-checkbox");
  checkboxes.forEach((cb) => {
    cb.checked = selectAll.checked;
  });
  updateDeleteState();
});
deleteBtn?.addEventListener("click", () => {
  const checkboxes = document.querySelectorAll(".row-checkbox:checked");
  const count = checkboxes.length;
  if (count === 0) {
    return;
  }
  deleteText.innerText = `Do you really want to delete ${count} employee${count > 1 ? "s" : ""}? This process cannot be undone`;
  deleteModal.style.display = "flex";
  document.body.classList.add("no-scroll");
});
confirmDelete.addEventListener("click", () => {
  let employees = JSON.parse(localStorage.getItem("employees") || "[]");
  const checkedBoxes = document.querySelectorAll(".row-checkbox:checked");
  const idsToDelete = Array.from(checkedBoxes).map((cb) => cb.dataset.id);
  employees = employees.filter(
    (emp) => !idsToDelete.includes(emp.empNo.toString()),
  );
  localStorage.setItem("employees", JSON.stringify(employees));
  renderTable(employees);
  updateFilterCounts();
  deleteModal.style.display = "none";
  resetSelection();
});
cancelDelete.addEventListener("click", () => {
  deleteModal.style.display = "none";
  document.body.classList.remove("no-scroll");
  deleteText.innerText = defaultDeleteMessage;
  resetSelection();
});
function resetSelection() {
  document
    .querySelectorAll(".row-checkbox")
    .forEach((cb) => (cb.checked = false));
  selectAll.checked = false;
  deleteBtn.disabled = true;
  deleteBtn.classList.remove("active");
}
let originalEmployees = JSON.parse(localStorage.getItem("employees") || "[]");
let sortState = {
  field: null,
  order: null,
};
function removeActiveClasses() {
  document
    .querySelectorAll(".arrow-asc, .arrow-desc")
    .forEach((el) => el.classList.remove("active-sort"));
}
function setActive(element) {
  removeActiveClasses();
  element.classList.add("active-sort");
}
function sortData(field, order) {
  let sorted = [...originalEmployees];
  sorted.sort((a, b) => {
    let valA = a[field];
    let valB = b[field];
    if (field === "empNo") {
      valA = Number(valA);
      valB = Number(valB);
    } else if (field === "joinDate") {
      valA = new Date(valA);
      valB = new Date(valB);
    } else {
      valA = (valA || "").toString().toLowerCase();
      valB = (valB || "").toString().toLowerCase();
    }
    if (order === "asc") {
      if (valA > valB) return 1;
      if (valA < valB) return -1;
      return 0;
    } else {
      if (valA < valB) return 1;
      if (valA > valB) return -1;
      return 0;
    }
  });
  renderTable(sorted);
  updateFilterCounts(sorted);
}
document.querySelectorAll(".arrow-asc").forEach((btn) => {
  btn.addEventListener("click", function () {
    const field = this.parentElement.getAttribute("data-sort");
    if (sortState.field === field && sortState.order === "asc") {
      sortState = { field: null, order: null };
      renderTable(originalEmployees);
      updateFilterCounts(originalEmployees);
      removeActiveClasses();
      return;
    }
    sortState = { field, order: "asc" };
    sortData(field, "asc");
    setActive(this);
  });
});
document.querySelectorAll(".arrow-desc").forEach((btn) => {
  btn.addEventListener("click", function () {
    const field = this.parentElement.getAttribute("data-sort");
    if (sortState.field === field && sortState.order === "desc") {
      sortState = { field: null, order: null };
      renderTable(originalEmployees);
      updateFilterCounts();
      removeActiveClasses();
      return;
    }
    sortState = { field, order: "desc" };
    sortData(field, "desc");
    setActive(this);
  });
});
applyBtn.disabled = true;
resetBtn.disabled = true;
function closeAllDropdowns() {
  document.querySelectorAll(".multi-dropdown").forEach((drop) => {
    drop.style.display = "none";
  });
}
function setupDropdown(boxId, dropdownId) {
  const box = document.getElementById(boxId);
  const dropdown = document.getElementById(dropdownId);
  box.addEventListener("click", function (e) {
    e.stopPropagation();
    const isOpen = dropdown.style.display === "block";
    closeAllDropdowns();
    if (!isOpen) {
      dropdown.style.display = "block";
    }
  });
}
setupDropdown("statusBox", "statusDropdown");
setupDropdown("locationBox", "locationDropdown");
setupDropdown("deptBox", "deptDropdown");
document.addEventListener("click", function (e) {
  const isInsideFilter =
    e.target.closest("#statusBox") ||
    e.target.closest("#locationBox") ||
    e.target.closest("#deptBox") ||
    e.target.closest("#statusDropdown") ||
    e.target.closest("#locationDropdown") ||
    e.target.closest("#deptDropdown");

  if (!isInsideFilter) {
    document.querySelectorAll(".multi-dropdown").forEach((drop) => {
      drop.style.display = "none";
    });
  }
});

document.querySelectorAll(".multi-dropdown").forEach((drop) => {
  drop.addEventListener("click", function (e) {
    e.stopPropagation();
  });
});
function handleDropdown(dropdownId, textId, defaultText) {
  const dropdown = document.getElementById(dropdownId);
  const text = document.getElementById(textId);
  if (!dropdown || !text) return;
  const checkboxes = dropdown.querySelectorAll("input[type='checkbox']");
  checkboxes.forEach((cb) => {
    cb.addEventListener("change", () => {
      const checked = dropdown.querySelectorAll(
        "input[type='checkbox']:checked",
      );
      if (checked.length === 0) {
        text.innerText = defaultText;
      } else {
        text.innerText = `${checked.length} selected`;
      }
      const totalChecked = document.querySelectorAll(
        "input[type='checkbox']:checked",
      ).length;
      applyBtn.disabled = totalChecked === 0;
      resetBtn.disabled = totalChecked === 0;
    });
  });
}
handleDropdown("statusDropdown", "statusText", "Status");
handleDropdown("locationDropdown", "locationText", "Location");
handleDropdown("deptDropdown", "deptText", "Department");
applyBtn.addEventListener("click", () => {
  let employees = JSON.parse(localStorage.getItem("employees") || "[]");
  const selectedStatus = Array.from(
    document.querySelectorAll("#statusDropdown input:checked"),
  ).map((cb) => cb.value);
  const selectedLocation = Array.from(
    document.querySelectorAll("#locationDropdown input:checked"),
  ).map((cb) => cb.value);
  const selectedDept = Array.from(
    document.querySelectorAll("#deptDropdown input:checked"),
  ).map((cb) => cb.value);
  const filtered = employees.filter((emp) => {
    const statusMatch =
      selectedStatus.length === 0 || selectedStatus.includes(emp.status);
    const locationMatch =
      selectedLocation.length === 0 || selectedLocation.includes(emp.location);
    const deptMatch =
      selectedDept.length === 0 || selectedDept.includes(emp.department);
    return statusMatch && locationMatch && deptMatch;
  });
  applyCombinedFilters();
  updateFilterCounts(filtered);
});
resetBtn.addEventListener("click", () => {
  document.querySelectorAll("input[type='checkbox']").forEach((cb) => {
    cb.checked = false;
  });
  document.getElementById("statusText").innerText = "Status";
  document.getElementById("locationText").innerText = "Location";
  document.getElementById("deptText").innerText = "Department";
  applyBtn.disabled = true;
  resetBtn.disabled = true;
  const employees = JSON.parse(localStorage.getItem("employees") || "[]");
  applyCombinedFilters();

  updateFilterCounts(employees);
  document.querySelectorAll(".multi-dropdown").forEach((d) => {
    d.style.display = "none";
  });
});
function setFilterIcon(icon, src, size, cursor) {
  const img = icon;
  img.src = src;
  img.style.width = size;
  img.style.height = size;
  img.style.cursor = cursor;
}
let selectedAlpha = null;
const alphaInputs = document.querySelectorAll('input[name="alpha"]');
const filterIcon = document.getElementById("filterIcon");
alphaInputs.forEach((input) => {
  input.addEventListener("click", function () {
    let employees = JSON.parse(localStorage.getItem("employees") || "[]");
    const clickedLetter = this.id.toLowerCase();
    if (selectedAlpha === clickedLetter) {
      selectedAlpha = null;
      alphaInputs.forEach((cb) => (cb.checked = false));
      if (filterIcon) {
        setFilterIcon(filterIcon, "emp-images/filter1.jpg", "20px", "default");
      }
      applyCombinedFilters();
      // renderTable(employees);

      updateFilterCounts(employees);
      return;
    }
    selectedAlpha = clickedLetter;
    alphaInputs.forEach((cb) => (cb.checked = false));
    this.checked = true;
    const filtered = employees.filter(
      (emp) => emp.name && emp.name.toLowerCase().startsWith(clickedLetter),
    );
    applyCombinedFilters();
    // renderTable(filtered);
    updateFilterCounts(filtered);
    if (filterIcon) {
      setFilterIcon(filterIcon, "emp-images/filter.svg", "20px", "pointer");
    }
  });
});
const filterBtn = document.getElementById("filterBtn");
if (filterBtn) {
  filterBtn.addEventListener("click", function () {
    const filterIcon = document.getElementById("filterIcon");
    if (selectedAlpha !== null && filterIcon) {
      selectedAlpha = null;
      document.querySelectorAll('input[name="alpha"]').forEach((cb) => {
        cb.checked = false;
      });
      if (filterIcon) {
        setFilterIcon(filterIcon, "emp-images/filter1.jpg", "18px", "default");
      }
      let employees = JSON.parse(localStorage.getItem("employees") || "[]");
      applyCombinedFilters();
      updateFilterCounts();
    }
  });
}
function applyCombinedFilters() {
  let employees = JSON.parse(localStorage.getItem("employees") || "[]");
  let result = employees;

  if (selectedAlpha) {
    result = result.filter(
      (emp) => emp.name && emp.name.toLowerCase().startsWith(selectedAlpha),
    );
  }
  let selectedStatus = Array.from(
    document.querySelectorAll("#statusDropdown input:checked"),
  ).map((cb) => cb.value);
  let selectedLocation = Array.from(
    document.querySelectorAll("#locationDropdown input:checked"),
  ).map((cb) => cb.value);
  let selectedDept = Array.from(
    document.querySelectorAll("#deptDropdown input:checked"),
  ).map((cb) => cb.value);

  result = result.filter((emp) => {
    let statusMatch =
      selectedStatus.length === 0 ||
      selectedStatus.includes(emp.status || "N/A");
    let locationMatch =
      selectedLocation.length === 0 ||
      selectedLocation.includes(emp.location || "N/A");
    let deptMatch =
      selectedDept.length === 0 ||
      selectedDept.includes(emp.department || "N/A");
    return statusMatch && locationMatch && deptMatch;
  });
  renderTable(result);
  updateFilterCounts(result);
}
document.addEventListener("click", function (e) {
  const target = e.target;
  if (!target) return;
  if (target.classList.contains("menu-dots")) {
    e.stopPropagation();
    document.querySelectorAll(".menu-options").forEach((menu) => {
      menu.style.display = "none";
    });
    const menu = target.nextElementSibling;
    if (menu) {
      menu.style.display = "block";
    }
  } else if (!target.closest(".menu-options")) {
    document.querySelectorAll(".menu-options").forEach((menu) => {
      menu.style.display = "none";
    });
  }
});
let originalData = {};
document.addEventListener("click", function (e) {
  const target = e.target;
  if (!target) return;
  if (target.classList.contains("menu-dots")) {
    document.querySelectorAll(".menu-options").forEach((menu) => {
      menu.style.display = "none";
    });
    const menu = target.nextElementSibling;
    if (menu) {
      menu.style.display = "block";
    }
    e.stopPropagation();
  }
  if (target.classList.contains("edit")) {
    const row = target.closest("tr");
    if (!row) return;
    const index = Number(row.getAttribute("data-index"));
    openEditForm(index);
  }
  if (!target.closest(".menu")) {
    document.querySelectorAll(".menu-options").forEach((menu) => {
      menu.style.display = "none";
    });
  }
});
tableBody.addEventListener("click", function (e) {
  const target = e.target;
  if (!target) return;
  if (!target.classList.contains("view")) return;
  const row = target.closest("tr");
  if (!row) return;
  const checkbox = row.querySelector(".row-checkbox");
  const empNo = checkbox?.dataset.id;
  let employees = JSON.parse(localStorage.getItem("employees") || "[]");
  const emp = employees.find((x) => String(x.empNo) === String(empNo));
  if (!emp) return;
  document.getElementById("viewImage").src = emp.image || "emp-images/user.png";
  document.getElementById("viewName").innerText = emp.name || "";
  document.getElementById("viewlastName").innerText = emp.lastname || "";
  document.getElementById("viewEmail").innerText = emp.email || "";
  document.getElementById("viewLocation").innerText = emp.location || "N/A";
  document.getElementById("viewDept").innerText = emp.department || "N/A";
  document.getElementById("viewStatus").innerText = emp.status || "N/A";
  document.getElementById("viewRole").innerText = emp.role || "N/A";
  document.getElementById("viewEmpNo").innerText = emp.empNo || "";
  document.getElementById("viewDate").innerText = emp.joinDate || "";
  document.getElementById("viewPopup").style.display = "flex";
  document.body.classList.add("no-scroll");
  const menu = target.closest(".menu-options");
  if (menu) menu.style.display = "none";
});
document.addEventListener("DOMContentLoaded", function () {
  const closeBtn = document.getElementById("closeBtn");
  const viewPopup = document.getElementById("viewPopup");
  if (closeBtn && viewPopup) {
    closeBtn.addEventListener("click", function () {
      viewPopup.style.display = "none";
      document.body.classList.remove("no-scroll");
    });
  }
});
const viewModal = document.getElementById("viewPopup");
if (viewModal) {
  viewModal.addEventListener("click", function (e) {
    if (e.target === viewModal) {
      viewModal.style.display = "none";
    }
    document.body.classList.remove("no-scroll");
  });
}
let deleteIndex = null;
document.addEventListener("click", function (e) {
  const target = e.target;
  if (!target) return;
  if (target.classList.contains("delete-row")) {
    deleteText.innerText = defaultDeleteMessage;
    const row = target.closest("tr");
    if (!row) return;
    deleteIndex = row.rowIndex - 1;
    const deleteModal = document.getElementById("deleteModal");
    if (deleteModal) {
      deleteModal.style.display = "flex";
      document.body.classList.add("no-scroll");
    }
    document
      .querySelectorAll(".menu-options")
      .forEach((d) => (d.style.display = "none"));
  }
});
if (confirmDelete && deleteModal) {
  confirmDelete.addEventListener("click", () => {
    let employees = JSON.parse(localStorage.getItem("employees") || "[]");
    employees.splice(deleteIndex, 1);
    localStorage.setItem("employees", JSON.stringify(employees));
    renderTable(employees);
    updateFilterCounts();
    deleteModal.style.display = "none";
  });
}
if (cancelDelete && deleteModal) {
  cancelDelete.addEventListener("click", () => {
    deleteModal.style.display = "none";
  });
}
document.addEventListener("click", function (e) {
  const target = e.target;
  if (!target) return;
  if (target.classList.contains("menu-dots")) {
    const dropdownBox = target.nextElementSibling;
    if (!dropdownBox) return;
    document
      .querySelectorAll(".menu-options")
      .forEach((item) => (item.style.display = "none"));
    dropdownBox.style.display = "block";
    dropdownBox.style.visibility = "hidden";
    const rect = target.getBoundingClientRect();
    const dropdownHeight = dropdownBox.offsetHeight;
    const spaceBelow = window.innerHeight - rect.bottom;
    dropdownBox.style.top = "";
    dropdownBox.style.bottom = "";
    if (spaceBelow < dropdownHeight) {
      dropdownBox.style.bottom = "100%";
    } else {
      dropdownBox.style.top = "100%";
    }
    dropdownBox.style.visibility = "visible";
  }
  if (!target.closest(".menu")) {
    document
      .querySelectorAll(".menu-options")
      .forEach((item) => (item.style.display = "none"));
  }
});
const sidebar = document.getElementById("sidebar");
const collapseBtn = document.getElementById("collapseBtn");
const logo = document.getElementById("mainLogo");
if (collapseBtn && sidebar && logo) {
  collapseBtn.addEventListener("click", () => {
    sidebar.classList.toggle("mini-sidebar");
    if (sidebar.classList.contains("mini-sidebar")) {
      logo.src = "emp-images/only-logo.jpeg";
    } else {
      logo.src = "left-side section/TezoLogo.png";
    }
  });
}
const dropdownConfig = [
  {
    selectId: "location",
    boxId: "locationAddBox",
    inputId: "locationNewValue",
    addBtnId: "addLocationBtn",
    storageKey: "locationList",
    filterId: "locationDropdown",
  },
  {
    selectId: "department",
    boxId: "deptAddBox",
    inputId: "deptNewValue",
    addBtnId: "addDeptBtn",
    storageKey: "deptList",
    filterId: "deptDropdown",
  },
  {
    selectId: "role",
    boxId: "roleAddBox",
    inputId: "roleNewValue",
    addBtnId: "addRoleBtn",
  },
];
dropdownConfig.forEach((cfg) => {
  let saved = JSON.parse(localStorage.getItem(cfg.storageKey) || "[]");
  const select = document.getElementById(cfg.selectId);
  [...select.options].forEach((opt) => {
    if (opt.value !== "" && opt.value !== "Other") opt.remove();
  });
  if (![...select.options].some((o) => o.value === "Other")) {
    const other = document.createElement("option");
    other.value = "Other";
    other.textContent = "Other";
    select.appendChild(other);
  }
  saved.forEach((item) => {
    if (!valueExists(select, item)) {
      addOptionBeforeOther(select, item);
    }
  });
});
dropdownConfig.forEach((cfg) => {
  const select = document.getElementById(cfg.selectId);
  const addBox = document.getElementById(cfg.boxId);

  select.addEventListener("change", () => {
    addBox.style.display = select.value === "Other" ? "flex" : "none";
  });
});
dropdownConfig.forEach((cfg) => {
  const addBtn = document.getElementById(cfg.addBtnId);
  const input = document.getElementById(cfg.inputId);
  const select = document.getElementById(cfg.selectId);

  addBtn.addEventListener("click", () => {
    const val = input.value.trim();
    if (!val) return;
    if (valueExists(select, val)) {
      showToast("Value already exists!", "error");
      return;
    }
    if (cfg.selectId === "role") {
      const dept = deptSelect.value;
      if (!dept) {
        showToast("Please select department first", "error");
        return;
      }
      tempNewValues.role = val;
      addOptionBeforeOther(select, val);

      input.value = "";
      document.getElementById(cfg.boxId).style.display = "none";
      return;
    }

    if (cfg.selectId === "location") {
      tempNewValues.location = val;
    }
    if (cfg.selectId === "department") {
      tempNewValues.department = val;

      addOptionBeforeOther(select, val);
      loadRolesForDepartment(val);
      roleSelect.value = "";
      input.value = "";
      document.getElementById(cfg.boxId).style.display = "none";
      return;
    }
    addOptionBeforeOther(select, val);

    input.value = "";
    document.getElementById(cfg.boxId).style.display = "none";
  });
});
if (exportBtn) {
  exportBtn.onclick = function () {
    const rows = document.querySelectorAll("tbody tr");

    if (
      rows.length === 0 ||
      (rows.length === 1 && rows[0].innerText.includes("No Employees Found"))
    ) {
      showToast("No data found to export!", "error");
      return;
    }
    const csv = [];
    const headers = [
      "User",
      "Email",
      "Location",
      "Department",
      "Role",
      "Emp No",
      "Status",
      "Join Date",
    ];
    csv.push(headers.join(","));
    rows.forEach((row) => {
      const cols = row.querySelectorAll("td");
      const userCell = cols[1].innerText.trim().split("\n");
      const name = userCell[0] || "";
      const email = userCell[1] || "";
      const rowData = [
        name,
        email,
        cols[2].innerText.trim(),
        cols[3].innerText.trim(),
        cols[4].innerText.trim(),
        cols[5].innerText.trim(),
        cols[6].innerText.trim(),
        cols[7].innerText.trim(),
      ];
      csv.push(rowData.join(","));
    });
    downloadCSV(csv.join("\n"));
  };
}
function downloadCSV(data) {
  const blob = new Blob([data], { type: "text/csv" });
  const url = URL.createObjectURL(blob);
  const a = document.createElement("a");
  a.href = url;
  a.download = "employees.csv";
  document.body.appendChild(a);
  a.click();
  document.body.removeChild(a);
}

function normalize(val) {
  return (val || "").trim().toLowerCase();
}
function valueExists(select, value) {
  return [...select.options].some(
    (opt) => normalize(opt.value) === normalize(value),
  );
}
function addOptionBeforeOther(select, value) {
  const option = document.createElement("option");
  option.value = value;
  option.textContent = value;
  const otherOption = [...select.options].find((opt) => opt.value === "Other");
  if (otherOption) select.insertBefore(option, otherOption);
  else select.appendChild(option);
  select.value = value;
}
let rolesByDept = JSON.parse(localStorage.getItem("rolesByDept")) || {
  CSE: ["System Designer", "Developer", "Tester"],
  "Product Engg": ["Product Analyst", "Product Manager", "UI/UX Designer"],
  mech: ["Mechanical Engineer", "CAD Designer"],
  HR: ["HR Manager", "Recruiter", "HR Executive"],
  Developer: ["Frontend Developer", "Backend Developer"],
};
localStorage.setItem("rolesByDept", JSON.stringify(rolesByDept));
let savedDepts = JSON.parse(localStorage.getItem("deptList") || "[]");
savedDepts.forEach((d) => {
  let opt = document.createElement("option");
  opt.value = d;
  opt.textContent = d;
  document.getElementById("department").appendChild(opt);
});
let savedLocations = JSON.parse(localStorage.getItem("locationList") || "[]");

savedLocations.forEach((l) => {
  let opt = document.createElement("option");
  opt.value = l;
  opt.textContent = l;
  document.getElementById("location").appendChild(opt);
});
document.addEventListener("DOMContentLoaded", () => {
  const searchInput = document.querySelector(".search-box-input");
  if (!searchInput) return;
  function searchEmployees(query) {
    const employees = JSON.parse(localStorage.getItem("employees") || "[]");
    if (!query) {
      renderTable(employees);
      updateFilterCounts(employees);
      return;
    }
    const q = query.toLowerCase();
    const filtered = employees.filter(
      (emp) =>
        (emp.name || "").toLowerCase().startsWith(q) ||
        (emp.lastname || "").toLowerCase().startsWith(q) ||
        (emp.email || "").toLowerCase().startsWith(q) ||
        (emp.location || "").toLowerCase().startsWith(q) ||
        (emp.department || "").toLowerCase().startsWith(q) ||
        (emp.role || "").toLowerCase().startsWith(q) ||
        (emp.status || "").toLowerCase().startsWith(q) ||
        String(emp.empNo || "")
          .toLowerCase()
          .startsWith(q) ||
        (emp.joinDate || "").toLowerCase().startsWith(q),
    );

    renderTable(filtered);
    updateFilterCounts(filtered);
  }
  searchInput.addEventListener("input", () => {
    searchEmployees(searchInput.value.trim());
  });
});
export {};
