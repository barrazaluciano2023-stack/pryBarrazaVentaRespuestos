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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRegistro));
            lblMarca = new Label();
            lblOrigen = new Label();
            lblNumero = new Label();
            lblDescripción = new Label();
            lblPrecio = new Label();
            lstMarca = new ComboBox();
            lstOrigen = new ComboBox();
            txtNumero = new MaskedTextBox();
            txtDescripcion = new TextBox();
            grbRegistro = new GroupBox();
            mtbPrecio = new MaskedTextBox();
            btnRegistrar = new Button();
            grbConsultar = new GroupBox();
            lsbRespuestos = new ListBox();
            btnConsultar = new Button();
            optconsImportado = new RadioButton();
            optconsNacional = new RadioButton();
            lblConsOrigen = new Label();
            lblConsMarca = new Label();
            cmbConsMarca = new ComboBox();
            tbcRegistro = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            grbRegistro.SuspendLayout();
            grbConsultar.SuspendLayout();
            tbcRegistro.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(51, 40);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(43, 15);
            lblMarca.TabIndex = 0;
            lblMarca.Text = "Marca ";
            // 
            // lblOrigen
            // 
            lblOrigen.AutoSize = true;
            lblOrigen.Location = new Point(51, 74);
            lblOrigen.Name = "lblOrigen";
            lblOrigen.Size = new Size(46, 15);
            lblOrigen.TabIndex = 1;
            lblOrigen.Text = "Origen ";
            // 
            // lblNumero
            // 
            lblNumero.AutoSize = true;
            lblNumero.Location = new Point(51, 116);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(54, 15);
            lblNumero.TabIndex = 2;
            lblNumero.Text = "Numero ";
            // 
            // lblDescripción
            // 
            lblDescripción.AutoSize = true;
            lblDescripción.Location = new Point(51, 156);
            lblDescripción.Name = "lblDescripción";
            lblDescripción.Size = new Size(72, 15);
            lblDescripción.TabIndex = 3;
            lblDescripción.Text = "Descripción ";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(51, 193);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(40, 15);
            lblPrecio.TabIndex = 4;
            lblPrecio.Text = "Precio";
            // 
            // lstMarca
            // 
            lstMarca.DropDownStyle = ComboBoxStyle.DropDownList;
            lstMarca.FormattingEnabled = true;
            lstMarca.Location = new Point(209, 32);
            lstMarca.Name = "lstMarca";
            lstMarca.Size = new Size(169, 23);
            lstMarca.TabIndex = 6;
            lstMarca.SelectedIndexChanged += lstMarca_SelectedIndexChanged;
            // 
            // lstOrigen
            // 
            lstOrigen.DropDownStyle = ComboBoxStyle.DropDownList;
            lstOrigen.Enabled = false;
            lstOrigen.FormattingEnabled = true;
            lstOrigen.Location = new Point(209, 70);
            lstOrigen.Name = "lstOrigen";
            lstOrigen.Size = new Size(169, 23);
            lstOrigen.TabIndex = 7;
            lstOrigen.SelectedIndexChanged += lstOrigen_SelectedIndexChanged;
            // 
            // txtNumero
            // 
            txtNumero.Enabled = false;
            txtNumero.Location = new Point(209, 112);
            txtNumero.Mask = "000000";
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(169, 23);
            txtNumero.TabIndex = 8;
            txtNumero.ValidatingType = typeof(int);
            txtNumero.TextChanged += txtNumero_TextChanged;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Enabled = false;
            txtDescripcion.Location = new Point(209, 153);
            txtDescripcion.MaxLength = 50;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(169, 23);
            txtDescripcion.TabIndex = 9;
            txtDescripcion.TextChanged += txtDescripcion_TextChanged;
            // 
            // grbRegistro
            // 
            grbRegistro.Controls.Add(mtbPrecio);
            grbRegistro.Controls.Add(btnRegistrar);
            grbRegistro.Controls.Add(lblMarca);
            grbRegistro.Controls.Add(lblOrigen);
            grbRegistro.Controls.Add(txtDescripcion);
            grbRegistro.Controls.Add(lblNumero);
            grbRegistro.Controls.Add(txtNumero);
            grbRegistro.Controls.Add(lblDescripción);
            grbRegistro.Controls.Add(lstOrigen);
            grbRegistro.Controls.Add(lblPrecio);
            grbRegistro.Controls.Add(lstMarca);
            grbRegistro.Location = new Point(24, 9);
            grbRegistro.Name = "grbRegistro";
            grbRegistro.Size = new Size(460, 350);
            grbRegistro.TabIndex = 11;
            grbRegistro.TabStop = false;
            grbRegistro.Text = "Registro del Respuesto";
            grbRegistro.Enter += grbRegistro_Enter;
            // 
            // mtbPrecio
            // 
            mtbPrecio.Enabled = false;
            mtbPrecio.Location = new Point(209, 193);
            mtbPrecio.Mask = "$000000";
            mtbPrecio.Name = "mtbPrecio";
            mtbPrecio.Size = new Size(169, 23);
            mtbPrecio.TabIndex = 12;
            mtbPrecio.TextChanged += mtbPrecio_TextChanged;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Enabled = false;
            btnRegistrar.Location = new Point(286, 252);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(84, 23);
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
            grbConsultar.Location = new Point(23, 22);
            grbConsultar.Name = "grbConsultar";
            grbConsultar.Size = new Size(460, 193);
            grbConsultar.TabIndex = 12;
            grbConsultar.TabStop = false;
            grbConsultar.Text = "Consultar";
            grbConsultar.Enter += grbConsultar_Enter;
            // 
            // lsbRespuestos
            // 
            lsbRespuestos.FormattingEnabled = true;
            lsbRespuestos.ItemHeight = 15;
            lsbRespuestos.Location = new Point(48, 106);
            lsbRespuestos.Name = "lsbRespuestos";
            lsbRespuestos.Size = new Size(358, 64);
            lsbRespuestos.TabIndex = 6;
            // 
            // btnConsultar
            // 
            btnConsultar.Enabled = false;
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
            optconsImportado.Enabled = false;
            optconsImportado.Location = new Point(325, 52);
            optconsImportado.Name = "optconsImportado";
            optconsImportado.Size = new Size(81, 19);
            optconsImportado.TabIndex = 4;
            optconsImportado.TabStop = true;
            optconsImportado.Text = "Importado";
            optconsImportado.UseVisualStyleBackColor = true;
            optconsImportado.Click += optconsImportado_Click;
            // 
            // optconsNacional
            // 
            optconsNacional.AutoSize = true;
            optconsNacional.Enabled = false;
            optconsNacional.Location = new Point(212, 52);
            optconsNacional.Name = "optconsNacional";
            optconsNacional.Size = new Size(72, 19);
            optconsNacional.TabIndex = 3;
            optconsNacional.TabStop = true;
            optconsNacional.Text = "Nacional";
            optconsNacional.UseVisualStyleBackColor = true;
            optconsNacional.Click += optconsNacional_Click;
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
            cmbConsMarca.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbConsMarca.FormattingEnabled = true;
            cmbConsMarca.Location = new Point(214, 16);
            cmbConsMarca.Name = "cmbConsMarca";
            cmbConsMarca.Size = new Size(169, 23);
            cmbConsMarca.TabIndex = 0;
            cmbConsMarca.SelectedIndexChanged += cmbConsMarca_SelectedIndexChanged;
            // 
            // tbcRegistro
            // 
            tbcRegistro.CausesValidation = false;
            tbcRegistro.Controls.Add(tabPage1);
            tbcRegistro.Controls.Add(tabPage2);
            tbcRegistro.Location = new Point(10, 9);
            tbcRegistro.Margin = new Padding(3, 2, 3, 2);
            tbcRegistro.Name = "tbcRegistro";
            tbcRegistro.SelectedIndex = 0;
            tbcRegistro.Size = new Size(549, 411);
            tbcRegistro.TabIndex = 7;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(grbRegistro);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Margin = new Padding(3, 2, 3, 2);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3, 2, 3, 2);
            tabPage1.Size = new Size(541, 383);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Registrar";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(grbConsultar);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Margin = new Padding(3, 2, 3, 2);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3, 2, 3, 2);
            tabPage2.Size = new Size(541, 383);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Consultar";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // frmRegistro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(570, 450);
            Controls.Add(tbcRegistro);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmRegistro";
            Text = "Registro de Respuestos";
            Load += frmRegistro_Load;
            grbRegistro.ResumeLayout(false);
            grbRegistro.PerformLayout();
            grbConsultar.ResumeLayout(false);
            grbConsultar.PerformLayout();
            tbcRegistro.ResumeLayout(false);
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
        internal TabControl tbcRegistro;
        private MaskedTextBox mtbPrecio;
    }
}