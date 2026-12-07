using System;
using System.Collections.Generic;
using System.Linq;

namespace ProyectoVeterinaria
{
    internal class Program
    {
        private static readonly CitasMedicasDAO citasDao = new CitasMedicasDAO();

        static void Main(string[] args)
        {
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("==========================================");
                Console.WriteLine("     SISTEMA VETERINARIA - MÓDULO CITAS    ");
                Console.WriteLine("==========================================");
                Console.WriteLine("1. Programar Cita Médica");
                Console.WriteLine("2. Actualizar / Atender Cita");
                Console.WriteLine("3. Consultar Información");
                Console.WriteLine("4. Salir");
                Console.Write("\nSeleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("\n[Error]: Debe ingresar un número válido.");
                    Console.ReadKey();
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        ProgramarCita();
                        break;
                    case 2:
                        ActualizarCita();
                        break;
                    case 3:
                        MenuConsultarInformacion();
                        break;
                    case 4:
                        Console.WriteLine("\n¡Gracias por usar el sistema! Saliendo...");
                        break;
                    default:
                        Console.WriteLine("\nOpción no válida.");
                        break;
                }

                if (opcion != 4)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 4);
        }

        static void ProgramarCita()
        {
            Console.Clear();
            Console.WriteLine("--- PROGRAMAR NUEVA CITA MÉDICA ---");

            try
            {
                List<VeterinarioDTO> veterinarios = citasDao.ObtenerVeterinarios();
                if (veterinarios.Count == 0)
                {
                    Console.WriteLine("\n[Advertencia]: No hay veterinarios registrados en la base de datos.");
                    return;
                }

                Console.WriteLine("\n[Doctores Disponibles]:");
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("CÓDIGO\t| NOMBRE\t\t| ESPECIALIDAD");
                Console.WriteLine("--------------------------------------------------");
                foreach (var vet in veterinarios)
                {
                    Console.WriteLine($"{vet.IdCodigoVeterinario}\t| {vet.Nombre}\t| {vet.Especialidad}");
                }
                Console.WriteLine("--------------------------------------------------");

                string codigoVet;
                while (true)
                {
                    Console.Write("\nIngrese el Código del Veterinario (ej. VET-001): ");
                    codigoVet = Console.ReadLine()?.Trim() ?? string.Empty;

                    if (veterinarios.Any(v => v.IdCodigoVeterinario.Equals(codigoVet, StringComparison.OrdinalIgnoreCase)))
                    {
                        codigoVet = veterinarios.First(v => v.IdCodigoVeterinario.Equals(codigoVet, StringComparison.OrdinalIgnoreCase)).IdCodigoVeterinario;
                        break;
                    }

                    Console.WriteLine("\n[Error]: El código ingresado no existe. Intente de nuevo.");
                }

                Console.Write("Ingrese la Fecha de la cita (Formato: YYYY-MM-DD, ej. 2026-11-15): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime fechaCita))
                {
                    Console.WriteLine("\n[Error]: Formato de fecha inválido.");
                    return;
                }

                Console.Write("Ingrese la Hora de la cita (Formato: HH:mm, ej. 14:30): ");
                if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan horaCita))
                {
                    Console.WriteLine("\n[Error]: Formato de hora inválido.");
                    return;
                }

                Console.Write("Ingrese el Motivo de la Consulta: ");
                string motivo = Console.ReadLine() ?? string.Empty;

                var nuevaCita = new CitaMedicaDTO
                {
                    IdCodigoVeterinario = codigoVet,
                    Fecha = fechaCita,
                    Hora = horaCita,
                    MotivoConsulta = motivo,
                    EstadoCita = true
                };

                citasDao.ProgramarCita(nuevaCita);
                Console.WriteLine("\n¡Cita médica programada con éxito en estado [Pendiente]!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error]: {ex.Message}");
            }
        }

        static void ActualizarCita()
        {
            Console.Clear();
            Console.WriteLine("--- ACTUALIZAR CITA MÉDICA ---");

            try
            {
                var citas = citasDao.ListarCitas();
                if (citas.Count == 0)
                {
                    Console.WriteLine("\n[Advertencia]: No hay citas registradas para actualizar.");
                    return;
                }

                Console.WriteLine("\n[Citas Registradas]:");
                Console.WriteLine("--------------------------------------------------------------------------------");
                Console.WriteLine("ID Cita | Dr. Código | Fecha      | Hora     | Motivo             | Estado");
                Console.WriteLine("--------------------------------------------------------------------------------");
                foreach (var c in citas)
                {
                    string estadoTexto = c.EstadoCita ? "Pendiente" : "Terminada";
                    Console.WriteLine($"{c.IdCita,-7} | {c.IdCodigoVeterinario,-10} | {c.Fecha:yyyy-MM-dd} | {c.Hora:hh\\:mm}    | {c.MotivoConsulta,-18} | {estadoTexto}");
                }
                Console.WriteLine("--------------------------------------------------------------------------------");

                Console.Write("\nIngrese el ID de la Cita que desea actualizar: ");
                if (!int.TryParse(Console.ReadLine(), out int idCitaModificar))
                {
                    Console.WriteLine("\n[Error]: ID inválido.");
                    return;
                }

                Console.WriteLine("\n¿Qué desea actualizar?");
                Console.WriteLine("1. Cambiar Estado (0: Terminada, 1: Pendiente)");
                Console.WriteLine("2. Cambiar Motivo de Consulta");
                Console.Write("Seleccione una opción: ");
                string opcionMod = Console.ReadLine() ?? string.Empty;

                bool actualizado;
                if (opcionMod == "1")
                {
                    Console.Write("Ingrese el nuevo estado (0: Terminada, 1: Pendiente): ");
                    if (!int.TryParse(Console.ReadLine(), out int valEstado) || (valEstado != 0 && valEstado != 1))
                    {
                        Console.WriteLine("\n[Error]: Estado inválido.");
                        return;
                    }
                    actualizado = citasDao.ActualizarEstadoCita(idCitaModificar, valEstado == 1);
                }
                else if (opcionMod == "2")
                {
                    Console.Write("Ingrese el nuevo motivo de consulta: ");
                    string nuevoMotivo = Console.ReadLine() ?? string.Empty;
                    actualizado = citasDao.ActualizarMotivoCita(idCitaModificar, nuevoMotivo);
                }
                else
                {
                    Console.WriteLine("\n[Error]: Opción no válida.");
                    return;
                }

                Console.WriteLine(actualizado
                    ? "\n¡Cita actualizada con éxito!"
                    : "\n[Aviso]: No se encontró ninguna cita con ese ID.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error]: {ex.Message}");
            }
        }

        static void MenuConsultarInformacion()
        {
            int opcionConsulta = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("--- MENÚ DE CONSULTAS DE CITAS ---");
                Console.WriteLine("1. Mostrar lista de todas las citas activas");
                Console.WriteLine("2. Consultar citas por Código de Veterinario");
                Console.WriteLine("3. Volver al Menú Principal");
                Console.Write("\nSeleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcionConsulta))
                {
                    Console.WriteLine("\n[Error]: Debe ingresar un número válido.");
                    Console.ReadKey();
                    continue;
                }

                switch (opcionConsulta)
                {
                    case 1:
                        ListarCitasActivas();
                        break;
                    case 2:
                        ConsultarCitasPorVeterinario();
                        break;
                    case 3:
                        return;
                    default:
                        Console.WriteLine("\n[Error]: Opción no válida.");
                        break;
                }

                if (opcionConsulta != 3)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcionConsulta != 3);
        }

        static void ListarCitasActivas()
        {
            Console.Clear();
            Console.WriteLine("--- LISTA DE CITAS ACTIVAS (PENDIENTES) ---");

            try
            {
                var citas = citasDao.ListarCitas(soloActivas: true);
                if (citas.Count == 0)
                {
                    Console.WriteLine("\nNo hay citas activas registradas en este momento.");
                    return;
                }

                Console.WriteLine("--------------------------------------------------------------------------------------------------");
                Console.WriteLine("ID Cita | Dr. Código | Veterinario          | Fecha      | Hora     | Motivo");
                Console.WriteLine("--------------------------------------------------------------------------------------------------");
                foreach (var c in citas)
                {
                    Console.WriteLine($"{c.IdCita,-7} | {c.IdCodigoVeterinario,-10} | {c.NombreVeterinario,-20} | {c.Fecha:yyyy-MM-dd} | {c.Hora:hh\\:mm}    | {c.MotivoConsulta}");
                }
                Console.WriteLine("--------------------------------------------------------------------------------------------------");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error]: {ex.Message}");
            }
        }

        static void ConsultarCitasPorVeterinario()
        {
            Console.Clear();
            Console.WriteLine("--- CONSULTAR CITAS POR CÓDIGO DE VETERINARIO ---");

            try
            {
                var veterinarios = citasDao.ObtenerVeterinarios();
                if (veterinarios.Count == 0)
                {
                    Console.WriteLine("\n[Advertencia]: No hay veterinarios registrados en la base de datos.");
                    return;
                }

                Console.WriteLine("\n[Veterinarios Registrados]:");
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("CÓDIGO\t| NOMBRE\t\t| ESPECIALIDAD");
                Console.WriteLine("--------------------------------------------------");
                foreach (var v in veterinarios)
                {
                    Console.WriteLine($"{v.IdCodigoVeterinario}\t| {v.Nombre}\t| {v.Especialidad}");
                }
                Console.WriteLine("--------------------------------------------------");

                Console.Write("\nIngrese el código del veterinario que desea consultar (ej. VET-001): ");
                string codigoVet = Console.ReadLine()?.Trim() ?? string.Empty;

                var vetEncontrado = veterinarios.FirstOrDefault(v =>
                    v.IdCodigoVeterinario.Equals(codigoVet, StringComparison.OrdinalIgnoreCase));

                if (vetEncontrado == null)
                {
                    Console.WriteLine("\n[Error]: El código ingresado no existe en el sistema.");
                    return;
                }

                var citas = citasDao.ListarCitas(codigoVeterinario: vetEncontrado.IdCodigoVeterinario);
                if (citas.Count == 0)
                {
                    Console.WriteLine($"\nNo se encontraron citas registradas para el veterinario '{vetEncontrado.IdCodigoVeterinario}'.");
                    return;
                }

                Console.WriteLine($"\n[Citas para el Veterinario: {vetEncontrado.IdCodigoVeterinario}]");
                Console.WriteLine("----------------------------------------------------------------------------------");
                Console.WriteLine("ID Cita | Fecha      | Hora     | Motivo                         | Estado");
                Console.WriteLine("----------------------------------------------------------------------------------");
                foreach (var c in citas)
                {
                    string estadoTxt = c.EstadoCita ? "Pendiente" : "Terminada";
                    Console.WriteLine($"{c.IdCita,-7} | {c.Fecha:yyyy-MM-dd} | {c.Hora:hh\\:mm}    | {c.MotivoConsulta,-30} | {estadoTxt}");
                }
                Console.WriteLine("----------------------------------------------------------------------------------");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error]: {ex.Message}");
            }
        }
    }
}