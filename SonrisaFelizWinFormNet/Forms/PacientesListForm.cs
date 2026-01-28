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
using SonrisaFelizWinFormNet.Servicios;


namespace SonrisaFelizWinFormNet.Forms
{
    public partial class PacientesListForm : Form
    {
        private CreateObjetService createObjetService;
        public PacientesListForm()
        {
            InitializeComponent();
            Ini();
        }

        private void PacientesListForm_Load(object sender, EventArgs e)
        {

        }

        private void Ini() {
            createObjetService = new CreateObjetService();
            DgPacientes.DataSource = null;
            DgPacientes.DataSource = RepoLoad.pacienteList;
        }

        private void DgPacientes_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            foreach (DataGridViewRow row in this.DgPacientes.SelectedRows)
            {
                Paciente paciente = row.DataBoundItem as Paciente;
                if (paciente != null)
                {
                    RunSaveData.SavePaciente(paciente);
                    createObjetService.LoadObraSociales();
                    PacienteDataViewForm pdv = new PacienteDataViewForm();
                    pdv.Show();
                }
            }
        }

        private void TbSearch_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
