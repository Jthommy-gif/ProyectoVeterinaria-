using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.SqlClient;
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
                List<VeterinarioDTO> doctores = veterinarioDao.ObtenerTodos();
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

                using SqlConnection conexion = new SqlConnection(CadenaConexion);
                const string query = @"
                    INSERT INTO CitasMedicas (IdCodigoVeterinario, fecha, hora, motivoConsulta, estadoCita)
                    VALUES (@IdCodigoVeterinario, @Fecha, @Hora, @MotivoConsulta, 1);";

                using SqlCommand comando = new SqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@IdCodigoVeterinario", codigoVet);
                comando.Parameters.AddWithValue("@Fecha", fechaCita);
                comando.Parameters.AddWithValue("@Hora", horaCita);
                comando.Parameters.AddWithValue("@MotivoConsulta", motivo);

                conexion.Open();
                comando.ExecuteNonQuery();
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
                using SqlConnection conexion = new SqlConnection(CadenaConexion);
                conexion.Open();

                const string selectSql = @"
                    SELECT IdCita, IdCodigoVeterinario, fecha, hora, motivoConsulta, estadoCita
                    FROM CitasMedicas
                    ORDER BY IdCita DESC;";

                using (SqlCommand cmdList = new SqlCommand(selectSql, conexion))
                using (SqlDataReader reader = cmdList.ExecuteReader())
                {
                    if (!reader.HasRows)
                    {
                        Console.WriteLine("\nNo hay citas registradas.");
                        return;
                    }

                    while (reader.Read())
                    {
                        bool activa = reader["estadoCita"] != DBNull.Value && Convert.ToBoolean(reader["estadoCita"]);
                        string estadoTexto = activa ? "Pendiente / Activa" : "Atendida / Cancelada";
                        Console.WriteLine(
                            $"ID: {reader["IdCita"]} | Vet: {reader["IdCodigoVeterinario"]} | " +
                            $"Fecha: {Convert.ToDateTime(reader["fecha"]):yyyy-MM-dd} | " +
                            $"Estado: {estadoTexto} | Motivo: {reader["motivoConsulta"]}");
                    }
                }

                Console.Write("\nIngrese el ID de la cita a actualizar: ");
                if (!int.TryParse(Console.ReadLine(), out int idCita) || idCita <= 0)
                {
                    Console.WriteLine("\n[Error]: ID de cita inválido.");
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

                const string updateSql = @"
                    UPDATE CitasMedicas
                    SET motivoConsulta = CASE WHEN @Motivo = '' THEN motivoConsulta ELSE @Motivo END,
                        estadoCita = @Estado
                    WHERE IdCita = @IdCita;";

                using SqlCommand cmdUpd = new SqlCommand(updateSql, conexion);
                cmdUpd.Parameters.AddWithValue("@IdCita", idCita);
                cmdUpd.Parameters.AddWithValue("@Motivo", nuevoMotivo);
                cmdUpd.Parameters.AddWithValue("@Estado", estadoInt == 1);

                int filas = cmdUpd.ExecuteNonQuery();
                Console.WriteLine(filas > 0
                    ? "\n¡Cita actualizada correctamente!"
                    : "\n[Aviso]: No se encontró la cita indicada.");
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
                using SqlConnection conexion = new SqlConnection(CadenaConexion);
                conexion.Open();

                if (subOp == 1)
                {
                    const string sql = @"
                        SELECT IdCita, IdCodigoVeterinario, fecha, hora, motivoConsulta
                        FROM CitasMedicas
                        WHERE estadoCita = 1
                        ORDER BY fecha, hora;";

                    using SqlCommand cmd = new SqlCommand(sql, conexion);
                    using SqlDataReader r = cmd.ExecuteReader();
                    Console.WriteLine("\n--- CITAS ACTIVAS ---");
                    while (r.Read())
                    {
                        Console.WriteLine($"Cita #{r["IdCita"]} | Vet: {r["IdCodigoVeterinario"]} | {Convert.ToDateTime(r["fecha"]):yyyy-MM-dd} {r["hora"]} | {r["motivoConsulta"]}");
                    }
                }
                else if (subOp == 2)
                {
                    List<VeterinarioDTO> doctores = veterinarioDao.ObtenerTodos();
                    Console.WriteLine("\n--- VETERINARIOS REGISTRADOS ---");
                    foreach (var v in doctores)
                    {
                        Console.WriteLine($"Código: {v.IdCodigoVeterinario} -> Dr(a). {v.Nombre}");
                    }

                    Console.Write("\nIngrese el código del veterinario a consultar: ");
                    string codigo = Console.ReadLine()?.Trim() ?? string.Empty;

                    const string sql = @"
                        SELECT IdCita, fecha, hora, motivoConsulta, estadoCita
                        FROM CitasMedicas
                        WHERE IdCodigoVeterinario = @Codigo
                        ORDER BY fecha DESC, hora DESC;";

                    using SqlCommand cmd = new SqlCommand(sql, conexion);
                    cmd.Parameters.AddWithValue("@Codigo", codigo);
                    using SqlDataReader r = cmd.ExecuteReader();

                    Console.WriteLine($"\n--- CITAS DEL VETERINARIO {codigo} ---");
                    bool tiene = false;
                    while (r.Read())
                    {
                        tiene = true;
                        bool activa = r["estadoCita"] != DBNull.Value && Convert.ToBoolean(r["estadoCita"]);
                        Console.WriteLine($"Cita #{r["IdCita"]} | {Convert.ToDateTime(r["fecha"]):yyyy-MM-dd} {r["hora"]} | {(activa ? "Activa" : "Cerrada")} | {r["motivoConsulta"]}");
                    }
                    if (!tiene) Console.WriteLine("No hay citas para este veterinario.");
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