

function GetAjaxCall(url, successCallback, errorCallback = null) {
    debugger;
    $.ajax({

        url: ApiBaseURL + url,

        type: 'GET',

        contentType: 'application/json',

        headers: GetTokenHeader(),

        success: function (response) {

            if (successCallback) {

                successCallback(response);
            }
        },

        error: function (xhr) {

            if (xhr.status === 401) {

                alert("Session Expired");

                localStorage.removeItem("token");

                window.location.href = "/Login";
            }

            if (errorCallback) {

                errorCallback(xhr);
            }
            else {

                alert("Something went wrong");
            }
        }
    });
}

function PostAjaxCall(url, data, buttonId, buttonText, loadingText, successCallback, errorCallback = null) {
    debugger;

    $.ajax({

        url: ApiBaseURL + url,

        type: 'POST',

        contentType: 'application/json',

        headers: GetTokenHeader(),

        data: JSON.stringify(data),

        beforeSend: function () {

            if (buttonId) {

                $(buttonId).html(loadingText);

                $(buttonId).prop("disabled", true);
            }
        },

        success: function (response) {

            if (successCallback) {

                successCallback(response);
            }
        },

        error: function (xhr) {

            if (xhr.status === 401) {

                alert("Session Expired");

                localStorage.removeItem("token");

                window.location.href = "/Login";
            }

            if (errorCallback) {

                errorCallback(xhr);
            }
            else {

                alert("Something went wrong");
            }
        },

        complete: function () {

            if (buttonId) {

                $(buttonId).html(buttonText);

                $(buttonId).prop("disabled", false);
            }
        }
    });
}
function GetTokenHeader() {

    var token = localStorage.getItem("token");

    return {
        "Authorization": "Bearer " + token
    };
}