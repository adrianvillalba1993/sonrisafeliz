using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SonrisaFelizWinFormNet.Servicios
{
    class ObraSocial
    {
        public string idObraSocial;
        public string nombre { get; set; }
        public string telefono { get; set; }

        public ObraSocial(string nombre, string telefono)
        {
            this.nombre = nombre;
            this.telefono = telefono;
        }

        public ObraSocial(string idObraSocial, string nombre, string telefono) 
        {
            this.nombre = nombre;
            this.telefono = telefono;
            this.idObraSocial = idObraSocial;
        }

        public ObraSocial() { }
    }
}
