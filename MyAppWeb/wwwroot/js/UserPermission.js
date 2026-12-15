$(document).ready(function () {
    debugger;
    loadAllEmployee();

});
function loadAllEmployee() {

    GetAjaxCall(

        'EmployeeRegistration/GetAllEmployeeForDropDwn',

        function (response) {
            debugger;
            $("#ddlEmployee").empty();
            $("#ddlEmployee").append('<option value="">Select Employee</option>');

            // SAFE CHECK
            if (!response || !response.data) {
                console.log("Invalid response:", response);
                return;
            }

            $.each(response.data.empList, function (index, item) {

                $("#ddlEmployee").append(
                    '<option value="' + item.employeeId + '">' +
                    item.firstName + ' ' + item.lastName +
                    '</option>'
                );

            });
            $("#menuContainer").empty();
            $.each(response.data.mainMenuList, function (index, mainMenu) {

                var subMenuId = "submenu_" + mainMenu.mainMenuId;

                var html = '';

                // Main Menu
                html += '<div class="upm-menu-wrapper">';

                html += '<div class="upm-main-menu">';
                html += '<button type="button" class="upm-expand-btn" onclick="toggleMenu(\'' + subMenuId + '\',this)">+</button>';
                html += '<input type="checkbox" class="main-menu-checkbox" value="' + mainMenu.mainMenuId + '" data-mainmenuid="' + mainMenu.mainMenuId + '"/>';
                html += '<span class="upm-menu-name">' + mainMenu.mainMenuName + '</span>';
                html += '</div>';

                // Sub Menu Start
                html += '<div id="' + subMenuId + '" class="upm-submenu">';

                $.each(response.data.menuList, function (i, menu) {

                    if (menu.mainMenuId == mainMenu.mainMenuId) {

                        html += '<div class="upm-submenu-item">';
                        html += '<input type="checkbox" class="sub-menu-checkbox" data-mainmenuid="' + mainMenu.mainMenuId + '" value="' + menu.menuId + '" />';
                        html += menu.menuName;
                        html += '</div>';
                    }
                });

                html += '</div>';
                html += '</div>';

                $("#menuContainer").append(html);
            });

        },

        function () {
            alert("Failed to load employees");
        }
    );
}

$(document).on("click", "#btnSavePermission", function () {
    debugger;
    var employeeId = $("#ddlEmployee").val();

    if (!employeeId) {
        alert("Please select employee");
        return;
    }

    var selectedMenus = [];

    $(".sub-menu-checkbox:checked").each(function () {

        selectedMenus.push({
            UserId: employeeId,
            MainMenuId: parseInt($(this).data("mainmenuid")),
            MenuId: parseInt($(this).val())
        });

    });

    var selectedMainMenus = [];

    //$(".main-menu-checkbox:checked").each(function () {

    //    selectedMainMenus.push({
    //        UserId: employeeId,
    //        MainMenuId: parseInt($(this).val())
    //    });

    //});
    $(".main-menu-checkbox").each(function () {

        if ($(this).prop("checked") || $(this).prop("indeterminate")) {

            selectedMainMenus.push({
                UserId: employeeId,
                MainMenuId: parseInt($(this).val())
            });
        }
    });

    console.log(selectedMenus);

    var requestData = {
        MainMenuList: selectedMainMenus,
        MenuList: selectedMenus
        
    };

   // console.log(requestData);
    console.log(JSON.stringify(requestData));

    PostAjaxCall(

        'UserPermission/AddUserMenuPermission',

        requestData,

        "#btnSavePermission",

        `<i class="fa fa-save"></i>Save Permissions`,

        "Inserting...",

        function (response) {

            console.log(response);

            if (response.status == true) {
                alert(response.message);
                window.location.href = "/Account/Login";
            }
            else {

            }
        },

        function (xhr) {

            alert("Something went wrong");
        }
    );

});
$(document).on("change", "#ddlEmployee", function () {
    debugger;
    var employeeId = $(this).val();

    if (!employeeId) {
        return;
    }

    loadEmployeePermissions(employeeId);
});
$(document).on("change", ".sub-menu-checkbox", function () {
    var employeeId = $("#ddlEmployee").val();

    if (!employeeId) {
        alert("Please select employee first");
        $(this).prop("checked", false);
        return;
    }
    var mainMenuId = $(this).data("mainmenuid");

    var total = $(".sub-menu-checkbox[data-mainmenuid='" + mainMenuId + "']").length;
    var checked = $(".sub-menu-checkbox[data-mainmenuid='" + mainMenuId + "']:checked").length;

    var parent = $(".main-menu-checkbox[data-mainmenuid='" + mainMenuId + "']");

    if (checked === 0) {
        parent.prop("checked", false);
        parent.prop("indeterminate", false);
    }
    else if (checked === total) {
        parent.prop("checked", true);
        parent.prop("indeterminate", false);
    }
    else {
        parent.prop("checked", false);
        parent.prop("indeterminate", true);
    }

});
function toggleMenu(id, btn) {

    var el = document.getElementById(id);

    if (!el) {
        console.log("Submenu not found:", id);
        return;
    }

    if (el.style.display === "block") {
        el.style.display = "none";
        btn.innerHTML = "+";
    }
    else {
        el.style.display = "block";
        btn.innerHTML = "−";
    }
}
$(document).on("change", ".main-menu-checkbox", function () {
    var employeeId = $("#ddlEmployee").val();

    if (!employeeId) {
        alert("Please select employee first");
        $(this).prop("checked", false);
        return;
    }
    var mainMenuId = $(this).data("mainmenuid");
    var isChecked = $(this).prop("checked");

    $(".sub-menu-checkbox[data-mainmenuid='" + mainMenuId + "']")
        .prop("checked", isChecked);

});
function loadEmployeePermissions(employeeId) {

    $(".main-menu-checkbox").prop("checked", false);
    $(".sub-menu-checkbox").prop("checked", false);
    $(".main-menu-checkbox").prop("indeterminate", false);

    GetAjaxCall(
        "UserPermission/GetEmployeePermissions?employeeId=" + employeeId,

        function (response) {

            // 3. Main menu check
            $.each(response.data.mainMenuList, function (i, item) {

                $(".main-menu-checkbox[value='" + item.mainMenuId + "']")
                    .prop("checked", true);
            });

            // 4. Sub menu check
            $.each(response.data.menuList, function (i, item) {

                $(".sub-menu-checkbox[value='" + item.menuId + "']")
                    .prop("checked", true);
            });

            // 5. Parent-child state fix
            updateParentCheckboxState();
        },

        function () {
            alert("Failed to load permissions");
        }
    );
}
function updateParentCheckboxState() {

    $(".main-menu-checkbox").each(function () {

        var mainMenuId = $(this).data("mainmenuid");

        var total = $(".sub-menu-checkbox[data-mainmenuid='" + mainMenuId + "']").length;

        var checked = $(".sub-menu-checkbox[data-mainmenuid='" + mainMenuId + "']:checked").length;

        if (checked === 0) {

            $(this).prop("checked", false);
            $(this).prop("indeterminate", false);

        } else if (checked === total) {

            $(this).prop("checked", true);
            $(this).prop("indeterminate", false);

        } else {

            $(this).prop("checked", false);
            $(this).prop("indeterminate", true);
        }
    });
}