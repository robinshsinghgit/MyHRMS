$(document).ready(function () {

    InitializeBankInformation();

});

function InitializeBankInformation() {

    BindSalaryPaymentDays();

    BindBankEvents();

}

//========================================================
// Bind Events
//========================================================

function BindBankEvents() {

    // Password Toggle

    $("#btnToggleAccount").on("click", function () {

        TogglePassword("#txtAccountNumber", this);

    });

    $("#btnToggleConfirmAccount").on("click", function () {

        TogglePassword("#txtConfirmAccountNumber", this);

    });

    // IFSC Uppercase

    $("#txtIFSCCode").on("keyup", function () {

        $(this).val($(this).val().toUpperCase());

    });

    // Only Numbers

    $("#txtAccountNumber,#txtConfirmAccountNumber").on("keypress", function (e) {

        if (e.which < 48 || e.which > 57)
            return false;

    });

    // Browse Buttons

    $("#btnBrowseCheque").on("click", function () {

        $("#fileCancelledCheque").click();

    });

    $("#btnBrowsePassbook").on("click", function () {

        $("#filePassbook").click();

    });

    // File Change

    $("#fileCancelledCheque").on("change", function () {

        PreviewDocument(this,
            "#imgChequePreview",
            "#hdnCancelledChequeBase64");

    });

    $("#filePassbook").on("change", function () {

        PreviewDocument(this,
            "#imgPassbookPreview",
            "#hdnPassbookBase64");

    });

    // Reset

    $("#btnResetCheque").on("click", function () {

        ResetCheque();

    });

    $("#btnResetPassbook").on("click", function () {

        ResetPassbook();

    });

    // Buttons

    $("#btnBankPrevious").on("click", function () {

        PreviousStep();

    });

    $("#btnBankNext").on("click", function () {

        SaveBankInformation();

    });

    $("#btnBankCancel").on("click", function () {

        ClearBankInformation();

    });

}

//========================================================
// Toggle Password
//========================================================

function TogglePassword(control, button) {

    var textbox = $(control);

    if (textbox.attr("type") == "password") {

        textbox.attr("type", "text");

        $(button).find("i")
            .removeClass("fa-eye")
            .addClass("fa-eye-slash");

    }
    else {

        textbox.attr("type", "password");

        $(button).find("i")
            .removeClass("fa-eye-slash")
            .addClass("fa-eye");

    }

}

//========================================================
// Salary Payment Days
//========================================================

function BindSalaryPaymentDays() {

    $("#ddlSalaryPaymentDay").empty();

    $("#ddlSalaryPaymentDay").append("<option value=''>Select Day</option>");

    for (var i = 1; i <= 31; i++) {

        $("#ddlSalaryPaymentDay").append(

            "<option value='" + i + "'>" + i + "</option>"

        );

    }

}

//========================================================
// Validation
//========================================================

function ValidateAccountNumber() {

    if ($("#txtAccountNumber").val() != $("#txtConfirmAccountNumber").val()) {

        alert("Account Number does not match.");

        $("#txtConfirmAccountNumber").focus();

        return false;

    }

    return true;

}

function ValidateBankInformation() {

    if ($("#txtAccountHolderName").val().trim() == "") {

        alert("Please enter Account Holder Name.");

        $("#txtAccountHolderName").focus();

        return false;

    }

    if ($("#txtBankName").val().trim() == "") {

        alert("Please enter Bank Name.");

        $("#txtBankName").focus();

        return false;

    }

    if ($("#txtAccountNumber").val().trim() == "") {

        alert("Please enter Account Number.");

        return false;

    }

    if (!ValidateAccountNumber())
        return false;

    if ($("#txtIFSCCode").val().trim() == "") {

        alert("Please enter IFSC Code.");

        return false;

    }

    if ($("#ddlPaymentFrequency").val() == "") {

        alert("Please select Payment Frequency.");

        return false;

    }

    return true;

}

//========================================================
// Save
//========================================================

function SaveBankInformation() {

    if (!ValidateBankInformation())
        return;

    var request = GetBankInformation();

    console.log(request);

    // API Call

    NextStep();

}

//========================================================
// Get Data
//========================================================

function GetBankInformation() {

    return {

        AccountHolderName: $("#txtAccountHolderName").val(),

        BankName: $("#txtBankName").val(),

        AccountNumber: $("#txtAccountNumber").val(),

        IFSCCode: $("#txtIFSCCode").val(),

        BranchName: $("#txtBranchName").val(),

        AccountType: $("#ddlAccountType").val(),

        MICRCode: $("#txtMICRCode").val(),

        PaymentFrequency: $("#ddlPaymentFrequency").val(),

        SalaryPaymentDay: $("#ddlSalaryPaymentDay").val(),

        UPIId: $("#txtUPIId").val(),

        DefaultSalaryAccount: $("#ddlDefaultSalaryAccount").val(),

        BankStatus: $("#ddlBankStatus").val(),

        CancelledCheque: $("#hdnCancelledChequeBase64").val(),

        Passbook: $("#hdnPassbookBase64").val()

    };

}

//========================================================
// Preview Document
//========================================================

function PreviewDocument(input, previewId, hiddenId) {

    if (!input.files || input.files.length == 0)
        return;

    var file = input.files[0];

    if (file.size > 2 * 1024 * 1024) {

        alert("Maximum file size is 2 MB.");

        input.value = "";

        return;

    }

    var extension = file.name.split(".").pop().toLowerCase();

    if ($.inArray(extension, ["jpg", "jpeg", "png", "pdf"]) == -1) {

        alert("Only JPG, JPEG, PNG and PDF files are allowed.");

        input.value = "";

        return;

    }

    var reader = new FileReader();

    reader.onload = function (e) {

        $(previewId).attr("src", e.target.result);

        $(hiddenId).val(e.target.result);

    };

    reader.readAsDataURL(file);

}

//========================================================
// Reset
//========================================================

function ResetCheque() {

    $("#fileCancelledCheque").val("");

    $("#hdnCancelledChequeBase64").val("");

    $("#imgChequePreview").attr("src", "/images/document.png");

}

function ResetPassbook() {

    $("#filePassbook").val("");

    $("#hdnPassbookBase64").val("");

    $("#imgPassbookPreview").attr("src", "/images/document.png");

}

//========================================================
// Clear
//========================================================

function ClearBankInformation() {

    $("#stepBankInfo")
        .find("input[type=text],input[type=password],input[type=hidden]")
        .val("");

    $("#stepBankInfo")
        .find("select")
        .prop("selectedIndex", 0);

    ResetCheque();

    ResetPassbook();

}