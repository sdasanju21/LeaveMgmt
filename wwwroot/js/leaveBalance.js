import { makeAjaxCall } from "./utility.js";

class LeaveBalance {
    constructor() {
        this.ddlEmp = document.getElementById('ddlEmp');
        this.levBalTab = document.getElementById('levBalTab');

        if (this.ddlEmp) {
            this.ddlEmp.addEventListener('change', (evt) => this.populateLeaveBalance());
        }

        this.populateEmpDropdown();
        this.populateLeaveBalance();
    }

    async populateEmpDropdown() {
        try {
            let responseData = await makeAjaxCall("GET", "/LeaveBal/GetEmployeeDropdown");
            let userData = JSON.parse(responseData);
            if (userData.status == 200) {
                let data = JSON.parse(userData.data);
                // console.log(data);
                data.forEach((element) => {
                    let option = new Option(element.EMP_NAME, element.EMP_ID);
                    this.ddlEmp.add(option);
                });
            } else {
                alert(userData.message);
            }
        } catch (err) {
            alert(err);
        }
    }

    async populateLeaveBalance() {
        let data = {
            EmpId: this.ddlEmp.value
        };
        try {
            let responseData = await makeAjaxCall("POST", "/LeaveBal/LeaveBalPopulate", JSON.stringify(data));
            let userData = JSON.parse(responseData);
            if (userData.status == 200) {
                let tabData = JSON.parse(userData.data);
                this.createBalanceTable(tabData);
            } else {
                alert(userData.message);
            }
        } catch (err) {
            alert(err);
        }
    }


    createBalanceTable(data) {
        this.levBalTab.innerHTML = "";
        if (data == null) return;
        let table = `<p class="h4">Leave Balance</p>
        <table class="table table-bordered table-striped table-hover">
        <thead>
            <tr>
            <th scope="col" style="display:none">EmpId</th>
            <th scope="col" style="display:none">LeaveId</th>
            <th scope="col">Employee Name</th>
            <th scope="col">Financial Year</th>
            <th scope="col">Leave Description</th>          
            <th scope="col">Total Leave</th>
            <th scope="col">Consumed Leave</th>          
            <th scope="col">Leave Balance</th>
            </tr>
        </thead>
        <tbody class="table-group-divider">`;
        data.forEach((element) => {
            table +=
                `<tr><th scope="row" style="display:none">` +
                element.EMP_ID +
                `</th><th scope="row" style="display:none">` +
                element.LEAVE_ID +
                `</th><td scope="row">` +
                element.EMP_NAME +
                `</td><td scope="row">` +
                element.FIN_YEAR +
                `</td><td scope="row">` +
                element.LEAVE +
                `</td><td>` +
                element.TOTAL_LEAVE +
                `</td><td>` +
                element.CONSUME_LEAVE +
                `</td><td>` +
                element.BAL_LEAVE +
                `</td>          
        </tr>`;
        });
        table += `</tbody></table>`;

        this.levBalTab.innerHTML = table;
    }
}


(() => {
    document.addEventListener('DOMContentLoaded', () => {
        const leaveBal = new LeaveBalance();
    })
})();