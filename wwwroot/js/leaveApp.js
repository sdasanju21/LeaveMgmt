class LeaveApp {
  constructor() {
    this.ddlLeave = document.getElementById("ddlLeave");
    this.dtPikFromDT = document.getElementById("dtPikFromDT");
    this.dtPikToDT = document.getElementById("dtPikToDT");
    this.btnSubmit = document.getElementById("btnSubmit");
    this.textRemark = document.getElementById("textRemark");
    this.leaveTable = document.getElementById("leaveTable");
    this.levBalTab = document.getElementById("levBalTab");

    if (this.btnSubmit) {
      this.btnSubmit.addEventListener("click", (e) => this.saveLeaveApp(e));
    }

    this.clearElement();

    this.populateLeave();

    this.populateLeaveBalance();

    this.populateTable();
  }

  async populateLeaveBalance() {
    try {
      let responseData = await this.makeAjaxCall(
        "GET",
        "/Home/LeaveBalPopulate",
      );
      let userData = JSON.parse(responseData);
      if (userData.status == 200) {
        let tabData = JSON.parse(userData.data);
        // console.log(tabData);
        this.createLeaveBalTable(tabData);
      } else {
        alert(userData.message);
      }
    } catch (err) {
      alert(err);
    }
  }

  createLeaveBalTable(data) {
    this.levBalTab.innerHTML = "";
    if (data == null) return;
    let table = `<p class="h4">Leave Balance</p>
    <table class="table table-bordered table-striped table-hover">
      <thead>
        <tr>
          <th scope="col">Leave Description</th>          
          <th scope="col">Total Leave</th>
          <th scope="col">Consumed Leave</th>          
          <th scope="col">Leave Balance</th>
        </tr>
      </thead>
      <tbody class="table-group-divider">`;
    data.forEach((element) => {
      table +=
        `<tr>
          <th scope="row">` +
        element.LEAVE +
        `</th>
          <td>` +
        element.TOTAL_LEAVE +
        `</td>
          <td>` +
        element.CONSUME_LEAVE +
        `</td>          
          <td>` +
        element.BAL_LEAVE +
        `</td>          
        </tr>`;
    });
    table += `</tbody></table>`;

    this.levBalTab.innerHTML = table;
  }

  createLeaveTable(data) {
    this.leaveTable.innerHTML = "";
    if (data == null) return;
    let table = `<table class="table table-bordered table-striped table-hover">
      <thead>
        <tr>
          <th scope="col">Leave Id</th>
          <th scope="col">Leave Description</th>          
          <th scope="col">From Date</th>
          <th scope="col">To Date</th>         
          <th scope="col">No of Days</th>          
          <th scope="col">Description</th>
          <th scope="col">Approved</th>
          <th scope="col">Approved On</th>
        </tr>
      </thead>
      <tbody class="table-group-divider">`;
    data.forEach((element) => {
      table +=
        `<tr>
          <th scope="row">` +
        element.LEAVE_ID +
        `</th>
          <td>` +
        element.LEAVE +
        `</td>          
          <td>` +
        element.DATE_FROM +
        `</td>
          <td>` +
        element.DATE_TO +
        `</td>
          <td>` +
        element.NO_OF_DAYS +
        `</td>
          <td>` +
        element.REMARKS +
        `</td>
          <td>` +
        element.APPROVED +
        `</td>
          <td>` +
        element.APPROVED_ON +
        `</td>
        </tr>`;
    });
    table += `</tbody></table>`;

    this.leaveTable.innerHTML = table;
  }

  async populateTable() {
    try {
      let responseData = await this.makeAjaxCall(
        "GET",
        "/Home/LeaveTablePopulate",
      );
      let userData = JSON.parse(responseData);
      if (userData.status == 200) {
        let tabData = JSON.parse(userData.data);
        // console.log(tabData);
        this.createLeaveTable(tabData);
      } else {
        alert(userData.message);
      }
    } catch (err) {
      alert(err);
    }
  }

  async saveLeaveApp(e) {
    e.preventDefault();

    if (this.isValidate()) {
      let noOfDays = this.dateDiff(
        this.dtPikFromDT.value,
        this.dtPikToDT.value,
      );
      let data = {
        LeaveId: this.ddlLeave.value,
        DateFrom: this.dtPikFromDT.value,
        DateTo: this.dtPikToDT.value,
        NoOfDays: noOfDays,
        Remarks: this.textRemark.value.trim(),
      };
      try {
        let isValid = await this.leaveValidate(data);
        if (isValid || isValid === undefined) {
          window.alert("Leave details already submited.");
          return;
        }
        let responseData = await this.makeAjaxCall(
          "POST",
          "/Home/SaveLeaveApplication",
          JSON.stringify(data),
        );
        let userData = JSON.parse(responseData);
        if (userData.status == 200) {
          window.alert(userData.message);
          this.populateTable();
          this.clearElement();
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

    let msDiff = edDtInMs - stDtInMs + dayInMs;

    let dayDiff = Math.round(msDiff / dayInMs);

    return dayDiff;
  }

  isValidate() {
    let _return = true;

    let leaveid = this.ddlLeave.value;

    let remark = this.textRemark.value;

    let date1 = new Date(dtPikFromDT.value);

    let date2 = new Date(dtPikToDT.value);

    if (
      !leaveid ||
      leaveid === "Select..." ||
      !remark.trim() ||
      !date1 ||
      !date2
    ) {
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

  async leaveValidate(data) {    
    try {
      let responseData = await this.makeAjaxCall(
        "POST",
        "/Home/LeaveDataValidate",
        JSON.stringify(data),
      );
      let userData = JSON.parse(responseData);
      if (userData.status == 200) {
        return userData.data;
      } else {
        return true;
      }
    } catch (err) {
      alert(err);
    }
  }

  clearElement() {
    this.dtPikFromDT.value = "";
    this.ddlLeave.value = "Select...";
    this.dtPikToDT.value = "";
    this.textRemark.value = "";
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
