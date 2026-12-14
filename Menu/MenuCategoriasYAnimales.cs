using System;
using System.Collections.Generic;
using System.Linq;
using ProyectoVeterinaria.DTOs;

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
            Console.Write("Nombre de la categoría (ej. Canino, Felino, Ave): ");
            string nombreCat = Console.ReadLine()?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(nombreCat))
            {
                Console.WriteLine("\n[Error]: El nombre de la categoría es obligatorio.");
                return;
            }

            try
            {
                var dto = new CategoriaDTO { NombreCategoria = nombreCat };
                int id = categoriaDao.Insertar(dto);
                Console.WriteLine($"\n¡Categoría registrada con éxito! ID: #{id}");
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

        private static void RegistrarAnimalConsola()
        {
            Console.Clear();
            Console.WriteLine("--- REGISTRAR ANIMAL ---");

            try
            {
                List<CategoriaDTO> categorias = categoriaDao.ListarTodas();
                if (categorias.Count > 0)
                {
                    Console.WriteLine("\nCategorías disponibles:");
                    foreach (var c in categorias)
                    {
                        Console.WriteLine($"- ID: {c.IdEspecie} | {c.NombreCategoria}");
                    }
                }
                else
                {
                    Console.WriteLine("\n[Aviso]: No hay categorías registradas todavía. Puedes ingresar 0 o registrar una categoría primero.");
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
                    Console.WriteLine("\n[Aviso]: No hay clientes propietarios registrados. Puedes ingresar 0 o registrar un cliente primero.");
                }

                var animal = new AnimalDTO();

                Console.Write("\nNombre del animal: ");
                animal.Nombre = Console.ReadLine()?.Trim() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(animal.Nombre))
                {
                    Console.WriteLine("\n[Error]: El nombre del animal es obligatorio.");
                    return;
                }

                Console.Write("ID Especie (0 si no aplica): ");
                if (!int.TryParse(Console.ReadLine(), out int idEsp) || idEsp < 0)
                {
                    Console.WriteLine("\n[Error]: ID de especie inválido.");
                    return;
                }

                if (idEsp > 0 && !categorias.Any(c => c.IdEspecie == idEsp))
                {
                    Console.WriteLine($"\n[Error]: No existe una categoría con ID #{idEsp}.");
                    return;
                }
                animal.IdEspecie = idEsp;

                Console.Write("ID Cliente Propietario (0 si no aplica): ");
                if (!int.TryParse(Console.ReadLine(), out int idCliente) || idCliente < 0)
                {
                    Console.WriteLine("\n[Error]: ID de cliente inválido.");
                    return;
                }

                if (idCliente > 0 && !clientes.Any(cl => cl.IdCliente == idCliente))
                {
                    Console.WriteLine($"\n[Error]: No existe un cliente propietario con ID #{idCliente}.");
                    return;
                }
                animal.IdCliente = idCliente;

                Console.Write("Sexo (ej. Macho / Hembra): ");
                animal.Sexo = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("Raza: ");
                animal.Raza = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("Edad (años): ");
                if (!int.TryParse(Console.ReadLine(), out int edad) || edad < 0)
                {
                    Console.WriteLine("\n[Error]: Edad inválida.");
                    return;
                }
                animal.Edad = edad;

                Console.Write("Peso (ej. 12.5): ");
                if (!float.TryParse(Console.ReadLine(), out float peso) || peso < 0)
                {
                    Console.WriteLine("\n[Error]: Peso inválido.");
                    return;
                }
                animal.Peso = peso;

                Console.Write("Color: ");
                animal.Color = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("Fecha de nacimiento (yyyy-MM-dd, vacío = hoy): ");
                string fnTexto = Console.ReadLine()?.Trim() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(fnTexto))
                {
                    animal.FechaNacimiento = DateTime.Today;
                }
                else if (DateTime.TryParse(fnTexto, out DateTime fnParsed))
                {
                    animal.FechaNacimiento = fnParsed.Date;
                }
                else
                {
                    Console.WriteLine("\n[Error]: Fecha de nacimiento inválida.");
                    return;
                }

                Console.Write("Estado de salud sano/estable? (s/n): ");
                string saludTexto = (Console.ReadLine()?.Trim() ?? "s").ToLowerInvariant();
                animal.EstadoSalud = saludTexto == "s" || saludTexto == "si" || saludTexto == "sí";

                int nuevoId = animalDao.Insertar(animal);
                string nombreCat = categorias.FirstOrDefault(c => c.IdEspecie == idEsp)?.NombreCategoria ?? "Sin categoría";
                string nombreDueno = clientes.FirstOrDefault(cl => cl.IdCliente == idCliente)?.Nombre ?? "Sin propietario";
                Console.WriteLine($"\n¡Animal registrado con éxito! ID: #{nuevoId} | {animal.Nombre} | Esp: {nombreCat} | Dueño: {nombreDueno}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al registrar animal]: {ex.Message}");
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
                if (animales.Count > 0)
                {
                    Console.WriteLine("\nAnimales registrados:");
                    foreach (var item in animales)
                    {
                        string cat = string.IsNullOrWhiteSpace(item.NombreCategoria) ? $"ID {item.IdEspecie}" : item.NombreCategoria;
                        string dueno = string.IsNullOrWhiteSpace(item.NombreCliente) ? "Sin dueño" : item.NombreCliente;
                        Console.WriteLine($"- #{item.IdAnimal} | {item.Nombre} ({cat}) | Dueño: {dueno} | Actual: {(item.EstadoSalud ? "Sano/Estable" : "En tratamiento")}");
                    }
                }

                Console.Write("\nIngrese el ID del animal: ");
                if (!int.TryParse(Console.ReadLine(), out int idAnimal))
                {
                    Console.WriteLine("\n[Error]: ID inválido.");
                    return;
                }

                AnimalDTO? animal = animalDao.ObtenerPorId(idAnimal);
                if (animal == null)
                {
                    Console.WriteLine("\n[Aviso]: No se encontró el animal.");
                    return;
                }

                Console.Write($"¿Está sano/estable actualmente? (actual: {(animal.EstadoSalud ? "Sí" : "No")}) [s/n]: ");
                string resp = (Console.ReadLine()?.Trim() ?? "").ToLowerInvariant();
                if (resp == "s" || resp == "si" || resp == "sí")
                    animal.EstadoSalud = true;
                else if (resp == "n" || resp == "no")
                    animal.EstadoSalud = false;
                else
                {
                    Console.WriteLine("\n[Error]: Responda 's' o 'n'.");
                    return;
                }

                bool ok = animalDao.Actualizar(animal);
                Console.WriteLine(ok ? "\n¡Estado de salud actualizado!" : "\n[Aviso]: No se pudo actualizar.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al actualizar]: {ex.Message}");
            }
        }
    }
}