$(document).ready(function () {

    function muestraError(input, mensaje) {
        $(input).addClass('is-invalid');
        if ($(input).next('.error-msg').length === 0) {
            $(input).after('<span class="error-msg text-danger">' + mensaje + '</span>');
        } else {
            $(input).next('.error-msg').text(mensaje);
        }
    }

    function limpiar(input) {
        $(input).removeClass('is-invalid');
        $(input).next('.error-msg').remove();
    }

    // Validaciones individuales
    function validarNombre() {
        var nombre = $('#Nombre').val().trim();
        if (!nombre || nombre.length < 3) {
            muestraError('#Nombre', 'El nombre es obligatorio (mínimo 3 caracteres)');
            return false;
        }
        limpiar('#Nombre');
        return true;
    }

    function validarDescripcion() {
        var Descripcion = $('#Descripcion').val().trim();
        if (!Descripcion || Descripcion.length < 3) {
            muestraError('#Descripcion', 'Los apellidos son obligatorios (mínimo 3 caracteres)');
            return false;
        }
        limpiar('#Descripcion');
        return true;
    }

    // Eventos de validación en tiempo real
    $('#Nombre').blur(validarNombre).keyup(validarNombre);
    $('#Descripcion').blur(validarDescripcion).keyup(validarDescripcion);

    // Validación global antes del envío
    window.ValidarCursoCompleto = function () {
        return validarNombre() && validarDescripcion();
    }

    // Envío por Ajax
    $('#FormularioCurso').submit(function (e) {
        e.preventDefault();

        if (!window.ValidarCursoCompleto()) {
            return;
        }

        var datos = {
            Nombre: $('#Nombre').val(),
            Descripcion: $('#Descripcion').val(),
            Activo: $('#Activo').val() === 'true'
        };

        $.ajax({
            url: '/Cursos/Create',
            type: 'POST',
            data: datos,
            success: function (response) {
                if (response.success) {
                    $('#FormularioCurso')[0].reset();
                    mostrarMensaje(response.mensaje, true);
                } else {
                    mostrarMensaje(response.mensaje, false);
                }
            },
            error: function (xhr, status, error) {
                mostrarMensaje('Error al registrar el docente: ' + error, false);
            }
        });
    });

    // Mostrar mensajes
    function mostrarMensaje(texto, exito) {
        var tipo = exito ? 'alert-success' : 'alert-danger';
        $('.alert').remove();
        $('<div class="alert ' + tipo + ' text-center mt-3" role="alert"></div>')
            .text(texto)
            .hide()
            .appendTo('.card')
            .fadeIn(300)
            .delay(2500)
            .fadeOut(600, function () { $(this).remove(); });
    }

});