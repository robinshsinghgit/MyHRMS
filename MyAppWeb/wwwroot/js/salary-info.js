$(document).ready(function () {

    InitializeSalaryInformation();

});

function InitializeSalaryInformation() {

    BindSalaryEvents();

}

function SaveSalaryInformation() {
    debugger;
    if (!ValidateSalaryInformation())
        return;

    var request = GetSalaryInformation();

    console.log(request);

    // API Call

    NextStep();

}

$("#txtBasicSalary,#txtHRA,#txtDA,#txtConveyance,#txtMedical,#txtSpecialAllowance,#txtBonus,#txtOtherAllowance").on("keyup change", function () {

        CalculateGrossSalary();

    });

function CalculateGrossSalary() {

    var basic = parseFloat($("#txtBasicSalary").val()) || 0;

    var hra = parseFloat($("#txtHRA").val()) || 0;

    var da = parseFloat($("#txtDA").val()) || 0;

    var conveyance = parseFloat($("#txtConveyance").val()) || 0;

    var medical = parseFloat($("#txtMedical").val()) || 0;

    var special = parseFloat($("#txtSpecialAllowance").val()) || 0;

    var bonus = parseFloat($("#txtBonus").val()) || 0;

    var other = parseFloat($("#txtOtherAllowance").val()) || 0;

    var gross = basic + hra + da + conveyance + medical + special + bonus + other;

    $("#txtGrossSalary").val(gross.toFixed(2));

    CalculateNetSalary();
}

$("#txtPF,#txtESIC,#txtProfessionalTax,#txtTDS,#txtLoanDeduction,#txtOtherDeduction").on("keyup change", function () {

        CalculateTotalDeduction();

    });
function CalculateTotalDeduction() {

    var pf = parseFloat($("#txtPF").val()) || 0;

    var esic = parseFloat($("#txtESIC").val()) || 0;

    var pt = parseFloat($("#txtProfessionalTax").val()) || 0;

    var tds = parseFloat($("#txtTDS").val()) || 0;

    var loan = parseFloat($("#txtLoanDeduction").val()) || 0;

    var other = parseFloat($("#txtOtherDeduction").val()) || 0;

    var total = pf + esic + pt + tds + loan + other;

    $("#txtTotalDeduction").val(total.toFixed(2));

    CalculateNetSalary();

}
function CalculateNetSalary() {

    var gross = parseFloat($("#txtGrossSalary").val()) || 0;

    var deduction = parseFloat($("#txtTotalDeduction").val()) || 0;

    var net = gross - deduction;

    $("#txtNetSalary").val(net.toFixed(2));

}
function ValidateSalaryInformation() {

    if ($("#ddlSalaryType").val() == "") {

        alert("Please select Salary Type.");

        $("#ddlSalaryType").focus();

        return false;

    }

    return true;

}

function BindSalaryEvents() {

    $("#btnSalaryPrevious").click(function () {

        PreviousStep();

    });

    $("#btnSalaryNext").click(function () {

        SaveSalaryInformation();

    });

    $("#btnSalaryCancel").click(function () {

        ClearSalaryInformation();

    });

}

function GetSalaryInformation() {

    return {

        EmployeeType: $("#ddlEmployeeType").val(),

        SalaryType: $("#ddlSalaryType").val(),

        PaymentMode: $("#ddlPaymentMode").val(),

        EffectiveDate: $("#txtEffectiveDate").val(),

        BasicSalary: $("#txtBasicSalary").val(),

        HRA: $("#txtHRA").val(),

        DA: $("#txtDA").val(),

        Conveyance: $("#txtConveyance").val(),

        Medical: $("#txtMedical").val(),

        SpecialAllowance: $("#txtSpecialAllowance").val(),

        Bonus: $("#txtBonus").val(),

        OtherAllowance: $("#txtOtherAllowance").val(),

        PF: $("#txtPF").val(),

        ESIC: $("#txtESIC").val(),

        ProfessionalTax: $("#txtProfessionalTax").val(),

        TDS: $("#txtTDS").val(),

        LoanDeduction: $("#txtLoanDeduction").val(),

        OtherDeduction: $("#txtOtherDeduction").val(),

        GrossSalary: $("#txtGrossSalary").val(),

        TotalDeduction: $("#txtTotalDeduction").val(),

        NetSalary: $("#txtNetSalary").val()

    };

}
function ClearSalaryInformation() {

    $("#stepSalaryInfo")
        .find("input,select")
        .val("");

    $("#txtGrossSalary").val("0.00");

    $("#txtTotalDeduction").val("0.00");

    $("#txtNetSalary").val("0.00");

}
