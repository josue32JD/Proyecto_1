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

    // Validaciones individuales (con IDs en minúscula)
    function validarUsuario() {
        var usuario = $('#Usuario').val().trim();  // ← minúscula
        if (!usuario || usuario.length < 3) {
            muestraError('#Usuario', 'El usuario es obligatorio (mínimo 3 caracteres)');
            return false;
        }
        limpiar('#Usuario');
        return true;
    }

    function validarContrasena() {
        var contra = $('#Contrasena').val().trim();  // ← minúscula
        if (!contra || contra.length < 6) {
            muestraError('#Contrasena', 'La contraseña debe tener al menos 6 caracteres');
            return false;
        }
        limpiar('#Contrasena');
        return true;
    }

    // Eventos de validación en tiempo real
    $('#Usuario').blur(validarUsuario).keyup(validarUsuario);
    $('#Contrasena').blur(validarContrasena).keyup(validarContrasena);

    // Validación global antes del envío
    window.ValidarLoggin = function () {
        return validarUsuario() && validarContrasena();
    }

    // Envío por Ajax
    $('#FormularioLogin').submit(function (e) {
        e.preventDefault();

        if (!window.ValidarLoggin()) {
            return;
        }

        var datos = {
            Usuario: $('#Usuario').val(),   
            Contrasena: $('#Contrasena').val()  
        };

        // Deshabilitar botón mientras procesa
        var $btn = $('button[type="submit"]');
        $btn.prop('disabled', true).text('Validando...');

        $.ajax({
            url: '/Loggin/Create',
            type: 'POST',
            data: datos,
            success: function (response) {
                if (response.success) {
                    // Login exitoso
                    mostrarMensaje(response.mensaje, true);

                    // Redirigir después de 1 segundo
                    setTimeout(function () {
                        window.location.href = response.redirectUrl;
                    }, 1000);
                } else {
                    // Login fallido
                    mostrarMensaje(response.mensaje, false);

                    // Si está bloqueado, deshabilitar formulario
                    if (response.bloqueado) {
                        $('#Usuario, #Contrasena').prop('disabled', true);
                        $btn.prop('disabled', true).text('Bloqueado');
                    } else {
                        $btn.prop('disabled', false).text('Ingresar');
                    }
                }
            },
            error: function (xhr, status, error) {
                mostrarMensaje('Error al loguear al usuario: ' + error, false);
                $btn.prop('disabled', false).text('Ingresar');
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
            .appendTo('.card-body')  // ← Cambié de '.card' a '.card-body'
            .fadeIn(300)
            .delay(2500)
            .fadeOut(600, function () { $(this).remove(); });
    }
});