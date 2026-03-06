using System;
using System.Threading.Tasks;

class Program
{
    // Método async: simula una descarga que tarda 3 segundos
    static async Task DescargarArchivo()
    {
        Console.WriteLine("📥 Iniciando descarga...");

        // await pausa ESTE método pero no bloquea el programa
        await Task.Delay(3000);   // simula 3 segundos de espera

        Console.WriteLine("✅ ¡Descarga completada!");
    }

    // Main también puede ser async en C# moderno
    static async Task Main()
    {
        Console.WriteLine("🚀 Programa iniciado.");

        // Llamamos al método async con await
        await DescargarArchivo();

        Console.WriteLine("🏁 El programa terminó correctamente.");
    }
}
/*  Salida (con 3 segundos de pausa entre líneas 2 y 3):
    🚀 Programa iniciado.
    📥 Iniciando descarga...
    ✅ ¡Descarga completada!
    🏁 El programa terminó correctamente.
*/