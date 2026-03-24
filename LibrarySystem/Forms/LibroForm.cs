using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LibrarySystem.Forms
{
    public class LibroForm : Form
    {
        private DataGridView dgvLibros = null!;
        private TextBox txtTitulo = null!;
        private TextBox txtAutor = null!;
        private DateTimePicker dtpFechaPublicacion = null!;

        public LibroForm()
        {
            InitializeComponent();
            CargarLibros();
        }

        private void InitializeComponent()
        {
            this.BackColor = Color.White;

            Label lblHeading = new Label { Text = "Gestión de Libros", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.FromArgb(41, 128, 185), AutoSize = true, Location = new Point(20, 20) };
            this.Controls.Add(lblHeading);

            int yPoints = 70;
            Label lblTitulo = new Label { Text = "Título:", Location = new Point(20, yPoints), AutoSize = true };
            txtTitulo = new TextBox { Location = new Point(100, yPoints), Width = 300 };

            Label lblAutor = new Label { Text = "Autor:", Location = new Point(420, yPoints), AutoSize = true };
            txtAutor = new TextBox { Location = new Point(480, yPoints), Width = 200 };

            Label lblFecha = new Label { Text = "Fecha Pub.:", Location = new Point(20, yPoints + 40), AutoSize = true };
            dtpFechaPublicacion = new DateTimePicker { Location = new Point(100, yPoints + 40), Width = 200, Format = DateTimePickerFormat.Short };

            Button btnGuardar = new Button { Text = "Guardar Libro", Location = new Point(320, yPoints + 35), Width = 150, Height = 30, BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;

            this.Controls.Add(lblTitulo); this.Controls.Add(txtTitulo);
            this.Controls.Add(lblAutor); this.Controls.Add(txtAutor);
            this.Controls.Add(lblFecha); this.Controls.Add(dtpFechaPublicacion);
            this.Controls.Add(btnGuardar);

            dgvLibros = new DataGridView
            {
                Location = new Point(20, 160),
                Width = 700,
                Height = 350,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None
            };
            this.Controls.Add(dgvLibros);
        }

        private void CargarLibros()
        {
            try
            {
                string query = "SELECT Id, Titulo as Título, Autor, FechaPublicacion as FechaPublicación, FechaRegistro FROM Libros";
                dgvLibros.DataSource = DataAccess.ExecuteQuery(query);
            }
            catch (Exception ex) { MessageBox.Show("Error cargando libros: " + ex.Message); }
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitulo.Text) || string.IsNullOrWhiteSpace(txtAutor.Text))
            {
                MessageBox.Show("Título y Autor son obligatorios");
                return;
            }

            try
            {
                string query = "INSERT INTO Libros (Titulo, Autor, FechaPublicacion) VALUES (@Titulo, @Autor, @FechaPublicacion)";
                SqlParameter[] parameters = {
                    new SqlParameter("@Titulo", txtTitulo.Text),
                    new SqlParameter("@Autor", txtAutor.Text),
                    new SqlParameter("@FechaPublicacion", dtpFechaPublicacion.Value.Date)
                };

                DataAccess.ExecuteNonQuery(query, parameters);
                MessageBox.Show("Libro guardado exitosamente.");
                txtTitulo.Clear(); txtAutor.Clear();
                CargarLibros();
            }
            catch (Exception ex) { MessageBox.Show("Error guardando libro: " + ex.Message); }
        }
    }
}
