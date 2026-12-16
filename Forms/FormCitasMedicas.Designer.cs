using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoVeterinaria.Forms
{
    partial class FormCitasMedicas
    {
        private System.ComponentModel.IContainer components = null;

        private ComboBox cmbVeterinario;
        private ComboBox cmbAnimal;
        private ComboBox cmbTratamiento;
        private DateTimePicker dtpFecha;
        private DateTimePicker dtpHora;
        private TextBox txtMotivo;
        private CheckBox chkEstadoActiva;
        private Button btnProgramar;
        private Button btnActualizarCita;
        private Button btnLimpiar;
        private Button btnRegresar;

        private ComboBox cmbFiltroVeterinario;
        private CheckBox chkSoloActivas;
        private Button btnFiltrar;
        private DataGridView dgvCitas;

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
            cmbVeterinario = new ComboBox();
            cmbAnimal = new ComboBox();
            cmbTratamiento = new ComboBox();
            dtpFecha = new DateTimePicker();
            dtpHora = new DateTimePicker();
            txtMotivo = new TextBox();
            chkEstadoActiva = new CheckBox();
            btnProgramar = new Button();
            btnActualizarCita = new Button();
            btnLimpiar = new Button();
            btnRegresar = new Button();

            cmbFiltroVeterinario = new ComboBox();
            chkSoloActivas = new CheckBox();
            btnFiltrar = new Button();
            dgvCitas = new DataGridView();

            Label lblVeterinario = CrearLabel("Veterinario:", 20, 20);
            Label lblAnimal = CrearLabel("Animal:", 20, 52);
            Label lblTratamiento = CrearLabel("Tratamiento:", 20, 84);
            Label lblMotivo = CrearLabel("Motivo:", 20, 116);

            Label lblFecha = CrearLabel("Fecha:", 340, 20);
            Label lblHora = CrearLabel("Hora:", 340, 52);

            cmbVeterinario.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVeterinario.Location = new Point(105, 17);
            cmbVeterinario.Size = new Size(215, 23);

            cmbAnimal.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAnimal.Location = new Point(105, 49);
            cmbAnimal.Size = new Size(215, 23);

            cmbTratamiento.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTratamiento.Location = new Point(105, 81);
            cmbTratamiento.Size = new Size(215, 23);

            ConfigurarTextBox(txtMotivo, 105, 113, 215);

            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(400, 17);
            dtpFecha.Size = new Size(165, 23);

            dtpHora.Format = DateTimePickerFormat.Time;
            dtpHora.ShowUpDown = true;
            dtpHora.Location = new Point(400, 49);
            dtpHora.Size = new Size(165, 23);

            chkEstadoActiva.Text = "Cita Activa";
            chkEstadoActiva.Checked = true;
            chkEstadoActiva.Location = new Point(400, 83);
            chkEstadoActiva.AutoSize = true;

            ConfigurarBoton(btnProgramar, "Programar", 590, 17, btnProgramar_Click);
            ConfigurarBoton(btnActualizarCita, "Act. Cita", 590, 52, btnActualizarCita_Click);
            ConfigurarBoton(btnLimpiar, "Limpiar", 590, 87, btnLimpiar_Click);
            ConfigurarBoton(btnRegresar, "Regresar", 590, 122, btnRegresar_Click);

            Label lblFiltroVet = CrearLabel("Filtrar Vet.:", 20, 162);
            cmbFiltroVeterinario.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltroVeterinario.Location = new Point(105, 159);
            cmbFiltroVeterinario.Size = new Size(215, 23);

            chkSoloActivas.Text = "Solo activas";
            chkSoloActivas.Location = new Point(340, 161);
            chkSoloActivas.AutoSize = true;

            ConfigurarBoton(btnFiltrar, "Consultar", 455, 157, btnFiltrar_Click);

            dgvCitas.Location = new Point(20, 195);
            dgvCitas.Size = new Size(700, 230);
            dgvCitas.CellClick += dgvCitas_CellClick;

            ClientSize = new Size(740, 445);
            Text = "Citas Médicas";
            StartPosition = FormStartPosition.CenterScreen;

            Controls.AddRange(new Control[]
            {
                lblVeterinario, cmbVeterinario,
                lblAnimal, cmbAnimal,
                lblTratamiento, cmbTratamiento,
                lblMotivo, txtMotivo,
                lblFecha, dtpFecha,
                lblHora, dtpHora,
                chkEstadoActiva,
                btnProgramar, btnActualizarCita, btnLimpiar, btnRegresar,
                lblFiltroVet, cmbFiltroVeterinario, chkSoloActivas, btnFiltrar,
                dgvCitas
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