using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SonrisaFelizWinFormNet.Servicios;

namespace SonrisaFelizWinFormNet.Dominios
{
    static class RunSaveData
    {
        private static Paciente paciente;
        private static ObraSocial obraSocial;
        private static bool IsLog;
        private static Prestaciones prestacion;

        public static void SavePrestacion(Prestaciones _prestacion) {
            prestacion = _prestacion;
        }

        public static Prestaciones getPrestacion() {
            return prestacion;
        }
        public static void SavePaciente(Paciente _paciente)
        {
            paciente = _paciente;
        }
        public static Paciente getPaciente()
        {
            return paciente;
        }

        public static void SaveObraSocial(ObraSocial _obraSocial)
        {
            obraSocial = _obraSocial;
        }

        public static ObraSocial getObraSocial()
        {
            return obraSocial;
        }
    }
}
