import { makeAjaxCall } from "./utility.js";

class Dashboard {
    constructor() {
        this.dashboardDiv = document.getElementById("dashboardDiv");

        this.dashboardInit();
    }

    async dashboardInit() {
        await makeAjaxCall("GET", "/Home/GetLeaveDashboard")
            .then((response) => {
                let resData = JSON.parse(response);
                if (resData.status == 200) {
                    this.populateDashboard(JSON.parse(resData.data));
                } else {
                    alert(userData.message);
                }
            })
            .catch((err) => {
                console.error(err);
            });
    }

    populateDashboard(data){
        this.dashboardDiv.innerHTML ="";

        let dashboard = `<div class="row">
            <main class="col-lg-12 px-md-4 py-4">
                <div class="d-flex justify-content-between align-items-center pb-3 mb-4 border-bottom">
                    <h1 class="h3 mb-0">Dashboard Overview</h1>                
                </div>           
                <div class="row g-3 mb-4">
                    <div class="col-sm-6 col-xl-3">
                        <div class="card shadow-sm border-0 text-bg-primary">
                            <div class="card-body">
                                <h5 class="mb-1">Total Employee</h5>
                                <h3 class="mb-0">${data[0].TOTAL_EMP}</h3>                                
                            </div>
                        </div>
                    </div>
                    <div class="col-sm-6 col-xl-3">
                        <div class="card shadow-sm border-0 text-bg-info">
                            <div class="card-body">
                                <h5 class="text-muted mb-1">Total Approved Leave</h5>
                                <h3 class="mb-0">${data[0].TOTAL_APPROVED_LEAVE}</h3>                                
                            </div>
                        </div>
                    </div>
                    <div class="col-sm-6 col-xl-3">
                        <div class="card shadow-sm border-0 text-bg-success">
                            <div class="card-body">
                                <h5 class="mb-1">Total Not Approved Leave</h5>
                                <h3 class="mb-0">${data[0].TOTAL_NOT_APPROVED_LEAVE}</h3>                                
                            </div>
                        </div>
                    </div>
                    <div class="col-sm-6 col-xl-3">
                        <div class="card shadow-sm border-0 text-bg-warning">
                            <div class="card-body">
                                <h5 class="mb-1">Today Attendence</h5>
                                <h3 class="mb-0">In: ${data[0].TOTAL_IN}, Out: ${data[0].TOTAL_OUT}</h3>                                
                            </div>
                        </div>
                    </div>                
                </div>     
            </main>
        </div>`;

        this.dashboardDiv.innerHTML = dashboard;
    }

}

(() => {
    document.addEventListener("DOMContentLoaded", (e) => {
        const dashboard = new Dashboard();
    });
})();