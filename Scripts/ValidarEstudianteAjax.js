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
    function validarIdentificacion() {
        var identificacion = $('#Identificacion').val().trim();
        if (!identificacion || identificacion.length !== 9) {
            muestraError('#Identificacion', 'La identificación debe tener exactamente 9 dígitos');
            return false;
        }
        if (!/^\d+$/.test(identificacion)) {
            muestraError('#Identificacion', 'La identificación solo debe contener números');
            return false;
        }
        limpiar('#Identificacion');
        return true;
    }

    function validarNombre() {
        var nombre = $('#Nombre').val().trim();
        if (!nombre || nombre.length < 2) {
            muestraError('#Nombre', 'El nombre es obligatorio (mínimo 2 caracteres)');
            return false;
        }
        limpiar('#Nombre');
        return true;
    }

    function validarApellidos() {
        var apellidos = $('#Apellidos').val().trim();
        if (!apellidos || apellidos.length < 2) {
            muestraError('#Apellidos', 'Los apellidos son obligatorios (mínimo 2 caracteres)');
            return false;
        }
        limpiar('#Apellidos');
        return true;
    }
    function validarProvincia() {
        var provincia = $('#Provincia').val().trim();
        if (!provincia || provincia.length < 3) {
            muestraError('#Provincia', 'La provincia es obligatoria (mínimo 3 caracteres)');
            return false;
        }
        limpiar('#Provincia');
        return true;
    }

    function validarCanton() {
        var canton = $('#Canton').val().trim();
        if (!canton || canton.length < 3) {
            muestraError('#Canton', 'El cantón es obligatorio (mínimo 3 caracteres)');
            return false;
        }
        limpiar('#Canton');
        return true;
    }

    function validarDistrito() {
        var distrito = $('#Distrito').val().trim();
        if (!distrito || distrito.length < 3) {
            muestraError('#Distrito', 'El distrito es obligatorio (mínimo 3 caracteres)');
            return false;
        }
        limpiar('#Distrito');
        return true;
    }

    function validarCuatrimestre() {
        if (!$('#ddlCuatrimestre').val()) {
            muestraError('#ddlCuatrimestre', 'Debe seleccionar un cuatrimestre');
            return false;
        }

        if ($('#ddlCuatrimestre').val() == null) {
            mostrarMensaje('Debe registrar primero los cuatrimestres', false);
            return;
        }

        limpiar('#ddlCuatrimestre');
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

    function validarFechaNacimiento() {
        var fecha = $('#FechaNacimiento').val();
        if (!fecha) {
            muestraError('#FechaNacimiento', 'La fecha de nacimiento es obligatoria');
            return false;
        }
        limpiar('#FechaNacimiento');
        return true;
    }

    function validarCursosSeleccionados() {
        var cursosSeleccionados = $('input[name="IdCursos"]:checked').length;

        if (cursosSeleccionados === 0) {
            mostrarMensaje('Debe seleccionar al menos un curso');
            return false;
        }
        return true;
    }

    function validarCursosSeleccionados() {
        var cursosSeleccionados = $('input[name="IdCursos"]:checked').length;

        if (cursosSeleccionados === 0) {
            mostrarMensaje('Debe seleccionar al menos un curso', false);
            return false;
        }
        limpiar('input[name="IdCursos"]')
        return true;
    }
    
    // Eventos en tiempo real
    $('#Identificacion').blur(validarIdentificacion).keyup(validarIdentificacion);
    $('#Nombre').blur(validarNombre).keyup(validarNombre);
    $('#Apellidos').blur(validarApellidos).keyup(validarApellidos);
    $('#FechaNacimiento').blur(validarFechaNacimiento).keyup(validarFechaNacimiento);
    $('#Provincia').blur(validarProvincia).keyup(validarProvincia);
    $('#Canton').blur(validarCanton).keyup(validarCanton);
    $('#Distrito').blur(validarDistrito).keyup(validarDistrito);
    $('#Email').blur(validarEmail).keyup(validarEmail);
    $('#ddlCuatrimestre').blur(validarCuatrimestre).change(validarCuatrimestre);
    $('input[name="IdCursos"]').blur(validarCursosSeleccionados).change(validarCursosSeleccionados);

    // Validación de identificación duplicada (AJAX)
    $('#Identificacion').on('blur', function () {
        var identificacion = $(this).val().trim();
        if (identificacion.length === 9) {
            $.post('/Estudiantes/ValidarIdentificacion', { Identificacion: identificacion }, function (data) {
                if (!data.disponible) {
                    muestraError('#Identificacion', 'Esta identificación ya está registrada');
                } else {
                    limpiar('#Identificacion');
                }
            });
        }
    });

    // Validación de correo duplicado (AJAX)
    $('#Email').on('blur', function () {
        var email = $(this).val().trim();
        var regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        if (regex.test(email)) {
            $.post('/Estudiantes/ValidarCorreo', { Email: email }, function (data) {
                if (!data.disponible) {
                    muestraError('#Email', 'Este correo ya está registrado');
                } else {
                    limpiar('#Email');
                }
            });
        }
    });

    // Validación global antes del envío
    window.ValidarEstudianteCompleto = function () {
        return validarIdentificacion() && validarNombre() && validarApellidos() && validarFechaNacimiento() && validarProvincia() &&
            validarCanton() && validarDistrito && validarEmail() && validarCuatrimestre() && validarCursosSeleccionados(); 
    }

    // Envío por AJAX
    $('#FormularioEstudiante').submit(function (e) {
        e.preventDefault();

        if (!window.ValidarEstudianteCompleto()) {
            return;
        }

        var datos = {
            Identificacion: $('#Identificacion').val(),
            Nombre: $('#Nombre').val(),
            Apellidos: $('#Apellidos').val(),
            FechaNacimiento: $('#FechaNacimiento').val(),
            Provincia: $('#Provincia').val(),
            Canton: $('#Canton').val(),
            Distrito: $('#Distrito').val(),
            Email: $('#Email').val(),
            IdCuatrimestre: $('#ddlCuatrimestre').val(),
            Activo: true
        };

        // Recopilar los cursos seleccionados del checked
        var cursosSeleccionados = [];
        $('input[name="IdCursos"]:checked').each(function () {
            cursosSeleccionados.push($(this).val());
        });
        datos.IdCursos = cursosSeleccionados;

        //// Deshabilitar botón
        //var $btn = $('input[type="submit"]');
        //$btn.prop('disabled', true).val('Registrando...');

        $.ajax({
            url: '/Estudiantes/Create',
            type: 'POST',
            data: datos,
            traditional: true,
            success: function (response) {
                if (response.success) {
                    $('#FormularioEstudiante')[0].reset();
                    mostrarMensaje(response.mensaje, true);
                } else {
                    mostrarMensaje(response.mensaje, false);
                }
            },
            error: function (xhr, status, error) {
                mostrarMensaje('Error al registrar el estudiante: ' + error, false);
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
            .delay(3000)
            .fadeOut(600, function () { $(this).remove(); });
    }

    // Marcar/Desmarcar todos los cursos
    $('#btnSeleccionarTodos').click(function () {
        $('input[name="IdCursos"]').prop('checked', true);
    });

    $('#btnDeseleccionarTodos').click(function () {
        $('input[name="IdCursos"]').prop('checked', false);
    });
});