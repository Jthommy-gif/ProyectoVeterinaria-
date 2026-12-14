using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.SqlClient;
using ProyectoVeterinaria.DTOs;
using ProyectoVeterinaria.Modelos;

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
            Console.WriteLine("(Escriba CANCELAR en cualquier momento para abortar)\n");

            try
            {
                List<AnimalDTO> animales = animalDao.ListarTodos();
                if (animales.Count == 0)
                {
                    bool crearAhora = LeerConfirmacionSN("[Aviso]: No hay animales registrados para asociar. ¿Desea registrar uno ahora? [s/n]: ");
                    if (crearAhora)
                    {
                        RegistrarAnimalConsola();
                        animales = animalDao.ListarTodos();
                    }

                    if (animales.Count == 0)
                    {
                        Console.WriteLine("\n[Aviso]: Sin animales registrados no se puede registrar la línea de venta.");
                        return;
                    }
                }

                int idVenta = LeerEntero("1. ID de Venta (número entero >= 1): ", minValor: 1);

                Console.WriteLine("\nAnimales disponibles (con propietario):");
                foreach (var a in animales)
                {
                    string cat = string.IsNullOrWhiteSpace(a.NombreCategoria) ? $"ID {a.IdEspecie}" : a.NombreCategoria;
                    string dueno = string.IsNullOrWhiteSpace(a.NombreCliente) ? "Sin propietario" : $"{a.NombreCliente} (ID #{a.IdCliente})";
                    Console.WriteLine($"- ID: {a.IdAnimal} | {a.Nombre} ({cat}) | Dueño: {dueno}");
                }

                AnimalDTO animalElegido;
                while (true)
                {
                    int idAnimal = LeerEntero("\n2. ID del Animal (número entero >= 1): ", minValor: 1);
                    AnimalDTO? encontrado = animales.FirstOrDefault(x => x.IdAnimal == idAnimal);
                    if (encontrado != null)
                    {
                        animalElegido = encontrado;
                        break;
                    }
                    Console.WriteLine($"[Aviso]: No existe un animal registrado con ID #{idAnimal}. Intente de nuevo.");
                }

                if (animalElegido.IdCliente > 0)
                    Console.WriteLine($"Propietario vinculado automáticamente: {animalElegido.NombreCliente} (#{animalElegido.IdCliente})");
                else
                    Console.WriteLine("[Aviso]: Este animal no tiene propietario asignado todavía.");

                List<DiagnosticoDTO> diagAnimal = diagnosticosDao.ListarDiagnosticos()
                    .Where(d => d.IdAnimal == animalElegido.IdAnimal)
                    .OrderByDescending(d => d.IdTratamiento)
                    .ToList();

                decimal precioSugerido = 0m;
                if (diagAnimal.Count > 0)
                {
                    var ultimoDiag = diagAnimal.First();
                    precioSugerido = ultimoDiag.PrecioTratamiento;
                    Console.WriteLine($"Último tratamiento registrado: '{ultimoDiag.NombreTratamiento}' | Precio: {precioSugerido:N2}");
                }

                int cantidad = LeerEntero("3. Cantidad (número entero >= 1): ", minValor: 1);
                decimal precioUnitario = LeerDecimal(
                    $"4. Precio unitario (sugerido {precioSugerido:N2}): ",
                    minValor: 0m);

                var linea = new LineaVentaDTO
                {
                    IdVenta = idVenta,
                    IdAnimal = animalElegido.IdAnimal,
                    Cantidad = cantidad
                };
                linea.CalcularTotalLinea(precioUnitario);

                AsegurarVentaExistente(idVenta, animalElegido.IdCliente, linea.TotalLinea);
                lineaVentaDao.RegistrarLineaVenta(linea);
                RecalcularTotalVenta(idVenta);

                Console.WriteLine($"\n¡Línea de venta registrada con éxito! Total de línea: {linea.TotalLinea:N2}");
            }
            catch (DatoInvalidoException ex)
            {
                Console.WriteLine($"\n[Aviso]: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al registrar línea]: {ex.Message}");
            }
        }

        private static void AsegurarVentaExistente(int idVenta, int idClienteAnimal, decimal montoInicial)
        {
            using SqlConnection con = new SqlConnection(CadenaConexion);
            con.Open();

            const string checkSql = "SELECT COUNT(1) FROM Venta WHERE IdVenta = @IdVenta;";
            using SqlCommand checkCmd = new SqlCommand(checkSql, con);
            checkCmd.Parameters.AddWithValue("@IdVenta", idVenta);
            int existe = Convert.ToInt32(checkCmd.ExecuteScalar());

            if (existe > 0)
            {
                if (idClienteAnimal > 0)
                {
                    const string updClienteSql = @"
                        UPDATE Venta
                        SET IdCliente = COALESCE(IdCliente, @IdCliente)
                        WHERE IdVenta = @IdVenta;";
                    using SqlCommand updClienteCmd = new SqlCommand(updClienteSql, con);
                    updClienteCmd.Parameters.AddWithValue("@IdVenta", idVenta);
                    updClienteCmd.Parameters.AddWithValue("@IdCliente", idClienteAnimal);
                    updClienteCmd.ExecuteNonQuery();
                }
                return;
            }

            string? codigoVet = veterinarioDao.ObtenerTodos().FirstOrDefault()?.IdCodigoVeterinario;

            const string insertVentaSql = @"
                SET IDENTITY_INSERT Venta ON;
                INSERT INTO Venta (IdVenta, IdCodigoVeterinario, IdCliente, fecha, metodoPago, subtotal, impuesto, descuento, total)
                VALUES (@IdVenta, @IdCodigoVeterinario, @IdCliente, GETDATE(), @MetodoPago, @Subtotal, 0, 0, @Total);
                SET IDENTITY_INSERT Venta OFF;";

            using SqlCommand insCmd = new SqlCommand(insertVentaSql, con);
            insCmd.Parameters.AddWithValue("@IdVenta", idVenta);
            insCmd.Parameters.AddWithValue("@IdCodigoVeterinario", (object?)codigoVet ?? DBNull.Value);
            insCmd.Parameters.AddWithValue("@IdCliente", idClienteAnimal > 0 ? idClienteAnimal : DBNull.Value);
            insCmd.Parameters.AddWithValue("@MetodoPago", "Efectivo");
            insCmd.Parameters.AddWithValue("@Subtotal", montoInicial);
            insCmd.Parameters.AddWithValue("@Total", montoInicial);
            insCmd.ExecuteNonQuery();
        }

        private static void RecalcularTotalVenta(int idVenta)
        {
            using SqlConnection con = new SqlConnection(CadenaConexion);
            con.Open();

            const string recalcSql = @"
                UPDATE Venta
                SET subtotal = ISNULL((SELECT SUM(totalLinea) FROM LineaVenta WHERE IdVenta = @IdVenta), 0),
                    total = ISNULL((SELECT SUM(totalLinea) FROM LineaVenta WHERE IdVenta = @IdVenta), 0) - ISNULL(descuento, 0) + ISNULL(impuesto, 0)
                WHERE IdVenta = @IdVenta;";

            using SqlCommand cmd = new SqlCommand(recalcSql, con);
            cmd.Parameters.AddWithValue("@IdVenta", idVenta);
            cmd.ExecuteNonQuery();
        }

        private static void VerFacturaPorVentaConsola()
        {
            Console.Clear();

            try
            {
                int idVenta = LeerEntero("Ingrese el ID de Venta a consultar: ", minValor: 1);
                List<LineaVentaDTO> lineas = lineaVentaDao.ListarPorVenta(idVenta);
                Dictionary<int, AnimalDTO> mapaAnimales = animalDao.ListarTodos()
                    .ToDictionary(a => a.IdAnimal);

                string nombreClienteVenta = "N/D";
                string codigoVetVenta = "N/D";

                using (SqlConnection con = new SqlConnection(CadenaConexion))
                {
                    con.Open();
                    const string ventaSql = @"
                        SELECT v.IdCodigoVeterinario, cp.nombre AS NombreCliente
                        FROM Venta v
                        LEFT JOIN ClientePropietario cp ON v.IdCliente = cp.IdCliente
                        WHERE v.IdVenta = @IdVenta;";
                    using SqlCommand vCmd = new SqlCommand(ventaSql, con);
                    vCmd.Parameters.AddWithValue("@IdVenta", idVenta);
                    using SqlDataReader vr = vCmd.ExecuteReader();
                    if (vr.Read())
                    {
                        codigoVetVenta = vr["IdCodigoVeterinario"] == DBNull.Value ? "N/D" : vr["IdCodigoVeterinario"].ToString() ?? "N/D";
                        nombreClienteVenta = vr["NombreCliente"] == DBNull.Value ? "Sin propietario" : vr["NombreCliente"].ToString() ?? "Sin propietario";
                    }
                }

                Console.Clear();
                Console.WriteLine("======================================================================");
                Console.WriteLine("                     CLÍNICA VETERINARIA - FACTURA                    ");
                Console.WriteLine("======================================================================");
                Console.WriteLine($" Venta # : {idVenta,-15} | Fecha emisión : {DateTime.Now:yyyy-MM-dd HH:mm}");
                Console.WriteLine($" Cliente : {nombreClienteVenta,-27} | Veterinario   : {codigoVetVenta}");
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
            catch (DatoInvalidoException ex)
            {
                Console.WriteLine($"\n[Aviso]: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al generar factura]: {ex.Message}");
            }
        }
    }
}