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
    function validarUsuario() {
        var usuario = $('#Usuario').val().trim();
        if (!usuario || usuario.length < 3) {
            muestraError('#Usuario', 'El usuario es obligatorio (mínimo 3 caracteres)');
            return false;
        }
        limpiar('#Usuario');
        return true;
    }

    function validarNombre() {
        var nombre = $('#Nombre').val().trim();
        if (!nombre || nombre.length < 3) {
            muestraError('#Nombre', 'El nombre es obligatorio (mínimo 3 caracteres)');
            return false;
        }
        limpiar('#Nombre');
        return true;
    }

    function validarApellidos() {
        var apellidos = $('#Apellidos').val().trim();
        if (!apellidos || apellidos.length < 3) {
            muestraError('#Apellidos', 'Los apellidos son obligatorios (mínimo 3 caracteres)');
            return false;
        }
        limpiar('#Apellidos');
        return true;
    }

    function validarEmail() {
        var email = $('#Email').val().trim();
        var regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        if (!email || !regex.test(email)) {
            muestraError('#Email', 'Ingrese un correo electrónico válido');
            return false;
        }
        limpiar('#Email');
        return true;
    }

    function validarContrasena() {
        var contra = $('#password').val().trim();
        if (!contra || contra.length < 6) {
            muestraError('#password', 'La contraseña debe tener al menos 6 caracteres');
            return false;
        }
        limpiar('#password');
        return true;
    }

    function validarConfirmarContrasena() {

        var contra = $('#password').val().trim();
        var confirmar = $('#ConfirmarContrasena').val().trim();

        if (!confirmar) {
            muestraError('#ConfirmarContrasena', 'Debe confirmar la contraseña');
            return false;
        }

        if (contra !== confirmar) {
            muestraError('#ConfirmarContrasena', 'Las contraseñas no coinciden');
            return false;
        }

        limpiar('#ConfirmarContrasena');
        return true;
    }

    // Eventos de validación en tiempo real
    $('#Usuario').blur(validarUsuario).keyup(validarUsuario);
    $('#Nombre').blur(validarNombre).keyup(validarNombre);
    $('#Apellidos').blur(validarApellidos).keyup(validarApellidos);
    $('#Email').blur(validarEmail).keyup(validarEmail);
    $('#password').blur(validarContrasena).keyup(validarContrasena);
    $('#ConfirmarContrasena').blur(validarConfirmarContrasena).keyup(validarConfirmarContrasena);

    // Validación usuario/correo en tiempo real
    $('#Usuario').on('blur', function () {
        var usuario = $(this).val().trim();
        if (usuario.length > 2) {
            $.post('/Docentes/ValidarUsuario', { Usuario: usuario }, function (data) {
                if (!data.disponible) {
                    muestraError('#Usuario', 'El usuario ya existe');
                } else {
                    limpiar('#Usuario');
                }
            });
        }
    });

    $('#Email').on('blur', function () {
        var email = $(this).val().trim();
        if (email.length > 0) {
            $.post('/Docentes/ValidarCorreo', { Email: email }, function (data) {
                if (!data.disponible) {
                    muestraError('#Email', 'El correo ya está registrado');
                } else {
                    limpiar('#Email');
                }
            });
        }
    });

    // Validación global antes del envío
    window.ValidarDocenteCompleto = function () {
        return validarUsuario() && validarNombre() && validarApellidos() && validarEmail() &&
            validarContrasena() && validarConfirmarContrasena();
    }

    // Envío por Ajax
    $('#FormularioDocente').submit(function (e) {
        e.preventDefault();

        if (!window.ValidarDocenteCompleto()) {
            return;
        }

        var datos = {
            Usuario: $('#Usuario').val(),
            Nombre: $('#Nombre').val(),
            Apellidos: $('#Apellidos').val(),
            Email: $('#Email').val(),
            Activo: $('#Activo').val() === 'true',
            password: $('#password').val()
        };

        $.ajax({
            url: '/Docentes/Create',
            type: 'POST',
            data: datos,
            success: function (response) {
                if (response.success) {
                    $('#FormularioDocente')[0].reset();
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
