using System;
using System.Collections.Generic;

namespace ProyectoVeterinaria
{
    internal partial class Program
    {
        static void MenuDiagnosticos()
        {
            int opDiag = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("--- DIAGNÓSTICOS Y TRATAMIENTOS ---");
                Console.WriteLine("1. Registrar nuevo diagnóstico");
                Console.WriteLine("2. Listar diagnósticos");
                Console.WriteLine("3. Volver al Menú Principal");
                Console.Write("\nSeleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opDiag))
                {
                    Console.WriteLine("\n[Error]: Debe ingresar un número válido.");
                    Console.ReadKey();
                    continue;
                }

                switch (opDiag)
                {
                    case 1:
                        RegistrarDiagnosticoConsola();
                        break;
                    case 2:
                        ListarDiagnosticosConsola();
                        break;
                    case 3:
                        return;
                    default:
                        Console.WriteLine("\n[Error]: Opción no válida.");
                        break;
                }

                if (opDiag != 3)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opDiag != 3);
        }

        private static void RegistrarDiagnosticoConsola()
        {
            Console.Clear();
            Console.WriteLine("--- REGISTRAR NUEVO DIAGNÓSTICO ---");

            try
            {
                Console.Write("ID del Animal: ");
                if (!int.TryParse(Console.ReadLine(), out int idAnimal) || idAnimal <= 0)
                {
                    Console.WriteLine("\n[Error]: ID de animal inválido.");
                    return;
                }

                Console.Write("Nombre del tratamiento: ");
                string nombreTrat = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("Tratamiento especial: ");
                string tratEsp = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("Nombre del medicamento: ");
                string nombreMed = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("Control periódico: ");
                string controlPer = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("Precio del tratamiento: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal precio) || precio < 0)
                {
                    Console.WriteLine("\n[Error]: Precio inválido.");
                    return;
                }

                Console.Write("Descripción del tratamiento: ");
                string descTrat = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("Duración del tratamiento (días): ");
                if (!int.TryParse(Console.ReadLine(), out int duracion) || duracion < 0)
                {
                    Console.WriteLine("\n[Error]: Duración inválida.");
                    return;
                }

                Console.Write("Observaciones: ");
                string obs = Console.ReadLine()?.Trim() ?? string.Empty;

                var diag = new DiagnosticoDTO
                {
                    IdAnimal = idAnimal,
                    NombreTratamiento = nombreTrat,
                    TratamientoEspecial = tratEsp,
                    NombreMedicamento = nombreMed,
                    ControlPeriodico = controlPer,
                    PrecioTratamiento = precio,
                    DescripTratamiento = descTrat,
                    DuracionTratamiento = duracion,
                    Observaciones = obs
                };

                diagnosticosDao.RegistrarDiagnostico(diag);
                Console.WriteLine("\n¡Diagnóstico registrado con éxito!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al registrar diagnóstico]: {ex.Message}");
            }
        }

        private static void ListarDiagnosticosConsola()
        {
            Console.Clear();
            Console.WriteLine("======================================================================");
            Console.WriteLine("                        LISTA DE DIAGNÓSTICOS                        ");
            Console.WriteLine("======================================================================");

            try
            {
                List<DiagnosticoDTO> lista = diagnosticosDao.ListarDiagnosticos();
                if (lista.Count == 0)
                {
                    Console.WriteLine("\nNo hay diagnósticos registrados.");
                    return;
                }

                foreach (var d in lista)
                {
                    Console.WriteLine("----------------------------------------------------------------------");
                    Console.WriteLine($" ID Trat. : #{d.IdTratamiento,-5} | ID Animal : #{d.IdAnimal,-5} | Duración : {d.DuracionTratamiento} día(s)");
                    Console.WriteLine($" Tratam.  : {d.NombreTratamiento,-24} | Medicam.  : {d.NombreMedicamento}");
                    Console.WriteLine($" Especial : {d.TratamientoEspecial,-24} | Control   : {d.ControlPeriodico}");
                    Console.WriteLine($" Precio   : {d.PrecioTratamiento:N2}");
                    Console.WriteLine($" Descrip. : {d.DescripTratamiento}");
                    Console.WriteLine($" Observ.  : {d.Observaciones}");
                }
                Console.WriteLine("----------------------------------------------------------------------");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al listar diagnósticos]: {ex.Message}");
            }
        }
    }
}