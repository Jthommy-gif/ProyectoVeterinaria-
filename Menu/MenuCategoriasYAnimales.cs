using System;
using System.Collections.Generic;
using System.Linq;
using ProyectoVeterinaria.DTOs;
using ProyectoVeterinaria.Modelos;

namespace ProyectoVeterinaria
{
    internal partial class Program
    {
        static void MenuCategoriasYAnimales()
        {
            int op = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("--- CATEGORÍAS Y ANIMALES ---");
                Console.WriteLine("1. Registrar Categoría");
                Console.WriteLine("2. Listar Categorías");
                Console.WriteLine("3. Registrar Animal");
                Console.WriteLine("4. Listar Animales");
                Console.WriteLine("5. Actualizar Estado de Salud de un Animal");
                Console.WriteLine("6. Volver al Menú Principal");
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
                        RegistrarCategoriaConsola();
                        break;
                    case 2:
                        ListarCategoriasConsola();
                        break;
                    case 3:
                        RegistrarAnimalConsola();
                        break;
                    case 4:
                        ListarAnimalesConsola();
                        break;
                    case 5:
                        ActualizarEstadoSaludAnimalConsola();
                        break;
                    case 6:
                        return;
                    default:
                        Console.WriteLine("\n[Error]: Opción no válida.");
                        break;
                }

                if (op != 6)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (op != 6);
        }

        private static void RegistrarCategoriaConsola()
        {
            Console.Clear();
            Console.WriteLine("--- REGISTRAR CATEGORÍA ---");
            Console.WriteLine("(Escriba CANCELAR para abortar)\n");

            try
            {
                string nombreCat = LeerTextoObligatorio("Nombre de la categoría (ej. Canino, Felino, Ave): ");
                var dto = new CategoriaDTO { NombreCategoria = nombreCat };
                int id = categoriaDao.Insertar(dto);
                Console.WriteLine($"\n¡Categoría registrada con éxito! ID: #{id}");
            }
            catch (DatoInvalidoException ex)
            {
                Console.WriteLine($"\n[Aviso]: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al registrar categoría]: {ex.Message}");
            }
        }

