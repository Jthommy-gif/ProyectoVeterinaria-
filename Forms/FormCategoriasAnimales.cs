using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ProyectoVeterinaria.Conexiones;
using ProyectoVeterinaria.DAOs;
using ProyectoVeterinaria.DTOs;
using ProyectoVeterinaria.Modelos;

namespace ProyectoVeterinaria.Forms
{
    public partial class FormCategoriasAnimales : Form
    {
        private readonly CategoriaDAO _categoriaDao = new CategoriaDAO();
        private readonly AnimalDAO _animalDao = new AnimalDAO();
        private readonly ClientePropietarioDAO _clienteDao = new ClientePropietarioDAO(ConexionBD.CadenaConexion);

        private int filaAnimalSeleccionada = -1;

        public FormCategoriasAnimales()
        {
            InitializeComponent();
            this.Load += FormCategoriasAnimales_Load;
        }

        private void FormCategoriasAnimales_Load(object sender, EventArgs e)
        {
            dgvCategorias.Columns.Clear();
            dgvCategorias.Columns.Add("IdEspecie", "ID");
            dgvCategorias.Columns.Add("NombreCategoria", "Categoría");
            dgvCategorias.Columns["IdEspecie"].Width = 55;
            dgvCategorias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategorias.MultiSelect = false;
            dgvCategorias.ReadOnly = true;

            dgvAnimales.Columns.Clear();
            dgvAnimales.Columns.Add("IdAnimal", "ID");
            dgvAnimales.Columns.Add("Nombre", "Nombre");
            dgvAnimales.Columns.Add("Especie", "Especie");
            dgvAnimales.Columns.Add("Dueno", "Dueño");
            dgvAnimales.Columns.Add("Sexo", "Sexo");
            dgvAnimales.Columns.Add("Raza", "Raza");
            dgvAnimales.Columns.Add("Color", "Color");
            dgvAnimales.Columns.Add("Edad", "Edad");
            dgvAnimales.Columns.Add("Peso", "Peso");
            dgvAnimales.Columns.Add("FechaNacimiento", "Nacimiento");
            dgvAnimales.Columns.Add("EstadoSalud", "Sano");
            dgvAnimales.Columns.Add("IdEspecie", "IdEspecie");
            dgvAnimales.Columns.Add("IdCliente", "IdCliente");

            dgvAnimales.Columns["Sexo"].Visible = false;
            dgvAnimales.Columns["Color"].Visible = false;
            dgvAnimales.Columns["FechaNacimiento"].Visible = false;
            dgvAnimales.Columns["IdEspecie"].Visible = false;
            dgvAnimales.Columns["IdCliente"].Visible = false;

            dgvAnimales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAnimales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAnimales.MultiSelect = false;
            dgvAnimales.ReadOnly = true;

            if (cmbSexo.Items.Count > 0 && cmbSexo.SelectedIndex < 0)
                cmbSexo.SelectedIndex = 0;

            CargarCategorias();
            CargarClientes();
            CargarAnimales();
        }

