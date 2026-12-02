// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


let currentRole = localStorage.getItem("role") || "secretary";

function applyRole(role) {
    document.getElementById("rolleCss").href = "/css/" + role + ".css";
}

function changeRole(role) {
    currentRole = role;
    localStorage.setItem("role", role);
    applyRole(role);
    console.log("Role changed to: " + role);
}

document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll("[data-role]").forEach(link => {
        link.addEventListener("click", () => {
            changeRole(link.dataset.role);
        });
    });
});

// Kjører på hver side ved innlasting
applyRole(currentRole);
