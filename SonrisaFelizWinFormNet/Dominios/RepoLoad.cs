using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SonrisaFelizWinFormNet.Servicios;

namespace SonrisaFelizWinFormNet.Dominios
{
    static class RepoLoad
    {
        public static List<Paciente> pacienteList;
        public static List<string> tipoServiciosList;
        public static List<Prestaciones> serviciosList;
        public static List<ObraSocial> obraSocialList;
        public static List<PacienteObraSocial> paciente_obraSocialList;


        public static void ini()
        {
            pacienteList = new List<Paciente>();
            tipoServiciosList = new List<string>();
            serviciosList = new List<Prestaciones>();
            obraSocialList = new List<ObraSocial>();
            paciente_obraSocialList = new List<PacienteObraSocial>();
            RellenarListaTipoServicios();
        }
        public static void RellenarListaTipoServicios()
        {
            tipoServiciosList.Add("Estetica");
            tipoServiciosList.Add("Tratamiento");
        }
    }
}

