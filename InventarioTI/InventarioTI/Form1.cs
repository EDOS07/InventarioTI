using InventarioTI.Datos;
using InventarioTI.Modelos;
using System;
using System.Windows.Forms;

namespace InventarioTI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 1. Probar la conexión
            if (!ConexionBD.ProbarConexion(out string error))
            {
                MessageBox.Show($"Error al conectar con PostgreSQL: {error}", "Error de Conexión",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Inicializar opciones de ComboBoxes
            InicializarCombos();

            // 3. Resetear formulario
            LimpiarFormulario();

            // 4. Cargar lista de la base de datos en la tabla
            CargarTablaEquipos();
        }

        private void InicializarCombos()
        {
            cmbEstado.Items.Clear();
            cmbEstado.Items.AddRange(new string[] { "En Resguardo", "Asignada", "Mantenimiento", "Baja" });

            cmbTipoEquipo.Items.Clear();
            cmbTipoEquipo.Items.AddRange(new string[] { "Laptop", "Desktop", "Servidor", "All-in-One", "Workstation" });

            cmbRamTipo.Items.Clear();
            cmbRamTipo.Items.AddRange(new string[] { "DDR3", "DDR4", "DDR5" });

            cmbArquitectura.Items.Clear();
            cmbArquitectura.Items.AddRange(new string[] { "64 bits", "32 bits" });

            numRam.Minimum = 1;
            numRam.Maximum = 512;
            numRam.Value = 8;
        }

        private void CargarTablaEquipos()
        {
            try
            {
                dgvEquipos.DataSource = EquipoDatos.ObtenerTodos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el inventario: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigoBarras.Text))
            {
                MessageBox.Show("El Código de Barras es obligatorio.", "Atención",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigoBarras.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSerie.Text))
            {
                MessageBox.Show("El Número de Serie es obligatorio.", "Atención",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSerie.Focus();
                return;
            }

            var equipo = new Equipo
            {
                CodigoBarras = txtCodigoBarras.Text.Trim(),
                Estado = cmbEstado.SelectedItem?.ToString() ?? "En Resguardo",
                NombreUsuario = string.IsNullOrWhiteSpace(txtUsuario.Text) ? "N/A" : txtUsuario.Text.Trim(),
                Area = string.IsNullOrWhiteSpace(txtArea.Text) ? "Sistemas" : txtArea.Text.Trim(),

                TipoEquipo = cmbTipoEquipo.SelectedItem?.ToString() ?? "Laptop",
                Marca = txtMarca.Text.Trim(),
                Modelo = txtModelo.Text.Trim(),
                NumeroSerie = txtSerie.Text.Trim(),
                TieneEliminador = chkEliminador.Checked,
                Procesador = txtProcesador.Text.Trim(),
                SistemaOperativo = txtSO.Text.Trim(),
                RamCantidadGb = (int)numRam.Value,
                RamTipo = cmbRamTipo.SelectedItem?.ToString() ?? "DDR4",
                Arquitectura = cmbArquitectura.Text.Contains("32") ? 32 : 64,
                Comentarios = "Registro ingresado desde WinForms"
            };

            try
            {
                if (EquipoDatos.GuardarEquipo(equipo))
                {
                    MessageBox.Show("¡Equipo registrado con éxito en PostgreSQL!", "Éxito",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                    CargarTablaEquipos();
                    LimpiarFormulario();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar en PostgreSQL: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txtCodigoBarras.Clear();
            cmbEstado.SelectedIndex = 0;
            txtUsuario.Text = "N/A";
            txtArea.Text = "Sistemas";

            cmbTipoEquipo.SelectedIndex = 0;
            txtMarca.Clear();
            txtModelo.Clear();
            txtSerie.Clear();
            chkEliminador.Checked = true;
            txtProcesador.Clear();
            txtSO.Text = "Windows 11";
            numRam.Value = 8;
            cmbRamTipo.SelectedIndex = 1;
            cmbArquitectura.SelectedIndex = 0;

            txtCodigoBarras.Focus();
        }

        private void txtCodigoBarras_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                txtMarca.Focus();
            }
        }
    }
}