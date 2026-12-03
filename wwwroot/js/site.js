// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.


let currentRole = localStorage.getItem("role");
let elementID = (id) => document.getElementById(id);

// Funksjon for å endre CSS basert på rollen
function applyRole(role) {
    if (!role || role === "null") {
        return;
    }

    const css = elementID("rolleCss");

    if (css) {
        css.href = "/css/" + role + ".css";
    }
}

//TODO: midlertidig Funksjon for å endre rolle og lagre den i localStorage
function changeRole(role) {
    currentRole = role;
    localStorage.setItem("role", role);
    applyRole(role);
    console.log("Role changed to: " + role);
}

//TODO: midlertidig løsning for å endre rolle uten å måtte logge inn. 
document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll("[data-role]").forEach(link => {
        link.addEventListener("click", () => {
            changeRole(link.dataset.role);
        });
    });
});

applyRole(currentRole);

function loggOut() {
    localStorage.removeItem("role");
    currentRole = null;

    checkRole();

    window.location.href = "/Login";
}

function checkRole() {
    const homeLink = elementID("homeLink");

    if (!homeLink) {
        console.log("Fant ikke homeLink");
        return;
    }

    if (currentRole === "null" || currentRole === null) {
        homeLink.href = "/Login";
    }
    else if (currentRole === "admin") {
        homeLink.href = "/Admin/MainPageAdmin";
    }
    else if (currentRole === "doctor") {
        homeLink.href = "/Lege/MainPageDR";
    }
    else if (currentRole === "secretary") {
        homeLink.href = "/Receptionist/MainPageReceptionist";
    }

    console.log("Current role:", currentRole);
    console.log("Updated href:", homeLink.href);
}

document.addEventListener("DOMContentLoaded", function () {
    checkRole();
});