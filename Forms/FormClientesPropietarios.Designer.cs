using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ProyectoVeterinaria.Conexiones;
using ProyectoVeterinaria.Modelos;

namespace ProyectoVeterinaria.Forms
{
    public partial class FormClientesPropietarios : Form
    {
        private int filaSeleccionada = -1;

        public FormClientesPropietarios()
        {
            InitializeComponent();
            this.Load += FormClientesPropietarios_Load;
        }

        private void FormClientesPropietarios_Load(object sender, EventArgs e)
        {
            dgvClientes.Columns.Clear();
            dgvClientes.Columns.Add("IdCliente", "ID");
            dgvClientes.Columns.Add("Identificacion", "Identificación");
            dgvClientes.Columns.Add("Nombre", "Nombre");
            dgvClientes.Columns.Add("Telefono", "Teléfono");
            dgvClientes.Columns.Add("Correo", "Correo");
            dgvClientes.Columns.Add("Direccion", "Dirección");

            CargarClientes();
            dgvClientes.Columns["IdCliente"].Visible = false;
        }

        public void CargarClientes()
        {
            dgvClientes.Rows.Clear();

            try
            {
                using SqlConnection conexion = new SqlConnection(ConexionBD.CadenaConexion);
                conexion.Open();

                const string sql = @"
                    SELECT IdCliente, identificacion, nombre, telefono, correo, direccion
                    FROM ClientePropietario
                    ORDER BY IdCliente DESC;";

                using SqlCommand comando = new SqlCommand(sql, conexion);
                using SqlDataReader lector = comando.ExecuteReader();

                while (lector.Read())
                {
                    dgvClientes.Rows.Add(
                        lector["IdCliente"],
                        lector["identificacion"] == DBNull.Value ? string.Empty : lector["identificacion"],
                        lector["nombre"] == DBNull.Value ? string.Empty : lector["nombre"],
                        lector["telefono"] == DBNull.Value ? string.Empty : lector["telefono"],
                        lector["correo"] == DBNull.Value ? string.Empty : lector["correo"],
                        lector["direccion"] == DBNull.Value ? string.Empty : lector["direccion"]
                    );
                }

                dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al cargar los clientes: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado al cargar clientes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvClientes.Rows.Count && !dgvClientes.Rows[e.RowIndex].IsNewRow)
            {
                filaSeleccionada = e.RowIndex;
                DataGridViewRow fila = dgvClientes.Rows[e.RowIndex];

                txtIdentificacion.Text = fila.Cells[1].Value?.ToString() ?? string.Empty;
                txtNombre.Text = fila.Cells[2].Value?.ToString() ?? string.Empty;
                txtTelefono.Text = fila.Cells[3].Value?.ToString() ?? string.Empty;
                txtCorreo.Text = fila.Cells[4].Value?.ToString() ?? string.Empty;
                txtDireccion.Text = fila.Cells[5].Value?.ToString() ?? string.Empty;
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtIdentificacion.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingresa al menos la identificación y el nombre del cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            try
            {
                using SqlConnection conexion = new SqlConnection(ConexionBD.CadenaConexion);
                conexion.Open();

                const string sql = @"
                    INSERT INTO ClientePropietario (identificacion, nombre, telefono, correo, direccion)
                    VALUES (@Identificacion, @Nombre, @Telefono, @Correo, @Direccion);";

                using SqlCommand comando = new SqlCommand(sql, conexion);
                comando.Parameters.AddWithValue("@Identificacion", txtIdentificacion.Text.Trim());
                comando.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                comando.Parameters.AddWithValue("@Telefono", txtTelefono.Text.Trim());
                comando.Parameters.AddWithValue("@Correo", txtCorreo.Text.Trim());
                comando.Parameters.AddWithValue("@Direccion", txtDireccion.Text.Trim());

                comando.ExecuteNonQuery();

                MessageBox.Show("Cliente propietario registrado correctamente", "Registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarClientes();
            }
            catch (DatoInvalidoException ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("Ya existe un cliente registrado con esa identificación.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Error al registrar el cliente: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (filaSeleccionada < 0 || filaSeleccionada >= dgvClientes.Rows.Count)
            {
                MessageBox.Show("Selecciona un cliente de la tabla para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidarCampos())
                return;

            try
            {
                using SqlConnection conexion = new SqlConnection(ConexionBD.CadenaConexion);
                conexion.Open();

                const string sql = @"
                    UPDATE ClientePropietario
                    SET identificacion = @Identificacion,
                        nombre = @Nombre,
                        telefono = @Telefono,
                        correo = @Correo,
                        direccion = @Direccion
                    WHERE IdCliente = @IdCliente;";

                using SqlCommand comando = new SqlCommand(sql, conexion);
                comando.Parameters.AddWithValue("@IdCliente", dgvClientes.Rows[filaSeleccionada].Cells[0].Value);
                comando.Parameters.AddWithValue("@Identificacion", txtIdentificacion.Text.Trim());
                comando.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                comando.Parameters.AddWithValue("@Telefono", txtTelefono.Text.Trim());
                comando.Parameters.AddWithValue("@Correo", txtCorreo.Text.Trim());
                comando.Parameters.AddWithValue("@Direccion", txtDireccion.Text.Trim());

                comando.ExecuteNonQuery();

                MessageBox.Show("Cliente propietario actualizado correctamente", "Edición", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarClientes();
            }
            catch (DatoInvalidoException ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("Ya existe otro cliente con esa identificación.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Error al actualizar el cliente: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (filaSeleccionada < 0 || filaSeleccionada >= dgvClientes.Rows.Count)
            {
                MessageBox.Show("Selecciona un cliente de la tabla para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de eliminar el cliente seleccionado?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
            {
                MessageBox.Show("Eliminación cancelada", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using SqlConnection conexion = new SqlConnection(ConexionBD.CadenaConexion);
                conexion.Open();

                const string sql = "DELETE FROM ClientePropietario WHERE IdCliente = @IdCliente;";
                using SqlCommand comando = new SqlCommand(sql, conexion);
                comando.Parameters.AddWithValue("@IdCliente", dgvClientes.Rows[filaSeleccionada].Cells[0].Value);

                comando.ExecuteNonQuery();

                MessageBox.Show("Cliente propietario eliminado correctamente", "Eliminación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarClientes();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    MessageBox.Show("No se puede eliminar este cliente porque tiene animales o ventas asociadas.", "Registro en uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Error al eliminar el cliente: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtIdentificacion.Clear();
            txtNombre.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();
            filaSeleccionada = -1;
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}