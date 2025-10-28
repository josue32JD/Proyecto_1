$(document).ready(function () {

    function muestraError(input, mensaje) {
        $(input).addClass('is-invalid');
        if ($(input).next('.error-msg').length === 0) {
            $(input).after('<span class="error-msg text-danger small d-block">' + mensaje + '</span>');
        } else {
            $(input).next('.error-msg').text(mensaje);
        }
    }

    function limpiar(input) {
        $(input).removeClass('is-invalid');
        $(input).next('.error-msg').remove();
    }

    // Validaciones individuales
    function validarCuatrimestre() {
        var cuatrimestre = $('#cmbCuatrimestre').val();
        if (!cuatrimestre) {
            muestraError('#cmbCuatrimestre', 'Debe seleccionar un cuatrimestre');
            return false;
        }
        limpiar('#cmbCuatrimestre');
        return true;
    }

    function validarCurso() {
        var curso = $('#cmbCurso').val();
        if (!curso) {
            muestraError('#cmbCurso', 'Debe seleccionar un curso');
            return false;
        }
        limpiar('#cmbCurso');
        return true;
    }

    // Eventos de validación en tiempo real
    $('#cmbCuatrimestre').blur(validarCuatrimestre).change(validarCuatrimestre);
    $('#cmbCurso').blur(validarCurso).change(validarCurso);

    // Validación global
    window.ValidarEstadisticasCompleto = function () {
        return validarCuatrimestre() && validarCurso();
    }

    // Evento del botón consultar
    $('#btnConsultar').click(function () {
        consultar();
    });

    function consultar() {
        if (!window.ValidarEstadisticasCompleto()) {
            return;
        }

        var cuatrimestre = $('#cmbCuatrimestre').val();
        var curso = $('#cmbCurso').val();

        // Ocultar mensajes previos
        $('#mensajeInicial').hide();
        $('#resultados').hide();
        $('#mensajeError').hide();

        // AJAX
        $.ajax({
            url: '/Estadisticas/ObtenerEstadisticas',
            type: 'POST',
            data: {
                idCuatrimestre: cuatrimestre,
                idCurso: curso
            },
            success: function (response) {
                if (response.success) {
                    mostrarResultados(response.data);
                    mostrarMensaje('Estadísticas cargadas correctamente', true);
                } else {
                    mostrarMensaje(response.mensaje, false);
                }
            },
            error: function (xhr, status, error) {
                mostrarMensaje('Error al consultar las estadísticas', false);
            }
        });
    }

    function mostrarResultados(data) {
        // Llenar datos
        $('#totalEstudiantes').text(data.TotalEstudiantes);
        $('#evaluados').text(data.Evaluados);
        $('#porcParticipacion').text(data.PorcentajeParticipacion.toFixed(1));
        $('#aprobados').text(data.Aprobados);
        $('#porcAprobados').text(data.PorcentajeAprobacion.toFixed(1));
        $('#reprobados').text(data.Reprobados);

        var porcReprobados = 100 - data.PorcentajeAprobacion;
        $('#porcReprobados').text(porcReprobados.toFixed(1));
        $('#promedio').text(data.PromedioGeneral.toFixed(2));
        $('#partAlta').text(data.ParticipacionAlta);
        $('#partMedia').text(data.ParticipacionMedia);
        $('#partBaja').text(data.ParticipacionBaja);

        // Mostrar sin animación
        $('#resultados').show();
    }

    // Mostrar mensajes sin animaciones
    function mostrarMensaje(texto, exito) {
        var tipo = exito ? 'alert-success' : 'alert-danger';
        var icono = exito ? 'fa-check-circle' : 'fa-exclamation-triangle';

        // Remover mensajes anteriores
        $('#mensaje-notificacion').remove();

        var mensaje = $('<div id="mensaje-notificacion" class="alert ' + tipo + ' alert-dismissible" role="alert" style="position: fixed; top: 80px; left: 50%; transform: translateX(-50%); z-index: 9998; min-width: 300px; max-width: 600px; box-shadow: 0 4px 6px rgba(0,0,0,0.2);"></div>')
            .html('<i class="fa ' + icono + '"></i> ' + texto +
                '<button type="button" class="close" data-dismiss="alert">&times;</button>')
            .appendTo('body');

        // Auto-remover después de 3 segundos
        setTimeout(function () {
            mensaje.remove();
        }, 3000);
    }
});