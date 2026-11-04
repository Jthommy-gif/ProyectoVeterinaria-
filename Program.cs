using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace ProyectoVeterinaria
{
    internal class Program
    {
        static string connectionString = "Server=localhost\\SQLEXPRESS;Database=VeterinariaDB;Trusted_Connection=True;Trust Server Certificate=True;";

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
                Console.WriteLine("2. Actualizar / Atender Cita ");
                Console.WriteLine("3. Consultar Información ");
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

        // Programar citas
        static void ProgramarCita()
        {
            Console.Clear();
            Console.WriteLine("--- PROGRAMAR NUEVA CITA MÉDICA ---");

            List<string> codigosValidos = new List<string>();
            string queryDoctores = "SELECT IdCodigoVeterinario, nombre, especialidad FROM Veterinarios";

            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();

                    using (SqlCommand cmdDoctores = new SqlCommand(queryDoctores, conexion))
                    {
                        using (SqlDataReader reader = cmdDoctores.ExecuteReader())
                        {
                            if (!reader.HasRows)
                            {
                                Console.WriteLine("\n[Advertencia]: No hay veterinarios registrados en la base de datos.");
                                return;
                            }

                            Console.WriteLine("\n[Doctores Disponibles]:");
                            Console.WriteLine("--------------------------------------------------");
                            Console.WriteLine("CÓDIGO\t| NOMBRE\t\t| ESPECIALIDAD");
                            Console.WriteLine("--------------------------------------------------");
                            while (reader.Read())
                            {
                                string codigo = reader["IdCodigoVeterinario"].ToString();
                                codigosValidos.Add(codigo);

                                string nombre = reader["nombre"].ToString();
                                string especialidad = reader["especialidad"].ToString();
                                Console.WriteLine($"{codigo}\t| {nombre}\t| {especialidad}");
                            }
                            Console.WriteLine("--------------------------------------------------");
                        }
                    }

                    string codigoVet = "";
                    while (true)
                    {
                        Console.Write("\nIngrese el Código del Veterinario (ej. VET-001): ");
                        codigoVet = Console.ReadLine();

                        if (codigosValidos.Contains(codigoVet))
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("\n[Error]: El código ingresado no existe. Intente de nuevo.");
                        }
                    }

                    Console.Write("Ingrese la Fecha de la cita (Formato: YYYY-MM-DD, ej. 2026-11-15): ");
                    if (!DateTime.TryParse(Console.ReadLine(), out DateTime fechaCita))
                    {
                        Console.WriteLine("\n[Error]: Formato de fecha inválido. Se cancelará la operación.");
                        return;
                    }

                    Console.Write("Ingrese la Hora de la cita (Formato: HH:mm, ej. 14:30): ");
                    if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan horaCita))
                    {
                        Console.WriteLine("\n[Error]: Formato de hora inválido. Se cancelará la operación.");
                        return;
                    }

                    Console.Write("Ingrese el Motivo de la Consulta: ");
                    string motivo = Console.ReadLine();

                    string queryCita = "INSERT INTO CitasMedicas (IdCodigoVeterinario, fecha, hora, motivoConsulta, estadoCita) " +
                                       "VALUES (@CodigoVet, @Fecha, @Hora, @Motivo, 1)";

                    using (SqlCommand comandoCita = new SqlCommand(queryCita, conexion))
                    {
                        comandoCita.Parameters.AddWithValue("@CodigoVet", codigoVet);
                        comandoCita.Parameters.AddWithValue("@Fecha", fechaCita);
                        comandoCita.Parameters.AddWithValue("@Hora", horaCita);
                        comandoCita.Parameters.AddWithValue("@Motivo", motivo);

                        comandoCita.ExecuteNonQuery();
                        Console.WriteLine("\n¡Cita médica programada con éxito en estado [Pendiente]!");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[Error]: {ex.Message}");
                }
            }
        }

        // Actualizar cita
        static void ActualizarCita()
        {
            Console.Clear();
            Console.WriteLine("--- ACTUALIZAR CITA MÉDICA ---");

            string queryList = "SELECT IdCita, IdCodigoVeterinario, fecha, hora, motivoConsulta, estadoCita FROM CitasMedicas";

            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();

                    using (SqlCommand cmdList = new SqlCommand(queryList, conexion))
                    {
                        using (SqlDataReader reader = cmdList.ExecuteReader())
                        {
                            if (!reader.HasRows)
                            {
                                Console.WriteLine("\n[Advertencia]: No hay citas registradas para actualizar.");
                                return;
                            }

                            Console.WriteLine("\n[Citas Registradas]:");
                            Console.WriteLine("--------------------------------------------------------------------------------");
                            Console.WriteLine("ID Cita | Dr. Código | Fecha      | Hora     | Motivo             | Estado");
                            Console.WriteLine("--------------------------------------------------------------------------------");
                            while (reader.Read())
                            {
                                string idCita = reader["IdCita"].ToString();
                                string codVet = reader["IdCodigoVeterinario"].ToString();
                                string fecha = Convert.ToDateTime(reader["fecha"]).ToShortDateString();
                                string hora = reader["hora"].ToString();
                                string motivo = reader["motivoConsulta"].ToString();

                                bool estadoCita = reader.GetBoolean(reader.GetOrdinal("estadoCita"));
                                string estadoTexto = estadoCita ? "Pendiente" : "Terminada";

                                Console.WriteLine($"{idCita}\t| {codVet}\t| {fecha} | {hora} | {motivo,-18} | {estadoTexto}");
                            }
                            Console.WriteLine("--------------------------------------------------------------------------------");
                        }
                    }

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
                    string opcionMod = Console.ReadLine();

                    string queryUpdate = "";
                    SqlCommand cmdUpdate = null;

                    if (opcionMod == "1")
                    {
                        Console.Write("Ingrese el nuevo estado (0: Terminada, 1: Pendiente): ");
                        int valEstado = int.Parse(Console.ReadLine()!);
                        queryUpdate = "UPDATE CitasMedicas SET estadoCita = @EstadoParam WHERE IdCita = @IdCitaParam";
                        cmdUpdate = new SqlCommand(queryUpdate, conexion);
                        cmdUpdate.Parameters.AddWithValue("@EstadoParam", valEstado);
                        cmdUpdate.Parameters.AddWithValue("@IdCitaParam", idCitaModificar);
                    }
                    else if (opcionMod == "2")
                    {
                        Console.Write("Ingrese el nuevo motivo de consulta: ");
                        string nuevoMotivo = Console.ReadLine();

                        queryUpdate = "UPDATE CitasMedicas SET motivoConsulta = @MotivoParam WHERE IdCita = @IdCitaParam";
                        cmdUpdate = new SqlCommand(queryUpdate, conexion);
                        cmdUpdate.Parameters.AddWithValue("@MotivoParam", nuevoMotivo);
                        cmdUpdate.Parameters.AddWithValue("@IdCitaParam", idCitaModificar);
                    }
                    else
                    {
                        Console.WriteLine("\n[Error]: Opción no válida.");
                        return;
                    }

                    int filasAfectadas = cmdUpdate.ExecuteNonQuery();
                    if (filasAfectadas > 0)
                    {
                        Console.WriteLine("\n¡Cita actualizada con éxito!");
                    }
                    else
                    {
                        Console.WriteLine("\n[Aviso]: No se encontró ninguna cita con ese ID.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[Error]: {ex.Message}");
                }
            }
        }

        // Consultar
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
)
        static void ListarCitasActivas()
        {
            Console.Clear();
            Console.WriteLine("--- LISTA DE CITAS ACTIVAS (PENDIENTES) ---");

            string query = "SELECT c.IdCita, c.IdCodigoVeterinario, v.nombre AS NombreVet, c.fecha, c.hora, c.motivoConsulta " +
                           "FROM CitasMedicas c " +
                           "LEFT JOIN Veterinarios v ON c.IdCodigoVeterinario = v.IdCodigoVeterinario " +
                           "WHERE c.estadoCita = 1";

            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.HasRows)
                            {
                                Console.WriteLine("\nNo hay citas activas registradas en este momento.");
                                return;
                            }

                            Console.WriteLine("--------------------------------------------------------------------------------------------------");
                            Console.WriteLine("ID Cita | Dr. Código | Veterinario          | Fecha      | Hora     | Motivo");
                            Console.WriteLine("--------------------------------------------------------------------------------------------------");
                            while (reader.Read())
                            {
                                string idCita = reader["IdCita"].ToString();
                                string codVet = reader["IdCodigoVeterinario"].ToString();
                                string nomVet = reader["NombreVet"] != DBNull.Value ? reader["NombreVet"].ToString() : "N/D";
                                string fecha = Convert.ToDateTime(reader["fecha"]).ToShortDateString();
                                string hora = reader["hora"].ToString();
                                string motivo = reader["motivoConsulta"].ToString();

                                Console.WriteLine($"{idCita,-7} | {codVet,-10} | {nomVet,-20} | {fecha,-10} | {hora,-8} | {motivo}");
                            }
                            Console.WriteLine("--------------------------------------------------------------------------------------------------");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[Error]: {ex.Message}");
                }
            }
        }

        static void ConsultarCitasPorVeterinario()
        {
            Console.Clear();
            Console.WriteLine("--- CONSULTAR CITAS POR CÓDIGO DE VETERINARIO ---");

            List<string> codigosValidos = new List<string>();
            string queryDoctores = "SELECT IdCodigoVeterinario, nombre, especialidad FROM Veterinarios";

            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();

                    using (SqlCommand cmdDoctores = new SqlCommand(queryDoctores, conexion))
                    {
                        using (SqlDataReader reader = cmdDoctores.ExecuteReader())
                        {
                            if (!reader.HasRows)
                            {
                                Console.WriteLine("\n[Advertencia]: No hay veterinarios registrados en la base de datos.");
                                return;
                            }

                            Console.WriteLine("\n[Veterinarios Registrados]:");
                            Console.WriteLine("--------------------------------------------------");
                            Console.WriteLine("CÓDIGO\t| NOMBRE\t\t| ESPECIALIDAD");
                            Console.WriteLine("--------------------------------------------------");
                            while (reader.Read())
                            {
                                string codigo = reader["IdCodigoVeterinario"].ToString();
                                codigosValidos.Add(codigo);

                                string nombre = reader["nombre"].ToString();
                                string especialidad = reader["especialidad"].ToString();
                                Console.WriteLine($"{codigo}\t| {nombre}\t| {especialidad}");
                            }
                            Console.WriteLine("--------------------------------------------------");
                        }
                    }


                    Console.Write("\nIngrese el código del veterinario que desea consultar (ej. VET-001): ");
                    string codigoVet = Console.ReadLine();

                    if (!codigosValidos.Contains(codigoVet))
                    {
                        Console.WriteLine("\n[Error]: El código ingresado no existe en el sistema.");
                        return;
                    }

                    string queryCitas = "SELECT IdCita, fecha, hora, motivoConsulta, estadoCita " +
                                        "FROM CitasMedicas " +
                                        "WHERE IdCodigoVeterinario = @CodigoVet";

                    using (SqlCommand cmdCitas = new SqlCommand(queryCitas, conexion))
                    {
                        cmdCitas.Parameters.AddWithValue("@CodigoVet", codigoVet);
                        using (SqlDataReader readerCitas = cmdCitas.ExecuteReader())
                        {
                            if (!readerCitas.HasRows)
                            {
                                Console.WriteLine($"\nNo se encontraron citas registradas para el veterinario '{codigoVet}'.");
                                return;
                            }

                            Console.WriteLine($"\n[Citas para el Veterinario: {codigoVet}]");
                            Console.WriteLine("----------------------------------------------------------------------------------");
                            Console.WriteLine("ID Cita | Fecha      | Hora     | Motivo                         | Estado");
                            Console.WriteLine("----------------------------------------------------------------------------------");
                            while (readerCitas.Read())
                            {
                                string idCita = readerCitas["IdCita"].ToString();
                                string fecha = Convert.ToDateTime(readerCitas["fecha"]).ToShortDateString();
                                string hora = readerCitas["hora"].ToString();
                                string motivo = readerCitas["motivoConsulta"].ToString();
                                bool estado = Convert.ToBoolean(readerCitas["estadoCita"]);
                                string estadoTxt = estado ? "Pendiente" : "Terminada";

                                Console.WriteLine($"{idCita,-7} | {fecha,-10} | {hora,-8} | {motivo,-30} | {estadoTxt}");
                            }
                            Console.WriteLine("----------------------------------------------------------------------------------");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[Error]: {ex.Message}");
                }
            }
        }
    }
}