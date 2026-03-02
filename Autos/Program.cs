using Autos.Servicios;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Autos
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Instanciamos nuestro servicio
            ApiServicio _apiService = new ApiServicio();

            Console.WriteLine("======================================");
            Console.WriteLine("   API DE AUTOS - LISTADO DE MARCAS   ");
            Console.WriteLine("======================================\n");

            try
            {
                Console.WriteLine("Cargando datos desde la API...\n");

                // Llamamos al método del servicio
                var marcas = await _apiService.GetVehiclesAsync();

                // Mostramos los primeros 15 resultados
                Console.WriteLine(string.Format("{0,-10} | {1,-30}", "ID", "MARCA"));
                Console.WriteLine(new string('-', 45));

                foreach (var item in marcas.Take(10000))
                {
                    Console.WriteLine(string.Format("{0,-10} | {1,-30}", item.Make_ID, item.Make_Name));
                }

                Console.WriteLine("\n¡Datos cargados con éxito!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocurrió un error: {ex.Message}");
            }

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
