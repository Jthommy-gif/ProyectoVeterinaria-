using System;
using System.Globalization;
using ProyectoVeterinaria.Modelos;

namespace ProyectoVeterinaria
{
    internal partial class Program
    {
        private static string LeerTextoObligatorio(string etiqueta, bool permitirCancelar = true)
        {
            while (true)
            {
                Console.Write(etiqueta);
                string valor = Console.ReadLine()?.Trim() ?? string.Empty;

                if (permitirCancelar && valor.Equals("CANCELAR", StringComparison.OrdinalIgnoreCase))
                    throw new DatoInvalidoException("Operación cancelada por el usuario.");

                try
                {
                    if (string.IsNullOrWhiteSpace(valor))
                        throw new DatoInvalidoException("Este campo es obligatorio y no puede quedar vacío.");

                    return valor;
                }
                catch (DatoInvalidoException ex)
                {
                    Console.WriteLine($"[Dato inválido]: {ex.Message} Intente de nuevo{(permitirCancelar ? " (o escriba CANCELAR para volver)" : "")}.");
                }
            }
        }

        private static int LeerEntero(string etiqueta, int minValor = int.MinValue, int maxValor = int.MaxValue, bool permitirCancelar = true)
        {
            while (true)
            {
                Console.Write(etiqueta);
                string entrada = Console.ReadLine()?.Trim() ?? string.Empty;

                if (permitirCancelar && entrada.Equals("CANCELAR", StringComparison.OrdinalIgnoreCase))
                    throw new DatoInvalidoException("Operación cancelada por el usuario.");

                try
                {
                    if (!int.TryParse(entrada, out int numero))
                        throw new DatoInvalidoException("Debe ingresar un número entero válido.");

                    if (numero < minValor || numero > maxValor)
                        throw new DatoInvalidoException($"El valor debe estar entre {minValor} y {maxValor}.");

                    return numero;
                }
                catch (DatoInvalidoException ex)
                {
                    Console.WriteLine($"[Dato inválido]: {ex.Message} Intente de nuevo{(permitirCancelar ? " (o escriba CANCELAR)" : "")}.");
                }
            }
        }

        private static int? LeerEnteroOpcional(string etiqueta, int minValor = 0, bool permitirCancelar = true)
        {
            while (true)
            {
                Console.Write(etiqueta);
                string entrada = Console.ReadLine()?.Trim() ?? string.Empty;

                if (permitirCancelar && entrada.Equals("CANCELAR", StringComparison.OrdinalIgnoreCase))
                    throw new DatoInvalidoException("Operación cancelada por el usuario.");

                if (string.IsNullOrWhiteSpace(entrada))
                    return null;

                try
                {
                    if (!int.TryParse(entrada, out int numero))
                        throw new DatoInvalidoException("Debe ingresar un número entero válido o dejarlo vacío.");

                    if (numero < minValor)
                        throw new DatoInvalidoException($"El valor no puede ser menor que {minValor}.");

                    return numero == 0 ? null : numero;
                }
                catch (DatoInvalidoException ex)
                {
                    Console.WriteLine($"[Dato inválido]: {ex.Message} Intente de nuevo.");
                }
            }
        }

        private static float LeerFloat(string etiqueta, float minValor = 0f, bool permitirCancelar = true)
        {
            while (true)
            {
                Console.Write(etiqueta);
                string entrada = (Console.ReadLine()?.Trim() ?? string.Empty).Replace(',', '.');

                if (permitirCancelar && entrada.Equals("CANCELAR", StringComparison.OrdinalIgnoreCase))
                    throw new DatoInvalidoException("Operación cancelada por el usuario.");

                try
                {
                    if (!float.TryParse(entrada, NumberStyles.Float, CultureInfo.InvariantCulture, out float valor) || float.IsNaN(valor) || float.IsInfinity(valor))
                        throw new DatoInvalidoException("Debe ingresar un número decimal válido (ej. 12.5).");

                    if (valor < minValor)
                        throw new DatoInvalidoException($"El valor no puede ser menor que {minValor}.");

                    return valor;
                }
                catch (DatoInvalidoException ex)
                {
                    Console.WriteLine($"[Dato inválido]: {ex.Message} Intente de nuevo.");
                }
            }
        }

