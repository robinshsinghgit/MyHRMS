

let currentPage = 1;

let pageSize = 10;

let totalRecords = 0;


$(document).ready(function () {

    debugger;

 


    $("#FromDate").datepicker({
        dateFormat: "dd/mm/yy",
        changeMonth: true,
        changeYear: true,
        yearRange: "1950:2050",
        showAnim: "slideDown",
        defaultDate: new Date()
    }).datepicker("setDate", new Date());

    $("#ToDate").datepicker({
        dateFormat: "dd/mm/yy",
        changeMonth: true,
        changeYear: true,
        yearRange: "1950:2050",
        showAnim: "slideDown",
        defaultDate: new Date()
    }).datepicker("setDate", new Date());

    loadDepartments();
    loadAllEmployee();



    // DYNAMIC IMAGE CLICK
    $(document).on("click", ".profile-img", function () {

        var imgSrc = $(this).attr("src");

        $("#popupImage").attr("src", imgSrc);

        $("#imageModal").fadeIn();

    });

    $(".close-btn").click(function () {

        $("#imageModal").fadeOut();

    });

    // OUTSIDE CLICK CLOSE
    $("#imageModal").click(function (e) {

        if (e.target.id == "imageModal") {

            $("#imageModal").fadeOut();

        }

    });

});


//function loadAllEmployee() {

//    debugger;

//    let employeeReq = {

//        FromDate: $("#FromDate").val(),
//        ToDate: $("#ToDate").val(),
//        DepartmentId: $("#Department").val(),
//        DesignationId: $("#Designation").val()
//    };

//    console.log(employeeReq);

//    PostAjaxCall(

//        'EmployeeRegistration/GetEmployee',

//        employeeReq,

//        "#btnSubmit",

//        `<i class="fa fa-search"></i>Search`,

//        "Searching...",

//        function (response) {
//            console.log(response);

//            let tbody = $("#employeeTableBody");

//            tbody.empty();

//            alert("Employee Data Found");
//        },

//        function (xhr) {

//            alert("Something went wrong");
//        }
//    );
//}

function loadAllEmployee() {

    debugger;

    let employeeReq = {

        FromDate: $("#FromDate").val(),
        ToDate: $("#ToDate").val(),
        DepartmentId: $("#Department").val(),
        DesignationId: $("#Designation").val(),
        PageNumber: currentPage,
        PageSize: pageSize
    };

    console.log(employeeReq);

    PostAjaxCall(

        'EmployeeRegistration/GetEmployee',

        employeeReq,

        "#btnSubmit",

        `<i class="fa fa-search"></i>Search`,

        "Searching...",

        function (response) {

            console.log(response);

            let tbody = $("#employeeTableBody");

            tbody.empty();

            if (response.status == true) {

                totalRecords = response.totalRecords;
                let employeeList = response.data;

                $.each(employeeList, function (index, item) {

                    let row = `

                        <tr>

                            <td>${index + 1}</td>
                            <td>${item.employeeID}</td>

                            <td>${item.firstName} ${item.lastName}</td>

                            <td>${item.gender}</td>

                            <td>${item.email}</td>

                            <td>${item.phoneNumber}</td>

                            <td>
                                <span class="badge-department">
                                    ${item.departmentName ?? ''}
                                </span>
                            </td>

                            <td>${item.designationName ?? ''}</td>

                            <td>${item.salary ?? ''}</td>

                            <td>${item.dateOfBirth}</td>
                            <td>
                             <img src="${ApiBaseURLWithoutAPI}${item.profileImage}" class="profile-img">
                            </td>

                            <td>
                                <button class="action-btn edit-btn" onclick="editEmployee('${item.employeeID}')">
                                    <i class="fa fa-pen"></i>
                                </button>

                                <button class="action-btn delete-btn">

                                    <i class="fa fa-trash"></i>

                                </button>

                            </td>

                        </tr>
                    `;

                    tbody.append(row);
                });
                renderPagination();
               // alert("Employee Data Found");
            }
            else {

                tbody.append(`
                    <tr>
                        <td colspan="10" class="text-center">
                            No Record Found
                        </td>
                    </tr>
                `);
            }
        },

        function (xhr) {

            alert("Something went wrong");
        }
    );
}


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


function renderPagination() {

    let totalPages = Math.ceil(totalRecords / pageSize);

    let html = '';

    // PREVIOUS BUTTON

    html += `
        <button onclick="changePage(${currentPage - 1})"
        ${currentPage == 1 ? 'disabled' : ''}>
            <i class="fa fa-angle-left"></i>
        </button>
    `;

    // PAGE BUTTONS

    for (let i = 1; i <= totalPages; i++) {

        html += `
            <button 
                class="${currentPage == i ? 'active' : ''}"
                onclick="changePage(${i})">
                ${i}
            </button>
        `;
    }

    // NEXT BUTTON

    html += `
        <button onclick="changePage(${currentPage + 1})"
        ${currentPage == totalPages ? 'disabled' : ''}>
            <i class="fa fa-angle-right"></i>
        </button>
    `;

    $("#paginationContainer").html(html);

    // PAGE INFO

    let start = ((currentPage - 1) * pageSize) + 1;

    let end = start + pageSize - 1;

    if (end > totalRecords) {
        end = totalRecords;
    }

    $("#pageInfo").html(
        `Showing ${start} to ${end} of ${totalRecords} entries`
    );
}
function changePage(page) {

    let totalPages = Math.ceil(totalRecords / pageSize);

    if (page < 1 || page > totalPages) {
        return;
    }

    currentPage = page;

    loadAllEmployee();
}
function changePageSize() {

    pageSize = $("#PageSize").val();

    currentPage = 1;

    loadAllEmployee();
}
function editEmployee(employeeID) {

    window.location.href = "/EmployeeRegistration/AddEmployee?EID=" + employeeID;

}

