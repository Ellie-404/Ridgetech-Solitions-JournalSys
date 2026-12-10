// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Rolle, CSS og hjem-lenke settes nå på serveren i _Layout.cshtml, basert på innloggingen.

const idag = new Date();
const maaned = idag.getMonth(); // 0 = januar, 11 = desember
const dag = idag.getDate();

// Juletema fra 1. til 26. desember
if (maaned === 11 && dag <= 26) {
  document.body.classList.add("jul");
}



