using Microsoft.Data.SqlClient;
using ProyectoVeterinaria.DAOs;
using ProyectoVeterinaria.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace ProyectoVeterinaria.Forms
{
    public partial class FormLineaVenta : Form
    {
        // Ajusta Server / Data Source según tu instancia de SQL Server (ej. .\SQLEXPRESS, (localdb)\MSSQLLocalDB o localhost)
        private const string CadenaConexion = "Server=localhost;Database=VeterinariaDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly LineaVentaDAO _dao = new LineaVentaDAO();
        private List<LineaVentaDTO> _lineasActuales = new List<LineaVentaDTO>();

        private ComboBox _cmbAnimal = null!;
        private string? _columnaDuenoAnimales;

        private int? _idVentaActual;
        private int? _idAnimalActual;
        private int? _idClienteActual;
        private string _nombreAnimalActual = "N/D";
        private string _especieRazaAnimalActual = "";
        private string _nombreClienteActual = "Consumidor Final";
        private string _identificacionClienteActual = "N/D";
        private string _metodoPagoActual = "Efectivo";
        private string _codigoVeterinarioActual = "N/D";
        private DateTime _fechaFacturaActual = DateTime.Now;

        private sealed class OpcionAnimalCombo
        {
            public int IdAnimal { get; set; }
            public string Texto { get; set; } = string.Empty;
        }

        private sealed class FilaVisualFactura
        {
            public int IdDetalle { get; set; }
            public int Cantidad { get; set; }
            public string Descripcion { get; set; } = string.Empty;
            public decimal PrecioUnitario { get; set; }
            public decimal TotalLinea { get; set; }
        }

        public FormLineaVenta()
        {
            InitializeComponent();
            ConfigurarComboAnimalSobreTextBox();
            this.Load += FormLineaVenta_Load;
        }

        private void ConfigurarComboAnimalSobreTextBox()
        {
            _cmbAnimal = new ComboBox
            {
                Location = txtIdAnimal.Location,
                Size = txtIdAnimal.Size,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Name = "cmbAnimal"
            };

            _cmbAnimal.SelectedIndexChanged += CmbAnimal_SelectedIndexChanged;

            txtIdAnimal.Visible = false;
            Controls.Add(_cmbAnimal);
            _cmbAnimal.BringToFront();
        }

        private void FormLineaVenta_Load_1(object? sender, EventArgs e)
        {
        }

        private void FormLineaVenta_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            DetectarColumnaDuenoAnimales();
            CargarAnimalesDisponibles();
            PrepararNuevaFacturaIncremental();
        }

        private void DetectarColumnaDuenoAnimales()
        {
            try
            {
                using var con = new SqlConnection(CadenaConexion);
                con.Open();

                const string sql = @"
                    SELECT TOP 1 COLUMN_NAME
                    FROM INFORMATION_SCHEMA.COLUMNS
                    WHERE TABLE_SCHEMA = 'dbo'
                      AND TABLE_NAME = 'Animales'
                      AND COLUMN_NAME IN ('IdCliente', 'IdPropietario', 'IdDueno')
                    ORDER BY CASE COLUMN_NAME
                        WHEN 'IdCliente' THEN 1
                        WHEN 'IdPropietario' THEN 2
                        WHEN 'IdDueno' THEN 3
                        ELSE 4
                    END;";

                using var cmd = new SqlCommand(sql, con);
                object? res = cmd.ExecuteScalar();
                _columnaDuenoAnimales = (res == null || res == DBNull.Value) ? null : res.ToString();
            }
            catch
            {
                _columnaDuenoAnimales = null;
            }
        }

        private void CargarAnimalesDisponibles()
        {
            try
            {
                var opciones = new List<OpcionAnimalCombo>();

                using var con = new SqlConnection(CadenaConexion);
                con.Open();

                const string sql = @"
                    SELECT a.IdAnimal,
                           a.nombre,
                           ISNULL(c.nombreCategoria, '') AS Especie
                    FROM dbo.Animales a
                    LEFT JOIN dbo.Categoria c ON a.IdEspecie = c.IdEspecie
                    ORDER BY a.IdAnimal;";

                using var cmd = new SqlCommand(sql, con);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader["IdAnimal"]);
                    string nombre = reader["nombre"]?.ToString() ?? $"Animal #{id}";
                    string especie = reader["Especie"]?.ToString() ?? "";
                    string etiqueta = string.IsNullOrWhiteSpace(especie)
                        ? $"ID {id} - {nombre}"
                        : $"ID {id} - {nombre} ({especie})";

                    opciones.Add(new OpcionAnimalCombo
                    {
                        IdAnimal = id,
                        Texto = etiqueta
                    });
                }

                _cmbAnimal.DataSource = null;
                _cmbAnimal.DisplayMember = nameof(OpcionAnimalCombo.Texto);
                _cmbAnimal.ValueMember = nameof(OpcionAnimalCombo.IdAnimal);
                _cmbAnimal.DataSource = opciones;

                if (opciones.Count > 0)
                {
                    _cmbAnimal.SelectedIndex = 0;
                    AplicarSeleccionAnimalCombo();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los animales disponibles: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CmbAnimal_SelectedIndexChanged(object? sender, EventArgs e)
        {
            AplicarSeleccionAnimalCombo();
        }

        private void AplicarSeleccionAnimalCombo()
        {
            if (_cmbAnimal.SelectedItem is OpcionAnimalCombo sel)
            {
                txtIdAnimal.Text = sel.IdAnimal.ToString();
                _idAnimalActual = sel.IdAnimal;

                if (ObtenerDatosAnimalBD(sel.IdAnimal, out string nombreAnim, out string raza, out string especie))
                {
                    _nombreAnimalActual = nombreAnim;
                    _especieRazaAnimalActual = string.IsNullOrWhiteSpace(raza) ? especie : $"{especie} - {raza}";
                }

                SincronizarClienteDesdeAnimal(sel.IdAnimal);

                decimal? sugerido = ObtenerPrecioSugeridoAnimalBD(sel.IdAnimal);
                if (sugerido.HasValue)
                {
                    txtPrecioUnitario.Text = sugerido.Value.ToString("0.00", CultureInfo.CurrentCulture);
                }

                ActualizarEncabezado();
            }
        }

        private void SincronizarClienteDesdeAnimal(int idAnimal)
        {
            if (string.IsNullOrWhiteSpace(_columnaDuenoAnimales))
                return;

            using var con = new SqlConnection(CadenaConexion);
            con.Open();

            string sql = $@"
                SELECT a.[{_columnaDuenoAnimales}] AS IdDuenoAnim,
                       cp.nombre,
                       ISNULL(cp.Identificacion, 'N/D') AS Identificacion
                FROM dbo.Animales a
                LEFT JOIN dbo.ClientePropietario cp ON a.[{_columnaDuenoAnimales}] = cp.IdCliente
                WHERE a.IdAnimal = @IdAnimal;";

            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.Add("@IdAnimal", SqlDbType.Int).Value = idAnimal;

            using var reader = cmd.ExecuteReader();
            if (reader.Read() && reader["IdDuenoAnim"] != DBNull.Value)
            {
                _idClienteActual = Convert.ToInt32(reader["IdDuenoAnim"]);
                _nombreClienteActual = reader["nombre"]?.ToString() ?? "Consumidor Final";
                _identificacionClienteActual = reader["Identificacion"]?.ToString() ?? "N/D";
            }
        }

        private int ObtenerSiguienteIdVentaIncremental()
        {
            using var con = new SqlConnection(CadenaConexion);
            con.Open();

            const string sql = "SELECT ISNULL(MAX(IdVenta), 0) + 1 FROM dbo.Venta;";
            using var cmd = new SqlCommand(sql, con);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private void PrepararNuevaFacturaIncremental()
        {
            try
            {
                int siguienteId = ObtenerSiguienteIdVentaIncremental();
                _idVentaActual = siguienteId;
                txtIdVenta.Text = siguienteId.ToString();
            }
            catch
            {
                txtIdVenta.Text = "1";
            }

            txtCantidad.Clear();
            txtPrecioUnitario.Clear();

            _lineasActuales = new List<LineaVentaDTO>();
            _idClienteActual = null;
            _nombreClienteActual = "Consumidor Final";
            _identificacionClienteActual = "N/D";
            _codigoVeterinarioActual = "N/D";
            _metodoPagoActual = "Efectivo";
            _fechaFacturaActual = DateTime.Now;

            if (_cmbAnimal.Items.Count > 0)
            {
                _cmbAnimal.SelectedIndex = 0;
                AplicarSeleccionAnimalCombo();
            }

            dgvLineasVenta.DataSource = null;
            ActualizarEncabezado();
            ActualizarTotalesFactura();
        }

        private void ConfigurarGrid()
        {
            dgvLineasVenta.Columns.Clear();
            dgvLineasVenta.AutoGenerateColumns = false;
            dgvLineasVenta.AllowUserToAddRows = false;
            dgvLineasVenta.ReadOnly = true;
            dgvLineasVenta.MultiSelect = false;
            dgvLineasVenta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLineasVenta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLineasVenta.RowHeadersVisible = false;
            dgvLineasVenta.BackgroundColor = System.Drawing.Color.White;
            dgvLineasVenta.BorderStyle = BorderStyle.FixedSingle;

            dgvLineasVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Cantidad",
                HeaderText = "Cant.",
                DataPropertyName = "Cantidad",
                FillWeight = 15,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvLineasVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Descripcion",
                HeaderText = "Paciente / Concepto Facturado",
                DataPropertyName = "Descripcion",
                FillWeight = 50
            });
            dgvLineasVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PrecioUnitario",
                HeaderText = "Precio Unit.",
                DataPropertyName = "PrecioUnitario",
                FillWeight = 17,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "₡#,##0.00", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvLineasVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalLinea",
                HeaderText = "Total Línea",
                DataPropertyName = "TotalLinea",
                FillWeight = 18,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "₡#,##0.00", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
        }

        private void ActualizarEncabezado()
        {
            string numFactura = _idVentaActual.HasValue ? $"FAC-{_idVentaActual.Value:D4}" : "FAC-0000";
            string paciente = _idAnimalActual.HasValue
                ? $"{_nombreAnimalActual}{(string.IsNullOrWhiteSpace(_especieRazaAnimalActual) ? "" : $" ({_especieRazaAnimalActual})")}"
                : "Sin asignar";

            lblInfoFactura.Text =
                $"N° {numFactura}   |   Fecha: {_fechaFacturaActual:dd/MM/yyyy}   |   Cliente: {_nombreClienteActual}   |   Paciente: {paciente}";
        }

        private void RefrescarVistaFactura()
        {
            var mapaAnimales = ObtenerMapaDetalleAnimalesBD();

            // Una factura independiente por animal (última línea registrada)
            var filasVisuales = _lineasActuales.Take(1).Select(l =>
            {
                string desc = mapaAnimales.TryGetValue(l.IdAnimal, out string? info)
                    ? info
                    : $"Atención Veterinaria — Paciente #{l.IdAnimal}";

                decimal precioUnit = l.Cantidad > 0 ? Math.Round(l.TotalLinea / l.Cantidad, 2) : l.TotalLinea;

                return new FilaVisualFactura
                {
                    IdDetalle = l.IdDetalle,
                    Cantidad = l.Cantidad,
                    Descripcion = desc,
                    PrecioUnitario = precioUnit,
                    TotalLinea = l.TotalLinea
                };
            }).ToList();

            dgvLineasVenta.DataSource = null;
            dgvLineasVenta.DataSource = filasVisuales;

            ActualizarEncabezado();
            ActualizarTotalesFactura();
        }

        private Dictionary<int, string> ObtenerMapaDetalleAnimalesBD()
        {
            var mapa = new Dictionary<int, string>();

            using var con = new SqlConnection(CadenaConexion);
            con.Open();

            const string sql = @"
                SELECT a.IdAnimal,
                       a.nombre,
                       ISNULL(c.nombreCategoria, '') AS Especie,
                       ISNULL(a.raza, '') AS Raza,
                       ISNULL((SELECT TOP 1 d.nombreTratamineto
                               FROM dbo.Diagnosticos d
                               WHERE d.IdAnimal = a.IdAnimal
                               ORDER BY d.IdTratamiento DESC), 'Consulta / Servicio Veterinario') AS Servicio
                FROM dbo.Animales a
                LEFT JOIN dbo.Categoria c ON a.IdEspecie = c.IdEspecie;";

            using var cmd = new SqlCommand(sql, con);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                int id = Convert.ToInt32(reader["IdAnimal"]);
                string nombre = reader["nombre"]?.ToString() ?? $"Animal #{id}";
                string especie = reader["Especie"]?.ToString() ?? "";
                string servicio = reader["Servicio"]?.ToString() ?? "Servicio Veterinario";

                string etiquetaAnimal = string.IsNullOrWhiteSpace(especie) ? nombre : $"{nombre} ({especie})";
                mapa[id] = $"{etiquetaAnimal} — {servicio}";
            }

            return mapa;
        }

        private void CargarLineasPorVenta(int idVenta)
        {
            try
            {
                bool existeVenta = CargarEncabezadoVentaBD(idVenta);
                var todasLineas = _dao.ListarPorVenta(idVenta);

                // Mantiene solo la factura de un solo animal por venta
                _lineasActuales = todasLineas.Count > 0
                    ? new List<LineaVentaDTO> { todasLineas.Last() }
                    : new List<LineaVentaDTO>();

                _idVentaActual = existeVenta || _lineasActuales.Count > 0 ? idVenta : null;

                if (_lineasActuales.Count > 0)
                {
                    int animalFactura = _lineasActuales[0].IdAnimal;
                    _cmbAnimal.SelectedValue = animalFactura;

                    if (ObtenerDatosAnimalBD(animalFactura, out string nomAnim, out string raza, out string especie))
                    {
                        _idAnimalActual = animalFactura;
                        _nombreAnimalActual = nomAnim;
                        _especieRazaAnimalActual = string.IsNullOrWhiteSpace(raza) ? especie : $"{especie} - {raza}";
                    }

                    SincronizarClienteDesdeAnimal(animalFactura);
                }

                RefrescarVistaFactura();

                if (!existeVenta && _lineasActuales.Count == 0)
                {
                    MessageBox.Show($"No se encontró la venta #{idVenta} en dbo.Venta.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la factura desde la base de datos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool CargarEncabezadoVentaBD(int idVenta)
        {
            _codigoVeterinarioActual = "N/D";
            _metodoPagoActual = "Efectivo";
            _fechaFacturaActual = DateTime.Now;

            using var con = new SqlConnection(CadenaConexion);
            con.Open();

            const string sql = @"
                SELECT v.IdCodigoVeterinario,
                       v.IdCliente,
                       v.fecha,
                       ISNULL(v.metodoPago, 'Efectivo') AS metodoPago,
                       ISNULL(cp.nombre, 'Consumidor Final') AS NombreCliente,
                       ISNULL(cp.Identificacion, 'N/D') AS Identificacion
                FROM dbo.Venta v
                LEFT JOIN dbo.ClientePropietario cp ON v.IdCliente = cp.IdCliente
                WHERE v.IdVenta = @IdVenta;";

            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.Add("@IdVenta", SqlDbType.Int).Value = idVenta;

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return false;

            _codigoVeterinarioActual = reader["IdCodigoVeterinario"] == DBNull.Value
                ? "N/D"
                : reader["IdCodigoVeterinario"].ToString() ?? "N/D";

            _metodoPagoActual = reader["metodoPago"]?.ToString() ?? "Efectivo";

            if (reader["fecha"] != DBNull.Value)
                _fechaFacturaActual = Convert.ToDateTime(reader["fecha"]);

            if (reader["IdCliente"] != DBNull.Value)
            {
                _idClienteActual = Convert.ToInt32(reader["IdCliente"]);
                _nombreClienteActual = reader["NombreCliente"]?.ToString() ?? "Consumidor Final";
                _identificacionClienteActual = reader["Identificacion"]?.ToString() ?? "N/D";
            }

            return true;
        }

        private bool ObtenerDatosAnimalBD(int idAnimal, out string nombreAnimal, out string raza, out string especie)
        {
            nombreAnimal = string.Empty;
            raza = string.Empty;
            especie = string.Empty;

            using var con = new SqlConnection(CadenaConexion);
            con.Open();

            const string sql = @"
                SELECT a.IdAnimal,
                       a.nombre,
                       ISNULL(a.raza, '') AS raza,
                       ISNULL(c.nombreCategoria, '') AS nombreCategoria
                FROM dbo.Animales a
                LEFT JOIN dbo.Categoria c ON a.IdEspecie = c.IdEspecie
                WHERE a.IdAnimal = @IdAnimal;";

            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.Add("@IdAnimal", SqlDbType.Int).Value = idAnimal;

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return false;

            nombreAnimal = reader["nombre"]?.ToString() ?? $"Animal #{idAnimal}";
            raza = reader["raza"]?.ToString() ?? string.Empty;
            especie = reader["nombreCategoria"]?.ToString() ?? string.Empty;
            return true;
        }

        private decimal? ObtenerPrecioSugeridoAnimalBD(int idAnimal)
        {
            using var con = new SqlConnection(CadenaConexion);
            con.Open();

            const string sql = @"
                SELECT TOP 1 precioTratamiento
                FROM dbo.Diagnosticos
                WHERE IdAnimal = @IdAnimal
                ORDER BY IdTratamiento DESC;";

            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.Add("@IdAnimal", SqlDbType.Int).Value = idAnimal;

            object? val = cmd.ExecuteScalar();
            return (val == null || val == DBNull.Value) ? null : Convert.ToDecimal(val);
        }

        private List<LineaVentaDTO> ConsultarLineasPorAnimalBD(int idAnimal)
        {
            var lista = new List<LineaVentaDTO>();

            using var con = new SqlConnection(CadenaConexion);
            con.Open();

            const string sql = @"
                SELECT TOP 1 IdDetalle, IdVenta, IdAnimal, cantidad, totalLinea
                FROM dbo.LineaVenta
                WHERE IdAnimal = @IdAnimal
                ORDER BY IdDetalle DESC;";

            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.Add("@IdAnimal", SqlDbType.Int).Value = idAnimal;

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new LineaVentaDTO
                {
                    IdDetalle = Convert.ToInt32(reader["IdDetalle"]),
                    IdVenta = Convert.ToInt32(reader["IdVenta"]),
                    IdAnimal = Convert.ToInt32(reader["IdAnimal"]),
                    Cantidad = Convert.ToInt32(reader["cantidad"]),
                    TotalLinea = reader["totalLinea"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["totalLinea"])
                });
            }

            return lista;
        }

        public void ConsultarPorIdCliente(int idCliente)
        {
            try
            {
                var lista = new List<LineaVentaDTO>();
                string nombreCliente = $"Cliente #{idCliente}";
                string identificacion = "N/D";

                using var con = new SqlConnection(CadenaConexion);
                con.Open();

                const string clienteSql = @"
                    SELECT nombre, ISNULL(Identificacion, 'N/D') AS Identificacion
                    FROM dbo.ClientePropietario
                    WHERE IdCliente = @IdCliente;";
                using (var cCmd = new SqlCommand(clienteSql, con))
                {
                    cCmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value = idCliente;
                    using var cReader = cCmd.ExecuteReader();
                    if (cReader.Read())
                    {
                        nombreCliente = cReader["nombre"]?.ToString() ?? nombreCliente;
                        identificacion = cReader["Identificacion"]?.ToString() ?? "N/D";
                    }
                }

                const string lineasSql = @"
                    SELECT TOP 1 lv.IdDetalle, lv.IdVenta, lv.IdAnimal, lv.cantidad, lv.totalLinea
                    FROM dbo.LineaVenta lv
                    INNER JOIN dbo.Venta v ON lv.IdVenta = v.IdVenta
                    WHERE v.IdCliente = @IdCliente
                    ORDER BY lv.IdDetalle DESC;";

                using (var lCmd = new SqlCommand(lineasSql, con))
                {
                    lCmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value = idCliente;
                    using var reader = lCmd.ExecuteReader();
                    while (reader.Read())
                    {
                        lista.Add(new LineaVentaDTO
                        {
                            IdDetalle = Convert.ToInt32(reader["IdDetalle"]),
                            IdVenta = Convert.ToInt32(reader["IdVenta"]),
                            IdAnimal = Convert.ToInt32(reader["IdAnimal"]),
                            Cantidad = Convert.ToInt32(reader["cantidad"]),
                            TotalLinea = reader["totalLinea"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["totalLinea"])
                        });
                    }
                }

                _idClienteActual = idCliente;
                _nombreClienteActual = nombreCliente;
                _identificacionClienteActual = identificacion;
                _lineasActuales = lista;

                if (_lineasActuales.Count > 0)
                {
                    _idVentaActual = _lineasActuales.Last().IdVenta;
                    CargarEncabezadoVentaBD(_idVentaActual.Value);
                }

                RefrescarVistaFactura();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar por ID de cliente: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AsegurarVentaExistente(int idVenta, int? idCliente, decimal montoInicial)
        {
            using var con = new SqlConnection(CadenaConexion);
            con.Open();

            const string checkSql = "SELECT COUNT(1) FROM dbo.Venta WHERE IdVenta = @IdVenta;";
            using var checkCmd = new SqlCommand(checkSql, con);
            checkCmd.Parameters.Add("@IdVenta", SqlDbType.Int).Value = idVenta;
            int existe = Convert.ToInt32(checkCmd.ExecuteScalar());

            if (existe > 0)
            {
                if (idCliente.HasValue && idCliente.Value > 0)
                {
                    const string updClienteSql = "UPDATE dbo.Venta SET IdCliente = @IdCliente WHERE IdVenta = @IdVenta;";
                    using var updCmd = new SqlCommand(updClienteSql, con);
                    updCmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value = idCliente.Value;
                    updCmd.Parameters.Add("@IdVenta", SqlDbType.Int).Value = idVenta;
                    updCmd.ExecuteNonQuery();
                }
                return;
            }

            string? codigoVet = null;
            const string vetSql = "SELECT TOP 1 IdCodigoVeterinario FROM dbo.Veterinarios;";
            using (var vetCmd = new SqlCommand(vetSql, con))
            {
                object? vetObj = vetCmd.ExecuteScalar();
                if (vetObj != null && vetObj != DBNull.Value)
                    codigoVet = vetObj.ToString();
            }

            int? idClienteAInsertar = idCliente;
            if (!idClienteAInsertar.HasValue || idClienteAInsertar.Value <= 0)
            {
                const string cliSql = "SELECT TOP 1 IdCliente FROM dbo.ClientePropietario;";
                using var cliCmd = new SqlCommand(cliSql, con);
                object? cliObj = cliCmd.ExecuteScalar();
                if (cliObj != null && cliObj != DBNull.Value)
                    idClienteAInsertar = Convert.ToInt32(cliObj);
            }

            const string insertSql = @"
                SET IDENTITY_INSERT dbo.Venta ON;
                INSERT INTO dbo.Venta (IdVenta, IdCodigoVeterinario, IdCliente, fecha, metodoPago, subtotal, impuesto, descuento, total)
                VALUES (@IdVenta, @IdCodigoVeterinario, @IdCliente, GETDATE(), @MetodoPago, @Subtotal, 0, 0, @Total);
                SET IDENTITY_INSERT dbo.Venta OFF;";

            using var insCmd = new SqlCommand(insertSql, con);
            insCmd.Parameters.Add("@IdVenta", SqlDbType.Int).Value = idVenta;
            insCmd.Parameters.Add("@IdCodigoVeterinario", SqlDbType.VarChar, 20).Value = (object?)codigoVet ?? DBNull.Value;
            insCmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value = idClienteAInsertar.HasValue ? idClienteAInsertar.Value : DBNull.Value;
            insCmd.Parameters.Add("@MetodoPago", SqlDbType.VarChar, 30).Value = "Efectivo";
            insCmd.Parameters.Add("@Subtotal", SqlDbType.Decimal).Value = montoInicial;
            insCmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = montoInicial;
            insCmd.ExecuteNonQuery();
        }

        private void RecalcularTotalVenta(int idVenta)
        {
            using var con = new SqlConnection(CadenaConexion);
            con.Open();

            const string recalcSql = @"
                UPDATE dbo.Venta
                SET subtotal = ISNULL((SELECT SUM(totalLinea) FROM dbo.LineaVenta WHERE IdVenta = @IdVenta), 0),
                    impuesto = ROUND(ISNULL((SELECT SUM(totalLinea) FROM dbo.LineaVenta WHERE IdVenta = @IdVenta), 0) * 0.13, 2),
                    total = ROUND(ISNULL((SELECT SUM(totalLinea) FROM dbo.LineaVenta WHERE IdVenta = @IdVenta), 0) * 1.13, 2) - ISNULL(descuento, 0)
                WHERE IdVenta = @IdVenta;";

            using var cmd = new SqlCommand(recalcSql, con);
            cmd.Parameters.Add("@IdVenta", SqlDbType.Int).Value = idVenta;
            cmd.ExecuteNonQuery();
        }

        private void ActualizarTotalesFactura()
        {
            decimal subtotal = _lineasActuales.Take(1).Sum(x => x.TotalLinea);
            decimal impuesto = Math.Round(subtotal * 0.13m, 2);
            decimal total = subtotal + impuesto;

            lblSubtotalValor.Text = $"₡{subtotal:N2}";
            lblImpuestoValor.Text = $"₡{impuesto:N2}";
            lblTotalValor.Text = $"₡{total:N2}";
        }

        private void btnBuscarVenta_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtIdVenta.Text.Trim(), out int idVenta) && idVenta > 0)
            {
                CargarLineasPorVenta(idVenta);
                return;
            }

            if (_cmbAnimal.SelectedValue != null &&
                int.TryParse(_cmbAnimal.SelectedValue.ToString(), out int idAnimal) && idAnimal > 0)
            {
                try
                {
                    if (!ObtenerDatosAnimalBD(idAnimal, out string nombreAnimal, out string raza, out string especie))
                    {
                        MessageBox.Show($"No existe un animal con ID #{idAnimal}.", "Aviso",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    _idAnimalActual = idAnimal;
                    _nombreAnimalActual = nombreAnimal;
                    _especieRazaAnimalActual = string.IsNullOrWhiteSpace(raza) ? especie : $"{especie} - {raza}";

                    SincronizarClienteDesdeAnimal(idAnimal);

                    decimal? sugerido = ObtenerPrecioSugeridoAnimalBD(idAnimal);
                    if (sugerido.HasValue && string.IsNullOrWhiteSpace(txtPrecioUnitario.Text))
                        txtPrecioUnitario.Text = sugerido.Value.ToString("0.00", CultureInfo.CurrentCulture);

                    _lineasActuales = ConsultarLineasPorAnimalBD(idAnimal);
                    RefrescarVistaFactura();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al consultar animal: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }

            MessageBox.Show("Ingresa un ID de venta o selecciona un animal válido.", "Validación",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnAgregarLinea_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIdVenta.Text))
            {
                txtIdVenta.Text = ObtenerSiguienteIdVentaIncremental().ToString();
            }

            if (!int.TryParse(txtIdVenta.Text.Trim(), out int idVenta) || idVenta <= 0)
            {
                MessageBox.Show("Ingresa un ID de venta válido.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_cmbAnimal.SelectedValue == null ||
                !int.TryParse(_cmbAnimal.SelectedValue.ToString(), out int idAnimal) || idAnimal <= 0)
            {
                MessageBox.Show("Selecciona un animal válido de la lista.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtCantidad.Text.Trim(), out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a cero.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrecioUnitario.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal precioUnitario) || precioUnitario < 0)
            {
                MessageBox.Show("Ingresa un precio unitario válido.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!ObtenerDatosAnimalBD(idAnimal, out string nombreAnimal, out string raza, out string especie))
                {
                    MessageBox.Show($"El animal con ID #{idAnimal} no existe en dbo.Animales.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _idAnimalActual = idAnimal;
                _nombreAnimalActual = nombreAnimal;
                _especieRazaAnimalActual = string.IsNullOrWhiteSpace(raza) ? especie : $"{especie} - {raza}";

                SincronizarClienteDesdeAnimal(idAnimal);

                var linea = new LineaVentaDTO
                {
                    IdVenta = idVenta,
                    IdAnimal = idAnimal,
                    Cantidad = cantidad
                };
                linea.CalcularTotalLinea(precioUnitario);

                AsegurarVentaExistente(idVenta, _idClienteActual, linea.TotalLinea);
                _dao.RegistrarLineaVenta(linea);
                RecalcularTotalVenta(idVenta);

                CargarLineasPorVenta(idVenta);
                txtCantidad.Clear();
                txtPrecioUnitario.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar línea de venta: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            PrepararNuevaFacturaIncremental();
        }

        private void btnRegresar_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void btnExportar_Click(object? sender, EventArgs e)
        {
            if (_lineasActuales == null || _lineasActuales.Count == 0)
            {
                MessageBox.Show("No hay líneas para exportar en la factura.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var guardar = new SaveFileDialog
            {
                Filter = "Archivo PDF (*.pdf)|*.pdf",
                FileName = _idVentaActual.HasValue
                    ? $"Factura_{_idVentaActual.Value}_{DateTime.Now:yyyyMMdd}.pdf"
                    : $"Factura_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
            };

            if (guardar.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                QuestPDF.Settings.License = LicenseType.Community;

                var mapaAnimales = ObtenerMapaDetalleAnimalesBD();
                var filas = _lineasActuales.Take(1).Select(l =>
                {
                    string desc = mapaAnimales.TryGetValue(l.IdAnimal, out string? info)
                        ? info
                        : $"Atención Veterinaria — Paciente #{l.IdAnimal}";

                    decimal precioUnit = l.Cantidad > 0 ? Math.Round(l.TotalLinea / l.Cantidad, 2) : l.TotalLinea;

                    return new FilaVisualFactura
                    {
                        IdDetalle = l.IdDetalle,
                        Cantidad = l.Cantidad,
                        Descripcion = desc,
                        PrecioUnitario = precioUnit,
                        TotalLinea = l.TotalLinea
                    };
                }).ToList();

                decimal subtotal = filas.Sum(x => x.TotalLinea);
                decimal impuesto = Math.Round(subtotal * 0.13m, 2);
                decimal total = subtotal + impuesto;
                string numFactura = _idVentaActual.HasValue ? $"FAC-{_idVentaActual.Value:D4}" : "FAC-0000";

                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.Letter);
                        page.Margin(36);
                        page.DefaultTextStyle(x => x.FontSize(10));

                        page.Header().Column(col =>
                        {
                            col.Item().Text("FACTURA DE VENTA — CLÍNICA VETERINARIA").Bold().FontSize(15);
                            col.Item().Text($"Factura: {numFactura} | Fecha: {_fechaFacturaActual:dd/MM/yyyy}");
                            col.Item().Text($"Cliente: {_nombreClienteActual} ({_identificacionClienteActual})");
                            col.Item().Text($"Paciente: {_nombreAnimalActual} | Método de pago: {_metodoPagoActual} | Vet: {_codigoVeterinarioActual}");
                            col.Item().PaddingTop(6).LineHorizontal(1);
                        });

                        page.Content().PaddingTop(12).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(55);
                                columns.RelativeColumn(4);
                                columns.RelativeColumn(1.5f);
                                columns.RelativeColumn(1.5f);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Text("Cant.").Bold();
                                header.Cell().Text("Descripción").Bold();
                                header.Cell().AlignRight().Text("P. Unitario").Bold();
                                header.Cell().AlignRight().Text("Total").Bold();
                            });

                            foreach (var f in filas)
                            {
                                table.Cell().Text(f.Cantidad.ToString());
                                table.Cell().Text(f.Descripcion);
                                table.Cell().AlignRight().Text($"₡{f.PrecioUnitario:N2}");
                                table.Cell().AlignRight().Text($"₡{f.TotalLinea:N2}");
                            }
                        });

                        page.Footer().AlignRight().Column(col =>
                        {
                            col.Item().Text($"Subtotal: ₡{subtotal:N2}");
                            col.Item().Text($"Impuesto (13%): ₡{impuesto:N2}");
                            col.Item().Text($"Total: ₡{total:N2}").Bold().FontSize(12);
                        });
                    });
                }).GeneratePdf(guardar.FileName);

                MessageBox.Show("Factura PDF exportada correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al exportar PDF: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}