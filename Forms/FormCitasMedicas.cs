using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ProyectoVeterinaria.Conexiones;
using ProyectoVeterinaria.DAOs;
using ProyectoVeterinaria.DTOs;
using ProyectoVeterinaria.Modelos;

namespace ProyectoVeterinaria.Forms
{
    public partial class FormCitasMedicas : Form
    {
        private readonly CitasMedicasDAO _citasDao = new CitasMedicasDAO();
        private readonly AnimalDAO _animalDao = new AnimalDAO();
        private readonly DiagnosticoDAO _diagnosticoDao = new DiagnosticoDAO();

        private int filaSeleccionada = -1;

        public FormCitasMedicas()
        {
            InitializeComponent();
            this.Load += FormCitasMedicas_Load;
        }

        private void FormCitasMedicas_Load(object sender, EventArgs e)
        {
            dgvCitas.Columns.Clear();
            dgvCitas.Columns.Add("IdCita", "ID");
            dgvCitas.Columns.Add("IdCodigoVeterinario", "Cód. Vet.");
            dgvCitas.Columns.Add("NombreVeterinario", "Veterinario");
            dgvCitas.Columns.Add("NombreAnimal", "Animal");
            dgvCitas.Columns.Add("NombreCliente", "Dueño");
            dgvCitas.Columns.Add("Fecha", "Fecha");
            dgvCitas.Columns.Add("Hora", "Hora");
            dgvCitas.Columns.Add("MotivoConsulta", "Motivo");
            dgvCitas.Columns.Add("EstadoCita", "Activa");
            dgvCitas.Columns.Add("IdAnimal", "IdAnimal");
            dgvCitas.Columns.Add("IdTratamiento", "IdTratamiento");

            dgvCitas.Columns["IdAnimal"].Visible = false;
            dgvCitas.Columns["IdTratamiento"].Visible = false;

            dgvCitas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCitas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCitas.MultiSelect = false;
            dgvCitas.ReadOnly = true;

            CargarCatalogos();
            CargarCitas();
        }

        public void CargarCatalogos()
        {
            try
            {
                var vets = _citasDao.ObtenerVeterinarios();
                cmbVeterinario.Items.Clear();
                cmbFiltroVeterinario.Items.Clear();
                cmbFiltroVeterinario.Items.Add(new ComboItem<string> { Value = string.Empty, Text = "-- Todos los veterinarios --" });

                foreach (var v in vets)
                {
                    string texto = $"{v.IdCodigoVeterinario} - {v.Nombre}";
                    cmbVeterinario.Items.Add(new ComboItem<string> { Value = v.IdCodigoVeterinario, Text = texto });
                    cmbFiltroVeterinario.Items.Add(new ComboItem<string> { Value = v.IdCodigoVeterinario, Text = texto });
                }

                if (cmbVeterinario.Items.Count > 0)
                    cmbVeterinario.SelectedIndex = 0;
                if (cmbFiltroVeterinario.Items.Count > 0)
                    cmbFiltroVeterinario.SelectedIndex = 0;

                var animales = _animalDao.ListarTodos();
                cmbAnimal.Items.Clear();
                cmbAnimal.Items.Add(new ComboItem<int?> { Value = null, Text = "-- Sin animal --" });
                foreach (var a in animales)
                {
                    cmbAnimal.Items.Add(new ComboItem<int?>
                    {
                        Value = a.IdAnimal,
                        Text = $"#{a.IdAnimal} - {a.Nombre} ({a.NombreCategoria ?? "Sin esp."})"
                    });
                }
                if (cmbAnimal.Items.Count > 0)
                    cmbAnimal.SelectedIndex = 0;

                var diagnosticos = _diagnosticoDao.ListarDiagnosticos();
                cmbTratamiento.Items.Clear();
                cmbTratamiento.Items.Add(new ComboItem<int?> { Value = null, Text = "-- Ninguno --" });
                foreach (var d in diagnosticos)
                {
                    cmbTratamiento.Items.Add(new ComboItem<int?>
                    {
                        Value = d.IdTratamiento,
                        Text = $"#{d.IdTratamiento} - {d.NombreTratamiento} (Anim #{d.IdAnimal})"
                    });
                }
                if (cmbTratamiento.Items.Count > 0)
                    cmbTratamiento.SelectedIndex = 0;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al cargar catálogos de citas: " + ex.Message, "Error SQL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado al cargar catálogos de citas: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void CargarCitas()
        {
            dgvCitas.Rows.Clear();

            try
            {
                string? codVet = cmbFiltroVeterinario.SelectedItem is ComboItem<string> vetItem
                    ? vetItem.Value
                    : null;
                bool soloActivas = chkSoloActivas.Checked;

                var lista = _citasDao.ListarCitas(soloActivas, codVet);
                foreach (var c in lista)
                {
                    dgvCitas.Rows.Add(
                        c.IdCita,
                        c.IdCodigoVeterinario,
                        c.NombreVeterinario,
                        c.NombreAnimal,
                        c.NombreCliente,
                        c.Fecha.ToString("yyyy-MM-dd"),
                        c.Hora.ToString(@"hh\:mm"),
                        c.MotivoConsulta,
                        c.EstadoCita,
                        c.IdAnimal,
                        c.IdTratamiento
                    );
                }

                filaSeleccionada = -1;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al consultar citas: " + ex.Message, "Error SQL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado al consultar citas: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarCitas();
        }

        private void dgvCitas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvCitas.Rows.Count && !dgvCitas.Rows[e.RowIndex].IsNewRow)
            {
                filaSeleccionada = e.RowIndex;
                DataGridViewRow fila = dgvCitas.Rows[e.RowIndex];

                string codVet = fila.Cells[1].Value?.ToString() ?? string.Empty;
                SeleccionarComboVeterinario(codVet);

                int? idAnimal = fila.Cells[9].Value == null || fila.Cells[9].Value == DBNull.Value
                    ? null
                    : Convert.ToInt32(fila.Cells[9].Value);
                SeleccionarComboNullable(cmbAnimal, idAnimal);

                int? idTrat = fila.Cells[10].Value == null || fila.Cells[10].Value == DBNull.Value
                    ? null
                    : Convert.ToInt32(fila.Cells[10].Value);
                SeleccionarComboNullable(cmbTratamiento, idTrat);

                if (DateTime.TryParse(fila.Cells[5].Value?.ToString(), out DateTime fecha) &&
                    fecha >= dtpFecha.MinDate)
                {
                    dtpFecha.Value = fecha;
                }

                if (TimeSpan.TryParse(fila.Cells[6].Value?.ToString(), out TimeSpan hora))
                {
                    dtpHora.Value = DateTime.Today.Add(hora);
                }

                txtMotivo.Text = fila.Cells[7].Value?.ToString() ?? string.Empty;
                chkEstadoActiva.Checked = fila.Cells[8].Value != null && Convert.ToBoolean(fila.Cells[8].Value);
            }
        }

        private static void SeleccionarComboVeterinario(string codigo)
        {
            for (int i = 0; i < cmbVeterinarioStaticHelper(codigo); i++) { }
        }

        private static int cmbVeterinarioStaticHelper(string _) => 0;

        private void SeleccionarComboNullable(ComboBox combo, int? valor)
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (combo.Items[i] is ComboItem<int?> item && item.Value == valor)
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
            if (combo.Items.Count > 0)
                combo.SelectedIndex = 0;
        }

