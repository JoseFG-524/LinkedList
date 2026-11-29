// Frontend: solo pide datos, llama al backend y muestra el resultado.
using ServicioRutas;
namespace ServicioRutas;

internal class program
{
    private static void Main(string[] args)
    {
        string datos = Path.Combine(AppContext.BaseDirectory, "Datos");
        string rutaMapa = args.Length > 0 ? args[0] : Path.Combine(datos, "city.txt");
        string rutaPaquetes = args.Length > 1 ? args[1] : Path.Combine(datos, "packages.txt");
        string inicio = args.Length > 2 ? args[2] : "D";

        try
        {
            var resultado = new ServicioRutas().Planificar(rutaMapa, rutaPaquetes, inicio);
            Mostrar(resultado);
        }
        catch (Exception ex) when (ex is FormatException or FileNotFoundException or InvalidOperationException)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.Exit(1);
        }

        static void Mostrar(ResultadoPlanificacion r)
        {
            Console.WriteLine($"Mapa: {r.Ubicaciones} ubicaciones, {r.Tramos} tramos dirigidos.");
            Console.WriteLine($"Paquetes: {r.Paquetes}. Inicio: {r.Inicio}");
            Console.WriteLine();

            foreach (var p in r.Ruta.Pasos)
            {
                if (p.Numero == 0)
                {
                    Console.WriteLine($"Paso  0 | Punto {p.Nodo,-3} | {p.Accion}");
                    continue;
                }

                Console.WriteLine(
                    $"Paso {p.Numero,2} | Punto {p.Nodo,-3} | +{p.MetrosTramo,4} m | " +
                    $"acum. {p.KmAcumulados,6:F2} km | {p.Accion}");
                Console.WriteLine($"          Camino: {string.Join(" -> ", p.Camino)}");
            }

            Console.WriteLine(new string('-', 70));
            Console.WriteLine($"Distancia total recorrida: {r.Ruta.TotalKm:F2} km ({r.Ruta.TotalMetros} m)");
        }
    }
}