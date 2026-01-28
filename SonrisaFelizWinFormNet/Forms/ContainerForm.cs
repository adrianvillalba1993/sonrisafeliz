using SonrisaFelizWinFormNet.Dominios;
using SonrisaFelizWinFormNet.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SonrisaFelizWinFormNet
{
    public partial class ContainerForm : Form
    {
        public ContainerForm()
        {
            InitializeComponent();
        }

        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PacientesListForm pf = new PacientesListForm();
            pf.MdiParent = this;
            pf.Show();
        }

        private void ContainerForm_Load(object sender, EventArgs e)
        {

        }

        private void SmLogin_Click(object sender, EventArgs e)
        {
            LoginForm log = new LoginForm();
            log.MdiParent = this;
            log.Show();
        }

        private void SmNuevaObraSocial_Click(object sender, EventArgs e)
        {
            NewObraSocialForm Ob = new NewObraSocialForm();
            Ob.MdiParent = this;
            Ob.Show();
        }

        private void SmVerObraSocial_Click(object sender, EventArgs e)
        {
            ObraSocialViewForm ob = new ObraSocialViewForm();
            ob.MdiParent = this;
            ob.Show();
        }

        private void SmVerPrestaciones_Click(object sender, EventArgs e)
        {
            PrestacionesViewForm pv = new PrestacionesViewForm();
            pv.MdiParent = this;
            pv.Show();
            /*ApiRequest api = new ApiRequest();
            api.SendUserToBsAsync();*/
        }

        private void SmNuevaPrestacion_Click(object sender, EventArgs e)
        {
            NewPrestacion np = new NewPrestacion();
            np.MdiParent = this;
            np.Show();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void sendUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void obraSocialToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void SmNuevoPaciente_Click(object sender, EventArgs e)
        {
            NewPacienteViewForm np = new NewPacienteViewForm();
            np.MdiParent = this;
            np.Show();
        }

        private void SmExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
