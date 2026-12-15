$(document).ready(function () {

   // alert("Personal JS Loaded");
    InitializePersonalInfo();

});

function InitializePersonalInfo() {

    SetDefaultValues();

    BindEvents();

}

function SetDefaultValues() {

    $("#txtNationality").val("Indian");
    $("#imgProfilePreview").attr("src", "https://cdn-icons-png.flaticon.com/512/149/149071.png");

    $("#hdnProfilePhotoBase64").val("");

}

//function BindEvents() {

//    $("#btnBrowsePhoto").click(function () {

//        $("#fileProfilePhoto").click();

//    });

//    $("#fileProfilePhoto").change(function () {

//        ReadProfilePhoto(this);

//    });

//    $("#btnResetPhoto").click(function () {

//        ResetProfilePhoto();

//    });

//}

function ValidatePersonalInformation() {

    //if ($("#txtFirstName").val().trim() == "") {

    //    alert("First Name is required.");

    //    $("#txtFirstName").focus();

    //    return false;

    //}

    //if ($("#txtLastName").val().trim() == "") {

    //    alert("Last Name is required.");

    //    $("#txtLastName").focus();

    //    return false;

    //}

    //if ($("#ddlGender").val() == "") {

    //    alert("Please select Gender.");

    //    $("#ddlGender").focus();

    //    return false;

    //}

    //if ($("#txtDOB").val() == "") {

    //    alert("Please select Date of Birth.");

    //    $("#txtDOB").focus();

    //    return false;

    //}

    //if ($("#txtMobileNumber").val().length != 10) {

    //    alert("Enter valid Mobile Number.");

    //    $("#txtMobileNumber").focus();

    //    return false;

    //}

    return true;

}

function BindEvents() {

    //$("#txtMobileNumber,#txtAlternateMobile").on("keypress", function (e) {

    //    var charCode = e.which ? e.which : e.keyCode;

    //    if (charCode < 48 || charCode > 57)
    //        return false;

    //});

    //// Aadhaar Only Numbers
    //$("#txtAadhaarNumber").on("keypress", function (e) {

    //    var charCode = e.which || e.keyCode;

    //    if (charCode < 48 || charCode > 57)
    //        return false;

    //});

    //// UAN Only Numbers
    //$("#txtUANNumber").on("keypress", function (e) {

    //    var charCode = e.which || e.keyCode;

    //    if (charCode < 48 || charCode > 57)
    //        return false;

    //});

    //// PAN Uppercase
    //$("#txtPANNumber").on("keyup", function () {

    //    $(this).val($(this).val().toUpperCase());

    //});

    //// Passport Uppercase
    //$("#txtPassportNumber").on("keyup", function () {

    //    $(this).val($(this).val().toUpperCase());

    //});

    //// Driving License Uppercase
    //$("#txtDrivingLicenseNumber").on("keyup", function () {

    //    $(this).val($(this).val().toUpperCase());

    //});

    //// Emergency Mobile Only Numbers
    //$("#txtEmergencyMobile,#txtEmergencyAlternateMobile").on("keypress", function (e) {

    //    var charCode = e.which || e.keyCode;

    //    if (charCode < 48 || charCode > 57)
    //        return false;

    //});

    //$("#txtFirstName").focus();

    $("#btnBrowsePhoto").click(function () {

        $("#fileProfilePhoto").click();

    });

    $("#fileProfilePhoto").change(function () {

        ReadProfilePhoto(this);

    });

    $("#btnResetPhoto").click(function () {

        ResetProfilePhoto();

    });

}

function ReadProfilePhoto(input) {

    if (!input.files || input.files.length === 0)
        return;

    var file = input.files[0];

    var reader = new FileReader();

    reader.onload = function (e) {

        $("#imgProfilePreview").attr("src", e.target.result);

        $("#hdnProfilePhotoBase64").val(e.target.result);

    };

    reader.readAsDataURL(file);

}

