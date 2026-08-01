

$(document).ready(function () {
    LoadLayOutData();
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
//function LoadLayOutData() {

//    debugger;

//    GetAjaxCall(

//        'User/GetdataLayout',

//        function (response) {

//            debugger;
//            response.data.userImage;
//        },

//        function () {

//            alert("Failed to load country");
//        }
//    );
//}
