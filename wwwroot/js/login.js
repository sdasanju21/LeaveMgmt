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
      let responseData = await this.makeAjaxCall(
        "POST",
        "Login/GetAuthenticate",
        JSON.stringify(user),
      );
      let userData = JSON.parse(responseData);
      if (userData.status == 200) {
        if (userData.data === "A") {
          window.location.href = "Home";
        } else {
          window.location.href = "Home/Dashboard";
        }
      } else {
        alert(userData.message);
      }
    } catch (err) {
      alert(err);
    }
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
  document.addEventListener("DOMContentLoaded", (event) => {
    const login = new Login("btnSignin", "password", "userId");
    console.log("Hi.....");
  });
})();
