// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


let currentRole = "secretary"; // Default role

function changeRole(role) {
    currentRole = role;
    document.getElementById("rolleCss").href = "/css/" + role + ".css";
    console.log("Role changed to: " + role);
}