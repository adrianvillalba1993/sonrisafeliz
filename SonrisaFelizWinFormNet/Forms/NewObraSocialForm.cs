using SonrisaFelizWinFormNet.Dominios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SonrisaFelizWinFormNet.Forms
{
    public partial class NewObraSocialForm : Form
    {
        public NewObraSocialForm()
        {
            InitializeComponent();
        }

        private void BtnCrear_Click(object sender, EventArgs e)
        {
            if (TbNombre.Text != "" && TbNombre.Text != " " && TbTelefono.Text != "" && TbTelefono.Text != " ")
            {
                CreateObjetService createObjetService = new CreateObjetService();
                createObjetService.CreaObraSocial(TbNombre.Text, TbTelefono.Text);
                MessageBox.Show("Obra Social Creada con Exito", "Creacion Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TbNombre.Text = "";
                TbTelefono.Text = "";
            }
            else {
                MessageBox.Show("Debe rellenar todos los campos", "Creacion Fallida", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NewObraSocialForm_Load(object sender, EventArgs e)
        {

        }
    }
}
