using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SonrisaFelizWinFormNet.Servicios
{
    class Prestaciones
    {
        public string titulo { get; set; }
        public string descripcion { get; set; }
        public float precio { get; set; }
        public string tipoPrestacion { get; set; }
        public string habilitado { get; set; }
        public string esUrgente { get; set; }

        public Prestaciones(string titulo, string descripcion, float precio, string tipoPrestacion, string habilitado, string esUrgente)
        {
            this.titulo = titulo;
            this.descripcion = descripcion;
            this.precio = precio;
            this.tipoPrestacion = tipoPrestacion;
            this.habilitado = habilitado;
            this.esUrgente = esUrgente;
        }

        public Prestaciones()
        {
        }
    }
}
