console.log("hello shakshi uh r the best !!!!!!!!!!");



$("#btnCreateSalary").click(function () {
    console.log("inside btn clcik ... ")
    $.get('/Salary/CreatePartialSalary', function (data) {
        $("#modalPlaceholderr").html(data);
        $.validator.unobtrusive.parse("#createFormSalary");
        $("#Craete_model_Salary").modal('show');
    });
});

$(document).on("submit", "#createFormSalary", function (e) {
    e.preventDefault();
    if (!$(this).valid()) return false;

    $.ajax({
        url: '/Salary/CreateSalary', 
        type: 'POST',
        data: $(this).serialize(),
        success: function (res) {
            if (res.success) {
                $("#Craete_model_Salary").modal('hide');
                location.reload();
            } else {
                $("#modalPlaceholderr").html(res);
                $.validator.unobtrusive.parse("#createFormSalary");
            }
        }
    });
});

//Edit Code ...

$(document).on("click", ".btn-edit-Salary", function () {
    var id = $(this).attr("data-id");

    $.get('/Salary/Edit', { id: id }, function (data) {
        $("#modalPlaceholderr").html(data);
        $.validator.unobtrusive.parse("#SalaryEditForm");
        $("#Edit_Model_Salary").modal('show');
    }).fail(function () {
        ToastNotification.show('error', 'Could not fetch record.');
    });
});
$(document).on("submit", "#SalaryEditForm", function (e) {
    e.preventDefault();
    var $form = $(this);
    if (!$form.valid()) return false;

    $.ajax({
        url: '/Salary/Edit',
        type: 'POST',
        data: $form.serialize(),
        success: function (res) {
            if (res.success) {
                ToastNotification.show('success', 'Updated Successfully!');
                $("#Edit_Model_Salary").modal('hide');
               location.reload();
            } else {
                $("#modalPlaceholderr").html(res);
                $.validator.unobtrusive.parse("#modalPlaceholderr form");
                $("#Edit_Model_Salary").modal('show');
            }
        }
    });
});


$(document).on("click", ".btn-delete-Salary", function () {
    var Id = $(this).attr("data-id");
    console.log(Id);
    rowToDelete = $(this).closest("tr");
    $("#confirmDelete").off("click").on("click", function () {
        $.ajax({
            type: "POST",
            url: "/Salary/DeleteSalary",
            data: { id: Id },
            success: function (response) {
                $('#deleteModal').modal('hide');
                if (rowToDelete) {
                    rowToDelete.fadeOut(500, function () { $(this).remove(); });
                }
                if (window.ToastNotification) ToastNotification.show('success', "Deleted successfully!");
            },
            error: function () {
                $('#deleteModal').modal('hide');
                alert("Error while Deleting!");
            }
        });
    });

    $('#deleteModal').modal('show');
});


