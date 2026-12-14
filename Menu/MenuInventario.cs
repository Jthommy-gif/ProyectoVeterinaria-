using System;
using System.Collections.Generic;
using ProyectoVeterinaria.DTOs;

namespace ProyectoVeterinaria
{
    internal partial class Program
    {
        static void MenuInventario()
        {
            int opcionInv = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("--- CONTROL DE INVENTARIO ---");
                Console.WriteLine("1. Registrar Ítem de Inventario");
                Console.WriteLine("2. Consultar Inventario");
                Console.WriteLine("3. Actualizar Cantidad Disponible");
                Console.WriteLine("4. Registrar Salida de Inventario");
                Console.WriteLine("5. Volver al Menú Principal");
                Console.Write("\nSeleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcionInv))
                {
                    Console.WriteLine("\n[Error]: Debe ingresar un número válido.");
                    Console.ReadKey();
                    continue;
                }

                switch (opcionInv)
                {
                    case 1:
                        RegistrarInventarioConsola();
                        break;
                    case 2:
                        ListarInventarioConsola();
                        break;
                    case 3:
                        ActualizarCantidadDisponibleConsola();
                        break;
                    case 4:
                        RegistrarSalidaInventarioConsola();
                        break;
                    case 5:
                        return;
                    default:
                        Console.WriteLine("\n[Error]: Opción no válida.");
                        break;
                }

                if (opcionInv != 5)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcionInv != 5);
        }

        private static void RegistrarInventarioConsola()
        {
            Console.Clear();
            Console.WriteLine("--- REGISTRAR INVENTARIO ---");

            try
            {
                var item = new InventarioDTO();

                Console.Write("ID Medicamento (entero, 0 para autoasignar): ");
                if (!int.TryParse(Console.ReadLine(), out int idMed) || idMed < 0)
                {
                    Console.WriteLine("\n[Error]: ID de medicamento inválido.");
                    return;
                }
                item.IdMedicamento = idMed;

                Console.Write("Nombre del medicamento: ");
                item.NombreMedicamento = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("Laboratorio fabricante (opcional): ");
                item.LaboratorioFabricante = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("Cantidad disponible: ");
                if (!int.TryParse(Console.ReadLine(), out int cant) || cant < 0)
                {
                    Console.WriteLine("\n[Error]: Cantidad inválida.");
                    return;
                }
                item.CantidadDisponible = cant;

                Console.Write("Dosis (entero): ");
                if (!int.TryParse(Console.ReadLine(), out int dosis) || dosis < 0)
                {
                    Console.WriteLine("\n[Error]: Dosis inválida.");
                    return;
                }
                item.Dosis = dosis;

                Console.Write("Fecha de vencimiento (yyyy-MM-dd): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime fechaVenc))
                {
                    Console.WriteLine("\n[Error]: Fecha inválida.");
                    return;
                }
                item.FechaVencimiento = fechaVenc.Date;

                int idInv = inventarioDao.RegistrarInventario(item);
                Console.WriteLine($"\n¡Inventario registrado con éxito! ID Inventario: #{idInv}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al registrar inventario]: {ex.Message}");
            }
        }

        private static void ListarInventarioConsola()
        {
            Console.Clear();
            Console.WriteLine("======================================================================");
            Console.WriteLine("                        INVENTARIO DISPONIBLE                         ");
            Console.WriteLine("======================================================================");

            try
            {
                List<InventarioDTO> items = inventarioDao.ListarInventario();
                if (items.Count == 0)
                {
                    Console.WriteLine("\nNo hay registros en el inventario.");
                    return;
                }

                foreach (var item in items)
                {
                    Console.WriteLine(
                        $"ID Inv: #{item.IdInventario,-4} | ID Med: {item.IdMedicamento,-4} | " +
                        $"Nombre: {item.NombreMedicamento,-18} | Stock: {item.CantidadDisponible,-5} | " +
                        $"Dosis: {item.Dosis,-4} | Vence: {item.FechaVencimiento:yyyy-MM-dd}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al consultar inventario]: {ex.Message}");
            }
        }

        private static void ActualizarCantidadDisponibleConsola()
        {
            Console.Clear();
            Console.WriteLine("--- ACTUALIZAR CANTIDAD DISPONIBLE ---");

            try
            {
                Console.Write("ID de Inventario: ");
                if (!int.TryParse(Console.ReadLine(), out int idInv) || idInv <= 0)
                {
                    Console.WriteLine("\n[Error]: ID de inventario inválido.");
                    return;
                }

                Console.Write("Nueva cantidad disponible: ");
                if (!int.TryParse(Console.ReadLine(), out int nuevaCantidad) || nuevaCantidad < 0)
                {
                    Console.WriteLine("\n[Error]: Cantidad inválida.");
                    return;
                }

                bool ok = inventarioDao.ActualizarCantidadDisp(idInv, nuevaCantidad);
                Console.WriteLine(ok
                    ? "\n¡Cantidad disponible actualizada con éxito!"
                    : "\n[Aviso]: No se encontró el registro de inventario.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al actualizar cantidad]: {ex.Message}");
            }
        }

        private static void RegistrarSalidaInventarioConsola()
        {
            Console.Clear();
            Console.WriteLine("--- REGISTRAR SALIDA DE INVENTARIO ---");

            try
            {
                Console.Write("ID de Inventario: ");
                if (!int.TryParse(Console.ReadLine(), out int idInv) || idInv <= 0)
                {
                    Console.WriteLine("\n[Error]: ID de inventario inválido.");
                    return;
                }

                Console.Write("Cantidad a descontar: ");
                if (!int.TryParse(Console.ReadLine(), out int cantidad) || cantidad <= 0)
                {
                    Console.WriteLine("\n[Error]: Cantidad inválida.");
                    return;
                }

                bool ok = inventarioDao.RegistrarSalidaInventario(idInv, cantidad);
                Console.WriteLine(ok
                    ? "\n¡Salida de inventario registrada y stock actualizado!"
                    : "\n[Aviso]: No se encontró el registro o no hay suficiente stock disponible.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al registrar salida]: {ex.Message}");
            }
        }
    }
}