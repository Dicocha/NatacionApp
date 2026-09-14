// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.


// Formatea un número de teléfono de Costa Rica (8 dígitos) como 8888-8888
function formatearTelefonoCR(valor) {
    var digitos = String(valor || '').replace(/\D/g, '').slice(0, 8);
    if (digitos.length > 4) {
        digitos = digitos.slice(0, 4) + '-' + digitos.slice(4);
    }
    return digitos;
}

document.addEventListener('DOMContentLoaded', function () {
    document.querySelectorAll('input.telefono-cr').forEach(function (input) {
        input.value = formatearTelefonoCR(input.value);
        input.addEventListener('input', function () {
            input.value = formatearTelefonoCR(input.value);
        });
    });
});