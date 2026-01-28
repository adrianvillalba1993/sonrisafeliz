using SonrisaFelizWinFormNet.Dominios;
using SonrisaFelizWinFormNet.Servicios;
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
    public partial class ObraSocialViewForm : Form
    {
        private ApiRequest api;
        private CreateObjetService createObjetService;
        public ObraSocialViewForm()
        {
            InitializeComponent();
            api = new ApiRequest();
            createObjetService = new CreateObjetService();
            Ini();
        }

        private void ObraSocialViewForm_Load(object sender, EventArgs e)
        {

        }

        private void Ini() {
            DgObraSocial.DataSource = RepoLoad.obraSocialList;
        }

        private void DgObraSocial_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1)
            {
                return;
            }
            Paciente paciente = RunSaveData.getPaciente();
            foreach (DataGridViewRow row in this.DgObraSocial.SelectedRows)
            {
                ObraSocial obraSocial = row.DataBoundItem as ObraSocial;
                string idObrasocial = obraSocial.idObraSocial;
                string idPaciente = paciente.idUsuario;
                //PacienteObraSocial pO = new PacienteObraSocial(idPaciente, idObrasocial);
                if (obraSocial != null)
                {
                    createObjetService.CrearPacienteObrasocial(idPaciente,idObrasocial);
                    createObjetService.LoadObraSociales();
                    this.Close();
                }
            }
        }
    }
}
