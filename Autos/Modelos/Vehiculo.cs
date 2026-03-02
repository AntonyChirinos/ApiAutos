using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Autos.Modelos
{
    internal class Vehiculo
    {
        // Esta clase representa una marca de auto individual
        public class VehiculoMake
        {
            public int Make_ID { get; set; }
            public string Make_Name { get; set; }
        }

        // Esta clase representa la respuesta completa de la API
        public class ApiResponse
        {
            public int Count { get; set; }
            public string Message { get; set; }
            public List<VehiculoMake> Results { get; set; }
        }
    }
}
