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
            listBox1 = new ListBox();
            btnConsultar = new Button();
            optconsImportado = new RadioButton();
            optconsNacional = new RadioButton();
            lblConsOrigen = new Label();
            lblConsMarca = new Label();
            cmbConsMarca = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)txtPrecio).BeginInit();
            grbRegistro.SuspendLayout();
            grbConsultar.SuspendLayout();
            SuspendLayout();
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(56, 24);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(43, 15);
            lblMarca.TabIndex = 0;
            lblMarca.Text = "Marca ";
            // 
            // lblOrigen
            // 
            lblOrigen.AutoSize = true;
            lblOrigen.Location = new Point(56, 58);
            lblOrigen.Name = "lblOrigen";
            lblOrigen.Size = new Size(46, 15);
            lblOrigen.TabIndex = 1;
            lblOrigen.Text = "Origen ";
            // 
            // lblNumero
            // 
            lblNumero.AutoSize = true;
            lblNumero.Location = new Point(56, 100);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(54, 15);
            lblNumero.TabIndex = 2;
            lblNumero.Text = "Numero ";
            // 
            // lblDescripción
            // 
            lblDescripción.AutoSize = true;
            lblDescripción.Location = new Point(56, 140);
            lblDescripción.Name = "lblDescripción";
            lblDescripción.Size = new Size(72, 15);
            lblDescripción.TabIndex = 3;
            lblDescripción.Text = "Descripción ";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(56, 177);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(40, 15);
            lblPrecio.TabIndex = 4;
            lblPrecio.Text = "Precio";
            // 
            // lstMarca
            // 
            lstMarca.FormattingEnabled = true;
            lstMarca.Items.AddRange(new object[] { "(P) Peugeot", "(F) Fiat", "(R) Renault." });
            lstMarca.Location = new Point(214, 16);
            lstMarca.Name = "lstMarca";
            lstMarca.Size = new Size(169, 23);
            lstMarca.TabIndex = 6;
            // 
            // lstOrigen
            // 
            lstOrigen.FormattingEnabled = true;
            lstOrigen.Items.AddRange(new object[] { "(N) Nacional ", "(I) Importado." });
            lstOrigen.Location = new Point(214, 55);
            lstOrigen.Name = "lstOrigen";
            lstOrigen.Size = new Size(169, 23);
            lstOrigen.TabIndex = 7;
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(214, 97);
            txtNumero.Mask = "000000";
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(169, 23);
            txtNumero.TabIndex = 8;
            txtNumero.ValidatingType = typeof(int);
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(214, 137);
            txtDescripcion.MaxLength = 50;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(169, 23);
            txtDescripcion.TabIndex = 9;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(214, 175);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(169, 23);
            txtPrecio.TabIndex = 10;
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
            grbRegistro.Location = new Point(50, 12);
            grbRegistro.Name = "grbRegistro";
            grbRegistro.Size = new Size(460, 227);
            grbRegistro.TabIndex = 11;
            grbRegistro.TabStop = false;
            grbRegistro.Text = "Registro del Respuesto";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(316, 204);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(84, 23);
            btnRegistrar.TabIndex = 11;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // grbConsultar
            // 
            grbConsultar.Controls.Add(listBox1);
            grbConsultar.Controls.Add(btnConsultar);
            grbConsultar.Controls.Add(optconsImportado);
            grbConsultar.Controls.Add(optconsNacional);
            grbConsultar.Controls.Add(lblConsOrigen);
            grbConsultar.Controls.Add(lblConsMarca);
            grbConsultar.Controls.Add(cmbConsMarca);
            grbConsultar.Location = new Point(50, 245);
            grbConsultar.Name = "grbConsultar";
            grbConsultar.Size = new Size(460, 193);
            grbConsultar.TabIndex = 12;
            grbConsultar.TabStop = false;
            grbConsultar.Text = "Consultar";
            grbConsultar.Enter += grbConsultar_Enter;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(48, 106);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(358, 64);
            listBox1.TabIndex = 6;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(325, 77);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(75, 23);
            btnConsultar.TabIndex = 5;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // optconsImportado
            // 
            optconsImportado.AutoSize = true;
            optconsImportado.Location = new Point(325, 52);
            optconsImportado.Name = "optconsImportado";
            optconsImportado.Size = new Size(81, 19);
            optconsImportado.TabIndex = 4;
            optconsImportado.TabStop = true;
            optconsImportado.Text = "Importado";
            optconsImportado.UseVisualStyleBackColor = true;
            // 
            // optconsNacional
            // 
            optconsNacional.AutoSize = true;
            optconsNacional.Location = new Point(212, 52);
            optconsNacional.Name = "optconsNacional";
            optconsNacional.Size = new Size(72, 19);
            optconsNacional.TabIndex = 3;
            optconsNacional.TabStop = true;
            optconsNacional.Text = "Nacional";
            optconsNacional.UseVisualStyleBackColor = true;
            // 
            // lblConsOrigen
            // 
            lblConsOrigen.AutoSize = true;
            lblConsOrigen.Location = new Point(56, 56);
            lblConsOrigen.Name = "lblConsOrigen";
            lblConsOrigen.Size = new Size(43, 15);
            lblConsOrigen.TabIndex = 2;
            lblConsOrigen.Text = "Origen";
            // 
            // lblConsMarca
            // 
            lblConsMarca.AutoSize = true;
            lblConsMarca.Location = new Point(56, 19);
            lblConsMarca.Name = "lblConsMarca";
            lblConsMarca.Size = new Size(40, 15);
            lblConsMarca.TabIndex = 1;
            lblConsMarca.Text = "Marca";
            // 
            // cmbConsMarca
            // 
            cmbConsMarca.FormattingEnabled = true;
            cmbConsMarca.Items.AddRange(new object[] { "P", "F", "R" });
            cmbConsMarca.Location = new Point(214, 16);
            cmbConsMarca.Name = "cmbConsMarca";
            cmbConsMarca.Size = new Size(169, 23);
            cmbConsMarca.TabIndex = 0;
            // 
            // frmRegistro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(570, 450);
            Controls.Add(grbConsultar);
            Controls.Add(grbRegistro);
            Name = "frmRegistro";
            Text = "Registro de Respuestos";
            Load += frmRegistro_Load;
            ((System.ComponentModel.ISupportInitialize)txtPrecio).EndInit();
            grbRegistro.ResumeLayout(false);
            grbRegistro.PerformLayout();
            grbConsultar.ResumeLayout(false);
            grbConsultar.PerformLayout();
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
        private ListBox listBox1;
    }
}