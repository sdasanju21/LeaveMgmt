class LeaveApp {
  constructor() {
    this.ddlLeave = document.getElementById("ddlLeave");
    this.dtPikFromDT = document.getElementById("dtPikFromDT");
    this.dtPikToDT = document.getElementById("dtPikToDT");
    this.btnSubmit = document.getElementById("btnSubmit");
    this.textRemark = document.getElementById("textRemark");

    if (this.btnSubmit) {
      this.btnSubmit.addEventListener("click", (e) => this.saveLeaveApp(e));
    }

    this.populateLeave();
  }

  async saveLeaveApp(e) {
    e.preventDefault();

    if (this.isValidate()) {
      let noOfDays = this.dateDiff(this.dtPikFromDT.value, this.dtPikToDT.value);
      let data = {
        LeaveId: this.ddlLeave.value,
        DateFrom: this.dtPikFromDT.value,
        DateTo: this.dtPikToDT.value,
        NoOfDays: noOfDays,
        Remarks: this.textRemark.value.trim(),
      };
      try {
        let responseData = await this.makeAjaxCall(
          "POST",
          "/Home/SaveLeaveApplication",
          JSON.stringify(data),
        );
        let userData = JSON.parse(responseData);
        if (userData.status == 200) {
          window.alert(userData.message);
        } else {
          alert(userData.message);
        }
      } catch (err) {
        alert(err);
      }
    }
  }

  dateDiff(stDt, edDt) {
    let dayInMs = 24 * 60 * 60 * 1000;

    let stDtInMs = new Date(stDt).getTime();

    let edDtInMs = new Date(edDt).getTime();

    let msDiff = (edDtInMs - stDtInMs) + dayInMs;

    let dayDiff = Math.round(msDiff / dayInMs);

    return dayDiff;
  }

  isValidate() {
    let _return = true;

    let leaveid = this.ddlLeave.value;

    let remark = this.textRemark.value;

    let date1 = new Date(dtPikFromDT.value);

    let date2 = new Date(dtPikToDT.value);

    if (!leaveid || !remark.trim() || !date1 || !date2) {
      _return = false;
      window.alert("Required field should not be blank.");
    } else {
      if (date1 > date2) {
        _return = false;
        window.alert("From date is later than To Date");
      }
      if (this.dateDiff(dtPikFromDT.value, dtPikToDT.value) < 1) {
        _return = false;
        window.alert("No of Days should not less then 1.");
      }
    }
    return _return;
  }

  async populateLeave() {
    try {
      let responseData = await this.makeAjaxCall("GET", "/Home/LeavePopulate");
      let userData = JSON.parse(responseData);
      if (userData.status == 200) {
        let leaves = JSON.parse(userData.data);
        // console.log(leaves);
        leaves.forEach((element) => {
          let option = new Option(element.LEAVE_DESC, element.LEAVE_ID);
          this.ddlLeave.add(option);
        });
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
  document.addEventListener("DOMContentLoaded", () => {
    console.log("LeaveApp");

    let leave = new LeaveApp();
  });
})();
