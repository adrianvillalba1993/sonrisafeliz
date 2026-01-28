using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Linq;
using SonrisaFelizWinFormNet.Dominios;

namespace SonrisaFelizWinFormNet.Servicios
{
    [JsonObject]
    [Serializable]
    class Paciente
    {
        public string idUsuario { get; set; }
        public string nombre { get; set; }
        public string apellido { get; set; }
        public string dni { get; set; }
        public string telefono { get; set; }
        public string rol { get; set; }
        public string correo { get; set; }
        public string fechaNacimiento { get; set; }

        public List<Prestaciones> historialMedico;
        public List<ObraSocial> obraSociales;

        public Paciente( string nombre, string apellido, string dni, string fechaNacimiento)
        {
            this.nombre = nombre;
            this.apellido = apellido;
            this.dni = dni;
            this.fechaNacimiento = fechaNacimiento;
            historialMedico = new List<Prestaciones>();
            obraSociales = new List<ObraSocial>();
        }

        public Paciente(string idUsuario, string nombre, string apellido, string dni, string telefono, string rol, string correo, string fechaNacimiento)
        {
            this.idUsuario = idUsuario;
            this.nombre = nombre;
            this.apellido = apellido;
            this.dni = dni;
            this.telefono = telefono;
            this.rol = rol;
            this.correo = correo;
            this.fechaNacimiento = fechaNacimiento;
            historialMedico = new List<Prestaciones>();
            obraSociales = new List<ObraSocial>();
        }

        public Paciente() {
            historialMedico = new List<Prestaciones>();
            obraSociales = new List<ObraSocial>();
        }     
    }
}
