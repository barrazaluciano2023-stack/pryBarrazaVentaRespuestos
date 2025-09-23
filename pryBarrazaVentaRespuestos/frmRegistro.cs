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
        int indice = 0;
        public frmRegistro()
        {
            InitializeComponent();
        }





        private void frmRegistro_Load(object sender, EventArgs e)
        {

        }

        private void grbConsultar_Enter(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {


        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {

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
                txtPrecio.Enabled = true;
            }
            else
            {
                txtPrecio.Enabled = false;
            }
        }

        private void txtPrecio_ValueChanged(object sender, EventArgs e)
        {
            if (txtPrecio.Text != "")
            {
                btnRegistrar.Enabled = true;
            }
            else
            {
                btnRegistrar.Enabled = false;
            }
        }
    }


}
