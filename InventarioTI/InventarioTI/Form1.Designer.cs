namespace InventarioTI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabRegistro = new TabPage();
            groupBox1 = new GroupBox();
            txtArea = new TextBox();
            label4 = new Label();
            txtUsuario = new TextBox();
            label3 = new Label();
            cmbEstado = new ComboBox();
            label2 = new Label();
            txtCodigoBarras = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            cmbArquitectura = new ComboBox();
            label12 = new Label();
            cmbRamTipo = new ComboBox();
            label11 = new Label();
            numRam = new NumericUpDown();
            label10 = new Label();
            txtSO = new TextBox();
            label9 = new Label();
            txtProcesador = new TextBox();
            label8 = new Label();
            chkEliminador = new CheckBox();
            txtSerie = new TextBox();
            label7 = new Label();
            txtModelo = new TextBox();
            label6 = new Label();
            txtMarca = new TextBox();
            label5 = new Label();
            cmbTipoEquipo = new ComboBox();
            labelTipo = new Label();
            groupBox3 = new GroupBox();
            btnLimpiar = new Button();
            btnGuardar = new Button();
            tabCatalogo = new TabPage();
            dgvEquipos = new DataGridView();
            tabControl1.SuspendLayout();
            tabRegistro.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numRam).BeginInit();
            groupBox3.SuspendLayout();
            tabCatalogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabRegistro);
            tabControl1.Controls.Add(tabCatalogo);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(784, 461);
            tabControl1.TabIndex = 0;
            // 
            // tabRegistro
            // 
            tabRegistro.Controls.Add(groupBox1);
            tabRegistro.Controls.Add(groupBox2);
            tabRegistro.Controls.Add(groupBox3);
            tabRegistro.Location = new Point(4, 24);
            tabRegistro.Name = "tabRegistro";
            tabRegistro.Padding = new Padding(3);
            tabRegistro.Size = new Size(776, 433);
            tabRegistro.TabIndex = 0;
            tabRegistro.Text = "Registro / Captura";
            tabRegistro.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtArea);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtUsuario);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(cmbEstado);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtCodigoBarras);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(8, 6);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(760, 85);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Asignación y Código";
            // 
            // txtArea
            // 
            txtArea.Location = new Point(570, 42);
            txtArea.Name = "txtArea";
            txtArea.Size = new Size(160, 23);
            txtArea.TabIndex = 7;
            txtArea.Text = "Sistemas";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(570, 22);
            label4.Name = "label4";
            label4.Size = new Size(34, 15);
            label4.Text = "Área:";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(390, 42);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(160, 23);
            txtUsuario.TabIndex = 5;
            txtUsuario.Text = "N/A";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(390, 22);
            label3.Name = "label3";
            label3.Size = new Size(113, 15);
            label3.Text = "Nombre de Usuario:";
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(200, 42);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(160, 23);
            cmbEstado.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(200, 22);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.Text = "Estado:";
            // 
            // txtCodigoBarras
            // 
            txtCodigoBarras.Location = new Point(15, 42);
            txtCodigoBarras.Name = "txtCodigoBarras";
            txtCodigoBarras.Size = new Size(160, 23);
            txtCodigoBarras.TabIndex = 1;
            txtCodigoBarras.KeyDown += txtCodigoBarras_KeyDown;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 22);
            label1.Name = "label1";
            label1.Size = new Size(98, 15);
            label1.Text = "Código de Barras:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(cmbArquitectura);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(cmbRamTipo);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(numRam);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(txtSO);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(txtProcesador);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(chkEliminador);
            groupBox2.Controls.Add(txtSerie);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(txtModelo);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(txtMarca);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(cmbTipoEquipo);
            groupBox2.Controls.Add(labelTipo);
            groupBox2.Location = new Point(8, 97);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(760, 220);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Datos del Equipo y Especificaciones";
            // 
            // cmbArquitectura
            // 
            cmbArquitectura.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbArquitectura.FormattingEnabled = true;
            cmbArquitectura.Location = new Point(570, 160);
            cmbArquitectura.Name = "cmbArquitectura";
            cmbArquitectura.Size = new Size(160, 23);
            cmbArquitectura.TabIndex = 18;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(570, 140);
            label12.Name = "label12";
            label12.Size = new Size(78, 15);
            label12.Text = "Arquitectura:";
            // 
            // cmbRamTipo
            // 
            cmbRamTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRamTipo.FormattingEnabled = true;
            cmbRamTipo.Location = new Point(390, 160);
            cmbRamTipo.Name = "cmbRamTipo";
            cmbRamTipo.Size = new Size(160, 23);
            cmbRamTipo.TabIndex = 16;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(390, 140);
            label11.Name = "label11";
            label11.Size = new Size(76, 15);
            label11.Text = "Tipo de RAM:";
            // 
            // numRam
            // 
            numRam.Location = new Point(200, 160);
            numRam.Name = "numRam";
            numRam.Size = new Size(160, 23);
            numRam.TabIndex = 14;
            numRam.Value = new decimal(new int[] { 8, 0, 0, 0 });
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(200, 140);
            label10.Name = "label10";
            label10.Size = new Size(110, 15);
            label10.Text = "Memoria RAM (GB):";
            // 
            // txtSO
            // 
            txtSO.Location = new Point(15, 160);
            txtSO.Name = "txtSO";
            txtSO.Size = new Size(160, 23);
            txtSO.TabIndex = 12;
            txtSO.Text = "Windows 11";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(15, 140);
            label9.Name = "label9";
            label9.Size = new Size(105, 15);
            label9.Text = "Sistema Operativo:";
            // 
            // txtProcesador
            // 
            txtProcesador.Location = new Point(570, 100);
            txtProcesador.Name = "txtProcesador";
            txtProcesador.Size = new Size(160, 23);
            txtProcesador.TabIndex = 10;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(570, 80);
            label8.Name = "label8";
            label8.Size = new Size(69, 15);
            label8.Text = "Procesador:";
            // 
            // chkEliminador
            // 
            chkEliminador.AutoSize = true;
            chkEliminador.Checked = true;
            chkEliminador.CheckState = CheckState.Checked;
            chkEliminador.Location = new Point(15, 85);
            chkEliminador.Name = "chkEliminador";
            chkEliminador.Size = new Size(169, 19);
            chkEliminador.TabIndex = 8;
            chkEliminador.Text = "Incluye eliminador/cargador";
            chkEliminador.UseVisualStyleBackColor = true;
            // 
            // txtSerie
            // 
            txtSerie.Location = new Point(570, 40);
            txtSerie.Name = "txtSerie";
            txtSerie.Size = new Size(160, 23);
            txtSerie.TabIndex = 7;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(570, 20);
            label7.Name = "label7";
            label7.Size = new Size(98, 15);
            label7.Text = "Número de Serie:";
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(390, 40);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(160, 23);
            txtModelo.TabIndex = 5;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(390, 20);
            label6.Name = "label6";
            label6.Size = new Size(51, 15);
            label6.Text = "Modelo:";
            // 
            // txtMarca
            // 
            txtMarca.Location = new Point(200, 40);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(160, 23);
            txtMarca.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(200, 20);
            label5.Name = "label5";
            label5.Size = new Size(43, 15);
            label5.Text = "Marca:";
            // 
            // cmbTipoEquipo
            // 
            cmbTipoEquipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoEquipo.FormattingEnabled = true;
            cmbTipoEquipo.Location = new Point(15, 40);
            cmbTipoEquipo.Name = "cmbTipoEquipo";
            cmbTipoEquipo.Size = new Size(160, 23);
            cmbTipoEquipo.TabIndex = 1;
            // 
            // labelTipo
            // 
            labelTipo.AutoSize = true;
            labelTipo.Location = new Point(15, 20);
            labelTipo.Name = "labelTipo";
            labelTipo.Size = new Size(89, 15);
            labelTipo.Text = "Tipo de Equipo:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnLimpiar);
            groupBox3.Controls.Add(btnGuardar);
            groupBox3.Location = new Point(8, 323);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(760, 65);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Acciones";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(410, 20);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(140, 35);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar Campos";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.LightGreen;
            btnGuardar.Location = new Point(210, 20);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(140, 35);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Guardar Equipo";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // tabCatalogo
            // 
            tabCatalogo.Controls.Add(dgvEquipos);
            tabCatalogo.Location = new Point(4, 24);
            tabCatalogo.Name = "tabCatalogo";
            tabCatalogo.Padding = new Padding(3);
            tabCatalogo.Size = new Size(776, 433);
            tabCatalogo.TabIndex = 1;
            tabCatalogo.Text = "Catálogo de Equipos";
            tabCatalogo.UseVisualStyleBackColor = true;
            // 
            // dgvEquipos
            // 
            dgvEquipos.AllowUserToAddRows = false;
            dgvEquipos.AllowUserToDeleteRows = false;
            dgvEquipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipos.Dock = DockStyle.Fill;
            dgvEquipos.Location = new Point(3, 3);
            dgvEquipos.Name = "dgvEquipos";
            dgvEquipos.ReadOnly = true;
            dgvEquipos.Size = new Size(770, 427);
            dgvEquipos.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(tabControl1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Inventario TI";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabRegistro.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numRam).EndInit();
            groupBox3.ResumeLayout(false);
            tabCatalogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabRegistro;
        private TabPage tabCatalogo;
        private DataGridView dgvEquipos;
        private GroupBox groupBox1;
        private Label label1;
        private TextBox txtCodigoBarras;
        private Label label2;
        private ComboBox cmbEstado;
        private Label label3;
        private TextBox txtUsuario;
        private Label label4;
        private TextBox txtArea;
        private GroupBox groupBox2;
        private Label labelTipo;
        private ComboBox cmbTipoEquipo;
        private Label label5;
        private TextBox txtMarca;
        private Label label6;
        private TextBox txtModelo;
        private Label label7;
        private TextBox txtSerie;
        private CheckBox chkEliminador;
        private Label label8;
        private TextBox txtProcesador;
        private Label label9;
        private TextBox txtSO;
        private Label label10;
        private NumericUpDown numRam;
        private Label label11;
        private ComboBox cmbRamTipo;
        private Label label12;
        private ComboBox cmbArquitectura;
        private GroupBox groupBox3;
        private Button btnGuardar;
        private Button btnLimpiar;
    }
}