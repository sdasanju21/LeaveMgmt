import { makeAjaxCall } from "./utility.js";

class Attendence {
    constructor() {
        this.hdnEmpId = document.getElementById('hdnEmpId');
        this.hdnAttId = document.getElementById('hdnAttId');
        this.hdnAttenMode = document.getElementById('hdnAttenMode');
        this.dtpikAttenDate = document.getElementById('dtpikAttenDate');
        this.dtpikAttenTime = document.getElementById('dtpikAttenTime');
        this.ddlAttendence = document.getElementById('ddlAttendence');

        this.btnSubmit = document.getElementById('btnSubmit');

        this.empAttendanceName = document.getElementById('empAttendanceName');
        this.attenTable = document.getElementById('attenTable');

        this.initializeForm();

        if (this.btnSubmit) {
            this.btnSubmit.addEventListener('click', (evt) => this.saveAtten());
        }
    }

    async initializeForm() {
        await makeAjaxCall("GET", "/Attendence/InitializeForm")
            .then((response) => {
                var responseData = JSON.parse(response);
                if (responseData.status === 200) {
                    let data = JSON.parse(responseData.data);
                    if (data[0].ATTEN_ID == null || data[0].ATTEN_ID === undefined) {
                        this.populateAttendence(data);
                    } else {
                        this.populateAttendence(data);
                        this.createAttendenceTable(data);
                    }
                } else {
                    alert(responseData.message);
                }
            })
            .catch((rejected) => {
                console.log(rejected);
            });
    }

    saveAtten() {
        if (this.hdnAttId.value === "")
            this.submitInAttendence();
        else
            this.submitOutAttendence();
    }

    async submitInAttendence() {

        if (this.hdnAttenMode.value === this.ddlAttendence.value) {
            let data = {
                EmpId: this.hdnEmpId.value,
                AttenDate: this.dtpikAttenDate.value,
                AttenInTime: this.dtpikAttenTime.value
            };

            try {
                let responseData = await makeAjaxCall(
                    "POST",
                    "/Attendence/SaveInAttendence",
                    JSON.stringify(data),
                );
                let userData = JSON.parse(responseData);
                if (userData.status == 200) {
                    window.alert(userData.message);
                    this.clearElement();
                    this.initializeForm();
                } else {
                    alert(userData.message);
                }
            } catch (err) {
                alert(err);
            }
        } else
            window.alert('Kindly check attendence type.');
    }

    async submitOutAttendence() {
        if (this.hdnAttenMode.value === this.ddlAttendence.value) {
            let data = {
                AttenId: this.hdnAttId.value,
                AttenDate: this.dtpikAttenDate.value,
                AttenOutTime: this.dtpikAttenTime.value
            };

            try {
                let responseData = await makeAjaxCall(
                    "POST",
                    "/Attendence/SaveOutAttendence",
                    JSON.stringify(data),
                );
                let userData = JSON.parse(responseData);
                if (userData.status == 200) {
                    window.alert(userData.message);
                    this.clearElement();
                    this.initializeForm();
                } else {
                    alert(userData.message);
                }
            } catch (err) {
                alert(err);
            }
        } else
            window.alert('Kindly check attendence type.');
    }

    populateAttendence(data) {
        this.hdnEmpId.value = data[0].EMP_ID;
        this.hdnAttId.value = data[0].ATTEN_ID;
        this.hdnAttenMode.value = data[0].ATTEN_TYPE;
        this.empAttendanceName.innerHTML = data[0].EMP_NAME;
        this.dtpikAttenDate.value = data[0].CURRENT_DT.split('T')[0];

        if (data[0].ATTEN_TYPE === 'I')
            this.dtpikAttenTime.value = data[0].ATTEN_IN_TIME.split('.')[0];
        else if (data[0].ATTEN_TYPE === 'O')
            this.dtpikAttenTime.value = data[0].ATTEN_OUT_TIME.split('.')[0];

        this.ddlAttendence.value = data[0].ATTEN_TYPE;
    }

    createAttendenceTable(data) {
        this.attenTable.innerHTML = "";
        if (data == null) return;
        let table = `<table id="tabLeave" class="table table-bordered table-striped table-hover">
      <thead>
        <tr>
          <th scope="col" style="display:none">Id</th>
          <th scope="col">Attendence On</th>    
          <th scope="col">In Time</th>               
          <th scope="col">Out Time</th>
        </tr>
      </thead>
      <tbody class="table-group-divider">`;
        data.forEach((element) => {
            table +=
                `<tr>
          <th style="display:none">` +
                element.ATTEN_ID +
                `</th><td scope="row">` +
                element.CURRENT_DT.split('T')[0] +
                `</td><td scope="row">` +
                element.ATTEN_IN_TIME +
                `</td><td scope="row">` +
                element.ATTEN_OUT_TIME +
                `</td>
        </tr>`;
        });
        table += `</tbody></table>`;

        this.attenTable.innerHTML = table;
    }

    clearElement() {
        this.hdnAttId.value = "";
        this.hdnEmpId.value = "";
        this.hdnAttenMode.value = "I";
        this.empAttendanceName.value = "";
        this.dtpikAttenDate.value = "";
        this.dtpikAttenTime.value = "";
        this.ddlAttendence.value = "Choose...";
    }
}

(() => {
    document.addEventListener('DOMContentLoaded', () => {
        const atten = new Attendence();
    });

})();