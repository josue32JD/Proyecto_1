$(document).ready(function () {

    function muestraError(input, mensaje) {
        $(input).addClass('is-invalid');
        if ($(input).next('.error-msg').length === 0) {
            $(input).after('<span class="error-msg text-danger small">' + mensaje + '</span>');
        } else {
            $(input).next('.error-msg').text(mensaje);
        }
    }

    function limpiar(input) {
        $(input).removeClass('is-invalid');
        $(input).next('.error-msg').remove();
    }

    function normalizarNumero(valor) {
        if (!valor) {
            return 0;
        } 
        return parseFloat(String(valor).replace(',', '.'));
    }

    // Validación de nota
    function validarNota() {
        var valor = $('#Nota').val();
        var nota = normalizarNumero(valor);

        if (isNaN(nota) || valor.trim() === '') {
            muestraError('#Nota', 'Debe ingresar una nota válida');
            return false;
        }
        if (nota < 0 || nota > 10) {
            muestraError('#Nota', 'La nota debe estar entre 0 y 10');
            return false;
        }

        limpiar('#Nota');
        return true;
    }

    function validarObservaciones() {
        var Observaciones = $('#Observaciones').val().trim();
        if (!Observaciones || Observaciones.length < 3) {
            muestraError('#Observaciones', 'Las observaciones son obligatorias');
            return false;
        }
        limpiar('#Observaciones');
        return true;
    }

    function validarTipoParticipacion() {
        if (!$('#TipoParticipacion').val()) {
            muestraError('#TipoParticipacion', 'Debe seleccionar un tipo de participación del estudiantes');
            return false;
        }
        limpiar('#TipoParticipacion');
        return true;
    }

    function validarCurso() {
        var curso = $('#IdMatricula').val();
        if (!curso) {
            muestraError('#IdMatricula', 'Debe seleccionar un curso');
            return false;
        }
        limpiar('#IdMatricula');
        return true;
    }

    // Actualizar estado automáticamente al cambiar la nota
    $('#Nota').on('input', function () {
        var nota = normalizarNumero($(this).val());
        var $estado = $('#Estado');

        if (!isNaN(nota)) {
            if (nota >= 7) {
                $estado.val('Aprobado').removeClass('text-danger').addClass('text-success');
            } else {
                $estado.val('Reprobado').removeClass('text-success').addClass('text-danger');
            }
        } else {
            $estado.val('');
        }
    });

    // Eventos en tiempo real
    $('#Nota').blur(validarNota).keyup(validarNota);
    $('#Observaciones').blur(validarObservaciones).keyup(validarObservaciones);
    $('#TipoParticipacion').blur(validarTipoParticipacion).keyup(validarTipoParticipacion);
    $('#IdMatricula').blur(validarCurso).keyup(validarCurso);

    // Validación global antes del envío
    window.ValidarEvaluacionCompleta = function () {
        return validarNota() && validarObservaciones() && validarTipoParticipacion() && validarCurso();
    }

    // Envío del formulario
    $('#FormularioEvaluacion').submit(function (e) {
        e.preventDefault();

        // Validar antes de enviar
        if (!window.ValidarEvaluacionCompleta()) {
            return;
        }

        var datos = {
            IdEvaluacion: $('#IdEvaluacion').val(), 
            IdEstudiante: $('#IdEstudiante').val(),
            IdMatricula: $('#IdMatricula').val(),
            Nota: parseFloat($('#Nota').val().replace(',', '.')),
            TipoParticipacion: $('#TipoParticipacion').val(),
            Observaciones: $('#Observaciones').val(),
            Estado: $('#Estado').val()
        };

        // Deshabilitar botón
        var $btn = $('#btnGuardar');
        $btn.prop('disabled', true).html('<i class="fa fa-spinner fa-spin"></i> Actualizando...');

        $.ajax({
            url: '/Evaluaciones/Edit',
            type: 'POST',
            data: datos,
            success: function (response) {
                if (response.success) {
                    // Mostrar mensaje de éxito
                    mostrarMensaje(response.mensaje, true);

                    // Actualizar el estado en el campo (por si cambió)
                    $('#Estado').val(response.evaluacion.estado);

                    // Rehabilitar el botón para que pueda editar de nuevo
                    $btn.prop('disabled', false).html('<i class="fa fa-save"></i> Actualizar Evaluación');

                } else {
                    mostrarMensaje(response.mensaje, false);
                    $btn.prop('disabled', false).html('<i class="fa fa-save"></i> Actualizar Evaluación');
                }
            },
            error: function (xhr, status, error) {
                mostrarMensaje('Error al actualizar la evaluación: ' + error, false);
                $btn.prop('disabled', false).html('<i class="fa fa-save"></i> Actualizar Evaluación');
            }
        });
    });

    function mostrarMensaje(texto, exito) {
        var tipo = exito ? 'alert-success' : 'alert-danger';
        $('.alert').remove();
        $('<div class="alert ' + tipo + ' text-center mt-3" role="alert"></div>')
            .text(texto)
            .hide()
            .appendTo('.card')
            .fadeIn(300)
            .delay(3000)
            .fadeOut(600, function () { $(this).remove(); });
    }
});