using System;
using System.Windows.Forms;

namespace ProyectoVeterinaria
{
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MenuPrincipalForm());
        }
    }
}

/*using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.SqlClient;
using ProyectoVeterinaria.DAOs;
using ProyectoVeterinaria.DTOs;

namespace ProyectoVeterinaria
{
    internal class Program
    {
        private static readonly string CadenaConexion = ConexionBD.CadenaConexion;

        private static readonly CategoriaDAO categoriaDao = new CategoriaDAO();
        private static readonly AnimalDAO animalDao = new AnimalDAO();
        private static readonly ClientePropietarioDAO clienteDao = new ClientePropietarioDAO(CadenaConexion);
        private static readonly InventarioDAO inventarioDao = new InventarioDAO();
        private static readonly LineaVentaDAO lineaVentaDao = new LineaVentaDAO();
        private static readonly VeterinarioDAO veterinarioDao = new VeterinarioDAO(CadenaConexion);
        private static readonly CitasMedicasDAO citasDao = new CitasMedicasDAO();
        private static readonly DiagnosticoDAO diagnosticosDao = new DiagnosticoDAO();

        static void Main(string[] args)
        {
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("        SISTEMA CLÍNICA VETERINARIA - MENÚ        ");
                Console.WriteLine("==================================================");
                Console.WriteLine("1. Citas Médicas");
                Console.WriteLine("2. Diagnósticos y Tratamientos");
                Console.WriteLine("3. Veterinarios");
                Console.WriteLine("4. Categorías y Animales");
                Console.WriteLine("5. Clientes Propietarios");
                Console.WriteLine("6. Inventario");
                Console.WriteLine("7. Línea de Venta / Factura");
                Console.WriteLine("8. Salir");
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
                        MenuCitasMedicas();
                        break;
                    case 2:
                        MenuDiagnosticos();
                        break;
                    case 3:
                        MenuVeterinarios();
                        break;
                    case 4:
                        MenuCategoriasYAnimales();
                        break;
                    case 5:
                        MenuClientesPropietarios();
                        break;
                    case 6:
                        MenuInventario();
                        break;
                    case 7:
                        MenuLineaVenta();
                        break;
                    case 8:
                        Console.WriteLine("\n¡Gracias por usar el sistema! Saliendo...");
                        break;
                    default:
                        Console.WriteLine("\n[Error]: Opción no válida.");
                        break;
                }

                if (opcion != 8)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 8);
        }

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

        static void MenuDiagnosticos()
        {
            Console.Clear();
            Console.WriteLine("--- DIAGNÓSTICOS Y TRATAMIENTOS ---");
            Console.WriteLine("Módulo conectado a DiagnosticoDAO (" + diagnosticosDao.GetType().Name + ").");
            Console.WriteLine("1. Registrar nuevo diagnóstico (próxima expansión)");
            Console.WriteLine("2. Volver");
            Console.Write("\nSeleccione una opción: ");
            _ = Console.ReadLine();
        }

        static void MenuVeterinarios()
        {
            int opcionVet = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("--- GESTIÓN DE VETERINARIOS ---");
                Console.WriteLine("1. Registrar Veterinario");
                Console.WriteLine("2. Listar Veterinarios");
                Console.WriteLine("3. Actualizar Veterinario");
                Console.WriteLine("4. Eliminar Veterinario");
                Console.WriteLine("5. Volver al Menú Principal");
                Console.Write("\nSeleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcionVet))
                {
                    Console.WriteLine("\n[Error]: Debe ingresar un número válido.");
                    Console.ReadKey();
                    continue;
                }

                switch (opcionVet)
                {
                    case 1:
                        RegistrarVeterinarioConsola();
                        break;
                    case 2:
                        ListarVeterinariosConsola();
                        break;
                    case 3:
                        ActualizarVeterinarioConsola();
                        break;
                    case 4:
                        EliminarVeterinarioConsola();
                        break;
                    case 5:
                        return;
                    default:
                        Console.WriteLine("\n[Error]: Opción no válida.");
                        break;
                }

                if (opcionVet != 5)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcionVet != 5);
        }

        private static void RegistrarVeterinarioConsola()
        {
            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine("            REGISTRAR NUEVO VETERINARIO           ");
            Console.WriteLine("==================================================");

            try
            {
                var vet = new VeterinarioDTO();

                Console.Write("1. Código del Veterinario (ej. VET-001): ");
                vet.IdCodigoVeterinario = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("2. Nombre completo: ");
                vet.Nombre = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("3. Especialidad (ej. Cirugía, Dermatología): ");
                vet.Especialidad = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("4. Horario (ej. L-V 08:00-17:00): ");
                vet.Horario = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("5. Años de experiencia (número entero): ");
                if (!int.TryParse(Console.ReadLine(), out int anhos) || anhos < 0)
                {
                    Console.WriteLine("\n[Error]: Años de experiencia inválidos.");
                    return;
                }
                vet.AnhosExperiencia = anhos;

                Console.Write("6. Salario: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal salario) || salario < 0)
                {
                    Console.WriteLine("\n[Error]: Salario inválido.");
                    return;
                }
                vet.Salario = salario;

                Console.Write("7. Teléfono: ");
                vet.Telefono = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("8. Correo electrónico: ");
                vet.Correo = Console.ReadLine()?.Trim() ?? string.Empty;

                int nuevoId = veterinarioDao.Insertar(vet);
                Console.WriteLine($"\n¡Veterinario registrado con éxito! ID asignado: #{nuevoId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al registrar]: {ex.Message}");
            }
        }

        private static void ListarVeterinariosConsola()
        {
            Console.Clear();
            Console.WriteLine("======================================================================");
            Console.WriteLine("                       LISTADO DE VETERINARIOS                        ");
            Console.WriteLine("======================================================================");

            try
            {
                List<VeterinarioDTO> lista = veterinarioDao.ObtenerTodos();
                if (lista.Count == 0)
                {
                    Console.WriteLine("\nNo hay veterinarios registrados.");
                    return;
                }

                foreach (var v in lista)
                {
                    Console.WriteLine("----------------------------------------------------------------------");
                    Console.WriteLine($" ID        : #{v.IdVeterinario,-5} | Código      : {v.IdCodigoVeterinario}");
                    Console.WriteLine($" Nombre    : {v.Nombre,-25} | Especialidad: {v.Especialidad}");
                    Console.WriteLine($" Horario   : {v.Horario,-25} | Experiencia : {v.AnhosExperiencia} año(s)");
                    Console.WriteLine($" Salario   : {v.Salario:N2}");
                    Console.WriteLine($" Teléfono  : {v.Telefono,-25} | Correo      : {v.Correo}");
                }
                Console.WriteLine("----------------------------------------------------------------------");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al listar]: {ex.Message}");
            }
        }

        private static void ActualizarVeterinarioConsola()
        {
            Console.Clear();
            Console.WriteLine("--- ACTUALIZAR VETERINARIO ---");

            try
            {
                Console.Write("Ingrese el ID del Veterinario a actualizar: ");
                if (!int.TryParse(Console.ReadLine(), out int idVet))
                {
                    Console.WriteLine("\n[Error]: ID inválido.");
                    return;
                }

                VeterinarioDTO? existente = veterinarioDao.ObtenerPorId(idVet);
                if (existente == null)
                {
                    Console.WriteLine("\n[Aviso]: No se encontró ningún veterinario con ese ID.");
                    return;
                }

                Console.Write($"Código ({existente.IdCodigoVeterinario}): ");
                string codigo = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(codigo)) existente.IdCodigoVeterinario = codigo;

                Console.Write($"Nombre ({existente.Nombre}): ");
                string nombre = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(nombre)) existente.Nombre = nombre;

                Console.Write($"Especialidad ({existente.Especialidad}): ");
                string esp = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(esp)) existente.Especialidad = esp;

                Console.Write($"Horario ({existente.Horario}): ");
                string horario = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(horario)) existente.Horario = horario;

                Console.Write($"Años experiencia ({existente.AnhosExperiencia}): ");
                string expInput = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(expInput) && int.TryParse(expInput, out int anhos) && anhos >= 0)
                    existente.AnhosExperiencia = anhos;

                Console.Write($"Salario ({existente.Salario:N2}): ");
                string salInput = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(salInput) && decimal.TryParse(salInput, out decimal salario) && salario >= 0)
                    existente.Salario = salario;

                Console.Write($"Teléfono ({existente.Telefono}): ");
                string tel = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(tel)) existente.Telefono = tel;

                Console.Write($"Correo ({existente.Correo}): ");
                string correo = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(correo)) existente.Correo = correo;

                bool actualizado = veterinarioDao.Actualizar(existente);
                Console.WriteLine(actualizado
                    ? "\n¡Veterinario actualizado con éxito!"
                    : "\n[Aviso]: No se pudo actualizar el registro.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al actualizar]: {ex.Message}");
            }
        }

        private static void EliminarVeterinarioConsola()
        {
            Console.Clear();
            Console.WriteLine("--- ELIMINAR VETERINARIO ---");
            Console.Write("Ingrese el ID del Veterinario a eliminar: ");
            if (!int.TryParse(Console.ReadLine(), out int idVet))
            {
                Console.WriteLine("\n[Error]: ID inválido.");
                return;
            }

            try
            {
                bool eliminado = veterinarioDao.Eliminar(idVet);
                Console.WriteLine(eliminado
                    ? "\n¡Veterinario eliminado con éxito!"
                    : "\n[Aviso]: No se encontró el veterinario o no pudo eliminarse.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al eliminar]: {ex.Message}");
            }
        }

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

                var animal = new AnimalDTO();

                Console.Write("\nNombre del animal: ");
                animal.Nombre = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("ID Especie (0 si no aplica): ");
                if (!int.TryParse(Console.ReadLine(), out int idEsp) || idEsp < 0)
                {
                    Console.WriteLine("\n[Error]: ID de especie inválido.");
                    return;
                }
                animal.IdEspecie = idEsp;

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
                animal.FechaNacimiento = string.IsNullOrWhiteSpace(fnTexto)
                    ? DateTime.Today
                    : DateTime.Parse(fnTexto).Date;

                Console.Write("Estado de salud sano/estable? (s/n): ");
                string saludTexto = (Console.ReadLine()?.Trim() ?? "s").ToLowerInvariant();
                animal.EstadoSalud = saludTexto == "s" || saludTexto == "si" || saludTexto == "sí";

                int nuevoId = animalDao.Insertar(animal);
                Console.WriteLine($"\n¡Animal registrado con éxito! ID asignado: #{nuevoId}");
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
                    string cat = string.IsNullOrWhiteSpace(a.NombreCategoria) ? $"ID {a.IdEspecie}" : a.NombreCategoria;
                    string salud = a.EstadoSalud ? "Estable/Sano" : "En tratamiento/Observación";
                    Console.WriteLine(
                        $"#{a.IdAnimal,-4} | {a.Nombre,-15} | Esp: {cat,-12} | " +
                        $"Raza: {a.Raza,-14} | Peso: {a.Peso:0.0} kg | {salud}");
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
                Console.Write("Ingrese el ID del animal: ");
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

        static void MenuClientesPropietarios()
        {
            int op = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("--- CLIENTES PROPIETARIOS ---");
                Console.WriteLine("1. Registrar Cliente");
                Console.WriteLine("2. Listar Clientes");
                Console.WriteLine("3. Buscar Cliente por Identificación");
                Console.WriteLine("4. Actualizar Cliente");
                Console.WriteLine("5. Eliminar Cliente por Identificación");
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
                        RegistrarClienteConsola();
                        break;
                    case 2:
                        ListarClientesConsola();
                        break;
                    case 3:
                        BuscarClienteConsola();
                        break;
                    case 4:
                        ActualizarClienteConsola();
                        break;
                    case 5:
                        EliminarClienteConsola();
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

        private static void RegistrarClienteConsola()
        {
            Console.Clear();
            Console.WriteLine("--- REGISTRAR CLIENTE PROPIETARIO ---");

            try
            {
                var cliente = new ClientePropietarioDTO();

                Console.Write("Identificación: ");
                cliente.Identificacion = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("Nombre completo: ");
                cliente.Nombre = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("Teléfono: ");
                cliente.Telefono = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("Correo: ");
                cliente.Correo = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("Dirección: ");
                cliente.Direccion = Console.ReadLine()?.Trim() ?? string.Empty;

                cliente.FechaRegistro = DateTime.Now;

                int id = clienteDao.Insertar(cliente);
                Console.WriteLine($"\n¡Cliente registrado con éxito! ID asignado: #{id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al registrar cliente]: {ex.Message}");
            }
        }

        private static void ListarClientesConsola()
        {
            Console.Clear();
            Console.WriteLine("--- LISTADO DE CLIENTES PROPIETARIOS ---");

            try
            {
                List<ClientePropietarioDTO> lista = clienteDao.ObtenerTodos();
                if (lista.Count == 0)
                {
                    Console.WriteLine("\nNo hay clientes registrados.");
                    return;
                }

                foreach (var c in lista)
                {
                    Console.WriteLine(
                        $"#{c.IdCliente,-4} | ID: {c.Identificacion,-14} | Nombre: {c.Nombre,-22} | " +
                        $"Tel: {c.Telefono,-12} | Correo: {c.Correo}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al listar clientes]: {ex.Message}");
            }
        }

        private static void BuscarClienteConsola()
        {
            Console.Clear();
            Console.WriteLine("--- BUSCAR CLIENTE POR IDENTIFICACIÓN ---");
            Console.Write("Ingrese la identificación: ");
            string ident = Console.ReadLine()?.Trim() ?? string.Empty;

            try
            {
                ClientePropietarioDTO? c = clienteDao.ObtenerPorIdentificacion(ident);
                if (c == null)
                {
                    Console.WriteLine("\n[Aviso]: Cliente no encontrado.");
                    return;
                }

                Console.WriteLine($"\nID Cliente : #{c.IdCliente}");
                Console.WriteLine($"Identif.   : {c.Identificacion}");
                Console.WriteLine($"Nombre     : {c.Nombre}");
                Console.WriteLine($"Teléfono   : {c.Telefono}");
                Console.WriteLine($"Correo     : {c.Correo}");
                Console.WriteLine($"Dirección  : {c.Direccion}");
                Console.WriteLine($"Registro   : {c.FechaRegistro:yyyy-MM-dd HH:mm}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al buscar cliente]: {ex.Message}");
            }
        }

        private static void ActualizarClienteConsola()
        {
            Console.Clear();
            Console.WriteLine("--- ACTUALIZAR CLIENTE ---");
            Console.Write("Ingrese la identificación del cliente a actualizar: ");
            string ident = Console.ReadLine()?.Trim() ?? string.Empty;

            try
            {
                ClientePropietarioDTO? c = clienteDao.ObtenerPorIdentificacion(ident);
                if (c == null)
                {
                    Console.WriteLine("\n[Aviso]: Cliente no encontrado.");
                    return;
                }

                Console.Write($"Nombre ({c.Nombre}): ");
                string nombre = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(nombre)) c.Nombre = nombre;

                Console.Write($"Teléfono ({c.Telefono}): ");
                string tel = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(tel)) c.Telefono = tel;

                Console.Write($"Correo ({c.Correo}): ");
                string correo = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(correo)) c.Correo = correo;

                Console.Write($"Dirección ({c.Direccion}): ");
                string dir = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(dir)) c.Direccion = dir;

                bool ok = clienteDao.Actualizar(c);
                Console.WriteLine(ok ? "\n¡Cliente actualizado!" : "\n[Aviso]: No se pudo actualizar.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al actualizar cliente]: {ex.Message}");
            }
        }

        private static void EliminarClienteConsola()
        {
            Console.Clear();
            Console.WriteLine("--- ELIMINAR CLIENTE ---");
            Console.Write("Ingrese la identificación del cliente a eliminar: ");
            string ident = Console.ReadLine()?.Trim() ?? string.Empty;

            try
            {
                bool ok = clienteDao.EliminarPorIdentificacion(ident);
                Console.WriteLine(ok ? "\n¡Cliente eliminado!" : "\n[Aviso]: No se encontró el cliente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al eliminar cliente]: {ex.Message}");
            }
        }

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
}*/