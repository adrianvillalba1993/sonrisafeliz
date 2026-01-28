using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using SonrisaFelizWinFormNet;
using SonrisaFelizWinFormNet.Dominios;

namespace SonrisaFelizWinFormNet
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            RepoLoad.ini();
            ApiRequest api = new ApiRequest();
            api.SyncWithBd();
            CreateObjetService createObjetService = new CreateObjetService();
            createObjetService.LoadObraSociales();
            Application.Run(new ContainerForm());
        }
    }
}
