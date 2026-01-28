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
    public partial class NewPacienteViewForm : Form
    {
        public NewPacienteViewForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CreateObjetService createObjetService = new CreateObjetService();
            string fecha = DtpFechaNacimiento.Value.ToString("yyyy-MM-dd");
            createObjetService.CrearPaciente(0, TbNombre.Text, TbApellido.Text, TbDni.Text, fecha, TbCorreo.Text, TbTelefono.Text);
        }

        private void NewPacienteViewForm_Load(object sender, EventArgs e)
        {

        }
    }
}
