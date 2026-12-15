$(document).ready(function () {

    $("#loginform").submit(function (e) {

        e.preventDefault();

        $(".error").text("");

        let isValid = true;

        if ($("#UserId").val().trim() === "") {

            $("#UserId")
                .next(".error")
                .text("UserId required");

            isValid = false;
        }

        if ($("#Password").val().trim() === "") {

            $("#Password")
                .next(".error")
                .text("Password required");

            isValid = false;
        }

        if (!isValid)
            return;

        let employee = {

            UserId: $("#UserId").val(),
            Password: $("#Password").val()
        };

        console.log(employee);

        $.ajax({

            url: ApiBaseURL + 'Account/Login',

            type: 'POST',

            contentType: 'application/json',

            data: JSON.stringify(employee),

            beforeSend: function () {

                $("#btnSubmit").html("Loading...");
                $("#btnSubmit").prop("disabled", true);
            },

            success: function (response) {
                debugger;
                console.log(response);

                if (response.status === true) {
                    debugger;
                    //alert(response.message);
                    //localStorage.setItem(
                    //    "token",
                    //    response.data.token
                    //);

                    //// OPTIONAL USER INFO
                    //localStorage.setItem(
                    //    "userId",
                    //    response.data.userId
                    //);
                    //localStorage.getItem("token");

                    localStorage.setItem("token", response.data.token);

                    console.log(response.data.token);

                    window.location.href = "/Home/Index";
                }
                else {

                    alert(response.message);
                }
            },

            error: function () {

                alert("Something went wrong");
            },

            complete: function () {

                $("#btnSubmit").html("Login");

                $("#btnSubmit").prop("disabled", false);
            }
        });

    });

});