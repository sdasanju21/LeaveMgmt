import { makeAjaxCall } from "./utility.js";

class Layout {
  constructor() {
    this.dvNavbar = document.getElementById("dvNavbar");    

    this.populateNavBar();
  }

  async logoutApp() {
    try {
      let responseData = await makeAjaxCall("GET", "/Login/Logout");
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

  async populateNavBar() {
    try {
      let responseData = await makeAjaxCall("GET", "/Login/GetRolePrivilege");
      let userData = JSON.parse(responseData);
      if (userData.status == 200) {
        this.layoutInitialize(JSON.parse(userData.data));
        // this.layoutNav();
      } else {
        alert(userData.message);
      }
    } catch (err) {
      alert(err);
    }
  }

  layoutInitialize(data) {
    let navMenu = `<nav class="navbar navbar-expand-lg bg-body-tertiary">
      <div class="container-fluid">
        <a class="navbar-brand" href="#">HRMS</a>
        <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#navbarScroll" aria-controls="navbarScroll" aria-expanded="false" aria-label="Toggle navigation">
          <span class="navbar-toggler-icon"></span>
        </button>
        <div class="collapse navbar-collapse" id="navbarScroll">
          <ul class="navbar-nav me-auto my-2 my-lg-0 navbar-nav-scroll" style="--bs-scroll-height: 100px;">
            <li class="nav-item dropdown">
              <a class="nav-link dropdown-toggle" href="#" role="button" data-bs-toggle="dropdown" aria-expanded="false">
                Menu
              </a>
              <ul class="dropdown-menu">`;
    if (data[0].USER_TYPE === "A") {
      navMenu += `<li><a class="dropdown-item" href="/Home">Dashboard</a></li>
                      <li><hr class="dropdown-divider"></li>`;
    }
    if (data[0].USER_TYPE === "A") {
      navMenu += `<li><a class="dropdown-item" href="/Employee">Employee Master</a></li>
                <li><hr class="dropdown-divider"></li>`;
    }
    if (data[0].USER_TYPE === "U" || data[0].USER_TYPE === "M") {
      navMenu += `<li><a class="dropdown-item" href="/Attendence">Attendance</a></li>
                <li><hr class="dropdown-divider"></li>`;
    }
    if (data[0].USER_TYPE === "U" || data[0].USER_TYPE === "M") {
      navMenu += `<li><a class="dropdown-item" href="/LeaveApp">Leave Application</a></li>
                <li><hr class="dropdown-divider"></li>`;
    }
    if (data[0].USER_TYPE === "M" || data[0].USER_TYPE === "A") {
      navMenu += `<li><a class="dropdown-item" href="/LeaveApproved">Leave Approval</a></li>
                <li><hr class="dropdown-divider"></li>`;
    }
    if (data[0].USER_TYPE === "M" || data[0].USER_TYPE === "A") {
      navMenu += `<li><a class="dropdown-item" href="/LeaveBal">Leave Balance</a></li>`;
    }
    navMenu += `</ul>
            </li>
          </ul>
          <div class="d-flex">
            <span class="h5 px-5">Welcome ${data[0].USER_NAME}</span>
           <button class="btn btn-outline-success btn-logout">Logout</button>
          </div>
        </div>
      </div>
    </nav>`;

    this.dvNavbar.innerHTML = navMenu;

    this.btnLogout = document.getElementsByClassName("btn-logout");
    if (this.btnLogout[0]) {
      this.btnLogout[0].addEventListener("click", (evt) => this.logoutApp());
    }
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
