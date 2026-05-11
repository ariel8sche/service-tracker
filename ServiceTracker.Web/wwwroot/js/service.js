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
                "data": "id",
                "render": function (data) {
                    return `
                        <div class="d-flex justify-content-center gap-2">
                            <div class="text-center">
                                <a href="/Admin/Services/Edit/${data}" class="btn btn-warning text-white" style="cursor:pointer; width:140px;">
                                    <i class="bi bi-pencil-fill"></i> Edit
                                </a>
                                &nbsp;
                                <a onclick=Delete("/Admin/Services/Delete/${data}") class="btn btn-danger text-white" style="cursor:pointer; width:140px;">
                                    <i class="bi bi-trash-fill"></i> Delete
                                </a>
                            </div>
                        </div>
                    `;
                }, "width": "30%"
            }
        ],
    });
}