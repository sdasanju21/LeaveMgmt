import { makeAjaxCall } from "./utility.js";

class Employee {
    constructor() {

        this.empName = document.getElementById('empName');
        this.empDesig = document.getElementById('empDesig');
        this.empEmail = document.getElementById('empEmail');
        this.ddlEmpRole = document.getElementById('ddlEmpRole');
        this.empSalary = document.getElementById('empSalary');
        this.dtpikDOB = document.getElementById('dtpikDOB');
        this.dtpikDOJ = document.getElementById('dtpikDOJ');
        this.ddlReportTo = document.getElementById('ddlReportTo');
        this.hdnEmpId = document.getElementById('hdnEmpId');
        this.hdnFormMode = document.getElementById('hdnFormMode');

        this.btnSubmit = document.getElementById('btnSubmit');

        this.empTable = document.getElementById('empTable');

        if (this.btnSubmit) {
            this.btnSubmit.addEventListener('click', (e) => this.save(e));
        }

        if (this.empTable) {
            this.empTable.addEventListener('click', (evt) => {
                let btnEdit = evt.target.closest('.btn-edit');
                let btnDelete = evt.target.closest('.btn-delete');

                if (btnEdit)
                    this.editEmployee(evt);

                if (btnDelete)
                    this.DeleteEmployee(evt);
            });
        }

        this.populateManager();

        this.populateEmpTable();
    }

    editEmployee(e) {
        this.clearElement();
        let row = e.target.closest('tr');

        this.empName.value = row.cells[1].innerText;
        this.empDesig.value = row.cells[2].innerText;
        this.empEmail.value = row.cells[5].innerText;
        this.ddlEmpRole.value = row.cells[9].innerText;
        this.empSalary.value = row.cells[6].innerText;
        this.dtpikDOB.value = row.cells[3].innerText.split('T')[0];
        this.dtpikDOJ.value = row.cells[4].innerText.split('T')[0];
        this.ddlReportTo.value = row.cells[7].innerText;
        this.hdnEmpId.value = row.cells[0].innerText;
        this.hdnFormMode.value = "U";

    }

    isValidate(ind) {
        let _return = true;

        if (ind === 'U') {
            let id = this.hdnEmpId.value;
            if (!id) {
                window.alert('Required field should not be blank.');
                _return = false;
                return _return;
            }
        }

        let name = this.empName.value.trim();
        let desig = this.empDesig.value.trim();
        let email = this.empEmail.value.trim();
        let role = this.ddlEmpRole.value.trim();
        let salary = this.empSalary.value.trim();
        let dob = new Date(this.dtpikDOB.value);
        let doj = new Date(this.dtpikDOJ.value);
        let report = this.ddlReportTo.value.trim();

        if (
            !name || !desig || !email || role === "Choose..." ||
            !salary || !dob || !doj || report === "Choose..."
        ) {
            _return = false;
            window.alert("Required field should not be blank.");
        } else {
            if (dob > doj) {
                _return = false;
                window.alert("From date is later than To Date");
            }
        }
        return _return;
    }

    save(evt) {
        let mode = this.hdnFormMode.value;
        if (mode === "I")
            this.saveEmployee();
        else if (mode === "U")
            this.UpdateEmployee();
    }

    async saveEmployee() {
        if (this.isValidate(this.hdnFormMode.value)) {
            let data = {
                EmpName: this.empName.value.trim(),
                EmpRole: this.ddlEmpRole.value.trim(),
                Dob: this.dtpikDOB.value.trim(),
                Doj: this.dtpikDOJ.value.trim(),
                Email: this.empEmail.value.trim(),
                Designation: this.empDesig.value.trim(),
                Salary: this.empSalary.value.trim(),
                ManagerId: this.ddlReportTo.value.trim()
            };
            try {

                let responseData = await makeAjaxCall(
                    "POST",
                    "/Employee/SaveEmp",
                    JSON.stringify(data),
                );
                let userData = JSON.parse(responseData);
                if (userData.status == 200) {
                    window.alert(userData.message);
                    this.populateEmpTable();
                    this.clearElement();
                } else {
                    alert(userData.message);
                }
            } catch (err) {
                alert(err);
            }
        }
    }