        private static decimal LeerDecimal(string etiqueta, decimal minValor = 0m, bool permitirCancelar = true)
        {
            while (true)
            {
                Console.Write(etiqueta);
                string entrada = (Console.ReadLine()?.Trim() ?? string.Empty).Replace(',', '.');

                if (permitirCancelar && entrada.Equals("CANCELAR", StringComparison.OrdinalIgnoreCase))
                    throw new DatoInvalidoException("Operación cancelada por el usuario.");

                try
                {
                    if (!decimal.TryParse(entrada, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal valor))
                        throw new DatoInvalidoException("Debe ingresar un monto numérico válido (ej. 25.00 o 15000).");

                    if (valor < minValor)
                        throw new DatoInvalidoException($"El monto no puede ser menor que {minValor:N2}.");

                    return valor;
                }
                catch (DatoInvalidoException ex)
                {
                    Console.WriteLine($"[Dato inválido]: {ex.Message} Intente de nuevo.");
                }
            }
        }

        private static DateTime LeerFecha(string etiqueta, DateTime? valorPorDefectoSiVacio = null, bool permitirCancelar = true)
        {
            while (true)
            {
                Console.Write(etiqueta);
                string entrada = Console.ReadLine()?.Trim() ?? string.Empty;

                if (permitirCancelar && entrada.Equals("CANCELAR", StringComparison.OrdinalIgnoreCase))
                    throw new DatoInvalidoException("Operación cancelada por el usuario.");

                if (string.IsNullOrWhiteSpace(entrada) && valorPorDefectoSiVacio.HasValue)
                    return valorPorDefectoSiVacio.Value.Date;

                try
                {
                    if (!DateTime.TryParseExact(entrada, new[] { "yyyy-MM-dd", "dd/MM/yyyy" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fecha)
                        && !DateTime.TryParse(entrada, out fecha))
                    {
                        throw new DatoInvalidoException("Ingrese una fecha válida (ej. 2026-06-15).");
                    }

                    return fecha.Date;
                }
                catch (DatoInvalidoException ex)
                {
                    Console.WriteLine($"[Fecha inválida]: {ex.Message} Intente de nuevo.");
                }
            }
        }

        private static TimeSpan LeerHora(string etiqueta, TimeSpan? valorPorDefectoSiVacio = null, bool permitirCancelar = true)
        {
            while (true)
            {
                Console.Write(etiqueta);
                string entrada = Console.ReadLine()?.Trim() ?? string.Empty;

                if (permitirCancelar && entrada.Equals("CANCELAR", StringComparison.OrdinalIgnoreCase))
                    throw new DatoInvalidoException("Operación cancelada por el usuario.");

                if (string.IsNullOrWhiteSpace(entrada) && valorPorDefectoSiVacio.HasValue)
                    return valorPorDefectoSiVacio.Value;

                try
                {
                    if (!TimeSpan.TryParseExact(entrada, new[] { @"hh\:mm", @"h\:mm", @"hh\:mm\:ss" }, CultureInfo.InvariantCulture, out TimeSpan hora)
                        && !TimeSpan.TryParse(entrada, out hora))
                    {
                        throw new DatoInvalidoException("Ingrese una hora válida en formato HH:mm (ej. 09:30 o 14:15).");
                    }

                    return hora;
                }
                catch (DatoInvalidoException ex)
                {
                    Console.WriteLine($"[Hora inválida]: {ex.Message} Intente de nuevo.");
                }
            }
        }

        private static bool LeerConfirmacionSN(string etiqueta, bool? porDefectoSiVacio = null, bool permitirCancelar = true)
        {
            while (true)
            {
                Console.Write(etiqueta);
                string entrada = (Console.ReadLine()?.Trim() ?? string.Empty).ToLowerInvariant();

                if (permitirCancelar && entrada == "cancelar")
                    throw new DatoInvalidoException("Operación cancelada por el usuario.");

                if (string.IsNullOrWhiteSpace(entrada) && porDefectoSiVacio.HasValue)
                    return porDefectoSiVacio.Value;

                try
                {
                    if (entrada == "s" || entrada == "si" || entrada == "sí")
                        return true;
                    if (entrada == "n" || entrada == "no")
                        return false;

                    throw new DatoInvalidoException("Responda 's' (sí) o 'n' (no).");
                }
                catch (DatoInvalidoException ex)
                {
                    Console.WriteLine($"[Entrada inválida]: {ex.Message} Intente de nuevo.");
                }
            }
        }
    }
}