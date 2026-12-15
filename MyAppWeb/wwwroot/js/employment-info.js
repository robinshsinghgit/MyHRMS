$(document).ready(function () {

    //alert("Personal JS Loaded");
    InitializePersonalInfo();

});

function InitializePersonalInfo() {

    //SetDefaultValues();

    BindEvents();

}

$("#btnEmploymentPrevious").click(function () {

    PreviousStep();

});

$("#btnEmploymentNext").click(function (e) {

    if (!ValidateEmploymentInformation())
        return;

    e.preventDefault();

    SaveEmploymentInformation();
    // Save

    

});
function SaveEmploymentInformation() {
    debugger;
    if (!ValidateEmploymentInformation())
        return;

    var request = GetEmploymentInformation();

    console.log(request);

    // AjaxCall()
    NextStep();

}
function ValidateEmploymentInformation() {

    //if ($("#txtEmployeeCode").val().trim() == "") {

    //    alert("Employee Code is required.");

    //    $("#txtEmployeeCode").focus();

    //    return false;

    //}

    //if ($("#ddlEmployeeType").val() == "") {

    //    alert("Please select Employee Type.");

    //    $("#ddlEmployeeType").focus();

    //    return false;

    //}

    //if ($("#ddlEmploymentStatus").val() == "") {

    //    alert("Please select Employment Status.");

    //    $("#ddlEmploymentStatus").focus();

    //    return false;

    //}

    //if ($("#txtDateOfJoining").val() == "") {

    //    alert("Please select Joining Date.");

    //    $("#txtDateOfJoining").focus();

    //    return false;

    //}

    //if ($("#ddlDepartment").val() == "") {

    //    alert("Please select Department.");

    //    $("#ddlDepartment").focus();

    //    return false;

    //}

    //if ($("#ddlDesignation").val() == "") {

    //    alert("Please select Designation.");

    //    $("#ddlDesignation").focus();

    //    return false;

    //}

    return true;

}
function ClearEmploymentInformation() {

    $("#frmEmploymentInfo")[0].reset();

}
function GetEmploymentInformation() {

    return {

        EmployeeCode: $("#txtEmployeeCode").val(),

        EmployeeType: $("#ddlEmployeeType").val(),

        EmploymentStatus: $("#ddlEmploymentStatus").val(),

        DateOfJoining: $("#txtDateOfJoining").val(),

        ConfirmationDate: $("#txtConfirmationDate").val(),

        ProbationPeriod: $("#txtProbationPeriod").val(),

        NoticePeriod: $("#txtNoticePeriod").val(),

        CompanyId: $("#ddlCompany").val(),

        BranchId: $("#ddlBranch").val(),

        DepartmentId: $("#ddlDepartment").val(),

        DesignationId: $("#ddlDesignation").val(),

        ReportingManagerId: $("#ddlReportingManager").val(),

        WorkLocationId: $("#ddlWorkLocation").val(),

        ShiftId: $("#ddlShift").val(),

        OfficeLocation: $("#txtOfficeLocation").val(),

        GradeId: $("#ddlGrade").val(),

        EmployeeLevelId: $("#ddlEmployeeLevel").val(),

        EmployeeCategoryId: $("#ddlEmployeeCategory").val(),

        BusinessUnitId: $("#ddlBusinessUnit").val(),

        DivisionId: $("#ddlDivision").val(),

        CostCenterId: $("#ddlCostCenter").val(),

        EmploymentClassId: $("#ddlEmploymentClass").val(),

        JobTitle: $("#txtJobTitle").val(),

        JobFamily: $("#txtJobFamily").val()

    };

}