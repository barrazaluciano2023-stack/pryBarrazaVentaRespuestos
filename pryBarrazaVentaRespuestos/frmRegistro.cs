using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryBarrazaVentaRespuestos
{
    public partial class frmRegistro : Form
    {
        string[] repuestos = new string[100];
        int indice = 0;
        int indiceconsultar = 0;
        public frmRegistro()
        {
            InitializeComponent();
        }





        private void frmRegistro_Load(object sender, EventArgs e)
        {
            lstMarca.Items.Add("(P) Peugeot");
            lstMarca.Items.Add("(R) Renault");
            lstMarca.Items.Add("(F) Fiat");

            lstOrigen.Items.Add("(N) Nacional");
            lstOrigen.Items.Add("(I) Importado");

            cmbConsMarca.Items.Add("(P) Peugeot");
            cmbConsMarca.Items.Add("(R) Renault");
            cmbConsMarca.Items.Add("(F) Fiat");
        }

        private void grbConsultar_Enter(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            repuestos[indice] = "marca: " + lstMarca.Text + "  origen: " + lstOrigen.Text + "  numero " + txtNumero.Text + "  Descripciòn: " + txtDescripcion.Text + "  precio: " + mtbPrecio.Text;
            indice ++;
            limpiar();
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            string marcaSeleccionada = cmbConsMarca.Text;
            string origenSeleccionado = optconsImportado.Checked ? "(I) Importado" : "(N) Nacional"; // guardo la palabra que voy a buscar
            for (int i = 0; i < repuestos.Length; i++)
            {
                if (!string.IsNullOrEmpty(repuestos[i]))
                {
                    if (repuestos[i].Contains(marcaSeleccionada) && repuestos[i].Contains(origenSeleccionado))// me busca la palabra en tdo un string
                    {
                        lsbRespuestos.Items.Add(repuestos[i]);
                    }
                }
            }

            if (lsbRespuestos.Items.Count == 0) // aca evit que el coun busque en lugares vacios asi no da error.
            {
                MessageBox.Show("No se encontraron repuestos con esos criterios.");
            }
        }

        private void grbRegistro_Enter(object sender, EventArgs e)
        {

        }
        private void lstMarca_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstMarca.Text != "")
            {
                lstOrigen.Enabled = true;
            }
            else
            {
                lstOrigen.Enabled = false;
            }
        }

        private void lstOrigen_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstOrigen.Text != "")
            {
                txtNumero.Enabled = true;
            }
            else
            {
                txtNumero.Enabled = false;
            }
        }

        private void txtNumero_TextChanged(object sender, EventArgs e)
        {
            if (txtNumero.Text != "")
            {
                txtDescripcion.Enabled = true;
            }
            else
            {
                txtDescripcion.Enabled = false;
            }
        }

        private void txtDescripcion_TextChanged(object sender, EventArgs e)
        {
            if (txtDescripcion.Text != "")
            {
                mtbPrecio.Enabled = true;
            }
            else
            {
                mtbPrecio.Enabled = false;
            }
        }

        //private void txtPrecio_ValueChanged(object sender, EventArgs e)
        //{
            
        //}
        private void mtbPrecio_TextChanged(object sender, EventArgs e)
        {
            if (mtbPrecio.Text != "")
            {
                btnRegistrar.Enabled = true;
            }
            else
            {
                btnRegistrar.Enabled = false;
            }
        }
        private void cmbConsMarca_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbConsMarca.Text != "")
            {
                optconsImportado.Enabled = true;
                optconsNacional.Enabled = true;
            }
        }




        private void optconsImportado_Click(object sender, EventArgs e)
        {
            btnConsultar.Enabled = true;

        }

        private void optconsNacional_Click(object sender, EventArgs e)
        {

            btnConsultar.Enabled = true;

        }
        private void limpiar()
        {
            lstMarca.SelectedIndex = -1;
            lstOrigen.SelectedIndex = -1;
            txtNumero.Text = "";
            txtDescripcion.Text = "";
            mtbPrecio.Text = "";
            lstOrigen.Enabled = false;
            txtNumero.Enabled = false;
            txtDescripcion.Enabled = false;
            mtbPrecio.Enabled = false;
            btnRegistrar.Enabled = false;
        }

        
    }


}