        private bool ValidarCampos()
        {
            if (cmbVeterinario.SelectedItem is not ComboItem<string> vetItem || string.IsNullOrWhiteSpace(vetItem.Value))
            {
                MessageBox.Show("Selecciona un veterinario para la cita.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtMotivo.Text))
            {
                MessageBox.Show("Ingresa el motivo de la consulta.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnProgramar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            try
            {
                var vetItem = (ComboItem<string>)cmbVeterinario.SelectedItem!;
                int? idAnimal = cmbAnimal.SelectedItem is ComboItem<int?> aniItem ? aniItem.Value : null;
                int? idTrat = cmbTratamiento.SelectedItem is ComboItem<int?> tratItem ? tratItem.Value : null;

                var nuevaCita = new CitaMedicaDTO
                {
                    IdCodigoVeterinario = vetItem.Value,
                    IdAnimal = idAnimal,
                    IdTratamiento = idTrat,
                    Fecha = dtpFecha.Value.Date,
                    Hora = dtpHora.Value.TimeOfDay,
                    MotivoConsulta = txtMotivo.Text.Trim(),
                    EstadoCita = chkEstadoActiva.Checked
                };

                _citasDao.ProgramarCita(nuevaCita);
                MessageBox.Show("Cita médica programada correctamente.", "Registro",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarCitas();
            }
            catch (DatoInvalidoException ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    MessageBox.Show("El veterinario, animal o tratamiento seleccionado no es válido.", "Registro en uso / Referencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Error al programar cita: " + ex.Message, "Error SQL",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizarCita_Click(object sender, EventArgs e)
        {
            if (filaSeleccionada < 0 || filaSeleccionada >= dgvCitas.Rows.Count)
            {
                MessageBox.Show("Selecciona una cita de la tabla para actualizar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidarCampos())
                return;

            try
            {
                int idCita = Convert.ToInt32(dgvCitas.Rows[filaSeleccionada].Cells[0].Value);
                bool okEstado = _citasDao.ActualizarEstadoCita(idCita, chkEstadoActiva.Checked);
                bool okMotivo = _citasDao.ActualizarMotivoCita(idCita, txtMotivo.Text.Trim());

                int? idTratamiento = cmbTratamiento.SelectedItem is ComboItem<int?> tratItem ? tratItem.Value : null;
                using SqlConnection conexion = new SqlConnection(ConexionBD.CadenaConexion);
                conexion.Open();
                const string sql = "UPDATE CitasMedicas SET IdTratamiento = @IdTratamiento WHERE IdCita = @IdCita;";
                using SqlCommand comando = new SqlCommand(sql, conexion);
                comando.Parameters.AddWithValue("@IdTratamiento", (object?)idTratamiento ?? DBNull.Value);
                comando.Parameters.AddWithValue("@IdCita", idCita);
                comando.ExecuteNonQuery();

                if (okEstado && okMotivo)
                {
                    MessageBox.Show("Cita actualizada correctamente.", "Edición",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    CargarCitas();
                }
                else
                {
                    MessageBox.Show("No se pudo actualizar la cita seleccionada.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (DatoInvalidoException ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al actualizar cita: " + ex.Message, "Error SQL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtMotivo.Clear();
            chkEstadoActiva.Checked = true;
            dtpFecha.Value = DateTime.Today;
            dtpHora.Value = DateTime.Now;
            if (cmbVeterinario.Items.Count > 0) cmbVeterinario.SelectedIndex = 0;
            if (cmbAnimal.Items.Count > 0) cmbAnimal.SelectedIndex = 0;
            if (cmbTratamiento.Items.Count > 0) cmbTratamiento.SelectedIndex = 0;
            filaSeleccionada = -1;
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private sealed class ComboItem<T>
        {
            public T Value { get; set; } = default!;
            public string Text { get; set; } = string.Empty;
            public override string ToString() => Text;
        }
    }
}