    async UpdateEmployee() {
        // alert('save method');
        if (this.isValidate(this.hdnFormMode.value)) {

            let data = {
                EmpId: this.hdnEmpId.value.trim(),
                EmpName: this.empName.value.trim(),
                EmpRole: this.ddlEmpRole.value.trim(),
                Dob: this.dtpikDOB.value.trim(),
                Doj: this.dtpikDOJ.value.trim(),
                Email: this.empEmail.value.trim(),
                Designation: this.empDesig.value.trim(),
                Salary: this.empSalary.value.trim(),
                ManagerId: this.ddlReportTo.value.trim()
            };

            try {

                let responseData = await makeAjaxCall(
                    "POST",
                    "/Employee/ModifyEmp",
                    JSON.stringify(data),
                );
                let userData = JSON.parse(responseData);
                if (userData.status == 200) {
                    window.alert(userData.message);
                    this.populateEmpTable();
                    this.clearElement();
                } else {
                    alert(userData.message);
                }
            } catch (err) {
                alert(err);
            }
        }
    }

    async DeleteEmployee(e) {
        // alert("Delete Button press");
        let btnDel = e.target.closest('.btn-delete');
        let currentRow = btnDel.closest('tr');
        let rowEmpId = currentRow.cells[0].innerText.trim();
        if (rowEmpId) {
            let data = {
                EmpId: rowEmpId
            };

            try {
                let responseData = await makeAjaxCall(
                    "POST",
                    "/Employee/RemoveEmp",
                    JSON.stringify(data),
                );
                let userData = JSON.parse(responseData);
                if (userData.status == 200) {
                    window.alert(userData.message);
                    this.populateEmpTable();
                    this.clearElement();
                } else {
                    alert(userData.message);
                }
            } catch (err) {
                alert(err);
            }
        }
    }

    async populateManager() {
        try {
            let responseData = await makeAjaxCall("GET", "/Employee/GetManager");
            let userData = JSON.parse(responseData);
            if (userData.status == 200) {
                let data = JSON.parse(userData.data);
                // console.log(data);
                data.forEach((element) => {
                    let option = new Option(element.EMP_NAME, element.EMP_ID);
                    this.ddlReportTo.add(option);
                });
            } else {
                alert(userData.message);
            }
        } catch (err) {
            alert(err);
        }
    }

    async populateEmpTable() {
        try {
            let data = { EmpId: 0 };
            let responseData = await makeAjaxCall("POST", "/Employee/ReadEmp", JSON.stringify(data));
            let userData = JSON.parse(responseData);
            if (userData.status == 200) {
                if (userData.data != undefined) {
                    let tabData = JSON.parse(userData.data);
                    console.log(tabData);
                    this.createEmpTable(tabData);
                }
                else {
                    window.alert(userData.message);
                }
            } else {
                alert(userData.message);
            }
        } catch (err) {
            alert(err);
        }
    }

    createEmpTable(data) {
        this.empTable.innerHTML = "";
        if (data == null) return;
        let table = `<table class="table table-bordered table-striped table-hover">
      <thead>
        <tr>
          <th scope="col" style="display:none">EmpId</th>
          <th scope="col">Name</th>          
          <th scope="col">Designation</th>
          <th scope="col">Date of Birth</th>         
          <th scope="col">Date of Joining</th>          
          <th scope="col">Email</th>
          <th scope="col">Salary</th>
          <th scope="col">Manager</th>
          <th scope="col">Role</th>
        </tr>
      </thead>
      <tbody class="table-group-divider">`;
        data.forEach((element) => {
            table +=
                `<tr><td style="display:none" class='rowId'>` +
                element.EMP_ID +
                `</td><td scope="row">` +
                element.EMP_NAME +
                `</td><td>` +
                element.DESIGNATION +
                `</td><td>` +
                element.DOB +
                `</td><td>` +
                element.DOJ +
                `</td><td>` +
                element.EMAIL +
                `</td><td>` +
                element.SALARY +
                `</td><td style="display:none">` +
                element.MANAGER_ID +
                `</td><td>` +
                element.MANAGER +
                `</td><td style="display:none">` +
                element.EMP_ROLE +
                `</td><td>` +
                element.EMP_ROLE_DESC +
                `</td>
                <td><button type="button" class='btn btn-warning btn-edit'>Edit</button>
                <button type="button" class='btn btn-danger btn-delete'>Del</button></td>
        </tr>`;
        });
        table += `</tbody></table>`;

        this.empTable.innerHTML = table;
    }

    clearElement() {
        this.empName.value = "";
        this.empDesig.value = "";
        this.empEmail.value = "";
        this.ddlEmpRole.value = "Choose...";
        this.empSalary.value = "";
        this.dtpikDOB.value = "";
        this.dtpikDOJ.value = "";
        this.ddlReportTo.value = "Choose...";
        this.hdnEmpId.value = "";
        this.hdnFormMode.value = "I";
    }
}


(() => {
    document.addEventListener('DOMContentLoaded', () => {
        const emp = new Employee();
    });
})();