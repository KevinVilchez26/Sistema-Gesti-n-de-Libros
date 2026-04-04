using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LibrarySystem.Forms
{
    public class LibroForm : Form
    {
        private DataGridView dgvLibros = null!;
        private TextBox txtTitulo = null!;
        private TextBox txtAutor = null!;
        private DateTimePicker dtpFechaPublicacion = null!;
        private Button btnGuardar = null!;
        private Button btnActualizar = null!;
        private Button btnEliminar = null!;
        private int selectedId = 0;

        public LibroForm()
        {
            InitializeComponent();
            CargarLibros();
        }

        private void InitializeComponent()
        {
            this.BackColor = Color.White;
            this.Size = new Size(820, 600);
            this.StartPosition = FormStartPosition.CenterParent;

            // Load background image
            string imgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Images\library_background.png");
            if (File.Exists(imgPath))
            {
                this.BackgroundImage = Image.FromFile(imgPath);
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }

            Panel overlayPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(220, 255, 255, 255) };
            this.Controls.Add(overlayPanel);

            Label lblHeading = new Label { Text = "Gestión de Libros", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Color.FromArgb(41, 128, 185), AutoSize = true, Location = new Point(20, 20), BackColor = Color.Transparent };
            overlayPanel.Controls.Add(lblHeading);

            int yPoints = 80;
            Label lblTitulo = new Label { Text = "Título:", Location = new Point(20, yPoints), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.Transparent };
            txtTitulo = new TextBox { Location = new Point(100, yPoints), Width = 300, Font = new Font("Segoe UI", 10) };

            Label lblAutor = new Label { Text = "Autor:", Location = new Point(420, yPoints), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.Transparent };
            txtAutor = new TextBox { Location = new Point(480, yPoints), Width = 200, Font = new Font("Segoe UI", 10) };

            Label lblFecha = new Label { Text = "Fecha Pub.:", Location = new Point(20, yPoints + 40), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.Transparent };
            dtpFechaPublicacion = new DateTimePicker { Location = new Point(100, yPoints + 40), Width = 200, Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 10) };

            btnGuardar = new Button { Text = "Guardar", Location = new Point(320, yPoints + 40), Width = 110, Height = 32, BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;

            btnActualizar = new Button { Text = "Actualizar", Location = new Point(440, yPoints + 40), Width = 110, Height = 32, BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand, Enabled = false };
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.Click += BtnActualizar_Click;

            btnEliminar = new Button { Text = "Eliminar", Location = new Point(560, yPoints + 40), Width = 110, Height = 32, BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand, Enabled = false };
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Click += BtnEliminar_Click;

            overlayPanel.Controls.Add(lblTitulo); overlayPanel.Controls.Add(txtTitulo);
            overlayPanel.Controls.Add(lblAutor); overlayPanel.Controls.Add(txtAutor);
            overlayPanel.Controls.Add(lblFecha); overlayPanel.Controls.Add(dtpFechaPublicacion);
            overlayPanel.Controls.Add(btnGuardar);
            overlayPanel.Controls.Add(btnActualizar);
            overlayPanel.Controls.Add(btnEliminar);

            dgvLibros = new DataGridView
            {
                Location = new Point(20, 180),
                Width = 740,
                Height = 350,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 10)
            };
            dgvLibros.EnableHeadersVisualStyles = false;
            dgvLibros.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
            dgvLibros.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLibros.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvLibros.CellClick += DgvLibros_CellClick;
            
            overlayPanel.Controls.Add(dgvLibros);
        }

        private void DgvLibros_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLibros.Rows[e.RowIndex];
                selectedId = Convert.ToInt32(row.Cells["Id"].Value);
                txtTitulo.Text = row.Cells["Título"].Value.ToString();
                txtAutor.Text = row.Cells["Autor"].Value.ToString();
                
                if (row.Cells["FechaPublicación"].Value != DBNull.Value && DateTime.TryParse(row.Cells["FechaPublicación"].Value.ToString(), out DateTime fecha))
                {
                    dtpFechaPublicacion.Value = fecha;
                }

                btnGuardar.Enabled = false;
                btnActualizar.Enabled = true;
                btnEliminar.Enabled = true;
            }
        }

        private void LimpiarCampos()
        {
            selectedId = 0;
            txtTitulo.Clear();
            txtAutor.Clear();
            dtpFechaPublicacion.Value = DateTime.Now;
            btnGuardar.Enabled = true;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
            dgvLibros.ClearSelection();
        }

        private void CargarLibros()
        {
            try
            {
                string query = "SELECT Id, Titulo as Título, Autor, FechaPublicacion as FechaPublicación, FechaRegistro FROM Libros";
                dgvLibros.DataSource = DataAccess.ExecuteQuery(query);
                LimpiarCampos();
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
                CargarLibros();
            }
            catch (Exception ex) { MessageBox.Show("Error guardando libro: " + ex.Message); }
        }

        private void BtnActualizar_Click(object? sender, EventArgs e)
        {
            if (selectedId == 0) return;

            if (string.IsNullOrWhiteSpace(txtTitulo.Text) || string.IsNullOrWhiteSpace(txtAutor.Text))
            {
                MessageBox.Show("Título y Autor son obligatorios");
                return;
            }

            try
            {
                string query = "UPDATE Libros SET Titulo = @Titulo, Autor = @Autor, FechaPublicacion = @FechaPublicacion WHERE Id = @Id";
                SqlParameter[] parameters = {
                    new SqlParameter("@Id", selectedId),
                    new SqlParameter("@Titulo", txtTitulo.Text),
                    new SqlParameter("@Autor", txtAutor.Text),
                    new SqlParameter("@FechaPublicacion", dtpFechaPublicacion.Value.Date)
                };

                DataAccess.ExecuteNonQuery(query, parameters);
                MessageBox.Show("Libro actualizado exitosamente.");
                CargarLibros();
            }
            catch (Exception ex) { MessageBox.Show("Error actualizando libro: " + ex.Message); }
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (selectedId == 0) return;

            DialogResult result = MessageBox.Show("¿Está seguro que desea eliminar este libro?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                try
                {
                    string query = "DELETE FROM Libros WHERE Id = @Id";
                    SqlParameter[] parameters = { new SqlParameter("@Id", selectedId) };

                    DataAccess.ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Libro eliminado exitosamente.");
                    CargarLibros();
                }
                catch (Exception ex) { MessageBox.Show("Error eliminando libro (podría tener préstamos activos).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }
    }
}
