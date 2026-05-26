/* =========================================
                INVOICE TABLE
========================================= */

let dataTable;

$(document).ready(function () {

    const table = $("#tblInvoices");

    if (!table.length) return;

    dataTable = table.DataTable({

        responsive: true,
        autoWidth: false,

        language: {
            emptyTable: "No invoices found"
        }
    });
});