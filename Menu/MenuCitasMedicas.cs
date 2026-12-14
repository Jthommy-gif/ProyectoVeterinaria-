using System;
using System.Collections.Generic;
using System.Linq;
using ProyectoVeterinaria.DTOs;

namespace ProyectoVeterinaria
{
    internal partial class Program
    {
        static void MenuCitasMedicas()
        {
            int op = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("--- MÓDULO DE CITAS MÉDICAS ---");
                Console.WriteLine("1. Programar Cita Médica");
                Console.WriteLine("2. Actualizar / Atender Cita");
                Console.WriteLine("3. Consultar Citas / Veterinarios");
                Console.WriteLine("4. Volver al Menú Principal");
                Console.Write("\nSeleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out op))
                {
                    Console.WriteLine("\n[Error]: Ingrese un número válido.");
                    Console.ReadKey();
                    continue;
                }

                switch (op)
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
                        return;
                    default:
                        Console.WriteLine("\n[Error]: Opción no válida.");
                        break;
                }

                if (op != 4)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (op != 4);
        }

        static void ProgramarCita()
        {
            Console.Clear();
            Console.WriteLine("--- PROGRAMAR NUEVA CITA MÉDICA ---");

            try
            {
                List<VeterinarioDTO> doctores = citasDao.ObtenerVeterinarios();
                if (doctores.Count == 0)
                {
                    Console.WriteLine("\n[Advertencia]: No hay veterinarios registrados en la base de datos.");
                    return;
                }

                Console.WriteLine("\nVeterinarios disponibles:");
                foreach (var v in doctores)
                {
                    Console.WriteLine($"- Código: {v.IdCodigoVeterinario} | Dr(a). {v.Nombre} ({v.Especialidad})");
                }

                Console.Write("\nIngrese el Código del Veterinario: ");
                string codigoVet = Console.ReadLine()?.Trim() ?? string.Empty;

                if (!doctores.Any(d => d.IdCodigoVeterinario.Equals(codigoVet, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine("\n[Error]: El código de veterinario no existe.");
                    return;
                }

                List<AnimalDTO> animales = animalDao.ListarTodos();
                int? idAnimal = null;
                if (animales.Count > 0)
                {
                    Console.WriteLine("\nAnimales registrados (con categoría y propietario):");
                    foreach (var a in animales)
                    {
                        string cat = string.IsNullOrWhiteSpace(a.NombreCategoria) ? $"ID {a.IdEspecie}" : a.NombreCategoria;
                        string dueno = string.IsNullOrWhiteSpace(a.NombreCliente) ? "Sin propietario" : a.NombreCliente;
                        Console.WriteLine($"- Animal #{a.IdAnimal}: {a.Nombre} ({cat}) | Dueño: {dueno}");
                    }

                    Console.Write("\nIngrese el ID del Animal para la cita (0 o vacío si no aplica): ");
                    string animalTexto = Console.ReadLine()?.Trim() ?? string.Empty;
                    if (!string.IsNullOrWhiteSpace(animalTexto))
                    {
                        if (!int.TryParse(animalTexto, out int animalId) || animalId < 0)
                        {
                            Console.WriteLine("\n[Error]: ID de animal inválido.");
                            return;
                        }
                        if (animalId > 0)
                        {
                            if (!animales.Any(x => x.IdAnimal == animalId))
                            {
                                Console.WriteLine($"\n[Error]: No existe un animal registrado con ID #{animalId}.");
                                return;
                            }
                            idAnimal = animalId;
                        }
                    }
                }
                else
                {
                    Console.WriteLine("\n[Aviso]: No hay animales registrados todavía. La cita quedará sin animal asignado.");
                }

                List<DiagnosticoDTO> diagnosticos = diagnosticosDao.ListarDiagnosticos();
                int? idTratamiento = null;
                if (diagnosticos.Count > 0)
                {
                    Console.WriteLine("\nDiagnósticos / Tratamientos registrados (opcional):");
                    foreach (var d in diagnosticos)
                    {
                        Console.WriteLine($"- Tratamiento #{d.IdTratamiento} | Animal #{d.IdAnimal} | {d.NombreTratamiento} ({d.NombreMedicamento})");
                    }

                    Console.Write("\nID de Tratamiento a asociar (0 o vacío si no aplica): ");
                    string tratTexto = Console.ReadLine()?.Trim() ?? string.Empty;
                    if (!string.IsNullOrWhiteSpace(tratTexto))
                    {
                        if (!int.TryParse(tratTexto, out int tratId) || tratId < 0)
                        {
                            Console.WriteLine("\n[Error]: ID de tratamiento inválido.");
                            return;
                        }
                        if (tratId > 0)
                        {
                            if (!diagnosticos.Any(x => x.IdTratamiento == tratId))
                            {
                                Console.WriteLine($"\n[Error]: No existe un diagnóstico/tratamiento con ID #{tratId}.");
                                return;
                            }
                            idTratamiento = tratId;
                        }
                    }
                }

                Console.Write("Ingrese el Motivo de Consulta: ");
                string motivo = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("Fecha de la cita (yyyy-MM-dd, vacío = hoy): ");
                string fechaTexto = Console.ReadLine()?.Trim() ?? string.Empty;
                DateTime fechaCita = string.IsNullOrWhiteSpace(fechaTexto)
                    ? DateTime.Today
                    : DateTime.Parse(fechaTexto).Date;

                Console.Write("Hora de la cita (HH:mm, vacío = ahora): ");
                string horaTexto = Console.ReadLine()?.Trim() ?? string.Empty;
                TimeSpan horaCita = string.IsNullOrWhiteSpace(horaTexto)
                    ? DateTime.Now.TimeOfDay
                    : TimeSpan.Parse(horaTexto);

                var nuevaCita = new CitaMedicaDTO
                {
                    IdCodigoVeterinario = codigoVet,
                    IdAnimal = idAnimal,
                    IdTratamiento = idTratamiento,
                    Fecha = fechaCita,
                    Hora = horaCita,
                    MotivoConsulta = motivo,
                    EstadoCita = true
                };

                citasDao.ProgramarCita(nuevaCita);
                Console.WriteLine("\n¡Cita médica programada y guardada en la Base de Datos con éxito!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al programar cita]: {ex.Message}");
            }
        }

        static void ActualizarCita()
        {
            Console.Clear();
            Console.WriteLine("--- ACTUALIZAR / ATENDER CITA ---");

            try
            {
                List<CitaMedicaDTO> citas = citasDao.ListarCitas();
                if (citas.Count == 0)
                {
                    Console.WriteLine("\nNo hay citas registradas.");
                    return;
                }

                foreach (var c in citas.OrderByDescending(x => x.IdCita))
                {
                    string estadoTexto = c.EstadoCita ? "Pendiente / Activa" : "Atendida / Cancelada";
                    string animalInfo = c.IdAnimal.HasValue ? $" | Animal: #{c.IdAnimal.Value} {c.NombreAnimal} (Dueño: {c.NombreCliente})" : string.Empty;
                    string tratInfo = c.IdTratamiento.HasValue ? $" | Trat: #{c.IdTratamiento.Value}" : string.Empty;
                    Console.WriteLine(
                        $"ID: {c.IdCita} | Vet: {c.IdCodigoVeterinario} ({c.NombreVeterinario}){animalInfo}{tratInfo} | " +
                        $"Fecha: {c.Fecha:yyyy-MM-dd} | Estado: {estadoTexto} | Motivo: {c.MotivoConsulta}");
                }

                Console.Write("\nIngrese el ID de la cita a actualizar: ");
                if (!int.TryParse(Console.ReadLine(), out int idCita) || idCita <= 0)
                {
                    Console.WriteLine("\n[Error]: ID de cita inválido.");
                    return;
                }

                if (!citas.Any(x => x.IdCita == idCita))
                {
                    Console.WriteLine("\n[Aviso]: No se encontró la cita indicada.");
                    return;
                }

                Console.Write("Nuevo motivo (dejar vacío para no cambiar): ");
                string nuevoMotivo = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("Marcar estado como (1 = Activa/Pendiente, 0 = Atendida/Cerrada): ");
                if (!int.TryParse(Console.ReadLine(), out int estadoInt) || (estadoInt != 0 && estadoInt != 1))
                {
                    Console.WriteLine("\n[Error]: Estado inválido.");
                    return;
                }

                bool okEstado = citasDao.ActualizarEstadoCita(idCita, estadoInt == 1);
                bool okMotivo = string.IsNullOrWhiteSpace(nuevoMotivo) || citasDao.ActualizarMotivoCita(idCita, nuevoMotivo);

                Console.WriteLine(okEstado && okMotivo
                    ? "\n¡Cita actualizada correctamente!"
                    : "\n[Aviso]: No se pudo actualizar la cita indicada.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al actualizar cita]: {ex.Message}");
            }
        }

        static void MenuConsultarInformacion()
        {
            Console.Clear();
            Console.WriteLine("--- CONSULTAR INFORMACIÓN ---");
            Console.WriteLine("1. Listar citas activas");
            Console.WriteLine("2. Consultar citas por veterinario");
            Console.Write("\nSeleccione una opción: ");

            if (!int.TryParse(Console.ReadLine(), out int subOp))
            {
                Console.WriteLine("\n[Error]: Ingrese un número válido.");
                return;
            }

            try
            {
                if (subOp == 1)
                {
                    List<CitaMedicaDTO> activas = citasDao.ListarCitas(soloActivas: true);
                    Console.WriteLine("\n--- CITAS ACTIVAS ---");
                    if (activas.Count == 0)
                    {
                        Console.WriteLine("No hay citas activas.");
                        return;
                    }

                    foreach (var c in activas)
                    {
                        string animalInfo = c.IdAnimal.HasValue ? $" | Animal: #{c.IdAnimal.Value} {c.NombreAnimal} (Dueño: {c.NombreCliente})" : string.Empty;
                        string tratInfo = c.IdTratamiento.HasValue ? $" | Trat: #{c.IdTratamiento.Value}" : string.Empty;
                        Console.WriteLine($"Cita #{c.IdCita} | Vet: {c.IdCodigoVeterinario} ({c.NombreVeterinario}){animalInfo}{tratInfo} | {c.Fecha:yyyy-MM-dd} {c.Hora} | {c.MotivoConsulta}");
                    }
                }
                else if (subOp == 2)
                {
                    List<VeterinarioDTO> doctores = citasDao.ObtenerVeterinarios();
                    Console.WriteLine("\n--- VETERINARIOS REGISTRADOS ---");
                    foreach (var v in doctores)
                    {
                        Console.WriteLine($"Código: {v.IdCodigoVeterinario} -> Dr(a). {v.Nombre}");
                    }

                    Console.Write("\nIngrese el código del veterinario a consultar: ");
                    string codigo = Console.ReadLine()?.Trim() ?? string.Empty;

                    List<CitaMedicaDTO> citasVet = citasDao.ListarCitas(codigoVeterinario: codigo)
                        .OrderByDescending(x => x.Fecha)
                        .ThenByDescending(x => x.Hora)
                        .ToList();

                    Console.WriteLine($"\n--- CITAS DEL VETERINARIO {codigo} ---");
                    if (citasVet.Count == 0)
                    {
                        Console.WriteLine("No hay citas para este veterinario.");
                        return;
                    }

                    foreach (var c in citasVet)
                    {
                        string animalInfo = c.IdAnimal.HasValue ? $" | Animal: #{c.IdAnimal.Value} {c.NombreAnimal} (Dueño: {c.NombreCliente})" : string.Empty;
                        string tratInfo = c.IdTratamiento.HasValue ? $" | Trat: #{c.IdTratamiento.Value}" : string.Empty;
                        Console.WriteLine($"Cita #{c.IdCita} | {c.Fecha:yyyy-MM-dd} {c.Hora} | {(c.EstadoCita ? "Activa" : "Cerrada")}{animalInfo}{tratInfo} | {c.MotivoConsulta}");
                    }
                }
                else
                {
                    Console.WriteLine("\n[Error]: Opción no válida.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al consultar]: {ex.Message}");
            }
        }
    }
}