        public void CargarCategorias()
        {
            dgvCategorias.Rows.Clear();

            try
            {
                var categorias = _categoriaDao.ListarTodas();
                foreach (var c in categorias)
                {
                    dgvCategorias.Rows.Add(c.IdEspecie, c.NombreCategoria);
                }

                cmbEspecie.Items.Clear();
                cmbEspecie.Items.Add(new ComboItem<int> { Value = 0, Text = "-- Sin categoría --" });
                foreach (var c in categorias)
                {
                    cmbEspecie.Items.Add(new ComboItem<int> { Value = c.IdEspecie, Text = c.NombreCategoria });
                }
                if (cmbEspecie.Items.Count > 0)
                    cmbEspecie.SelectedIndex = 0;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al cargar categorías: " + ex.Message, "Error SQL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado al cargar categorías: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void CargarClientes()
        {
            try
            {
                var clientes = _clienteDao.ObtenerTodos();
                cmbCliente.Items.Clear();
                cmbCliente.Items.Add(new ComboItem<int> { Value = 0, Text = "-- Sin dueño --" });
                foreach (var cl in clientes)
                {
                    cmbCliente.Items.Add(new ComboItem<int> { Value = cl.IdCliente, Text = cl.Nombre });
                }
                if (cmbCliente.Items.Count > 0)
                    cmbCliente.SelectedIndex = 0;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message, "Error SQL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado al cargar clientes: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void CargarAnimales()
        {
            dgvAnimales.Rows.Clear();

            try
            {
                var animales = _animalDao.ListarTodos();
                foreach (var a in animales)
                {
                    string especieTexto = string.IsNullOrWhiteSpace(a.NombreCategoria)
                        ? (a.IdEspecie > 0 ? $"ID {a.IdEspecie}" : "Sin categoría")
                        : a.NombreCategoria;

                    string duenoTexto = string.IsNullOrWhiteSpace(a.NombreCliente)
                        ? (a.IdCliente > 0 ? $"ID {a.IdCliente}" : "Sin dueño")
                        : a.NombreCliente;

                    dgvAnimales.Rows.Add(
                        a.IdAnimal,
                        a.Nombre,
                        especieTexto,
                        duenoTexto,
                        a.Sexo,
                        a.Raza,
                        a.Color,
                        a.Edad,
                        a.Peso,
                        a.FechaNacimiento == DateTime.MinValue ? string.Empty : a.FechaNacimiento.ToString("yyyy-MM-dd"),
                        a.EstadoSalud,
                        a.IdEspecie,
                        a.IdCliente
                    );
                }

                filaAnimalSeleccionada = -1;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al cargar animales: " + ex.Message, "Error SQL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado al cargar animales: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegistrarCategoria_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreCategoria.Text))
            {
                MessageBox.Show("Ingresa el nombre de la categoría.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var dto = new CategoriaDTO { NombreCategoria = txtNombreCategoria.Text.Trim() };
                int id = _categoriaDao.Insertar(dto);
                MessageBox.Show($"Categoría registrada correctamente (ID #{id}).", "Registro",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNombreCategoria.Clear();
                CargarCategorias();
            }
            catch (DatoInvalidoException ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("Ya existe una categoría con ese nombre.", "Registro duplicado",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Error al registrar categoría: " + ex.Message, "Error SQL",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAnimales_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvAnimales.Rows.Count && !dgvAnimales.Rows[e.RowIndex].IsNewRow)
            {
                filaAnimalSeleccionada = e.RowIndex;
                DataGridViewRow fila = dgvAnimales.Rows[e.RowIndex];

                txtNombreAnimal.Text = fila.Cells[1].Value?.ToString() ?? string.Empty;
                cmbSexo.SelectedItem = string.IsNullOrWhiteSpace(fila.Cells[4].Value?.ToString())
                    ? "Macho"
                    : fila.Cells[4].Value?.ToString();
                txtRaza.Text = fila.Cells[5].Value?.ToString() ?? string.Empty;
                txtColor.Text = fila.Cells[6].Value?.ToString() ?? string.Empty;
                txtEdad.Text = fila.Cells[7].Value?.ToString() ?? "0";
                txtPeso.Text = fila.Cells[8].Value?.ToString() ?? "0";
                chkEstadoSalud.Checked = fila.Cells[10].Value != null && Convert.ToBoolean(fila.Cells[10].Value);

                if (DateTime.TryParse(fila.Cells[9].Value?.ToString(), out DateTime fechaNac) &&
                    fechaNac >= dtpFechaNacimiento.MinDate)
                {
                    dtpFechaNacimiento.Value = fechaNac;
                }

                int idEsp = fila.Cells[11].Value != null ? Convert.ToInt32(fila.Cells[11].Value) : 0;
                SeleccionarComboPorValor(cmbEspecie, idEsp);

                int idCli = fila.Cells[12].Value != null ? Convert.ToInt32(fila.Cells[12].Value) : 0;
                SeleccionarComboPorValor(cmbCliente, idCli);
            }
        }

        private static void SeleccionarComboPorValor(ComboBox combo, int valor)
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (combo.Items[i] is ComboItem<int> item && item.Value == valor)
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
            if (combo.Items.Count > 0)
                combo.SelectedIndex = 0;
        }

        private bool ValidarCampos(out int edad, out float peso)
        {
            edad = 0;
            peso = 0f;

            if (string.IsNullOrWhiteSpace(txtNombreAnimal.Text))
            {
                MessageBox.Show("Ingresa el nombre del animal.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtEdad.Text) &&
                (!int.TryParse(txtEdad.Text.Trim(), out edad) || edad < 0))
            {
                MessageBox.Show("La edad debe ser un número entero válido (>= 0).", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtPeso.Text) &&
                (!float.TryParse(txtPeso.Text.Trim(), out peso) || peso < 0f))
            {
                MessageBox.Show("El peso debe ser un valor numérico válido (>= 0).", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnRegistrarAnimal_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos(out int edad, out float peso))
                return;

            try
            {
                int idEspecie = cmbEspecie.SelectedItem is ComboItem<int> espItem ? espItem.Value : 0;
                int idCliente = cmbCliente.SelectedItem is ComboItem<int> cliItem ? cliItem.Value : 0;

                var dto = new AnimalDTO
                {
                    Nombre = txtNombreAnimal.Text.Trim(),
                    IdEspecie = idEspecie,
                    IdCliente = idCliente,
                    Sexo = cmbSexo.SelectedItem?.ToString() ?? "Macho",
                    Raza = txtRaza.Text.Trim(),
                    Color = txtColor.Text.Trim(),
                    Edad = edad,
                    Peso = peso,
                    FechaNacimiento = dtpFechaNacimiento.Value.Date,
                    EstadoSalud = chkEstadoSalud.Checked
                };

                int nuevoId = _animalDao.Insertar(dto);
                MessageBox.Show($"Animal registrado correctamente (ID #{nuevoId}).", "Registro",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarAnimales();
            }
            catch (DatoInvalidoException ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    MessageBox.Show("La categoría o el cliente seleccionado no es válido en la base de datos.", "Registro en uso / Referencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Error al registrar animal: " + ex.Message, "Error SQL",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizarEstadoSalud_Click(object sender, EventArgs e)
        {
            if (filaAnimalSeleccionada < 0 || filaAnimalSeleccionada >= dgvAnimales.Rows.Count)
            {
                MessageBox.Show("Selecciona un animal de la tabla para actualizar su estado de salud.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int idAnimal = Convert.ToInt32(dgvAnimales.Rows[filaAnimalSeleccionada].Cells[0].Value);
                AnimalDTO? animal = _animalDao.ObtenerPorId(idAnimal);

                if (animal == null)
                {
                    MessageBox.Show("No se encontró el animal seleccionado.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                animal.EstadoSalud = chkEstadoSalud.Checked;
                bool ok = _animalDao.Actualizar(animal);

                if (!ok)
                {
                    MessageBox.Show("No se pudo actualizar el estado de salud.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Estado de salud actualizado correctamente.", "Edición",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarAnimales();
            }
            catch (DatoInvalidoException ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al actualizar estado de salud: " + ex.Message, "Error SQL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtNombreCategoria.Clear();
            txtNombreAnimal.Clear();
            txtRaza.Clear();
            txtColor.Clear();
            txtEdad.Clear();
            txtPeso.Clear();
            chkEstadoSalud.Checked = true;
            dtpFechaNacimiento.Value = DateTime.Today;
            if (cmbEspecie.Items.Count > 0) cmbEspecie.SelectedIndex = 0;
            if (cmbCliente.Items.Count > 0) cmbCliente.SelectedIndex = 0;
            if (cmbSexo.Items.Count > 0) cmbSexo.SelectedIndex = 0;
            filaAnimalSeleccionada = -1;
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