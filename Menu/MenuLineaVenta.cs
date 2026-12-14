using System;
using System.Collections.Generic;
using System.Linq;
using ProyectoVeterinaria.DTOs;

namespace ProyectoVeterinaria
{
    internal partial class Program
    {
        static void MenuLineaVenta()
        {
            int opcionVenta = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("--- LÍNEA DE VENTA Y FACTURACIÓN ---");
                Console.WriteLine("1. Registrar Línea de Venta");
                Console.WriteLine("2. Ver Factura por ID de Venta");
                Console.WriteLine("3. Volver al Menú Principal");
                Console.Write("\nSeleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcionVenta))
                {
                    Console.WriteLine("\n[Error]: Debe ingresar un número válido.");
                    Console.ReadKey();
                    continue;
                }

                switch (opcionVenta)
                {
                    case 1:
                        RegistrarLineaVentaConsola();
                        break;
                    case 2:
                        VerFacturaPorVentaConsola();
                        break;
                    case 3:
                        return;
                    default:
                        Console.WriteLine("\n[Error]: Opción no válida.");
                        break;
                }

                if (opcionVenta != 3)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcionVenta != 3);
        }

        private static void RegistrarLineaVentaConsola()
        {
            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine("            REGISTRAR LÍNEA DE VENTA              ");
            Console.WriteLine("==================================================");

            try
            {
                List<AnimalDTO> animales = animalDao.ListarTodos();
                if (animales.Count == 0)
                {
                    Console.WriteLine("\n[Advertencia]: No hay animales registrados para asociar a la línea de venta.");
                    return;
                }

                Console.Write("1. ID de Venta (número entero): ");
                if (!int.TryParse(Console.ReadLine(), out int idVenta) || idVenta <= 0)
                {
                    Console.WriteLine("\n[Error]: ID de venta inválido.");
                    return;
                }

                Console.WriteLine("\nAnimales disponibles:");
                foreach (var a in animales)
                {
                    string cat = string.IsNullOrWhiteSpace(a.NombreCategoria) ? $"ID {a.IdEspecie}" : a.NombreCategoria;
                    Console.WriteLine($"- ID: {a.IdAnimal} | {a.Nombre} ({cat})");
                }

                Console.Write("\n2. ID del Animal (número entero): ");
                if (!int.TryParse(Console.ReadLine(), out int idAnimal) || idAnimal <= 0)
                {
                    Console.WriteLine("\n[Error]: ID de animal inválido.");
                    return;
                }

                if (!animales.Any(x => x.IdAnimal == idAnimal))
                {
                    Console.WriteLine($"\n[Error]: No existe un animal registrado con ID #{idAnimal}.");
                    return;
                }

                Console.Write("3. Cantidad (número entero): ");
                if (!int.TryParse(Console.ReadLine(), out int cantidad) || cantidad <= 0)
                {
                    Console.WriteLine("\n[Error]: Cantidad inválida.");
                    return;
                }

                Console.Write("4. Total de la línea (ej. 15000.00): ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal totalLinea) || totalLinea < 0)
                {
                    Console.WriteLine("\n[Error]: Total de línea inválido.");
                    return;
                }

                var linea = new LineaVentaDTO
                {
                    IdVenta = idVenta,
                    IdAnimal = idAnimal,
                    Cantidad = cantidad,
                    TotalLinea = totalLinea
                };

                lineaVentaDao.RegistrarLineaVenta(linea);
                Console.WriteLine("\n¡Línea de venta registrada con éxito!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al registrar línea]: {ex.Message}");
            }
        }

        private static void VerFacturaPorVentaConsola()
        {
            Console.Clear();
            Console.Write("Ingrese el ID de Venta a consultar: ");
            if (!int.TryParse(Console.ReadLine(), out int idVenta) || idVenta <= 0)
            {
                Console.WriteLine("\n[Error]: ID de venta inválido.");
                return;
            }

            try
            {
                List<LineaVentaDTO> lineas = lineaVentaDao.ListarPorVenta(idVenta);
                Dictionary<int, AnimalDTO> mapaAnimales = animalDao.ListarTodos()
                    .ToDictionary(a => a.IdAnimal);

                Console.Clear();
                Console.WriteLine("======================================================================");
                Console.WriteLine("                     CLÍNICA VETERINARIA - FACTURA                    ");
                Console.WriteLine("======================================================================");
                Console.WriteLine($" Venta # : {idVenta,-15} | Fecha emisión : {DateTime.Now:yyyy-MM-dd HH:mm}");
                Console.WriteLine("----------------------------------------------------------------------");

                if (lineas.Count == 0)
                {
                    Console.WriteLine("\nNo se encontraron líneas de venta registradas para este ID.");
                    Console.WriteLine("======================================================================");
                    return;
                }

                Console.WriteLine($" {"DETALLE",-9} | {"ANIMAL",-20} | {"CANT",-6} | {"TOTAL LÍNEA",15}");
                Console.WriteLine("----------------------------------------------------------------------");

                decimal totalFactura = 0m;
                int totalUnidades = 0;

                foreach (var l in lineas)
                {
                    totalFactura += l.TotalLinea;
                    totalUnidades += l.Cantidad;

                    string animalTexto = mapaAnimales.TryGetValue(l.IdAnimal, out AnimalDTO? a)
                        ? $"#{l.IdAnimal} {a.Nombre}"
                        : $"#{l.IdAnimal}";

                    if (animalTexto.Length > 20)
                        animalTexto = animalTexto[..20];

                    Console.WriteLine($" #{l.IdDetalle,-8} | {animalTexto,-20} | {l.Cantidad,-6} | {l.TotalLinea,15:N2}");
                }

                Console.WriteLine("----------------------------------------------------------------------");
                Console.WriteLine($" Ítems / Líneas : {lineas.Count,-10} | Unidades      : {totalUnidades}");
                Console.WriteLine($" TOTAL A PAGAR  : {totalFactura,51:N2}");
                Console.WriteLine("======================================================================");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al generar factura]: {ex.Message}");
            }
        }
    }
}