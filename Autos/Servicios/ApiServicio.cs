using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using static Autos.Modelos.Vehiculo;

namespace Autos.Servicios
{
    internal class ApiServicio
    {
        private readonly HttpClient _httpClient = new HttpClient();

        // Método que obtiene el listado de marcas
        public async Task<List<VehiculoMake>> GetVehiclesAsync()
        {
            // Este es el ENDPOINT oficial de la NHTSA
            string url = "https://vpic.nhtsa.dot.gov/api/vehicles/getallmakes?format=json";

            // Hacemos la petición a internet
            var response = await _httpClient.GetStringAsync(url);

            // Convertimos el JSON de texto a objetos de C#
            var data = JsonConvert.DeserializeObject<ApiResponse>(response);

            return data.Results;
        }
    }
}
