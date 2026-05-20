let dataTable;

$(document).ready(function () {

    dataTable = $("#tblInvoices").DataTable({

        responsive: true,
        autoWidth: false,
        language: {
            emptyTable: "No invoices found"
        }

    });

});

function Delete(url) {

    swal({
        title: "Are you sure?",
        text: "This invoice will be permanently deleted.",
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#d33",
        confirmButtonText: "Yes, delete it!",
        closeOnConfirm: true
    },
        function () {

            $.ajax({
                type: "DELETE",
                url: url,
                success: function (data) {

                    if (data.success) {

                        toastr.success("Invoice deleted successfully.");

                        dataTable.ajax.reload();
                    }
                    else {

                        toastr.error(data.message);
                    }
                }
            });

        });
}