import { makeAjaxCall } from "./utility.js";

class Login {
  constructor(buttonId, password, userId) {
    this.actionbutton = document.getElementById(buttonId);
    this.elementPassword = document.getElementById(password);
    this.elementUserId = document.getElementById(userId);

    if (this.actionbutton && this.elementPassword && this.elementUserId) {
      this.actionbutton.addEventListener(
        "click",
        this.authentication.bind(this),
      );
    }
  }

  async authentication() {
    let user = {
      UserId: this.elementUserId.value,
      Password: this.elementPassword.value,
    };
    try {
      let responseData = await makeAjaxCall(
        "POST",
        "Login/GetAuthenticate",
        JSON.stringify(user),
      );
      let userData = JSON.parse(responseData);
      if (userData.status == 200) {
        if (userData.data === "A") {
          window.location.href = "Home/Dashboard";
        } else {
          window.location.href = "Home";
        }
      } else {
        alert(userData.message);
      }
    } catch (err) {
      alert(err);
    }
  }
}

(() => {
  document.addEventListener("DOMContentLoaded", (event) => {
    const login = new Login("btnSignin", "password", "userId");
    console.log("Hi.....");
  });
})();
