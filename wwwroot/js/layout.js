// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

class Layout {
  constructor() {
    this.dvNavbar = document.getElementById("dvNavbar");
    this.setNavbar();

    this.btnLogout = document.getElementById("btnLogout");

    if (this.btnLogout) {
      this.btnLogout.addEventListener("click", (evt) => this.logoutApp(evt));
    }
  }

  async logoutApp(evt) {
    evt.preventDefault();
    try {
      let responseData = await this.makeAjaxCall("GET", "/Login/Logout");
      let userData = JSON.parse(responseData);
      if (userData.status == 200) {
        window.alert(userData.message);
        window.location.href = "/Login";
      } else {
        alert(userData.message);
      }
    } catch (err) {
      alert(err);
    }
  }

  setNavbar() {
    console.log("Navbar call");

    const nav = document.createElement("nav");
    nav.setAttribute("class", "navbar bg-body-tertiary");

    const div = document.createElement("div");
    div.setAttribute("class", "container-fluid");

    const att = document.createElement("a");
    att.setAttribute("class", "navbar-brand");
    att.innerHTML = "Leave Management";
    div.appendChild(att);

    const form = document.createElement("form");
    form.setAttribute("class", "d-flex");

    const button = document.createElement("button");
    button.setAttribute("class", "btn btn-outline-success");
    button.setAttribute("id", "btnLogout");
    button.innerText = "Logout";
    form.appendChild(button);

    div.appendChild(form);

    nav.appendChild(div);

    this.dvNavbar.appendChild(nav);
  }

  makeAjaxCall(method, url, data = null) {
    return new Promise((resolve, reject) => {
      const xhr = new XMLHttpRequest();
      xhr.open(method, url, true);
      xhr.onload = function () {
        if (xhr.status >= 200 && xhr.status <= 300) {
          try {
            resolve(xhr.responseText);
          } catch (err) {
            resolve(xhr.responseText);
          }
        } else {
          reject(
            new Error(
              `AJAX request failed with status ${xhr.status} ${xhr.statusText} `,
            ),
          );
        }
      };

      xhr.onerror = function () {
        reject(new Error("Network error or request failed.."));
      };

      xhr.setRequestHeader("Content-Type", "application/json; charset=UTF-8");
      xhr.send(data);
    });
  }
}

(() => {
  document.addEventListener("DOMContentLoaded", () => {
    const hdnField = document.querySelector(".hdn-is-authenticate").value;
    if (Number(hdnField)) {
      const layout = new Layout();
    }
  });
})();
