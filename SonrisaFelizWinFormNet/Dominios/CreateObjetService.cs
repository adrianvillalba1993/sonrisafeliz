using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SonrisaFelizWinFormNet.Servicios;

namespace SonrisaFelizWinFormNet.Dominios
{
    class CreateObjetService
    {
        private ApiRequest api;

        public CreateObjetService()
        {
            api = new ApiRequest();
        }

        public ObraSocial CreaObraSocial(string nombre, string telefono)
        {
            ObraSocial obraSocial = new ObraSocial(nombre, telefono);
            api.SendObraSocialToBdAsync(obraSocial);
            Thread.Sleep(500);
            api.GetObraSocialApi();
            return obraSocial;
        }

        public Prestaciones CrearServicio(string titulo, string descripcion, float precio, string tipoPrestacion,string habilitado, string esUrgente)
        {
            Prestaciones servicio = new Prestaciones(titulo, descripcion, precio, tipoPrestacion, habilitado, esUrgente);
            RepoLoad.serviciosList.Add(servicio);
            api.SendPrestacionToBdAsync(servicio);
            Thread.Sleep(500);
            api.GetPrestacionesApi();
            return servicio;
        }

        public Paciente CrearPaciente(int id, string nombre, string apellido, string dni, string fechaNacimiento, string correo, string telefono)
        {
            Paciente paciente = new Paciente(nombre, apellido, dni, fechaNacimiento);
            paciente.correo = correo;
            paciente.telefono = telefono;
            paciente.rol = "paciente";
            RepoLoad.pacienteList.Add(paciente);
            api.SendUserToBsAsync(paciente);
            Thread.Sleep(500);
            api.GetUserFromApi();
            return paciente;
        }

        public PacienteObraSocial CrearPacienteObrasocial(string idPaciente, string idObrasocial)
        {
            PacienteObraSocial pacienteObraSocial = new PacienteObraSocial(idPaciente, idObrasocial);
            api.SendUsuario_obraSocial(pacienteObraSocial);
            Thread.Sleep(500);
            api.GetUser_ObraSocial();
            return pacienteObraSocial;
        }

        public void LoadObraSociales()
        {
            for (int k = 0; k < RepoLoad.pacienteList.Count; k++)
            {
                RepoLoad.pacienteList[k].obraSociales.Clear();
                for (int i = 0; i < RepoLoad.paciente_obraSocialList.Count; i++)
                {
                    if (RepoLoad.paciente_obraSocialList[i].idUsuario == RepoLoad.pacienteList[k].idUsuario)
                    {
                        for (int j = 0; j < RepoLoad.obraSocialList.Count; j++)
                        {
                            if (RepoLoad.obraSocialList[j].idObraSocial == RepoLoad.paciente_obraSocialList[i].idObraSocial)
                            {
                                RepoLoad.pacienteList[k].obraSociales.Add(RepoLoad.obraSocialList[j]);
                            }
                        }
                    }
                }
            }
            
        }
    }
}
