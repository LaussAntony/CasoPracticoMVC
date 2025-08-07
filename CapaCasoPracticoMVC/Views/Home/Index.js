
$(document).ready(function () {

    //fnLimpiar();

    configParamsObj2 = {
        width: '100%',
        dropdownAutoWidth: true,
        placeholder: 'TODOS', // Place holder text to place in the select
        minimumResultsForSearch: 5 // Overrides default of 15 set above
    };
    $("#cmbTipoMovimiento").select2(configParamsObj2);

    //$("#cmbUsuario").select2(configParamsObj);
    //$("#cmbUsuario").val("0");
    //$('#cmbUsuario').change();

    //$("#cmbSede").select2(configParamsObj);
    //$("#tabReporte").click();
    //fnInicioConfigSede();
    //fnListaCombo()
    fnObtieneHorasRecuperadas();

});

function fnObtieneHorasRecuperadas() {
let sHoras = "";
let oData = { vCodPlanilla: ""};
    fnLlamadaAjax(oData, "HomeController.cs/fnListaAsistenciaCodigo");
    console.log(sData);
    console.log(aResponse);
//if (sData !== "") {
//let aResponse = sData.split('*');
//if (parseInt(aResponse[0]) === 1) {
//    sHoras = aResponse[1];
//}
//}
   //return sHoras;
}

function fnLlamadaAjax(oData, sMetodo, sChar = '*') {
    sData = "";
    $.ajax({
        type: 'POST',
        url: sMetodo,
        data: JSON.stringify(oData),
        contentType: "application/json;charset=utf-8",
        dataType: 'json',
        async: false,
        success: function (data) {
            //OK                    
            if ($.trim(data.d.iTipoResultado) === "1") {
                //Html  
                sData = data.d.iTipoResultado + sChar + data.d.sValor1 + sChar + data.d.sValor2;
            } else if (data.d.iTipoResultado === "99") {
                bootbox.alert(data.d.sMensajeError, function () {
                    window.location = "../Default.aspx";
                });
            }
            //ERROR
            else {
                bootbox.alert(data.d.sMensajeError);
                return false;
            }
        },
        error: function (jqXHR, textStatus, errorThrown) {
        }
    });
}