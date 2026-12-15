using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ProyectoVeterinaria.Forms
{
    public partial class FormDiagnosticos : Form
    {
        private readonly DiagnosticoDAO _dao = new DiagnosticoDAO();
        private int _idTratamientoSeleccionado = -1;

        public FormDiagnosticos()
        {
            InitializeComponent();
            this.Load += FormDiagnosticos_Load;
        }

        private void FormDiagnosticos_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            CargarDiagnosticos();
        }

        private void ConfigurarGrid()
        {
            dgvDiagnosticos.Columns.Clear();
            dgvDiagnosticos.AutoGenerateColumns = false;

            dgvDiagnosticos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IdTratamiento",
                HeaderText = "ID",
                DataPropertyName = "IdTratamiento",
                Visible = false
            });
            dgvDiagnosticos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IdAnimal",
                HeaderText = "ID Animal",
                DataPropertyName = "IdAnimal"
            });
            dgvDiagnosticos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NombreTratamiento",
                HeaderText = "Tratamiento",
                DataPropertyName = "NombreTratamiento"
            });
            dgvDiagnosticos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NombreMedicamento",
                HeaderText = "Medicamento",
                DataPropertyName = "NombreMedicamento"
            });
            dgvDiagnosticos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TratamientoEspecial",
                HeaderText = "Trat. Especial",
                DataPropertyName = "TratamientoEspecial"
            });
            dgvDiagnosticos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ControlPeriodico",
                HeaderText = "Control",
                DataPropertyName = "ControlPeriodico"
            });
            dgvDiagnosticos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PrecioTratamiento",
                HeaderText = "Precio",
                DataPropertyName = "PrecioTratamiento"
            });
            dgvDiagnosticos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DuracionTratamiento",
                HeaderText = "Duración (días)",
                DataPropertyName = "DuracionTratamiento"
            });
            dgvDiagnosticos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DescripTratamiento",
                HeaderText = "Descripción",
                DataPropertyName = "DescripTratamiento"
            });
            dgvDiagnosticos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Observaciones",
                HeaderText = "Observaciones",
                DataPropertyName = "Observaciones"
            });

            dgvDiagnosticos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDiagnosticos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDiagnosticos.MultiSelect = false;
            dgvDiagnosticos.ReadOnly = true;
        }

        private void CargarDiagnosticos()
        {
            try
            {
                List<DiagnosticoDTO> lista = _dao.ListarDiagnosticos();
                dgvDiagnosticos.DataSource = null;
                dgvDiagnosticos.DataSource = lista;
                _idTratamientoSeleccionado = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar diagnósticos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDiagnosticos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvDiagnosticos.Rows[e.RowIndex].DataBoundItem is DiagnosticoDTO diag)
            {
                _idTratamientoSeleccionado = diag.IdTratamiento;
                txtIdAnimal.Text = diag.IdAnimal.ToString();
                txtTratamientoEspecial.Text = diag.TratamientoEspecial;
                txtNombreMedicamento.Text = diag.NombreMedicamento;
                txtControlPeriodico.Text = diag.ControlPeriodico;
                txtNombreTratamiento.Text = diag.NombreTratamiento;
                txtPrecioTratamiento.Text = diag.PrecioTratamiento.ToString("0.00");
                txtDuracionTratamiento.Text = diag.DuracionTratamiento.ToString();
                txtDescripTratamiento.Text = diag.DescripTratamiento;
                txtObservaciones.Text = diag.Observaciones;
            }
        }

        private bool ValidarCampos(out int idAnimal, out decimal precio, out int duracion)
        {
            idAnimal = 0;
            precio = 0m;
            duracion = 0;

            if (!int.TryParse(txtIdAnimal.Text.Trim(), out idAnimal) || idAnimal <= 0)
            {
                MessageBox.Show("Ingresa un ID de animal válido.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombreTratamiento.Text))
            {
                MessageBox.Show("Ingresa el nombre del tratamiento.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtPrecioTratamiento.Text) &&
                (!decimal.TryParse(txtPrecioTratamiento.Text.Trim(), out precio) || precio < 0))
            {
                MessageBox.Show("El precio del tratamiento debe ser un número válido.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtDuracionTratamiento.Text) &&
                (!int.TryParse(txtDuracionTratamiento.Text.Trim(), out duracion) || duracion < 0))
            {
                MessageBox.Show("La duración debe ser un número entero de días válido.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos(out int idAnimal, out decimal precio, out int duracion))
                return;

            try
            {
                var diag = new DiagnosticoDTO
                {
                    IdAnimal = idAnimal,
                    TratamientoEspecial = txtTratamientoEspecial.Text.Trim(),
                    NombreMedicamento = txtNombreMedicamento.Text.Trim(),
                    ControlPeriodico = txtControlPeriodico.Text.Trim(),
                    NombreTratamiento = txtNombreTratamiento.Text.Trim(),
                    PrecioTratamiento = precio,
                    DescripTratamiento = txtDescripTratamiento.Text.Trim(),
                    DuracionTratamiento = duracion,
                    Observaciones = txtObservaciones.Text.Trim()
                };

                _dao.RegistrarDiagnostico(diag);

                MessageBox.Show("Diagnóstico y tratamiento registrados correctamente.", "Registro",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarDiagnosticos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar diagnóstico: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            txtIdAnimal.Clear();
            txtTratamientoEspecial.Clear();
            txtNombreMedicamento.Clear();
            txtControlPeriodico.Clear();
            txtNombreTratamiento.Clear();
            txtPrecioTratamiento.Clear();
            txtDuracionTratamiento.Clear();
            txtDescripTratamiento.Clear();
            txtObservaciones.Clear();
            _idTratamientoSeleccionado = -1;
        }

        private void btnLimpiar_Click(object sender, EventArgs e) => LimpiarCampos();

        private void btnRegresar_Click(object sender, EventArgs e) => this.Close();

        private void FormDiagnosticos_Load_1(object sender, EventArgs e)
        {

        }
    }
}