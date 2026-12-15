var CurrentStep = 1;
var TotalSteps = 6;

$(document).ready(function () {

    ShowStep(1);

});

function ShowStep(step) {

    $(".wizard-step").hide();

    switch (step) {

        case 1:

            $("#stepPersonalInfo").show();

            break;

        case 2:

            $("#stepEmploymentInfo").show();

            break;

        case 3:

            $("#stepSalaryInfo").show();

            break;

        case 4:

            $("#stepBankInfo").show();

            break;

        case 5:

            $("#stepDocuments").show();

            break;

        case 6:

            $("#stepReview").show();

            break;

    }

    CurrentStep = step;

    UpdateWizard(step);

}

//function NextStep() {

//    if (CurrentStep < TotalSteps) {

//        ShowStep(CurrentStep + 1);

//    }

//}
function NextStep() {
    debugger;

    if (CurrentStep < TotalSteps) {

        ShowStep(CurrentStep + 1);

    }

}

function PreviousStep() {

    if (CurrentStep > 1) {

        ShowStep(CurrentStep - 1);

    }

}

function GoToStep(step) {

    if (step >= 1 && step <= TotalSteps) {

        ShowStep(step);

    }

}

function UpdateWizard(step) {

    $(".wizard-item").removeClass("active completed");

    for (var i = 1; i <= 6; i++) {

        if (i < step) {

            $("#wizardStep" + i).addClass("completed");

        }
        else if (i == step) {

            $("#wizardStep" + i).addClass("active");

        }

    }

}

//function UpdateWizard(step) {

//    $(".wizard-item").removeClass("active completed");

//    $(".wizard-item").each(function (index) {

//        var stepNo = index + 1;

//        if (stepNo < step) {

//            $(this).addClass("completed");

//        }
//        else if (stepNo == step) {

//            $(this).addClass("active");

//        }

//    });

