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
    public partial class PrestacionesViewForm : Form
    {
        public PrestacionesViewForm()
        {
            InitializeComponent();
            DgPrestaciones.DataSource = RepoLoad.serviciosList;
        }

        private void PrestacionesViewForm_Load(object sender, EventArgs e)
        {

        }

        private void DgPrestaciones_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1)
            {
                return;
            }
            Paciente paciente = RunSaveData.getPaciente();
            foreach (DataGridViewRow row in this.DgPrestaciones.SelectedRows)
            {
                Prestaciones prestacion = row.DataBoundItem as Prestaciones;
                if (prestacion != null)
                {
                    RunSaveData.SavePrestacion(prestacion);
                    paciente.historialMedico.Add(prestacion);
                    this.Close();
                }
            }

        }
    }
}
