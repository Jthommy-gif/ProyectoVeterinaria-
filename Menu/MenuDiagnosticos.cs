using System;
using System.Collections.Generic;
using System.Linq;
using ProyectoVeterinaria.DTOs;
using ProyectoVeterinaria.Modelos;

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
            Console.WriteLine("(Escriba CANCELAR en cualquier momento para abortar)\n");

            try
            {
                List<AnimalDTO> animales = animalDao.ListarTodos();
                if (animales.Count == 0)
                {
                    bool crearAhora = LeerConfirmacionSN("[Aviso]: No hay animales registrados. ¿Desea registrar un animal ahora? [s/n]: ");
                    if (crearAhora)
                    {
                        RegistrarAnimalConsola();
                        animales = animalDao.ListarTodos();
                    }

                    if (animales.Count == 0)
                    {
                        Console.WriteLine("\n[Aviso]: Sin animales registrados no se puede asociar el diagnóstico.");
                        return;
                    }
                }

                Console.WriteLine("\nAnimales registrados:");
                foreach (var a in animales)
                {
                    string cat = string.IsNullOrWhiteSpace(a.NombreCategoria) ? $"ID {a.IdEspecie}" : a.NombreCategoria;
                    string dueno = string.IsNullOrWhiteSpace(a.NombreCliente) ? "Sin dueño" : a.NombreCliente;
                    Console.WriteLine($"- ID: {a.IdAnimal} | {a.Nombre} | Categoría: {cat} | Dueño: {dueno}");
                }

                AnimalDTO animalSeleccionado;
                while (true)
                {
                    int idAnimal = LeerEntero("\nID del Animal: ", minValor: 1);
                    AnimalDTO? encontrado = animales.FirstOrDefault(x => x.IdAnimal == idAnimal);
                    if (encontrado != null)
                    {
                        animalSeleccionado = encontrado;
                        break;
                    }
                    Console.WriteLine($"[Aviso]: No existe un animal registrado con ID #{idAnimal}. Intente de nuevo.");
                }

                string nombreTrat = LeerTextoObligatorio("Nombre del tratamiento: ");
                string tratEsp = LeerTextoObligatorio("Tratamiento especial: ");

                string nombreMed = string.Empty;
                InventarioDTO? itemInventarioSeleccionado = null;
                int cantidadDescontar = 0;

                List<InventarioDTO> inventarioDisponible = inventarioDao.ListarInventario();
                if (inventarioDisponible.Count > 0)
                {
                    Console.WriteLine("\nMedicamentos disponibles en Inventario:");
                    foreach (var inv in inventarioDisponible)
                    {
                        string estadoStock = inv.CantidadDisponible <= 0 ? "SIN STOCK" : $"Stock: {inv.CantidadDisponible}";
                        string estadoVenc = inv.FechaVencimiento != DateTime.MinValue && inv.FechaVencimiento.Date < DateTime.Today
                            ? "VENCIDO"
                            : $"Vence: {inv.FechaVencimiento:yyyy-MM-dd}";
                        Console.WriteLine($"- Inv #{inv.IdInventario} (Med #{inv.IdMedicamento}): {inv.NombreMedicamento} | {estadoStock} | {estadoVenc}");
                    }

                    int? idInvElegido = LeerEnteroOpcional("\nID de Inventario a utilizar (0 o Enter para escribir nombre manual): ", minValor: 0);
                    if (idInvElegido.HasValue)
                    {
                        while (true)
                        {
                            itemInventarioSeleccionado = inventarioDisponible.FirstOrDefault(x => x.IdInventario == idInvElegido.Value);
                            if (itemInventarioSeleccionado != null)
                                break;

                            Console.WriteLine($"[Aviso]: No existe un ítem de inventario con ID #{idInvElegido.Value}.");
                            idInvElegido = LeerEnteroOpcional("ID de Inventario a utilizar (0 o Enter para manual): ", minValor: 0);
                            if (!idInvElegido.HasValue)
                                break;
                        }
                    }
                }

                if (itemInventarioSeleccionado != null)
                {
                    nombreMed = itemInventarioSeleccionado.NombreMedicamento;
                    Console.WriteLine($"Medicamento seleccionado: {nombreMed}");

                    if (itemInventarioSeleccionado.FechaVencimiento != DateTime.MinValue &&
                        itemInventarioSeleccionado.FechaVencimiento.Date < DateTime.Today)
                    {
                        Console.WriteLine($"[Advertencia]: Este lote venció el {itemInventarioSeleccionado.FechaVencimiento:yyyy-MM-dd}.");
                    }

                    bool aplicarAhora = LeerConfirmacionSN("¿Desea descontar cantidad de este medicamento del inventario ahora? [s/n]: ");
                    if (aplicarAhora)
                    {
                        if (itemInventarioSeleccionado.CantidadDisponible <= 0)
                        {
                            Console.WriteLine("[Aviso]: No hay stock disponible en este registro de inventario. No se descontó stock.");
                        }
                        else
                        {
                            while (true)
                            {
                                cantidadDescontar = LeerEntero(
                                    $"Cantidad a descontar (máx. {itemInventarioSeleccionado.CantidadDisponible}): ",
                                    minValor: 1);

                                if (cantidadDescontar <= itemInventarioSeleccionado.CantidadDisponible)
                                    break;

                                Console.WriteLine($"[Aviso]: Solo hay {itemInventarioSeleccionado.CantidadDisponible} unidad(es) disponibles.");
                            }
                        }
                    }
                }
                else
                {
                    nombreMed = LeerTextoObligatorio("Nombre del medicamento: ");
                }

                string controlPer = LeerTextoObligatorio("Control periódico: ");
                decimal precio = LeerDecimal("Precio del tratamiento: ", minValor: 0m);
                string descTrat = LeerTextoObligatorio("Descripción del tratamiento: ");
                int duracion = LeerEntero("Duración del tratamiento (días): ", minValor: 0);
                string obs = LeerTextoObligatorio("Observaciones: ");

                var diag = new DiagnosticoDTO
                {
                    IdAnimal = animalSeleccionado.IdAnimal,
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

                string mensajeStock = string.Empty;
                if (itemInventarioSeleccionado != null && cantidadDescontar > 0)
                {
                    bool descontado = inventarioDao.RegistrarSalidaInventario(itemInventarioSeleccionado.IdInventario, cantidadDescontar);
                    mensajeStock = descontado
                        ? $" Se descontaron {cantidadDescontar} unidad(es) del Inventario #{itemInventarioSeleccionado.IdInventario}."
                        : " [Aviso]: No fue posible descontar el stock en inventario.";
                }

                Console.WriteLine($"\n¡Diagnóstico registrado con éxito para {animalSeleccionado.Nombre} (#{animalSeleccionado.IdAnimal})!{mensajeStock}");
            }
            catch (DatoInvalidoException ex)
            {
                Console.WriteLine($"\n[Aviso]: {ex.Message}");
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

                Dictionary<int, AnimalDTO> mapaAnimales = animalDao.ListarTodos()
                    .ToDictionary(a => a.IdAnimal);

                foreach (var d in lista)
                {
                    string infoAnimal = mapaAnimales.TryGetValue(d.IdAnimal, out AnimalDTO? a)
                        ? $"#{d.IdAnimal} - {a.Nombre} ({(string.IsNullOrWhiteSpace(a.NombreCategoria) ? $"Esp {a.IdEspecie}" : a.NombreCategoria)})"
                        : $"#{d.IdAnimal} (No encontrado)";

                    Console.WriteLine("----------------------------------------------------------------------");
                    Console.WriteLine($" ID Trat. : #{d.IdTratamiento,-5} | Animal    : {infoAnimal}");
                    Console.WriteLine($" Duración : {d.DuracionTratamiento,-5} día(s) | Precio    : {d.PrecioTratamiento:N2}");
                    Console.WriteLine($" Tratam.  : {d.NombreTratamiento,-24} | Medicam.  : {d.NombreMedicamento}");
                    Console.WriteLine($" Especial : {d.TratamientoEspecial,-24} | Control   : {d.ControlPeriodico}");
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