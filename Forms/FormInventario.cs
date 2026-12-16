using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ProyectoVeterinaria.Conexiones;
using ProyectoVeterinaria.DAOs;
using ProyectoVeterinaria.DTOs;
using ProyectoVeterinaria.Modelos;

namespace ProyectoVeterinaria.Forms
{
    public partial class FormInventario : Form
    {
        private readonly InventarioDAO _inventarioDao = new InventarioDAO();
        private int filaSeleccionada = -1;

        public FormInventario()
        {
            InitializeComponent();
            this.Load += FormInventario_Load;
        }

        private void FormInventario_Load(object sender, EventArgs e)
        {
            dgvInventario.Columns.Clear();
            dgvInventario.Columns.Add("IdInventario", "ID Inv.");
            dgvInventario.Columns.Add("IdMedicamento", "ID Med.");
            dgvInventario.Columns.Add("NombreMedicamento", "Medicamento");
            dgvInventario.Columns.Add("LaboratorioFabricante", "Laboratorio");
            dgvInventario.Columns.Add("CantidadDisponible", "Disponible");
            dgvInventario.Columns.Add("Dosis", "Dosis");
            dgvInventario.Columns.Add("FechaVencimiento", "Vencimiento");

            CargarInventario();
            dgvInventario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventario.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventario.MultiSelect = false;
            dgvInventario.ReadOnly = true;
        }

        public void CargarInventario()
        {
            dgvInventario.Rows.Clear();

            try
            {
                var lista = _inventarioDao.ListarInventario();
                foreach (var item in lista)
                {
                    dgvInventario.Rows.Add(
                        item.IdInventario,
                        item.IdMedicamento,
                        item.NombreMedicamento,
                        item.LaboratorioFabricante,
                        item.CantidadDisponible,
                        item.Dosis,
                        item.FechaVencimiento == DateTime.MinValue
                            ? string.Empty
                            : item.FechaVencimiento.ToString("yyyy-MM-dd")
                    );
                }

                filaSeleccionada = -1;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al cargar el inventario: " + ex.Message, "Error SQL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado al cargar el inventario: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvInventario_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvInventario.Rows.Count && !dgvInventario.Rows[e.RowIndex].IsNewRow)
            {
                filaSeleccionada = e.RowIndex;
                DataGridViewRow fila = dgvInventario.Rows[e.RowIndex];

                txtIdMedicamento.Text = fila.Cells[1].Value?.ToString() ?? "0";
                txtNombreMedicamento.Text = fila.Cells[2].Value?.ToString() ?? string.Empty;
                txtLaboratorio.Text = fila.Cells[3].Value?.ToString() ?? string.Empty;
                txtCantidad.Text = fila.Cells[4].Value?.ToString() ?? string.Empty;
                txtDosis.Text = fila.Cells[5].Value?.ToString() ?? string.Empty;

                if (DateTime.TryParse(fila.Cells[6].Value?.ToString(), out DateTime fechaVence) &&
                    fechaVence >= dtpFechaVencimiento.MinDate)
                {
                    dtpFechaVencimiento.Value = fechaVence;
                }
            }
        }

        private bool ValidarCampos(out int idMed, out int cantidad, out int dosis)
        {
            idMed = 0;
            cantidad = 0;
            dosis = 0;

            if (!int.TryParse(txtIdMedicamento.Text.Trim(), out idMed) || idMed < 0)
            {
                MessageBox.Show("El ID de medicamento debe ser un número entero mayor o igual a 0.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombreMedicamento.Text))
            {
                MessageBox.Show("Ingresa el nombre del medicamento.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtCantidad.Text.Trim(), out cantidad) || cantidad < 0)
            {
                MessageBox.Show("La cantidad disponible debe ser un número entero mayor o igual a 0.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtDosis.Text) &&
                (!int.TryParse(txtDosis.Text.Trim(), out dosis) || dosis < 0))
            {
                MessageBox.Show("La dosis debe ser un número entero mayor o igual a 0.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos(out int idMed, out int cantidad, out int dosis))
                return;

            try
            {
                var dto = new InventarioDTO
                {
                    IdMedicamento = idMed,
                    NombreMedicamento = txtNombreMedicamento.Text.Trim(),
                    LaboratorioFabricante = string.IsNullOrWhiteSpace(txtLaboratorio.Text)
                        ? "General"
                        : txtLaboratorio.Text.Trim(),
                    CantidadDisponible = cantidad,
                    Dosis = dosis,
                    FechaVencimiento = dtpFechaVencimiento.Value.Date
                };

                int nuevoId = _inventarioDao.RegistrarInventario(dto);
                MessageBox.Show($"Inventario registrado correctamente (ID #{nuevoId}).", "Registro",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarInventario();
            }
            catch (DatoInvalidoException ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("Ya existe un registro duplicado en el inventario.", "Registro duplicado",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Error al registrar el inventario: " + ex.Message, "Error SQL",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizarCantidad_Click(object sender, EventArgs e)
        {
            if (filaSeleccionada < 0 || filaSeleccionada >= dgvInventario.Rows.Count)
            {
                MessageBox.Show("Selecciona un registro de inventario de la tabla para actualizar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!int.TryParse(txtCantidad.Text.Trim(), out int nuevaCantidad) || nuevaCantidad < 0)
            {
                MessageBox.Show("Ingresa una cantidad disponible válida (>= 0).", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int idInventario = Convert.ToInt32(dgvInventario.Rows[filaSeleccionada].Cells[0].Value);
                bool ok = _inventarioDao.ActualizarCantidadDisp(idInventario, nuevaCantidad);

                if (!ok)
                {
                    MessageBox.Show("No se pudo actualizar la cantidad del inventario.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Cantidad disponible actualizada correctamente.", "Edición",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarInventario();
            }
            catch (DatoInvalidoException ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al actualizar cantidad: " + ex.Message, "Error SQL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegistrarSalida_Click(object sender, EventArgs e)
        {
            if (filaSeleccionada < 0 || filaSeleccionada >= dgvInventario.Rows.Count)
            {
                MessageBox.Show("Selecciona un registro de inventario de la tabla para descontar stock.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!int.TryParse(txtCantidadSalida.Text.Trim(), out int salida) || salida <= 0)
            {
                MessageBox.Show("Ingresa una cantidad a descontar mayor a 0.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int idInventario = Convert.ToInt32(dgvInventario.Rows[filaSeleccionada].Cells[0].Value);
                bool ok = _inventarioDao.RegistrarSalidaInventario(idInventario, salida);

                if (!ok)
                {
                    MessageBox.Show("No hay suficiente stock disponible o no se encontró el registro.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Salida de inventario registrada correctamente.", "Salida de Stock",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarInventario();
            }
            catch (DatoInvalidoException ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al registrar salida: " + ex.Message, "Error SQL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtIdMedicamento.Text = "0";
            txtNombreMedicamento.Clear();
            txtLaboratorio.Clear();
            txtCantidad.Clear();
            txtDosis.Clear();
            txtCantidadSalida.Clear();
            dtpFechaVencimiento.Value = DateTime.Today;
            filaSeleccionada = -1;
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}