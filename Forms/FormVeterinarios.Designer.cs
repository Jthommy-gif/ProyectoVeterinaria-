using static System.Net.Mime.MediaTypeNames;


namespace ProyectoVeterinaria.Forms
{
    partial class FormVeterinarios
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvVeterinarios;
        private TextBox txtCodigo;
        private TextBox txtNombre;
        private TextBox txtEspecialidad;
        private TextBox txtHorario;
        private TextBox txtAnhosExp;
        private TextBox txtSalario;
        private TextBox txtTelefono;
        private TextBox txtCorreo;
        private Button btnRegistrar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private Button btnRegresar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvVeterinarios = new DataGridView();
            txtCodigo = new TextBox();
            txtNombre = new TextBox();
            txtEspecialidad = new TextBox();
            txtHorario = new TextBox();
            txtAnhosExp = new TextBox();
            txtSalario = new TextBox();
            txtTelefono = new TextBox();
            txtCorreo = new TextBox();
            btnRegistrar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            btnRegresar = new Button();

            Label lblCodigo = CrearLabel("Código:", 20, 20);
            Label lblNombre = CrearLabel("Nombre:", 20, 52);
            Label lblEspecialidad = CrearLabel("Especialidad:", 20, 84);
            Label lblHorario = CrearLabel("Horario:", 20, 116);
            Label lblAnhosExp = CrearLabel("Años Exp.:", 320, 20);
            Label lblSalario = CrearLabel("Salario:", 320, 52);
            Label lblTelefono = CrearLabel("Teléfono:", 320, 84);
            Label lblCorreo = CrearLabel("Correo:", 320, 116);

            ConfigurarTextBox(txtCodigo, 120, 17, 170);
            ConfigurarTextBox(txtNombre, 120, 49, 170);
            ConfigurarTextBox(txtEspecialidad, 120, 81, 170);
            ConfigurarTextBox(txtHorario, 120, 113, 170);

            ConfigurarTextBox(txtAnhosExp, 410, 17, 170);
            ConfigurarTextBox(txtSalario, 410, 49, 170);
            ConfigurarTextBox(txtTelefono, 410, 81, 170);
            ConfigurarTextBox(txtCorreo, 410, 113, 170);

            ConfigurarBoton(btnRegistrar, "Registrar", 610, 17, btnRegistrar_Click);
            ConfigurarBoton(btnEditar, "Editar", 610, 52, btnEditar_Click);
            ConfigurarBoton(btnEliminar, "Eliminar", 610, 87, btnEliminar_Click);
            ConfigurarBoton(btnLimpiar, "Limpiar", 610, 122, btnLimpiar_Click);
            ConfigurarBoton(btnRegresar, "Regresar", 610, 157, btnRegresar_Click);

            dgvVeterinarios.Location = new Point(20, 195);
            dgvVeterinarios.Size = new Size(700, 230);
            dgvVeterinarios.TabIndex = 13;
            dgvVeterinarios.CellClick += dgvVeterinarios_CellClick;

            ClientSize = new Size(740, 445);
            Text = "Veterinarios";
            StartPosition = FormStartPosition.CenterScreen;

            Controls.AddRange(new Control[]
            {
                lblCodigo, txtCodigo,
                lblNombre, txtNombre,
                lblEspecialidad, txtEspecialidad,
                lblHorario, txtHorario,
                lblAnhosExp, txtAnhosExp,
                lblSalario, txtSalario,
                lblTelefono, txtTelefono,
                lblCorreo, txtCorreo,
                btnRegistrar, btnEditar, btnEliminar, btnLimpiar, btnRegresar,
                dgvVeterinarios
            });
        }

        private static Label CrearLabel(string texto, int x, int y)
        {
            return new Label
            {
                Text = texto,
                Location = new Point(x, y),
                AutoSize = true
            };
        }

        private static void ConfigurarTextBox(TextBox tb, int x, int y, int ancho)
        {
            tb.Location = new Point(x, y);
            tb.Size = new Size(ancho, 23);
        }

        private static void ConfigurarBoton(Button btn, string texto, int x, int y, EventHandler onClick)
        {
            btn.Text = texto;
            btn.Location = new Point(x, y);
            btn.Size = new Size(110, 28);
            btn.Click += onClick;
        }
    }
}