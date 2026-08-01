

function getQueryStringValue(key) {

    let urlParams = new URLSearchParams(window.location.search);

    return urlParams.get(key);
}

$(document).ready(function () {

    debugger;
    let profileBase64 = "";
    // =========================
    // DATE PICKER
    // =========================

    $("#DateOfBirth").datepicker({
        dateFormat: "dd/mm/yy",
        changeMonth: true,
        changeYear: true,
        yearRange: "1950:2050",
        showAnim: "slideDown"
    });

    // =========================
    // LOAD DATA ON PAGE LOAD
    // =========================

    let EID = getQueryStringValue("EID");

    if (EID) {
        $("#formTitle").html(`<i class="fa fa-user-pen"></i> Update Employee`);
        $("#formSubTitle").text("Update existing employee account");
        // hide save button
        $("#btnSave").hide();
        // show update button
        $("#btnUpdate").show();
        // disable password fields
        $("#PasswordHash").prop("disabled", true);
        $("#ConfirmPassword").prop("disabled", true);
        // hide eye icons
        $(".toggle-password").hide();
        $(".toggle-confirm-password").hide();
        // show warning
        $("#passwordWarning").show();
        loadEmployeeByIdUpdate(EID);
    }
    else {

        loadDepartments();
        loadCountry();
    }

    //loadDepartments();

    //loadCountry();

    // =========================
    // TOGGLE PASSWORD
    // =========================

    $(".toggle-password").click(function () {

        let passwordInput = $("#PasswordHash");

        if (passwordInput.attr("type") === "password") {

            passwordInput.attr("type", "text");

            $(this)
                .removeClass("fa-eye")
                .addClass("fa-eye-slash");
        }
        else {

            passwordInput.attr("type", "password");

            $(this)
                .removeClass("fa-eye-slash")
                .addClass("fa-eye");
        }
    });

    // =========================
    // TOGGLE CONFIRM PASSWORD
    // =========================

    $(".toggle-confirm-password").click(function () {

        let confirmPasswordInput = $("#ConfirmPassword");

        if (confirmPasswordInput.attr("type") === "password") {

            confirmPasswordInput.attr("type", "text");

            $(this)
                .removeClass("fa-eye")
                .addClass("fa-eye-slash");
        }
        else {

            confirmPasswordInput.attr("type", "password");

            $(this)
                .removeClass("fa-eye-slash")
                .addClass("fa-eye");
        }
    });

    //========================================================
    // MOBILE NUMBER VALIDATION
    //========================================================

    $("#MobileNumber").on("input", function () {

        this.value = this.value.replace(/\D/g, '');

        let mobile = $(this).val();

        let regex = /^[6-9]\d{9}$/;

        if (mobile.length === 0) {

            $("#MobileNumber")
                .removeClass("valid invalid");

            $("#mobileStatusIcon").hide();
        }
        else if (regex.test(mobile)) {

            $("#MobileNumber")
                .addClass("valid")
                .removeClass("invalid");

            $("#mobileStatusIcon")
                .html("✔")
                .removeClass("cross")
                .addClass("tick")
                .show();
        }
        else {

            $("#MobileNumber")
                .addClass("invalid")
                .removeClass("valid");

            $("#mobileStatusIcon")
                .html("✖")
                .removeClass("tick")
                .addClass("cross")
                .show();
        }
    });

    //========================================================
    // POSTAL CODE VALIDATION
    //========================================================

    $("#PostalCode").on("input", function () {

        let pincode = $(this).val();

        let regex = /^[1-9][0-9]{5}$/;

        if (pincode.length === 0) {

            $("#PostalCode")
                .removeClass("valid invalid");

            $("#statusIcon").hide();
        }
        else if (regex.test(pincode)) {

            $("#PostalCode")
                .addClass("valid")
                .removeClass("invalid");

            $("#statusIcon")
                .html("✔")
                .removeClass("cross")
                .addClass("tick")
                .show();
        }
        else {

            $("#PostalCode")
                .addClass("invalid")
                .removeClass("valid");

            $("#statusIcon")
                .html("✖")
                .removeClass("tick")
                .addClass("cross")
                .show();
        }
    });

    //========================================================
    // EMAIL VALIDATION
    //========================================================

    $("#Email").on("input", function () {

        let email = $(this).val();

        let regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

        if (email.length === 0) {

            $("#Email")
                .removeClass("valid invalid");

            $("#emailStatusIcon").hide();
        }
        else if (regex.test(email)) {

            $("#Email")
                .addClass("valid")
                .removeClass("invalid");

            $("#emailStatusIcon")
                .html("✔")
                .removeClass("cross")
                .addClass("tick")
                .show();
        }
        else {

            $("#Email")
                .addClass("invalid")
                .removeClass("valid");

            $("#emailStatusIcon")
                .html("✖")
                .removeClass("tick")
                .addClass("cross")
                .show();
        }
    });

    // ======================================
    // BROWSE IMAGE BUTTON
    // ======================================

    $("#btnBrowseImage").click(function () {

        $("#ProfileImage").click();
    });

    // ======================================
    // IMAGE PREVIEW + BASE64
    // ======================================

    $("#ProfileImage").change(function (e) {

        let file = e.target.files[0];

        if (!file)
            return;

        let reader = new FileReader();

        reader.onload = function (event) {

            profileBase64 = event.target.result;

            $("#profilePreview").attr("src", profileBase64);
        };

        reader.readAsDataURL(file);
    });

    // ======================================
    // RESET IMAGE
    // ======================================

    $("#btnResetImage").click(function () {

        profileBase64 = "";

        $("#ProfileImage").val("");

        $("#profilePreview").attr(
            "src",
            "https://cdn-icons-png.flaticon.com/512/149/149071.png"
        );
    });
    // =========================
    // UPDATE EMPLOYEE
    // =========================

    $("#btnUpdate").click(function () {

        debugger;

        $(".error").text("");

        let isValid = true;

        // =========================
        // VALIDATION
        // =========================

        if ($("#FirstName").val().trim() === "") {

            $("#FirstName")
                .next(".error")
                .text("First name required");

            isValid = false;
        }

        if ($("#LastName").val().trim() === "") {

            $("#LastName")
                .next(".error")
                .text("Last name required");

            isValid = false;
        }

        if ($("#Gender").val() === "") {

            $("#Gender")
                .next(".error")
                .text("Please select gender");

            isValid = false;
        }

        if ($("#DateOfBirth").val() === "") {

            $("#DateOfBirth")
                .next(".error")
                .text("Date of birth required");

            isValid = false;
        }

        if ($("#Email").val().trim() === "") {

            $("#Email")
                .next(".error")
                .text("Email required");

            isValid = false;
        }

        if ($("#Username").val().trim() === "") {

            $("#Username")
                .next(".error")
                .text("Username required");

            isValid = false;
        }

        if ($("#Department").val() === "") {

            $("#Department")
                .next(".error")
                .text("Please select department");

            isValid = false;
        }

        // STOP IF INVALID

        if (!isValid)
            return;

        // =========================
        // OBJECT
        // =========================

        let employee = {

            EmployeeId: EID,

            FirstName: $("#FirstName").val(),

            LastName: $("#LastName").val(),

            Gender: $("#Gender").val(),

            DateOfBirth: $("#DateOfBirth").val(),

            Email: $("#Email").val(),

            MobileNumber: $("#MobileNumber").val(),

            AddressLine1: $("#AddressLine1").val(),

            AddressLine2: $("#AddressLine2").val(),

            City: $("#City").val(),

            State: $("#State").val(),

            PostalCode: $("#PostalCode").val(),

            Country: $("#Country").val(),

            Department: $("#Department").val(),

            Designation: $("#Designation").val(),

            Salary: $("#Salary").val(),

            Username: $("#Username").val(),

            ProfilePicture: profileBase64
        };

        console.log(employee);

        // =========================
        // UPDATE API CALL
        // =========================

        PostAjaxCall(

            'EmployeeRegistration/UpdateEmployeeData',

            employee,

            "#btnUpdate",

            `
        <i class="fa fa-pen"></i>
        Update Employee
        `,

            "Updating...",

            function (response) {

                alert("Employee Updated Successfully");
                window.location.href = "/EmployeeRegistration/AllEmployee";

            },

            function (xhr) {

                alert("Something went wrong");
            }
        );
    });

    // =========================
    // FORM SUBMIT
    // =========================

    $("#employeeForm").submit(function (e) {

        debugger;

        e.preventDefault();

        $(".error").text("");

        let isValid = true;

        // =========================
        // VALIDATION
        // =========================

        // FIRST NAME
        if ($("#FirstName").val().trim() === "") {

            $("#FirstName")
                .next(".error")
                .text("First name required");

            isValid = false;
        }

        // LAST NAME
        if ($("#LastName").val().trim() === "") {

            $("#LastName")
                .next(".error")
                .text("Last name required");

            isValid = false;
        }

        // GENDER
        if ($("#Gender").val() === "") {

            $("#Gender")
                .next(".error")
                .text("Please select gender");

            isValid = false;
        }

        // DATE OF BIRTH
        if ($("#DateOfBirth").val() === "") {

            $("#DateOfBirth")
                .next(".error")
                .text("Date of birth required");

            isValid = false;
        }

        // EMAIL
        if ($("#Email").val().trim() === "") {

            $("#Email")
                .next(".error")
                .text("Email required");

            isValid = false;
        }

        // USERNAME
        if ($("#Username").val().trim() === "") {

            $("#Username")
                .next(".error")
                .text("Username required");

            isValid = false;
        }

        // DEPARTMENT
        if ($("#Department").val() === "") {

            $("#Department")
                .next(".error")
                .text("Please select department");

            isValid = false;
        }

        // PASSWORD
        if ($("#btnSave").is(":visible") && $("#PasswordHash").val().trim() === "") {
            $("#PasswordHash").closest(".password-box").next(".error").text("Password required");
            isValid = false;
        }

        // CONFIRM PASSWORD
        if ($("#btnSave").is(":visible") && $("#ConfirmPassword").val().trim() === "") {
            $("#ConfirmPassword").closest(".password-box").next(".error").text("Confirm password required");
            isValid = false;
        }

        // PASSWORD MATCH
        if ($("#btnSave").is(":visible") &&
            $("#PasswordHash").val().trim() !== "" && $("#ConfirmPassword").val().trim() !== "" &&
            $("#PasswordHash").val() !== $("#ConfirmPassword").val())
        {
            $("#ConfirmPassword").closest(".password-box").next(".error").text("Password and confirm password do not match");
            isValid = false;
        }

        // STOP IF INVALID
        if (!isValid)
            return;

        // =========================
        // OBJECT
        // =========================

        let employee = {

            FirstName: $("#FirstName").val(),
            LastName: $("#LastName").val(),
            Gender: $("#Gender").val(),
            DateOfBirth: $("#DateOfBirth").val(),
            Email: $("#Email").val(),
            MobileNumber: $("#MobileNumber").val(),
            AddressLine1: $("#AddressLine1").val(),
            AddressLine2: $("#AddressLine2").val(),
            City: $("#City").val(),
            State: $("#State").val(),
            PostalCode: $("#PostalCode").val(),
            Country: $("#Country").val(),
            Department: $("#Department").val(),
            Designation: $("#Designation").val(),
            Salary: $("#Salary").val(),
            Username: $("#Username").val(),
            PasswordHash: $("#PasswordHash").val(),
            ProfilePicture: profileBase64
        };

        console.log(employee);

        // =========================
        // API CALL
        // =========================

        PostAjaxCall(

            'EmployeeRegistration/AddEmployee',

            employee,

            "#btnSave",

            `
            <i class="fa fa-save"></i>
            Register Employee
            `,

            "Saving...",

            function (response) {

                alert("Employee Registered Successfully");

                $("#employeeForm")[0].reset();

                loadDepartments();

                loadCountry();
            },

            function (xhr) {

                alert("Something went wrong");
            }
        );
    });
});

