document.addEventListener("DOMContentLoaded", () => {
    console.log("sidebar.js loaded");

    const sidebar = document.getElementById("sidebar");
    const collapseBtn = document.getElementById("collapseBtn");
    const logo = document.getElementById("mainLogo");

    console.log("sidebar:", sidebar);
    console.log("collapseBtn:", collapseBtn);
    console.log("logo:", logo);

    if (!sidebar || !collapseBtn || !logo) return;

    collapseBtn.addEventListener("click", () => {
        sidebar.classList.toggle("mini-sidebar");

        if (sidebar.classList.contains("mini-sidebar")) {
            logo.src = "emp-images/only-logo.jpeg";
        } else {
            logo.src = "left-side section/TezoLogo.png";
        }
    });
});
