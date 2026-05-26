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