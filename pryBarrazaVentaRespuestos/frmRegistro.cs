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
        public frmRegistro()
        {
            InitializeComponent();
        }
        string[] marca = new string[100];
        string[] origen = new string[100];
        string[] numero = new string[100];
        string[] descripcion = new string[100];
        string[] precio = new string[100];
        int indice = 0;
        private void frmRegistro_Load(object sender, EventArgs e)
        {

        }

        private void grbConsultar_Enter(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            marca[indice] = lstMarca.Text;
            origen[indice] = lstOrigen.Text;
            numero[indice] = txtNumero.Text;
            descripcion[indice] = txtDescripcion.Text;
            precio[indice] = txtPrecio.Text;
            indice++;
            MessageBox.Show(precio[0]);

        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {

        }
    }
}
