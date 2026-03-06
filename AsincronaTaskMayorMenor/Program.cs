using System;
using System.Threading.Tasks;

class Program
{
    // Devuelve un int de forma asíncrona
    static async Task<int> ObtenerDatos()
    {
        await Task.Delay(2000);   // simula consulta a base de datos
        return 42;
    }

    static async Task Main()
    {
        Console.WriteLine("Consultando datos...");
        int resultado = await ObtenerDatos();
        Console.WriteLine($"Dato recibido: {resultado}");
    }
}