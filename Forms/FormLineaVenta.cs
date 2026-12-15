using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using ProyectoVeterinaria.DAOs;
using ProyectoVeterinaria.DTOs;

namespace ProyectoVeterinaria.Forms
{
    public partial class FormLineaVenta : Form
    {
        private readonly LineaVentaDAO _dao = new LineaVentaDAO();
        private List<LineaVentaDTO> _lineasActuales = new List<LineaVentaDTO>();
        private int? _idVentaActual;

        public FormLineaVenta()
        {
            InitializeComponent();
            this.Load += FormLineaVenta_Load;
        }

        private void FormLineaVenta_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            ActualizarTotalesFactura();
        }

        private void ConfigurarGrid()
        {
            dgvLineasVenta.Columns.Clear();
            dgvLineasVenta.AutoGenerateColumns = false;

            dgvLineasVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IdDetalle",
                HeaderText = "ID Detalle",
                DataPropertyName = "IdDetalle"
            });
            dgvLineasVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IdVenta",
                HeaderText = "ID Venta",
                DataPropertyName = "IdVenta"
            });
            dgvLineasVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IdAnimal",
                HeaderText = "ID Animal",
                DataPropertyName = "IdAnimal"
            });
            dgvLineasVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Cantidad",
                HeaderText = "Cantidad",
                DataPropertyName = "Cantidad"
            });
            dgvLineasVenta.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalLinea",
                HeaderText = "Total Línea",
                DataPropertyName = "TotalLinea",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });

            dgvLineasVenta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLineasVenta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLineasVenta.MultiSelect = false;
            dgvLineasVenta.ReadOnly = true;
        }

        private void CargarLineasPorVenta(int idVenta)
        {
            try
            {
                _lineasActuales = _dao.ListarPorVenta(idVenta);
                _idVentaActual = idVenta;

                dgvLineasVenta.DataSource = null;
                dgvLineasVenta.DataSource = _lineasActuales;

                lblInfoFactura.Text = $"Venta #: {idVenta}   |   Fecha: {DateTime.Now:dd/MM/yyyy}";
                ActualizarTotalesFactura();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar líneas de venta: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarTotalesFactura()
        {
            decimal subtotal = 0m;
            foreach (var item in _lineasActuales)
            {
                subtotal += item.TotalLinea;
            }

            decimal impuesto = Math.Round(subtotal * 0.13m, 2);
            decimal total = subtotal + impuesto;

            lblSubtotalValor.Text = $"₡{subtotal:N2}";
            lblImpuestoValor.Text = $"₡{impuesto:N2}";
            lblTotalValor.Text = $"₡{total:N2}";
        }

        private void btnBuscarVenta_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtIdVenta.Text.Trim(), out int idVenta) || idVenta <= 0)
            {
                MessageBox.Show("Ingresa un ID de venta válido para consultar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CargarLineasPorVenta(idVenta);
        }

        private void btnAgregarLinea_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtIdVenta.Text.Trim(), out int idVenta) || idVenta <= 0)
            {
                MessageBox.Show("Ingresa un ID de venta válido.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtIdAnimal.Text.Trim(), out int idAnimal) || idAnimal <= 0)
            {
                MessageBox.Show("Ingresa un ID de animal válido.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtCantidad.Text.Trim(), out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("La cantidad debe ser un número entero mayor a cero.", "Validación",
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
                var linea = new LineaVentaDTO
                {
                    IdVenta = idVenta,
                    IdAnimal = idAnimal,
                    Cantidad = cantidad
                };
                linea.CalcularTotalLinea(precioUnitario);

                _dao.RegistrarLineaVenta(linea);

                MessageBox.Show("Línea de venta registrada correctamente.", "Registro",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarLineasPorVenta(idVenta);
                LimpiarCamposParciales();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar línea de venta: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (_lineasActuales == null || _lineasActuales.Count == 0 || !_idVentaActual.HasValue)
            {
                MessageBox.Show("Primero busca o registra líneas de una venta para exportar la factura.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialogo = new SaveFileDialog
            {
                Title = "Exportar Factura",
                Filter = "Archivo de texto (*.txt)|*.txt|Archivo CSV (*.csv)|*.csv",
                FileName = $"Factura_Venta_{_idVentaActual.Value}_{DateTime.Now:yyyyMMdd}"
            };

            if (dialogo.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                decimal subtotal = 0m;
                foreach (var item in _lineasActuales)
                    subtotal += item.TotalLinea;

                decimal impuesto = Math.Round(subtotal * 0.13m, 2);
                decimal total = subtotal + impuesto;

                var sb = new StringBuilder();
                string extension = Path.GetExtension(dialogo.FileName).ToLowerInvariant();

                if (extension == ".csv")
                {
                    sb.AppendLine("IdDetalle,IdVenta,IdAnimal,Cantidad,TotalLinea");
                    foreach (var l in _lineasActuales)
                    {
                        sb.AppendLine($"{l.IdDetalle},{l.IdVenta},{l.IdAnimal},{l.Cantidad},{l.TotalLinea.ToString("F2", CultureInfo.InvariantCulture)}");
                    }
                    sb.AppendLine();
                    sb.AppendLine($"Subtotal,, , ,{subtotal.ToString("F2", CultureInfo.InvariantCulture)}");
                    sb.AppendLine($"Impuesto (13%),,, ,{impuesto.ToString("F2", CultureInfo.InvariantCulture)}");
                    sb.AppendLine($"Total,,, ,{total.ToString("F2", CultureInfo.InvariantCulture)}");
                }
                else
                {
                    sb.AppendLine("==========================================");
                    sb.AppendLine("      FACTURA - CLÍNICA VETERINARIA       ");
                    sb.AppendLine("==========================================");
                    sb.AppendLine($"Venta #: {_idVentaActual.Value}");
                    sb.AppendLine($"Fecha  : {DateTime.Now:dd/MM/yyyy HH:mm}");
                    sb.AppendLine("------------------------------------------");
                    sb.AppendLine("Detalle | Animal | Cant. | Total Línea");
                    foreach (var l in _lineasActuales)
                    {
                        sb.AppendLine($"{l.IdDetalle,-7} | {l.IdAnimal,-6} | {l.Cantidad,-5} | ₡{l.TotalLinea:N2}");
                    }
                    sb.AppendLine("------------------------------------------");
                    sb.AppendLine($"Subtotal      : ₡{subtotal:N2}");
                    sb.AppendLine($"Impuesto (13%): ₡{impuesto:N2}");
                    sb.AppendLine($"TOTAL A PAGAR : ₡{total:N2}");
                    sb.AppendLine("==========================================");
                }

                File.WriteAllText(dialogo.FileName, sb.ToString(), Encoding.UTF8);

                MessageBox.Show("Factura exportada correctamente.", "Exportación exitosa",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al exportar la factura: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCamposParciales()
        {
            txtIdAnimal.Clear();
            txtCantidad.Clear();
            txtPrecioUnitario.Clear();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtIdVenta.Clear();
            LimpiarCamposParciales();
            _lineasActuales = new List<LineaVentaDTO>();
            _idVentaActual = null;
            dgvLineasVenta.DataSource = null;
            lblInfoFactura.Text = "Venta #: ---   |   Fecha: --/--/----";
            ActualizarTotalesFactura();
        }

        private void btnRegresar_Click(object sender, EventArgs e) => this.Close();
    }
}