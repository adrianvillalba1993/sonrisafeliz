using SonrisaFelizWinFormNet.Dominios;
using SonrisaFelizWinFormNet.Servicios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SonrisaFelizWinFormNet.Forms
{
    public partial class PacienteDataViewForm : Form
    {
        public PacienteDataViewForm()
        {
            InitializeComponent();
            Ini();
        }

        private void PacienteDataViewForm_Load(object sender, EventArgs e)
        {
            
        }

        private void Ini() {
            Paciente paciente = RunSaveData.getPaciente();
            this.Text = paciente.apellido + " " + paciente.nombre;
            LbNombre.Text = paciente.apellido + " " + paciente.nombre;
            LbDni.Text = paciente.dni;
            LbEmail.Text = paciente.correo;
            LbNacimiento.Text = paciente.fechaNacimiento;
            LbTelefono.Text = paciente.telefono;
            DgHistorial.DataSource = null;
            DgObraSocial.DataSource = null;
            DgHistorial.DataSource = paciente.historialMedico;
            DgObraSocial.DataSource = paciente.obraSociales;
        }

        private void BtnAddObraSocial_Click(object sender, EventArgs e)
        {
            ObraSocialViewForm ob = new ObraSocialViewForm();
            ob.ShowDialog();
            DgObraSocial.DataSource = null;
            Paciente pa = RunSaveData.getPaciente();           
            DgObraSocial.DataSource = pa.obraSociales;
        }

        private void BtnAgregarPrestacion_Click(object sender, EventArgs e)
        {
            PrestacionesViewForm ob = new PrestacionesViewForm();
            ob.ShowDialog();
            DgHistorial.DataSource = null;
            DgHistorial.DataSource = RunSaveData.getPaciente().historialMedico;
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
