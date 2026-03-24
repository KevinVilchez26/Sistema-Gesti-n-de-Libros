using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LibrarySystem.Forms
{
    public class PrestamoForm : Form
    {
        private DataGridView dgvPrestamos = null!;
        private ComboBox cbUsuarios = null!;
        private ComboBox cbLibros = null!;
        private DateTimePicker dtpFechaPrestamo = null!;
        private DateTimePicker dtpFechaDevolucion = null!;

        public PrestamoForm()
        {
            InitializeComponent();
            CargarListas();
            CargarPrestamos();
        }

        private void InitializeComponent()
        {
            this.BackColor = Color.White;

            Label lblHeading = new Label { Text = "Gestión de Préstamos", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.FromArgb(41, 128, 185), AutoSize = true, Location = new Point(20, 20) };
            this.Controls.Add(lblHeading);

            int yPoints = 70;
            Label lblUsuario = new Label { Text = "Usuario:", Location = new Point(20, yPoints), AutoSize = true };
            cbUsuarios = new ComboBox { Location = new Point(90, yPoints), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblLibro = new Label { Text = "Libro:", Location = new Point(310, yPoints), AutoSize = true };
            cbLibros = new ComboBox { Location = new Point(360, yPoints), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblFechaPrestamo = new Label { Text = "F. Préstamo:", Location = new Point(20, yPoints + 40), AutoSize = true };
            dtpFechaPrestamo = new DateTimePicker { Location = new Point(100, yPoints + 40), Width = 110, Format = DateTimePickerFormat.Short, Enabled = false };

            Label lblFechaDevolucion = new Label { Text = "F. Devolución (Modificable):", Location = new Point(220, yPoints + 40), AutoSize = true };
            dtpFechaDevolucion = new DateTimePicker { Location = new Point(380, yPoints + 40), Width = 110, Format = DateTimePickerFormat.Short };
            dtpFechaDevolucion.Value = DateTime.Now.AddDays(7); 

            Button btnGuardar = new Button { Text = "Registrar Préstamo", Location = new Point(510, yPoints + 35), Width = 150, Height = 30, BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;

            this.Controls.Add(lblUsuario); this.Controls.Add(cbUsuarios);
            this.Controls.Add(lblLibro); this.Controls.Add(cbLibros);
            this.Controls.Add(lblFechaPrestamo); this.Controls.Add(dtpFechaPrestamo);
            this.Controls.Add(lblFechaDevolucion); this.Controls.Add(dtpFechaDevolucion);
            this.Controls.Add(btnGuardar);

            dgvPrestamos = new DataGridView
            {
                Location = new Point(20, 160),
                Width = 720,
                Height = 350,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None
            };
            this.Controls.Add(dgvPrestamos);
        }

        private void CargarListas()
        {
            try
            {
                DataTable dtUsuarios = DataAccess.ExecuteQuery("SELECT Id, Nombre FROM Usuarios");
                cbUsuarios.DataSource = dtUsuarios;
                cbUsuarios.DisplayMember = "Nombre";
                cbUsuarios.ValueMember = "Id";

                DataTable dtLibros = DataAccess.ExecuteQuery("SELECT Id, Titulo FROM Libros");
                cbLibros.DataSource = dtLibros;
                cbLibros.DisplayMember = "Titulo";
                cbLibros.ValueMember = "Id";
            }
            catch (Exception ex) { MessageBox.Show("Error cargando listas: " + ex.Message); }
        }

        private void CargarPrestamos()
        {
            try
            {
                string query = @"SELECT p.Id, u.Nombre as Usuario, l.Titulo as Libro, 
                                 p.FechaPrestamo, p.FechaDevolucion 
                                 FROM Prestamos p
                                 INNER JOIN Usuarios u ON p.UsuarioId = u.Id
                                 INNER JOIN Libros l ON p.LibroId = l.Id";
                dgvPrestamos.DataSource = DataAccess.ExecuteQuery(query);
            }
            catch (Exception ex) { MessageBox.Show("Error cargando préstamos: " + ex.Message); }
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (cbUsuarios.SelectedValue == null || cbLibros.SelectedValue == null)
            {
                MessageBox.Show("Debes seleccionar un usuario y un libro.");
                return;
            }

            try
            {
                string query = "INSERT INTO Prestamos (UsuarioId, LibroId, FechaPrestamo, FechaDevolucion) VALUES (@UsuarioId, @LibroId, @FechaPrestamo, @FechaDevolucion)";
                SqlParameter[] parameters = {
                    new SqlParameter("@UsuarioId", cbUsuarios.SelectedValue),
                    new SqlParameter("@LibroId", cbLibros.SelectedValue),
                    new SqlParameter("@FechaPrestamo", dtpFechaPrestamo.Value.Date),
                    new SqlParameter("@FechaDevolucion", dtpFechaDevolucion.Value.Date)
                };

                DataAccess.ExecuteNonQuery(query, parameters);
                MessageBox.Show("Préstamo registrado exitosamente.");
                CargarPrestamos();
            }
            catch (Exception ex) { MessageBox.Show("Error registrando préstamo: " + ex.Message); }
        }
    }
}