// ======================================
// LOAD DEPARTMENTS FUNCTION
// ======================================

function loadDepartments() {

    debugger;

    GetAjaxCall(

        'Master/GetDepartmentList',

        function (response) {

            $("#Department").empty();

            $("#Department").append(`
                <option value="">Select Department</option>
            `);

            $.each(response.data, function (index, item) {

                $("#Department").append(`
                    <option value="${item.deptId}">
                        ${item.deptName}
                    </option>
                `);
            });
        },

        function () {

            alert("Failed to load departments");
        }
    );
}

// ======================================
// LOAD COUNTRY FUNCTION
// ======================================

function loadCountry() {

    debugger;

    GetAjaxCall(

        'Master/GetCountryList',

        function (response) {

            $("#Country").empty();

            $("#Country").append(`
                <option value="">Select Country</option>
            `);

            $.each(response.data, function (index, item) {

                $("#Country").append(`
                    <option value="${item.countryId}">
                        ${item.countryName}
                    </option>
                `);
            });
        },

        function () {

            alert("Failed to load country");
        }
    );
}

// ======================================
// LOAD STATE FUNCTION
// ======================================

function BindState() {

    debugger;

    var CountryId = $("#Country").val();

    GetAjaxCall(

        'Master/GetStateByCountryList?CId=' + CountryId,

        function (response) {

            $("#State").empty();

            $("#State").append(`
                <option value="">Select State</option>
            `);

            $.each(response.data, function (index, item) {

                $("#State").append(`
                    <option value="${item.stateId}">
                        ${item.stateName}
                    </option>
                `);
            });
        },

        function () {

            alert("Failed to load state");
        }
    );
}

