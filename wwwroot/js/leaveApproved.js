import { makeAjaxCall } from "./utility.js";

class LeaveApproved {
  constructor() {
    this.divTable = document.getElementById("divTable");
    this.populateTable();

    if (this.divTable) {
      this.divTable.addEventListener("click", (evt) => {
        let btnApproved = evt.target.closest('.btn-update');
        let btnNotApproved = evt.target.closest('.btn-not-update');

        if (btnApproved)
          this.updateLeaveDetails(evt);

        if (btnNotApproved)
          this.leaveNotApproved(evt);
      });
    }
  }

  async leaveNotApproved(e) {
    alert('not approved');

    const btnNot = e.target.closest(".btn-not-update");
    if (btnNot) {
      const currntRow = btnNot.closest("tr");
      let id = currntRow.cells[0].textContent;
      const data = {
        DetailId: id,
      };

    }
  }

  async updateLeaveDetails(e) {
    const btnApproved = e.target.closest(".btn-update");
    if (btnApproved) {
      const currntRow = btnApproved.closest("tr");
      let id = currntRow.cells[0].textContent;
      const data = {
        DetailId: id,
      };

      await makeAjaxCall(
        "POST",
        "/LeaveApproved/ApprovedLeave",
        JSON.stringify(data),
        true,
      )
        .then((response) => {
          var responseData = JSON.parse(response);
          if (responseData.status === 200) {
            this.populateTable();
            window.alert(responseData.message);
          } else {
            window.alert(responseData.message);
          }
        })
        .catch((rejected) => {
          console.log(rejected.message);
        });
    }
  }

  createLeaveTable(data) {
    this.divTable.innerHTML = "";
    if (data == null) return;
    let table = `<table id="tabLeave" class="table table-bordered table-striped table-hover">
      <thead>
        <tr>
          <th scope="col" style="display:none">Id</th>
          <th scope="col">Employee</th>    
          <th scope="col">Leave Description</th>               
          <th scope="col">From Date</th>
          <th scope="col">To Date</th>         
          <th scope="col">No of Days</th>          
          <th scope="col">Description</th>
          <th scope="col">Approved</th>
        </tr>
      </thead>
      <tbody class="table-group-divider">`;
    data.forEach((element) => {
      table +=
        `<tr>
          <th style="display:none">` +
        element.ID +
        `</th>
        <td scope="row">` +
        element.EMP_NAME +
        `</td>  
          <td scope="row">` +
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
        (!element.APPROVED_FLAG
          ? `<button type="button" class='btn btn-success btn-update'>Approve</button>
          <button type="button" class='btn btn-danger btn-not-update'>Not Approve</button>`
          : ``) +
        `</td>
        </tr>`;
    });
    table += `</tbody></table>`;

    this.divTable.innerHTML = table;
  }

  async populateTable() {
    await makeAjaxCall("GET", "/LeaveApproved/LeaveTablePopulate")
      .then((response) => {
        var responseData = JSON.parse(response);
        if (responseData.status === 200) {
          this.createLeaveTable(JSON.parse(responseData.data));
        } else {
          alert(responseData.message);
        }
      })
      .catch((rejected) => {
        console.log(rejected);
      });
  }
}

(() => {
  document.addEventListener("DOMContentLoaded", (e) => {
    let dashboard = new LeaveApproved();
  });
})();
