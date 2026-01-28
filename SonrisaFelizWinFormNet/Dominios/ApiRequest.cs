using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SonrisaFelizWinFormNet.Servicios;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SonrisaFelizWinFormNet.Dominios
{
    class ApiRequest
    {
        public string GetApiData(string url)
        {

            using (var httpClient = new HttpClient())
            {
                string contentType = "application/json";
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(contentType));
                var userAgent = "d-fens HttpClient";
                httpClient.DefaultRequestHeaders.Add("User-Agent", userAgent);

                var response = httpClient.GetStringAsync(new Uri(url)).Result;

                return response;
            }
        }
        public void SyncWithBd() {
            GetUser_ObraSocial();
            GetUserFromApi();
            GetPrestacionesApi();
            GetPrestacionesApi();
            GetObraSocialApi();
        }
        public void GetUserFromApi()
        {
            var output = GetApiData("https://sebapegoraro.com/API/sonrisafelizapi/action/readUsuarios.php");
            var result = JsonConvert.DeserializeObject<List<Paciente>>(output);

            if (result != null)
            {
                RepoLoad.pacienteList = null;
                RepoLoad.pacienteList = result.ToList();      
            }
            else
            {
                Console.WriteLine("Sin datos");
            }
        }

        public void GetPrestacionesApi() {
            var output = GetApiData("https://sebapegoraro.com/API/sonrisafelizapi/action/readServicios.php");
            var result = JsonConvert.DeserializeObject<List<Prestaciones>>(output);

            if (result != null)
            {
                RepoLoad.serviciosList = null;
                RepoLoad.serviciosList = result.ToList();
            }
            else
            {
                Console.WriteLine("Sin datos");
            }
        }
        public void GetObraSocialApi()
        {
            var output = GetApiData("https://sebapegoraro.com/API/sonrisafelizapi/action/readObraSocial.php");
            var result = JsonConvert.DeserializeObject<List<ObraSocial>>(output);

            if (result != null)
            {
                RepoLoad.obraSocialList = null;
                RepoLoad.obraSocialList = result.ToList();
            }
            else
            {
                Console.WriteLine("Sin datos");
            }
        }

        public void GetUser_ObraSocial() {
            var output = GetApiData("https://sebapegoraro.com/API/sonrisafelizapi/action/readUsuarioObraSocial.php");
            var result = JsonConvert.DeserializeObject<List<PacienteObraSocial>>(output);

            if (result != null)
            {
                RepoLoad.paciente_obraSocialList = null;
                RepoLoad.paciente_obraSocialList = result.ToList();
            }
            else
            {
                Console.WriteLine("Sin datos");
            }
        }
        public async Task SendObraSocialToBdAsync(ObraSocial ob) {
            var myJson = JsonConvert.SerializeObject(ob);
            Console.WriteLine(myJson.ToString());

            using (var client = new HttpClient())
            {
                var response = await client.PostAsync("https://sebapegoraro.com/API/sonrisafelizapi/action/createObraSocial.php", new StringContent(myJson, Encoding.UTF8, "application/json"));
                Console.WriteLine(response.ToString());
            }
        }

        public async Task SendUserToBsAsync(Paciente paciente) {
            var myJson = JsonConvert.SerializeObject(paciente);
            var json2 = JObject.Parse(myJson);
            Console.WriteLine(myJson.ToString());
            Console.WriteLine(json2.GetType().ToString());

            using (var client = new HttpClient())
            {
                var response = await client.PostAsync("https://sebapegoraro.com/API/sonrisafelizapi/action/createUsuario.php", new StringContent(myJson, Encoding.UTF8, "application/json"));
                Console.WriteLine(response.ToString());
            }
        }

        public async Task SendPrestacionToBdAsync(Prestaciones pres)
        {
            var myJson = JsonConvert.SerializeObject(pres);
            Console.WriteLine(myJson.ToString());  
            using (var client = new HttpClient())
            {
                var response = await client.PostAsync("https://sebapegoraro.com/API/sonrisafelizapi/action/createServicio.php", new StringContent(myJson, Encoding.UTF8, "application/json"));
                Console.WriteLine(response.ToString());
            }
        }

        public async Task SendUsuario_obraSocial(PacienteObraSocial pacienteObraSocial)
        {
            var myJson = JsonConvert.SerializeObject(pacienteObraSocial);
            Console.WriteLine(myJson.ToString());
            using (var client = new HttpClient())
            {
                var response = await client.PostAsync("https://sebapegoraro.com/API/sonrisafelizapi/action/createUsuarioObraSocial.php", new StringContent(myJson, Encoding.UTF8, "application/json"));
                Console.WriteLine(response.ToString());
                RepoLoad.paciente_obraSocialList.Clear();
                GetUser_ObraSocial();
            }
        }

        public async Task UpdateUserAsync(Paciente paciente) {
            var myJson = JsonConvert.SerializeObject(paciente);
            Console.WriteLine(myJson.ToString());
            using (var client = new HttpClient())
            {
                var response = await client.PostAsync("https://sebapegoraro.com/API/sonrisafelizapi/action/updateUsuario.php", new StringContent(myJson, Encoding.UTF8, "application/json"));
                Console.WriteLine(response.ToString());
            }
        }
    }
}