        private static void ListarCategoriasConsola()
        {
            Console.Clear();
            Console.WriteLine("--- LISTADO DE CATEGORÍAS ---");

            try
            {
                List<CategoriaDTO> lista = categoriaDao.ListarTodas();
                if (lista.Count == 0)
                {
                    Console.WriteLine("\nNo hay categorías registradas.");
                    return;
                }

                foreach (var c in lista)
                {
                    Console.WriteLine($"ID Especie: #{c.IdEspecie} | Categoría: {c.NombreCategoria}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al listar categorías]: {ex.Message}");
            }
        }

        private static int? RegistrarAnimalConsola()
        {
            Console.Clear();
            Console.WriteLine("--- REGISTRAR ANIMAL ---");
            Console.WriteLine("(Escriba CANCELAR para abortar)\n");

            try
            {
                List<CategoriaDTO> categorias = categoriaDao.ListarTodas();
                if (categorias.Count > 0)
                {
                    Console.WriteLine("Categorías disponibles:");
                    foreach (var c in categorias)
                    {
                        Console.WriteLine($"- ID: {c.IdEspecie} | {c.NombreCategoria}");
                    }
                }
                else
                {
                    Console.WriteLine("[Aviso]: No hay categorías registradas todavía. Puede ingresar 0 o registrar una categoría primero.");
                }

                List<ClientePropietarioDTO> clientes = clienteDao.ObtenerTodos();
                if (clientes.Count > 0)
                {
                    Console.WriteLine("\nClientes propietarios disponibles:");
                    foreach (var cl in clientes)
                    {
                        Console.WriteLine($"- ID: {cl.IdCliente} | {cl.Nombre} (Identif: {cl.Identificacion})");
                    }
                }
                else
                {
                    Console.WriteLine("\n[Aviso]: No hay clientes propietarios registrados. Puede ingresar 0 o registrar un cliente primero.");
                }

                var animal = new AnimalDTO
                {
                    Nombre = LeerTextoObligatorio("\nNombre del animal: ")
                };

                while (true)
                {
                    int idEsp = LeerEntero("ID Especie (0 si no aplica): ", minValor: 0);
                    if (idEsp == 0 || categorias.Any(c => c.IdEspecie == idEsp))
                    {
                        animal.IdEspecie = idEsp;
                        break;
                    }
                    Console.WriteLine($"[Aviso]: No existe una categoría con ID #{idEsp}. Intente de nuevo o ingrese 0.");
                }

                while (true)
                {
                    int idCliente = LeerEntero("ID Cliente Propietario (0 si no aplica): ", minValor: 0);
                    if (idCliente == 0 || clientes.Any(cl => cl.IdCliente == idCliente))
                    {
                        animal.IdCliente = idCliente;
                        break;
                    }
                    Console.WriteLine($"[Aviso]: No existe un cliente propietario con ID #{idCliente}. Intente de nuevo o ingrese 0.");
                }

                animal.Sexo = LeerTextoObligatorio("Sexo (ej. Macho / Hembra): ");
                animal.Raza = LeerTextoObligatorio("Raza: ");
                animal.Edad = LeerEntero("Edad (años): ", minValor: 0);
                animal.Peso = LeerFloat("Peso (ej. 12.5): ", minValor: 0f);
                animal.Color = LeerTextoObligatorio("Color: ");
                animal.FechaNacimiento = LeerFecha("Fecha de nacimiento (yyyy-MM-dd, vacío = hoy): ", valorPorDefectoSiVacio: DateTime.Today);
                animal.EstadoSalud = LeerConfirmacionSN("¿Estado de salud sano/estable? [s/n] (vacío = s): ", porDefectoSiVacio: true);

                int nuevoId = animalDao.Insertar(animal);
                string nombreCat = categorias.FirstOrDefault(c => c.IdEspecie == animal.IdEspecie)?.NombreCategoria ?? "Sin categoría";
                string nombreDueno = clientes.FirstOrDefault(cl => cl.IdCliente == animal.IdCliente)?.Nombre ?? "Sin propietario";
                Console.WriteLine($"\n¡Animal registrado con éxito! ID: #{nuevoId} | {animal.Nombre} | Esp: {nombreCat} | Dueño: {nombreDueno}");
                return nuevoId > 0 ? nuevoId : null;
            }
            catch (DatoInvalidoException ex)
            {
                Console.WriteLine($"\n[Aviso]: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al registrar animal]: {ex.Message}");
                return null;
            }
        }

        private static void ListarAnimalesConsola()
        {
            Console.Clear();
            Console.WriteLine("--- LISTADO DE ANIMALES ---");

            try
            {
                List<AnimalDTO> lista = animalDao.ListarTodos();
                if (lista.Count == 0)
                {
                    Console.WriteLine("\nNo hay animales registrados.");
                    return;
                }

                foreach (var a in lista)
                {
                    string cat = string.IsNullOrWhiteSpace(a.NombreCategoria)
                        ? (a.IdEspecie > 0 ? $"ID {a.IdEspecie}" : "Sin categoría")
                        : a.NombreCategoria;
                    string dueno = string.IsNullOrWhiteSpace(a.NombreCliente)
                        ? (a.IdCliente > 0 ? $"ID {a.IdCliente}" : "Sin dueño")
                        : a.NombreCliente;
                    string salud = a.EstadoSalud ? "Estable/Sano" : "En tratamiento/Observación";
                    Console.WriteLine(
                        $"#{a.IdAnimal,-4} | {a.Nombre,-14} | Esp: {cat,-10} | " +
                        $"Dueño: {dueno,-16} | Raza: {a.Raza,-12} | {salud}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al listar animales]: {ex.Message}");
            }
        }

        private static void ActualizarEstadoSaludAnimalConsola()
        {
            Console.Clear();
            Console.WriteLine("--- ACTUALIZAR ESTADO DE SALUD DEL ANIMAL ---");

            try
            {
                List<AnimalDTO> animales = animalDao.ListarTodos();
                if (animales.Count == 0)
                {
                    Console.WriteLine("\nNo hay animales registrados.");
                    return;
                }

                Console.WriteLine("\nAnimales registrados:");
                foreach (var item in animales)
                {
                    string cat = string.IsNullOrWhiteSpace(item.NombreCategoria) ? $"ID {item.IdEspecie}" : item.NombreCategoria;
                    string dueno = string.IsNullOrWhiteSpace(item.NombreCliente) ? "Sin dueño" : item.NombreCliente;
                    Console.WriteLine($"- #{item.IdAnimal} | {item.Nombre} ({cat}) | Dueño: {dueno} | Actual: {(item.EstadoSalud ? "Sano/Estable" : "En tratamiento")}");
                }

                int idAnimal = LeerEntero("\nIngrese el ID del animal: ", minValor: 1);
                AnimalDTO? animal = animalDao.ObtenerPorId(idAnimal);
                if (animal == null)
                {
                    Console.WriteLine("\n[Aviso]: No se encontró el animal.");
                    return;
                }

                animal.EstadoSalud = LeerConfirmacionSN(
                    $"¿Está sano/estable actualmente? (actual: {(animal.EstadoSalud ? "Sí" : "No")}) [s/n]: ");

                bool ok = animalDao.Actualizar(animal);
                Console.WriteLine(ok ? "\n¡Estado de salud actualizado!" : "\n[Aviso]: No se pudo actualizar.");
            }
            catch (DatoInvalidoException ex)
            {
                Console.WriteLine($"\n[Aviso]: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al actualizar]: {ex.Message}");
            }
        }
    }
}