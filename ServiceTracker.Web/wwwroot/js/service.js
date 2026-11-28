var dataTable;

$(document).ready(function () {
    cargarDatatable();
});

function cargarDatatable() {
    dataTable = $("#tblServices").DataTable({
        "ajax": {
            "url": "/Admin/Services/GetAll",
            "type": "GET",
            "datatype": "json"
        },
        "columns": [
            { "data": "id", "width": "10%" },
            { "data": "name", "width": "20%" },
            {
                "data": "image",
                "render": function (data) {

                    return `
                        <div class="text-center">
                            <img src="../${data}"
                                 class="rounded"
                                 style="width: 160px; height: 80px; object-fit: contain;" />
                        </div>
                    `;
                },
                "width": "20%"
            },
            {
                "data": "isActive",
                "render": function (data) {

                    if (data) {
                        return `
                            <div class="text-center"" >
                                <h5>
                                    <span class="badge bg-success">
                                        Active
                                    </span>
                                </h5>
                            </div>
                            
                        `;
                    }

                    return `
                            <div class="text-center"" >
                                <h5>
                                    <span class="badge bg-danger">
                                        Inactive
                                    </span>
                                </h5>
                            </div>
                    `;
                },
                "width": "10%"
            },
            {
                "data": null,
                "render": function (data) {

                    let statusButton = "";

                    if (data.isActive) {

                        statusButton = `
                            <a onclick=Deactivate("/Admin/Services/Deactivate/${data.id}")
                                class="btn btn-danger text-white"
                                style="cursor:pointer; width:140px;">

                                <i class="bi bi-x-circle-fill"></i>
                                Deactivate

                            </a>
                        `;
                    }
                    else {

                        statusButton = `
                            <a onclick=Activate("/Admin/Services/Activate/${data.id}")
                               class="btn btn-success text-white"
                               style="cursor:pointer; width:140px;">

                                <i class="bi bi-check-circle-fill"></i>
                                Activate

                            </a>
                        `;
                    }

                    return `
                        <div class="d-flex justify-content-center gap-2">

                            <a href="/Admin/Services/Edit/${data.id}"
                               class="btn btn-info text-white"
                               style="cursor:pointer; width:140px;">

                                <i class="bi bi-pencil-fill"></i>
                                Edit

                            </a>

                            ${statusButton}

                        </div>
                    `;
                },
                "width": "30%"
            }
        ],
    });
}

function Activate(url) {

    $.ajax({
        url: url,
        type: 'POST',
        success: function () {

            dataTable.ajax.reload();
        }
    });
}

function Deactivate(url) {

    $.ajax({
        url: url,
        type: 'POST',
        success: function () {

            dataTable.ajax.reload();
        }
    });
}