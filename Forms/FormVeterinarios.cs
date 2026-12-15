using System;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ProyectoVeterinaria.Conexiones;
using ProyectoVeterinaria.DAOs;
using ProyectoVeterinaria.DTOs;

namespace ProyectoVeterinaria.Forms
{
    public partial class FormVeterinarios : Form
    {
        private readonly VeterinarioDAO _dao = new VeterinarioDAO(ConexionBD.CadenaConexion);
        private int _idVeterinarioSeleccionado = -1;

        public FormVeterinarios()
        {
            InitializeComponent();
            this.Load += FormVeterinarios_Load;
        }

        private void FormVeterinarios_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            CargarVeterinarios();
        }

        private void ConfigurarGrid()
        {
            dgvVeterinarios.Columns.Clear();
            dgvVeterinarios.AutoGenerateColumns = false;

            dgvVeterinarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IdVeterinario",
                HeaderText = "ID",
                DataPropertyName = "IdVeterinario",
                Visible = false
            });
            dgvVeterinarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IdCodigoVeterinario",
                HeaderText = "Código",
                DataPropertyName = "IdCodigoVeterinario"
            });
            dgvVeterinarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                HeaderText = "Nombre",
                DataPropertyName = "Nombre"
            });
            dgvVeterinarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Especialidad",
                HeaderText = "Especialidad",
                DataPropertyName = "Especialidad"
            });
            dgvVeterinarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Horario",
                HeaderText = "Horario",
                DataPropertyName = "Horario"
            });
            dgvVeterinarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "AnhosExperiencia",
                HeaderText = "Años Exp.",
                DataPropertyName = "AnhosExperiencia"
            });
            dgvVeterinarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Salario",
                HeaderText = "Salario",
                DataPropertyName = "Salario"
            });
            dgvVeterinarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Telefono",
                HeaderText = "Teléfono",
                DataPropertyName = "Telefono"
            });
            dgvVeterinarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Correo",
                HeaderText = "Correo",
                DataPropertyName = "Correo"
            });

            dgvVeterinarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVeterinarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVeterinarios.MultiSelect = false;
            dgvVeterinarios.ReadOnly = true;
        }

        private void CargarVeterinarios()
        {
            try
            {
                List<VeterinarioDTO> lista = _dao.ObtenerTodos();
                dgvVeterinarios.DataSource = null;
                dgvVeterinarios.DataSource = lista;
                _idVeterinarioSeleccionado = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar veterinarios: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvVeterinarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvVeterinarios.Rows[e.RowIndex].DataBoundItem is VeterinarioDTO vet)
            {
                _idVeterinarioSeleccionado = vet.IdVeterinario;
                txtCodigo.Text = vet.IdCodigoVeterinario;
                txtNombre.Text = vet.Nombre;
                txtEspecialidad.Text = vet.Especialidad;
                txtHorario.Text = vet.Horario;
                txtAnhosExp.Text = vet.AnhosExperiencia.ToString();
                txtSalario.Text = vet.Salario.ToString("0.00");
                txtTelefono.Text = vet.Telefono;
                txtCorreo.Text = vet.Correo;
            }
        }

        private bool ValidarCampos(out int anhosExp, out decimal salario)
        {
            anhosExp = 0;
            salario = 0m;

            if (string.IsNullOrWhiteSpace(txtCodigo.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingresa al menos el código y el nombre del veterinario.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtAnhosExp.Text) &&
                (!int.TryParse(txtAnhosExp.Text.Trim(), out anhosExp) || anhosExp < 0))
            {
                MessageBox.Show("Los años de experiencia deben ser un número entero válido.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtSalario.Text) &&
                (!decimal.TryParse(txtSalario.Text.Trim(), out salario) || salario < 0))
            {
                MessageBox.Show("El salario debe ser un monto numérico válido.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private VeterinarioDTO ConstruirDto(int id, int anhosExp, decimal salario)
        {
            return new VeterinarioDTO
            {
                IdVeterinario = id,
                IdCodigoVeterinario = txtCodigo.Text.Trim(),
                Nombre = txtNombre.Text.Trim(),
                Especialidad = txtEspecialidad.Text.Trim(),
                Horario = txtHorario.Text.Trim(),
                AnhosExperiencia = anhosExp,
                Salario = salario,
                Telefono = txtTelefono.Text.Trim(),
                Correo = txtCorreo.Text.Trim()
            };
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos(out int anhosExp, out decimal salario))
                return;

            try
            {
                VeterinarioDTO dto = ConstruirDto(0, anhosExp, salario);
                _dao.Insertar(dto);

                MessageBox.Show("Veterinario registrado correctamente.", "Registro",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarVeterinarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar veterinario: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (_idVeterinarioSeleccionado <= 0)
            {
                MessageBox.Show("Selecciona un veterinario de la tabla para editar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidarCampos(out int anhosExp, out decimal salario))
                return;

            try
            {
                VeterinarioDTO dto = ConstruirDto(_idVeterinarioSeleccionado, anhosExp, salario);
                _dao.Actualizar(dto);

                MessageBox.Show("Veterinario actualizado correctamente.", "Edición",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarVeterinarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar veterinario: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idVeterinarioSeleccionado <= 0)
            {
                MessageBox.Show("Selecciona un veterinario de la tabla para eliminar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult resp = MessageBox.Show(
                "¿Está seguro de eliminar el veterinario seleccionado?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resp != DialogResult.Yes)
                return;

            try
            {
                _dao.Eliminar(_idVeterinarioSeleccionado);

                MessageBox.Show("Veterinario eliminado correctamente.", "Eliminación",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarVeterinarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar veterinario: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtEspecialidad.Clear();
            txtHorario.Clear();
            txtAnhosExp.Clear();
            txtSalario.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            _idVeterinarioSeleccionado = -1;
        }

        private void btnLimpiar_Click(object sender, EventArgs e) => LimpiarCampos();

        private void btnRegresar_Click(object sender, EventArgs e) => this.Close();
    }
}