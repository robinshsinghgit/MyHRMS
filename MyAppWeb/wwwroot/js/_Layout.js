

$(document).ready(function () {
    LoadLayOutData();
    LoadMenuData();
    $('.user-profile').click(function (e) {

        e.stopPropagation();

        $(this)
            .find('.profile-dropdown')
            .slideToggle(200);
    });

    $(document).click(function () {

        $('.profile-dropdown').slideUp(200);

    });

});
function toggleMenu(menuId) {

    var submenu = document.getElementById(menuId);

    if (submenu.style.display === "block") {
        submenu.style.display = "none";
    }
    else {
        submenu.style.display = "block";
    }
}
function LoadLayOutData() {

    GetAjaxCall(
        'User/GetdataLayout',
        function (response) {

            if (response.status === true) {

                var imagePath = ApiBaseURLWithoutAPI+response.data.userImage;

                if (imagePath) {
                    $("#profileImage").attr("src", imagePath);
                    $("#userName").text(response.data.userName);
                    $("#userName2").text(response.data.userName);
                }

            } else {
                alert("Data not found");
            }
        },
        function () {
            alert("Failed to load data");
        }
    );
}
function LoadMenuData() {

    GetAjaxCall(
        'User/MenuList',
        function (response) {
            debugger;
            if (response.status === true) {

                BindMenus(
                    response.data.mainMenuList,
                    response.data.menuList
                );

            }

        },
        function () {
            alert("Failed");
        }
    );
}
function BindMenus(mainMenus, menus) {

    let html = '';

    $.each(mainMenus, function (index, mainMenu) {

        let submenuId = "menu_" + mainMenu.mainMenuId;

        html += `
            <div class="menu-item"
                 onclick="toggleMenu('${submenuId}')">

                <span>
                    <i class="fa ${mainMenu.mainMenuIcon}"></i>
                    ${mainMenu.mainMenuName}
                </span>

                <i class="fa fa-angle-down"></i>

            </div>

            <div class="submenu" id="${submenuId}">
        `;

        let childMenus = menus.filter(x =>
            x.mainMenuId == mainMenu.mainMenuId
        );

        $.each(childMenus, function (i, menu) {

            html += `
                <a href="${menu.menuURL}">
                    ${menu.menuName}
                </a>
            `;
        });

        html += `</div>`;
    });

    $("#dynamicMenuContainer").html(html);
}