function PreviewProfilePhoto(input) {

    if (input.files && input.files.length > 0) {

        var reader = new FileReader();

        reader.onload = function (e) {

            $("#imgProfilePreview").attr("src", e.target.result);

        };

        reader.readAsDataURL(input.files[0]);

    }

}
function ResetProfilePhoto() {


    $("#fileProfilePhoto").val("");
    $("#imgProfilePreview").attr("src", "https://cdn-icons-png.flaticon.com/512/149/149071.png");

    $("#hdnProfilePhotoBase64").val("");

}
$("#chkSameAddress").change(function () {

    if ($(this).is(":checked")) {

        $("#txtPermanentAddress1").val($("#txtCurrentAddress1").val());

        $("#txtPermanentAddress2").val($("#txtCurrentAddress2").val());

        $("#ddlPermanentCountry").val($("#ddlCurrentCountry").val());

        $("#ddlPermanentState").val($("#ddlCurrentState").val());

        $("#ddlPermanentCity").val($("#ddlCurrentCity").val());

        $("#txtPermanentPincode").val($("#txtCurrentPincode").val());

    }

});

$("#btnPersonalNext").click(function (e) {

    e.preventDefault();

    SavePersonalInformation();

});

$("#btnCancel").click(function () {

    ClearForm();

});
function SavePersonalInformation() {
    debugger;

    if (!ValidatePersonalInformation())
        return;

    var request = GetPersonalInformation();

    console.log(request);

    NextStep();

}

function GetPersonalInformation() {

    return {

        ProfileImage: $("#hdnProfilePhotoBase64").val(),

        FirstName: $("#txtFirstName").val(),

        MiddleName: $("#txtMiddleName").val(),

        LastName: $("#txtLastName").val(),

        Gender: $("#ddlGender").val(),

        DateOfBirth: $("#txtDOB").val(),

        BloodGroup: $("#ddlBloodGroup").val(),

        MaritalStatus: $("#ddlMaritalStatus").val(),

        Nationality: $("#txtNationality").val(),

        MobileNumber: $("#txtMobileNumber").val(),

        AlternateMobile: $("#txtAlternateMobile").val(),

        PersonalEmail: $("#txtPersonalEmail").val(),

        OfficialEmail: $("#txtOfficialEmail").val(),

        AadhaarNumber: $("#txtAadhaarNumber").val(),

        PANNumber: $("#txtPANNumber").val(),

        PassportNumber: $("#txtPassportNumber").val(),

        DrivingLicenseNumber: $("#txtDrivingLicenseNumber").val(),

        VoterId: $("#txtVoterId").val(),

        UANNumber: $("#txtUANNumber").val(),

        EmergencyContactName: $("#txtEmergencyContactName").val(),

        Relationship: $("#ddlRelationship").val(),

        EmergencyMobile: $("#txtEmergencyMobile").val(),

        EmergencyAlternateMobile: $("#txtEmergencyAlternateMobile").val(),

        EmergencyEmail: $("#txtEmergencyEmail").val(),

        EmergencyAddress: $("#txtEmergencyAddress").val(),

        CurrentAddress1: $("#txtCurrentAddress1").val(),

        CurrentAddress2: $("#txtCurrentAddress2").val(),

        CurrentCountry: $("#ddlCurrentCountry").val(),

        CurrentState: $("#ddlCurrentState").val(),

        CurrentCity: $("#ddlCurrentCity").val(),

        CurrentPincode: $("#txtCurrentPincode").val(),

        PermanentAddress1: $("#txtPermanentAddress1").val(),

        PermanentAddress2: $("#txtPermanentAddress2").val(),

        PermanentCountry: $("#ddlPermanentCountry").val(),

        PermanentState: $("#ddlPermanentState").val(),

        PermanentCity: $("#ddlPermanentCity").val(),

        PermanentPincode: $("#txtPermanentPincode").val()

    };

}

function ClearForm() {

    $("#frmPersonalInfo")[0].reset();

    ResetProfilePhoto();

    SetDefaultValues();

}