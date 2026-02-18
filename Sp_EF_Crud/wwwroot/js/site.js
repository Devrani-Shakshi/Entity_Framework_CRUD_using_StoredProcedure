var idToDelete = null;
var rowToDelete = null;
var isForced = false;

const ToastNotification = {
    options: {
        "positionClass": "toast-top-center",
        "closeButton": true,
        "progressBar": true,
        "timeOut": "5000",
        "showDuration": "300",
        "hideDuration": "1000"
    },
    show: function (type, message) {
        toastr.options = this.options;
        if (type === 'success') toastr.success(message);
        else if (type === 'error') toastr.error(message);
        else if (type === 'warning') toastr.warning(message);
        else toastr.info(message);
    }
};


//Create Code ....
$(document).on("click", "#btnCreate", function () {
    $.get('/Home/CreatePartial', function (data) {
        $("#modalPlaceholder").html(data);

        if ($.validator && $.validator.unobtrusive) {
            $.validator.unobtrusive.parse("#createForm");
        }
        $("#Craete_model").modal('show'); 
    });
});

$(document).on("submit", "#createForm", function (e) {
    e.preventDefault();
    var $form = $(this);  
    if (!$form.valid()) return false;
    $.ajax({
        url: '/Home/Create',
        type: 'POST',
        data: $form.serialize(),
        success: function (res) {
            if (res.success) {  
                $("#Craete_model").modal('hide');  
                location.reload(); 
                ToastNotification.show('success', 'Employee Saved!');
            } else {
                $("#modalPlaceholder").html(res);
                $.validator.unobtrusive.parse("#createForm");
                $("#Craete_model").modal('show');
            }
        }
    });
});

//Edit Code ...

$(document).on("click", ".btn-edit", function () {
    var id = $(this).attr("data-id");

    $.get('/Home/Edit', { id: id }, function (data) {
        $("#modalPlaceholder").html(data);
        $.validator.unobtrusive.parse("#EditForm");
        $("#Craete_model").modal('show');
    }).fail(function () {
        ToastNotification.show('error', 'Could not fetch record.');
    });
});

$(document).on("submit", "#EditForm", function (e) {
    e.preventDefault();
    if (!$(this).valid()) return false;
    $.ajax({
        url: '/Home/Edit',
        type: 'POST',
        data: $(this).serialize(),
        success: function (res) {
            if (res.success) {
                ToastNotification.show('success', 'Updated Successfully!');
                $("#Craete_model").modal('hide');
                setTimeout(function () { location.reload(); }, 800);
            } else {
                $("#modalPlaceholder").html(res);
                $.validator.unobtrusive.parse("#EditForm");
            }
        }
    });
});

//Delete codde...

$(".btn-delete").on("click", function () {
    idToDelete = $(this).attr("data-id");
    rowToDelete = $(this).closest("tr");
    isForced = false;

    $('#deleteModal .modal-body').text("Are you sure you want to delete this employee?");

    // Fix: Remove previous handlers before attaching Student delete logic
    $("#confirmDelete").off("click").on("click", function () {
        $.ajax({
            type: "POST",
            url: "/Home/Delete",
            data: { id: idToDelete, forceDelete: isForced },
            success: function (response) {
                if (response.requireConfirmation) {
                    isForced = true;
                    $('#deleteModal .modal-body').html(
                        `<b class="text-danger">${response.message}</b><br>This will permanently remove their salary history.`
                    );
                } else if (response.success) {
                    $('#deleteModal').modal('hide');
                    rowToDelete.fadeOut(500, function () { $(this).remove(); });
                    ToastNotification.show('success', response.message || "Deleted successfully!");
                }
            },
            error: function () {
                $('#deleteModal').modal('hide');
                ToastNotification.show('error', "Error while Deleting!");
            }
        });
    });

    $('#deleteModal').modal('show');
});



