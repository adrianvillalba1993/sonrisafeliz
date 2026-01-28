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
    public partial class NewPrestacion : Form
    {
        private bool obligatoryCampSet;
        private ApiRequest api;
        private CreateObjetService createObjetService;
        public NewPrestacion()
        {
            InitializeComponent();
            obligatoryCampSet = false;
            ActiveObligatoryCampText(false);
            api = new ApiRequest();
            createObjetService = new CreateObjetService();
            CbTipoPrestacion.DataSource = RepoLoad.tipoServiciosList;
        }

        private void BtnCrear_Click(object sender, EventArgs e)
        {
            if (TbTitulo.Text != "" && RtbDescripcion.Text != "" && CbTipoPrestacion.Text != "")
            {
                Prestaciones pres;
                if (TbPrecio.Text == "")
                {
                    if (ChbEsUrgente.Checked) { createObjetService.CrearServicio(TbTitulo.Text, RtbDescripcion.Text, 0, CbTipoPrestacion.Text, "1", "1"); }

                    else { createObjetService.CrearServicio(TbTitulo.Text, RtbDescripcion.Text, 0, CbTipoPrestacion.Text, "1", "0"); }
                }
                else if (ChbEsUrgente.Checked)
                {
                    float precioDouble = 0;
                    float.TryParse(TbPrecio.Text, out precioDouble);
                    createObjetService.CrearServicio(TbTitulo.Text, RtbDescripcion.Text, precioDouble, CbTipoPrestacion.Text, "1", "1");
                }
                else
                {
                    float precioDouble = 0;
                    float.TryParse(TbPrecio.Text, out precioDouble);
                    createObjetService.CrearServicio(TbTitulo.Text, RtbDescripcion.Text, precioDouble, CbTipoPrestacion.Text, "1", "0");
                }
                MessageBox.Show("Servicio creado con exito", "Servicio Creado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TbTitulo.Text = "";
                TbPrecio.Text = "";
                RtbDescripcion.Text = "";
                ChbEsUrgente.Checked = false;
                ActiveObligatoryCampText(false);
            }
            else {
                MessageBox.Show("Debe rellenar los campos obligatorios","Error al crear Nuevo Servicio",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ActiveObligatoryCampText(true);
            }
        }

        private void ActiveObligatoryCampText(bool checkCamps)
        {
            if (!checkCamps) {
                LbCamObligatorioDesc.Visible = false;
                LbCamObligatorioNombre.Visible = false;
                LbCampObligatorioTipo.Visible = false;
            }
            else {
                LbCamObligatorioDesc.Visible = true;
                LbCamObligatorioNombre.Visible = true;
                LbCampObligatorioTipo.Visible = true;
            }
                
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
