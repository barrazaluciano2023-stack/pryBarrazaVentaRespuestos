namespace pryBarrazaVentaRespuestos
{
    partial class frmRegistro
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblMarca = new Label();
            lblOrigen = new Label();
            lblNumero = new Label();
            lblDescripción = new Label();
            lblPrecio = new Label();
            lstMarca = new ComboBox();
            lstOrigen = new ComboBox();
            txtNumero = new MaskedTextBox();
            txtDescripcion = new TextBox();
            txtPrecio = new NumericUpDown();
            grbRegistro = new GroupBox();
            btnRegistrar = new Button();
            grbConsultar = new GroupBox();
            lsbRespuestos = new ListBox();
            btnConsultar = new Button();
            optconsImportado = new RadioButton();
            optconsNacional = new RadioButton();
            lblConsOrigen = new Label();
            lblConsMarca = new Label();
            cmbConsMarca = new ComboBox();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            ((System.ComponentModel.ISupportInitialize)txtPrecio).BeginInit();
            grbRegistro.SuspendLayout();
            grbConsultar.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(58, 53);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(54, 20);
            lblMarca.TabIndex = 0;
            lblMarca.Text = "Marca ";
            // 
            // lblOrigen
            // 
            lblOrigen.AutoSize = true;
            lblOrigen.Location = new Point(58, 98);
            lblOrigen.Name = "lblOrigen";
            lblOrigen.Size = new Size(58, 20);
            lblOrigen.TabIndex = 1;
            lblOrigen.Text = "Origen ";
            // 
            // lblNumero
            // 
            lblNumero.AutoSize = true;
            lblNumero.Location = new Point(58, 154);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(67, 20);
            lblNumero.TabIndex = 2;
            lblNumero.Text = "Numero ";
            // 
            // lblDescripción
            // 
            lblDescripción.AutoSize = true;
            lblDescripción.Location = new Point(58, 208);
            lblDescripción.Name = "lblDescripción";
            lblDescripción.Size = new Size(91, 20);
            lblDescripción.TabIndex = 3;
            lblDescripción.Text = "Descripción ";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(58, 257);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(50, 20);
            lblPrecio.TabIndex = 4;
            lblPrecio.Text = "Precio";
            // 
            // lstMarca
            // 
            lstMarca.FormattingEnabled = true;
            lstMarca.Items.AddRange(new object[] { "(P) Peugeot", "(F) Fiat", "(R) Renault." });
            lstMarca.Location = new Point(239, 42);
            lstMarca.Margin = new Padding(3, 4, 3, 4);
            lstMarca.Name = "lstMarca";
            lstMarca.Size = new Size(193, 28);
            lstMarca.TabIndex = 6;
            lstMarca.SelectedIndexChanged += lstMarca_SelectedIndexChanged;
            // 
            // lstOrigen
            // 
            lstOrigen.Enabled = false;
            lstOrigen.FormattingEnabled = true;
            lstOrigen.Items.AddRange(new object[] { "(N) Nacional ", "(I) Importado." });
            lstOrigen.Location = new Point(239, 94);
            lstOrigen.Margin = new Padding(3, 4, 3, 4);
            lstOrigen.Name = "lstOrigen";
            lstOrigen.Size = new Size(193, 28);
            lstOrigen.TabIndex = 7;
            lstOrigen.SelectedIndexChanged += lstOrigen_SelectedIndexChanged;
            // 
            // txtNumero
            // 
            txtNumero.Enabled = false;
            txtNumero.Location = new Point(239, 150);
            txtNumero.Margin = new Padding(3, 4, 3, 4);
            txtNumero.Mask = "000000";
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(193, 27);
            txtNumero.TabIndex = 8;
            txtNumero.ValidatingType = typeof(int);
            txtNumero.TextChanged += txtNumero_TextChanged;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Enabled = false;
            txtDescripcion.Location = new Point(239, 204);
            txtDescripcion.Margin = new Padding(3, 4, 3, 4);
            txtDescripcion.MaxLength = 50;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(193, 27);
            txtDescripcion.TabIndex = 9;
            txtDescripcion.TextChanged += txtDescripcion_TextChanged;
            // 
            // txtPrecio
            // 
            txtPrecio.Enabled = false;
            txtPrecio.Location = new Point(239, 254);
            txtPrecio.Margin = new Padding(3, 4, 3, 4);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(193, 27);
            txtPrecio.TabIndex = 10;
            txtPrecio.ValueChanged += txtPrecio_ValueChanged;
            txtPrecio.EnabledChanged += txtPrecio_EnabledChanged;
            txtPrecio.TabIndexChanged += txtPrecio_TabIndexChanged;
            // 
            // grbRegistro
            // 
            grbRegistro.Controls.Add(btnRegistrar);
            grbRegistro.Controls.Add(lblMarca);
            grbRegistro.Controls.Add(txtPrecio);
            grbRegistro.Controls.Add(lblOrigen);
            grbRegistro.Controls.Add(txtDescripcion);
            grbRegistro.Controls.Add(lblNumero);
            grbRegistro.Controls.Add(txtNumero);
            grbRegistro.Controls.Add(lblDescripción);
            grbRegistro.Controls.Add(lstOrigen);
            grbRegistro.Controls.Add(lblPrecio);
            grbRegistro.Controls.Add(lstMarca);
            grbRegistro.Location = new Point(27, 12);
            grbRegistro.Margin = new Padding(3, 4, 3, 4);
            grbRegistro.Name = "grbRegistro";
            grbRegistro.Padding = new Padding(3, 4, 3, 4);
            grbRegistro.Size = new Size(526, 467);
            grbRegistro.TabIndex = 11;
            grbRegistro.TabStop = false;
            grbRegistro.Text = "Registro del Respuesto";
            grbRegistro.Enter += grbRegistro_Enter;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Enabled = false;
            btnRegistrar.Location = new Point(327, 336);
            btnRegistrar.Margin = new Padding(3, 4, 3, 4);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(96, 31);
            btnRegistrar.TabIndex = 11;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // grbConsultar
            // 
            grbConsultar.Controls.Add(lsbRespuestos);
            grbConsultar.Controls.Add(btnConsultar);
            grbConsultar.Controls.Add(optconsImportado);
            grbConsultar.Controls.Add(optconsNacional);
            grbConsultar.Controls.Add(lblConsOrigen);
            grbConsultar.Controls.Add(lblConsMarca);
            grbConsultar.Controls.Add(cmbConsMarca);
            grbConsultar.Location = new Point(26, 30);
            grbConsultar.Margin = new Padding(3, 4, 3, 4);
            grbConsultar.Name = "grbConsultar";
            grbConsultar.Padding = new Padding(3, 4, 3, 4);
            grbConsultar.Size = new Size(526, 257);
            grbConsultar.TabIndex = 12;
            grbConsultar.TabStop = false;
            grbConsultar.Text = "Consultar";
            grbConsultar.Enter += grbConsultar_Enter;
            // 
            // lsbRespuestos
            // 
            lsbRespuestos.FormattingEnabled = true;
            lsbRespuestos.Location = new Point(55, 141);
            lsbRespuestos.Margin = new Padding(3, 4, 3, 4);
            lsbRespuestos.Name = "lsbRespuestos";
            lsbRespuestos.Size = new Size(409, 84);
            lsbRespuestos.TabIndex = 6;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(371, 103);
            btnConsultar.Margin = new Padding(3, 4, 3, 4);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(86, 31);
            btnConsultar.TabIndex = 5;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // optconsImportado
            // 
            optconsImportado.AutoSize = true;
            optconsImportado.Location = new Point(371, 69);
            optconsImportado.Margin = new Padding(3, 4, 3, 4);
            optconsImportado.Name = "optconsImportado";
            optconsImportado.Size = new Size(101, 24);
            optconsImportado.TabIndex = 4;
            optconsImportado.TabStop = true;
            optconsImportado.Text = "Importado";
            optconsImportado.UseVisualStyleBackColor = true;
            // 
            // optconsNacional
            // 
            optconsNacional.AutoSize = true;
            optconsNacional.Location = new Point(242, 69);
            optconsNacional.Margin = new Padding(3, 4, 3, 4);
            optconsNacional.Name = "optconsNacional";
            optconsNacional.Size = new Size(89, 24);
            optconsNacional.TabIndex = 3;
            optconsNacional.TabStop = true;
            optconsNacional.Text = "Nacional";
            optconsNacional.UseVisualStyleBackColor = true;
            // 
            // lblConsOrigen
            // 
            lblConsOrigen.AutoSize = true;
            lblConsOrigen.Location = new Point(64, 75);
            lblConsOrigen.Name = "lblConsOrigen";
            lblConsOrigen.Size = new Size(54, 20);
            lblConsOrigen.TabIndex = 2;
            lblConsOrigen.Text = "Origen";
            // 
            // lblConsMarca
            // 
            lblConsMarca.AutoSize = true;
            lblConsMarca.Location = new Point(64, 25);
            lblConsMarca.Name = "lblConsMarca";
            lblConsMarca.Size = new Size(50, 20);
            lblConsMarca.TabIndex = 1;
            lblConsMarca.Text = "Marca";
            // 
            // cmbConsMarca
            // 
            cmbConsMarca.FormattingEnabled = true;
            cmbConsMarca.Items.AddRange(new object[] { "P", "F", "R" });
            cmbConsMarca.Location = new Point(245, 21);
            cmbConsMarca.Margin = new Padding(3, 4, 3, 4);
            cmbConsMarca.Name = "cmbConsMarca";
            cmbConsMarca.Size = new Size(193, 28);
            cmbConsMarca.TabIndex = 0;
            // 
            // tabControl1
            // 
            tabControl1.CausesValidation = false;
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(12, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(627, 548);
            tabControl1.TabIndex = 7;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(grbRegistro);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(619, 515);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Registrar";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(grbConsultar);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(619, 515);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Consultar";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // frmRegistro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(651, 600);
            Controls.Add(tabControl1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmRegistro";
            Text = "Registro de Respuestos";
            Load += frmRegistro_Load;
            ((System.ComponentModel.ISupportInitialize)txtPrecio).EndInit();
            grbRegistro.ResumeLayout(false);
            grbRegistro.PerformLayout();
            grbConsultar.ResumeLayout(false);
            grbConsultar.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblMarca;
        private Label lblOrigen;
        private Label lblNumero;
        private Label lblDescripción;
        private Label lblPrecio;
        private ComboBox lstMarca;
        private ComboBox lstOrigen;
        private MaskedTextBox txtNumero;
        private TextBox txtDescripcion;
        private NumericUpDown txtPrecio;
        private GroupBox grbRegistro;
        private GroupBox grbConsultar;
        private Button btnRegistrar;
        private Button btnConsultar;
        private RadioButton optconsImportado;
        private RadioButton optconsNacional;
        private Label lblConsOrigen;
        private Label lblConsMarca;
        private ComboBox cmbConsMarca;
        private ListBox lsbRespuestos;
        private TabPage tabPage1;
        private TabPage tabPage2;
        internal TabControl tabControl1;
    }
}