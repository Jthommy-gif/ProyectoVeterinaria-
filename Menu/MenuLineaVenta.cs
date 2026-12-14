using System;
using System.Collections.Generic;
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
                Console.Write("1. ID de Venta (número entero): ");
                if (!int.TryParse(Console.ReadLine(), out int idVenta) || idVenta <= 0)
                {
                    Console.WriteLine("\n[Error]: ID de venta inválido.");
                    return;
                }

                Console.Write("2. ID del Animal (número entero): ");
                if (!int.TryParse(Console.ReadLine(), out int idAnimal) || idAnimal <= 0)
                {
                    Console.WriteLine("\n[Error]: ID de animal inválido.");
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

                Console.WriteLine($" {"DETALLE",-10} | {"ID ANIMAL",-10} | {"CANTIDAD",-10} | {"TOTAL LÍNEA",15}");
                Console.WriteLine("----------------------------------------------------------------------");

                decimal totalFactura = 0m;
                int totalUnidades = 0;

                foreach (var l in lineas)
                {
                    totalFactura += l.TotalLinea;
                    totalUnidades += l.Cantidad;

                    Console.WriteLine($" #{l.IdDetalle,-9} | {l.IdAnimal,-10} | {l.Cantidad,-10} | {l.TotalLinea,15:N2}");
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