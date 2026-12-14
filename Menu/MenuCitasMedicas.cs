using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.SqlClient;
using ProyectoVeterinaria.DTOs;
using ProyectoVeterinaria.Modelos;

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
            Console.WriteLine("(Escriba CANCELAR en cualquier momento para abortar)\n");

            try
            {
                List<VeterinarioDTO> doctores = citasDao.ObtenerVeterinarios();
                if (doctores.Count == 0)
                {
                    Console.WriteLine("[Advertencia]: No hay veterinarios registrados en la base de datos. Registre uno primero en 'Veterinarios'.");
                    return;
                }

                Console.WriteLine("Veterinarios disponibles:");
                foreach (var v in doctores)
                {
                    Console.WriteLine($"- Código: {v.IdCodigoVeterinario} | Dr(a). {v.Nombre} ({v.Especialidad})");
                }

                string codigoVet;
                while (true)
                {
                    codigoVet = LeerTextoObligatorio("\nIngrese el Código del Veterinario: ");
                    if (doctores.Any(d => d.IdCodigoVeterinario.Equals(codigoVet, StringComparison.OrdinalIgnoreCase)))
                        break;

                    Console.WriteLine("[Aviso]: El código de veterinario no existe. Intente de nuevo.");
                }

                List<AnimalDTO> animales = animalDao.ListarTodos();
                if (animales.Count == 0)
                {
                    bool crearAhora = LeerConfirmacionSN("\n[Aviso]: No hay animales registrados todavía. ¿Desea registrar uno ahora? [s/n]: ");
                    if (crearAhora)
                    {
                        RegistrarAnimalConsola();
                        animales = animalDao.ListarTodos();
                    }
                }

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

                    while (true)
                    {
                        int? animalId = LeerEnteroOpcional("\nIngrese el ID del Animal para la cita (0 o Enter = sin animal): ", minValor: 0);
                        if (!animalId.HasValue)
                        {
                            idAnimal = null;
                            break;
                        }
                        if (animales.Any(x => x.IdAnimal == animalId.Value))
                        {
                            idAnimal = animalId.Value;
                            break;
                        }
                        Console.WriteLine($"[Aviso]: No existe un animal registrado con ID #{animalId.Value}. Intente de nuevo o ingrese 0.");
                    }
                }

                List<DiagnosticoDTO> diagnosticos = diagnosticosDao.ListarDiagnosticos();
                int? idTratamiento = null;
                if (diagnosticos.Count > 0)
                {
                    var diagFiltrados = idAnimal.HasValue
                        ? diagnosticos.Where(d => d.IdAnimal == idAnimal.Value).ToList()
                        : diagnosticos;

                    if (diagFiltrados.Count > 0)
                    {
                        Console.WriteLine("\nDiagnósticos / Tratamientos registrados (opcional):");
                        foreach (var d in diagFiltrados)
                        {
                            Console.WriteLine($"- Tratamiento #{d.IdTratamiento} | Animal #{d.IdAnimal} | {d.NombreTratamiento} ({d.NombreMedicamento})");
                        }

                        while (true)
                        {
                            int? tratId = LeerEnteroOpcional("\nID de Tratamiento a asociar (0 o Enter = ninguno): ", minValor: 0);
                            if (!tratId.HasValue)
                            {
                                idTratamiento = null;
                                break;
                            }
                            if (diagnosticos.Any(x => x.IdTratamiento == tratId.Value))
                            {
                                idTratamiento = tratId.Value;
                                break;
                            }
                            Console.WriteLine($"[Aviso]: No existe un diagnóstico/tratamiento con ID #{tratId.Value}. Intente de nuevo o ingrese 0.");
                        }
                    }
                }

                string motivo = LeerTextoObligatorio("Ingrese el Motivo de Consulta: ");
                DateTime fechaCita = LeerFecha("Fecha de la cita (yyyy-MM-dd, vacío = hoy): ", valorPorDefectoSiVacio: DateTime.Today);
                TimeSpan horaCita = LeerHora("Hora de la cita (HH:mm, vacío = ahora): ", valorPorDefectoSiVacio: DateTime.Now.TimeOfDay);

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
            catch (DatoInvalidoException ex)
            {
                Console.WriteLine($"\n[Aviso]: {ex.Message}");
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
            Console.WriteLine("(Escriba CANCELAR para abortar)\n");

            try
            {
                List<CitaMedicaDTO> citas = citasDao.ListarCitas();
                if (citas.Count == 0)
                {
                    Console.WriteLine("No hay citas registradas.");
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

                CitaMedicaDTO citaSeleccionada;
                while (true)
                {
                    int idCita = LeerEntero("\nIngrese el ID de la cita a actualizar: ", minValor: 1);
                    CitaMedicaDTO? encontrada = citas.FirstOrDefault(x => x.IdCita == idCita);
                    if (encontrada != null)
                    {
                        citaSeleccionada = encontrada;
                        break;
                    }
                    Console.WriteLine($"[Aviso]: No se encontró la cita #{idCita}. Intente de nuevo.");
                }

                Console.Write("Nuevo motivo (dejar vacío para no cambiar): ");
                string nuevoMotivo = Console.ReadLine()?.Trim() ?? string.Empty;

                int estadoInt = LeerEntero("Marcar estado como (1 = Activa/Pendiente, 0 = Atendida/Cerrada): ", minValor: 0, maxValor: 1);

                List<DiagnosticoDTO> diagnosticos = diagnosticosDao.ListarDiagnosticos();
                var diagDisponibles = citaSeleccionada.IdAnimal.HasValue
                    ? diagnosticos.Where(d => d.IdAnimal == citaSeleccionada.IdAnimal.Value).ToList()
                    : diagnosticos;

                int? nuevoIdTratamiento = citaSeleccionada.IdTratamiento;
                if (diagDisponibles.Count > 0)
                {
                    Console.WriteLine("\nDiagnósticos / Tratamientos disponibles para asociar a esta cita:");
                    foreach (var d in diagDisponibles)
                    {
                        Console.WriteLine($"- Tratamiento #{d.IdTratamiento} | Animal #{d.IdAnimal} | {d.NombreTratamiento} | Precio: {d.PrecioTratamiento:N2}");
                    }

                    string actualTrat = citaSeleccionada.IdTratamiento.HasValue ? $"#{citaSeleccionada.IdTratamiento.Value}" : "Ninguno";
                    Console.Write($"ID Tratamiento a vincular (actual: {actualTrat}, Enter = mantener, 0 = quitar): ");
                    string tratEntrada = Console.ReadLine()?.Trim() ?? string.Empty;
                    if (!string.IsNullOrWhiteSpace(tratEntrada))
                    {
                        if (int.TryParse(tratEntrada, out int tratId) && tratId >= 0)
                        {
                            if (tratId == 0)
                                nuevoIdTratamiento = null;
                            else if (diagnosticos.Any(d => d.IdTratamiento == tratId))
                                nuevoIdTratamiento = tratId;
                            else
                                Console.WriteLine($"[Aviso]: No existe el tratamiento #{tratId}; se mantuvo el valor anterior.");
                        }
                        else
                        {
                            Console.WriteLine("[Aviso]: ID de tratamiento inválido; se mantuvo el valor anterior.");
                        }
                    }
                }

                bool okEstado = citasDao.ActualizarEstadoCita(citaSeleccionada.IdCita, estadoInt == 1);
                bool okMotivo = string.IsNullOrWhiteSpace(nuevoMotivo) || citasDao.ActualizarMotivoCita(citaSeleccionada.IdCita, nuevoMotivo);

                using (SqlConnection con = new SqlConnection(CadenaConexion))
                {
                    con.Open();
                    const string updTratSql = "UPDATE CitasMedicas SET IdTratamiento = @IdTratamiento WHERE IdCita = @IdCita;";
                    using SqlCommand cmdTrat = new SqlCommand(updTratSql, con);
                    cmdTrat.Parameters.AddWithValue("@IdTratamiento", (object?)nuevoIdTratamiento ?? DBNull.Value);
                    cmdTrat.Parameters.AddWithValue("@IdCita", citaSeleccionada.IdCita);
                    cmdTrat.ExecuteNonQuery();
                }

                Console.WriteLine(okEstado && okMotivo
                    ? "\n¡Cita actualizada correctamente!"
                    : "\n[Aviso]: No se pudo actualizar la cita indicada.");
            }
            catch (DatoInvalidoException ex)
            {
                Console.WriteLine($"\n[Aviso]: {ex.Message}");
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

                    string codigo = LeerTextoObligatorio("\nIngrese el código del veterinario a consultar: ");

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
            catch (DatoInvalidoException ex)
            {
                Console.WriteLine($"\n[Aviso]: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al consultar]: {ex.Message}");
            }
        }
    }
}