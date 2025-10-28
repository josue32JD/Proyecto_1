$(document).ready(function () {

    // Función para mostrar un mensaje de error debajo de un input
    function muestraError(input, mensaje) {
        $(input).addClass('is-invalid');
        if ($(input).next('.error-msg').length === 0) {
            $(input).after('<span class="error-msg text-danger small">' + mensaje + '</span>');
        } else {
            $(input).next('.error-msg').text(mensaje);
        }
    }

    // Función para limpiar el error de un input
    function limpiar(input) {
        $(input).removeClass('is-invalid');
        $(input).next('.error-msg').remove();
    }

    // Función para convertir valor con coma a número decimal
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
            IdEstudiante: $('#IdEstudiante').val(),
            IdMatricula: $('#IdMatricula').val(),
            Nota: parseFloat($('#Nota').val().replace(',', '.')),
            TipoParticipacion: $('#TipoParticipacion').val(),
            Observaciones: $('#Observaciones').val(),
            Estado: $('#Estado').val()
        };

        // Deshabilitar botón
        var $btn = $('#btnGuardar');

        $btn.prop('disabled', true).html('<i class="fa fa-spinner fa-spin"></i> Guardando...');

        $.ajax({
            url: '/Evaluaciones/Create',
            type: 'POST',
            data: datos,
            success: function (response) {

                if (response.success) {
                    mostrarMensaje(response.mensaje, 'success');

                    // Mostrar resumen de la evaluación
                    if (response.evaluacion) {
                        var resumen = '<div class="alert alert-success mt-3">';
                        resumen += '<h5><i class="fa fa-check-circle"></i> Evaluación Registrada</h5>';
                        resumen += '<p><strong>Nota:</strong> ' + response.evaluacion.nota + '</p>';
                        resumen += '<p><strong>Estado:</strong> ' + response.evaluacion.estado + '</p>';
                        if (response.evaluacion.tipoParticipacion) {
                            resumen += '<p><strong>Participación:</strong> ' + response.evaluacion.tipoParticipacion + '</p>';
                        }
                        resumen += '<hr>';
                        resumen += '<a href="/Evaluaciones/Index" class="btn btn-primary">Evaluar otro estudiante</a> ';
                        resumen += '<a href="/Evaluaciones/Edit/' + response.idEvaluacion + '" class="btn btn-warning">Modificar evaluación</a>';
                        resumen += '</div>';

                        $('#mensaje').html(resumen);
                        $('#FormularioEvaluacion').hide();
                    } else {
                        // Si no hay evaluación, limpia el formulario
                        $('#FormularioEvaluacion')[0].reset();
                        $('#Estado').val('');

                        setTimeout(function () {
                            window.location.href = '/Evaluaciones/Index';
                        }, 2000);
                    }
                } else {
                    mostrarMensaje(response.mensaje, 'danger');
                    $btn.prop('disabled', false).html('<i class="fa fa-save"></i> Guardar Evaluación');
                }
            },
            error: function (xhr, status, error) {
                mostrarMensaje('Error al guardar la evaluación: ' + error, 'danger');
                $btn.prop('disabled', false).html('<i class="fa fa-save"></i> Guardar Evaluación');
            }
        });

        /* Mostrar mensajes*/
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
    })
});



