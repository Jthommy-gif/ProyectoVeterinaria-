using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace ProyectoVeterinaria
{
    internal class Program
    {

        static string connectionString = "Server=localhost\\SQLEXPRESS02;Database=VeterinariaDB;Trusted_Connection=True;Trust Server Certificate=True;";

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
                        MenuActualizarCita();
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

        // ==========================================
        // 1. PROGRAMAR CITA MÉDICA (Inserción en BD)
        // ==========================================
        static void ProgramarCita()
        {
            Console.Clear();
            Console.WriteLine("--- PROGRAMAR NUEVA CITA MÉDICA ---");

            Console.Write("Ingrese el Código del Veterinario (ej. VET-001): ");
            string codigoVet = Console.ReadLine();

            Console.Write("Ingrese el Motivo de la Consulta: ");
            string motivo = Console.ReadLine();

            // Usamos la fecha y hora actual del sistema por defecto para asegurar el formato correcto
            DateTime fechaCita = DateTime.Today;
            TimeSpan horaCita = DateTime.Now.TimeOfDay;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();
                  
                    string query = "INSERT INTO CitasMedicas (IdCodigoVeterinario, fecha, hora, motivoConsulta, estadoCita) " +
                                   "VALUES (@CodigoVet, @Fecha, @Hora, @Motivo, 1)";

                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@CodigoVet", codigoVet);
                        comando.Parameters.AddWithValue("@Fecha", fechaCita);
                        comando.Parameters.AddWithValue("@Hora", horaCita);
                        comando.Parameters.AddWithValue("@Motivo", motivo);

                        comando.ExecuteNonQuery();
                        Console.WriteLine("\n¡Cita médica programada y guardada en la base de datos con éxito!");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[Error al guardar la cita]: {ex.Message}");
                }
            }
        }

        // ==========================================
        // 2. ACTUALIZAR / ATENDER CITA
        // ==========================================
        static void MenuActualizarCita()
        {
            Console.Clear();
            Console.WriteLine("--- ACTUALIZAR / ATENDER CITA ---");
            Console.WriteLine("1. Cambiar estado de Cita (Pendiente a Terminada)");
            Console.Write("\nSeleccione una opción: ");

            string subOp = Console.ReadLine();
            if (subOp == "1")
            {
                // Aquí puedes implementar el UPDATE para cambiar el estadoCita a 0 (terminada/cancelada)
                Console.WriteLine("\n[Módulo de actualización de estado en desarrollo...]");
            }
            else
            {
                Console.WriteLine("\nOpción inválida.");
            }
        }

        // ==========================================
        // 3. CONSULTAR INFORMACIÓN
        // ==========================================
        static void MenuConsultarInformacion()
        {
            Console.Clear();
            Console.WriteLine("--- CONSULTAR INFORMACIÓN ---");
            Console.WriteLine("1. Ver Citas Registradas en la BD");
            Console.Write("\nSeleccione una opción: ");

            string subOp = Console.ReadLine();
            if (subOp == "1")
            {
                // Aquí tus compañeros o tú pueden agregar un SELECT con SqlDataReader para listar las citas
                Console.WriteLine("\n[Módulo de consulta de citas en desarrollo...]");
            }
            else
            {
                Console.WriteLine("\nOpción inválida.");
            }
        }
    }
}