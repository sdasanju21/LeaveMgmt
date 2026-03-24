import { makeAjaxCall } from "./utility.js";

class Dashboard{
    constructor(){
        this.divTable = document.getElementById('divTable');
    }

    populateTable(){
        let tab = document.getElementById("myTable");
        if (tab)
        {
            tab.remove();
        }

        let table = document.createElement('table');
        table.setAttribute('id', 'myTable');
        table.setAttribute("class", "table");
        // table.style.borderCollapse = "collapse";

        let thead = document.createElement('thead');
        let tr = document.createElement('tr');
            // for (var col = 0; col < keys.length; col++) {
        let th1 = document.createElement('th');
        th1.appendChild(document.createTextNode("First"));
        tr.appendChild(th1);
        let th2 = document.createElement('th');
        th2.appendChild(document.createTextNode("Last"));
        tr.appendChild(th2);
        let th3 = document.createElement('th');
        th3.appendChild(document.createTextNode("Handle"));
        tr.appendChild(th3);
            // }
        thead.appendChild(tr);

        table.appendChild(thead);

        let tbody = document.createElement('tbody');
        tbody.setAttribute("class", "table-group-divider");
            // for (var row = 0; row < data.length; row++) {
        let trb1 = document.createElement('tr');
                // for (var col = 0; col < keys.length; col++) {
        let td1 = document.createElement('td');
        td1.appendChild(document.createTextNode("Mark"));
        trb1.appendChild(td1);

        let td2 = document.createElement('td');
        td2.appendChild(document.createTextNode("Otto"));
        trb1.appendChild(td2);

        let td3 = document.createElement('td');
        td3.appendChild(document.createTextNode("1"));
        trb1.appendChild(td3);
                // }
        tbody.appendChild(trb1);
        

        table.appendChild(tbody);
        
        

        

        
        this.divTable.appendChild(table);
        
    }
    
}


(() => {
    let dashboard = new Dashboard();
    dashboard.populateTable();
    console.log("dashboard");
})();