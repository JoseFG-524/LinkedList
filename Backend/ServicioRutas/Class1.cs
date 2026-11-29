namespace ServicioRutas;

namespace RutaDomiciliario.Core;

/// <summary>Resumen de lo que se cargó más la ruta calculada.</summary>
public sealed record ResultadoPlanificacion(
    int Ubicaciones,
    int Tramos,
    int Paquetes,
    string Inicio,
    ResultadoRuta Ruta);

/// <summary>
/// Punto de entrada único del backend. Cualquier frontend (consola, web, escritorio)
/// solo necesita llamar a este servicio: no conoce el grafo ni el algoritmo.
/// </summary>
public sealed class ServicioRutas
{
    public ResultadoPlanificacion Planificar(string rutaMapa, string rutaPaquetes, string inicio)
    {
        var grafo = Lectores.CargarMapa(rutaMapa);
        var paradas = Lectores.CargarParadas(rutaPaquetes, grafo);
        var ruta = new PlanificadorDomiciliario(grafo).CalcularRuta(inicio, paradas);

        return new ResultadoPlanificacion(
            grafo.CantidadNodos,
            grafo.CantidadAristas,
            paradas.Count / 2,
            inicio,
            ruta);
    }
}
