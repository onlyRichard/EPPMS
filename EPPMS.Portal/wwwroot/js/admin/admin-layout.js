document.addEventListener("DOMContentLoaded", () => {
    const layout = document.getElementById("adminLayout");
    const toggle = document.getElementById("sidebarToggle");
    const mobile = window.matchMedia("(max-width: 640px)");
    const setCollapsed = (collapsed) => {
        layout.classList.toggle("collapsed", collapsed);
        toggle.setAttribute("aria-expanded", String(!collapsed));
    };
    if (layout && toggle) {
        let saved = false;
        try { saved = localStorage.getItem("sidebar-collapsed") === "true"; } catch (_) {}
        setCollapsed(mobile.matches || saved);
        toggle.addEventListener("click", () => {
            const collapsed = !layout.classList.contains("collapsed");
            setCollapsed(collapsed);
            if (!mobile.matches) { try { localStorage.setItem("sidebar-collapsed", String(collapsed)); } catch (_) {} }
        });
        mobile.addEventListener("change", e => { if (e.matches) setCollapsed(true); });
    }
    if (window.toastr) {
        for (const [id, type] of [["SuccessMessage","success"],["ErrorMessage","error"],["WarningMessage","warning"],["InfoMessage","info"]]) {
            const value = document.getElementById(id)?.value;
            if (value) toastr[type](value);
        }
    }
});