// ======================================
// LOAD CITY FUNCTION
// ======================================

function BindCity() {

    debugger;

    var StateId = $("#State").val();

    GetAjaxCall(

        'Master/GetCityByStateList?SId=' + StateId,

        function (response) {

            $("#City").empty();

            $("#City").append(`
                <option value="">Select City</option>
            `);

            $.each(response.data, function (index, item) {

                $("#City").append(`
                    <option value="${item.cityId}">
                        ${item.cityName}
                    </option>
                `);
            });
        },

        function () {

            alert("Failed to load city");
        }
    );
}

// ======================================
// LOAD DESIGNATION FUNCTION
// ======================================

function loadDesignation() {

    debugger;

    var departId = $("#Department").val();

    GetAjaxCall(

        'Master/GetDesignationByDepartmentList?DepartId=' + departId,

        function (response) {

            $("#Designation").empty();

            $("#Designation").append(`
                <option value="">Select Designation</option>
            `);

            $.each(response.data, function (index, item) {

                $("#Designation").append(`
                    <option value="${item.desigId}">
                        ${item.desigName}
                    </option>
                `);
            });
        },

        function () {

            alert("Failed to load designation");
        }
    );
}

function loadEmployeeByIdUpdate(EID) {

    GetAjaxCall(

        'EmployeeRegistration/GetEmployeeById?EID=' + EID,

        function (response) {
            debugger;
            if (response.status && response.data) {
                debugger;
                let item = response.data;
                // ===============================
                // DISABLE PASSWORD FIELDS
                // ===============================

                $("#PasswordHash").prop("disabled", true);

                $("#ConfirmPassword").prop("disabled", true);

                // hide eye icons

                $(".toggle-password").hide();

                $(".toggle-confirm-password").hide();

                // show warning message

                $("#passwordWarning").show();

                var date = new Date(item.dateOfBirth);

                $("#DateOfBirth").datepicker("setDate", date).val($.datepicker.formatDate('dd/mm/yy', date));

                $("#FirstName").val(item.firstName);
                $("#LastName").val(item.lastName);
                $("#Gender").val(item.gender);
                $("#Email").val(item.email);
                $("#MobileNumber").val(item.phoneNumber);
                $("#AddressLine1").val(item.addressLine1);
                $("#AddressLine2").val(item.addressLine2);

                $("#PostalCode").val(item.postalCode);
                $("#Salary").val(item.salary);
                $("#Username").val(item.username);

                // dropdown ke liye delay important
                loadDepartments();
                loadCountry();

                setTimeout(function () {

                    $("#Department").val(item.department).trigger("change");
                    $("#Country").val(item.country).trigger("change");

                    setTimeout(function () {
                        $("#State").val(item.state).trigger("change");

                        setTimeout(function () {
                            $("#City").val(item.city);
                            $("#Designation").val(item.designation);
                        }, 300);

                    }, 300);

                }, 300);

                // image preview
                if (item.profileImage) {
                    $("#profilePreview").attr("src", ApiBaseURLWithoutAPI+item.profileImage);
                }
            }
        },

        function () {
            alert("Failed to load employee data");
        }
    );
}