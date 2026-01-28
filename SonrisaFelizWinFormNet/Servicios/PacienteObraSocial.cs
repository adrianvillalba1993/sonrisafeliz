using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SonrisaFelizWinFormNet.Servicios
{
    class PacienteObraSocial
    {
        public string idUsuario;
        public string idObraSocial;

        public PacienteObraSocial(string idUsuario, string idObraSocial)
        {
            this.idUsuario = idUsuario;
            this.idObraSocial = idObraSocial;
        }
        public PacienteObraSocial()
        {
        }
    }
}
