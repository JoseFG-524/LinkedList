namespace Backend;
//namespace RutaDomiciliario.Core;
public enum TipoParada { Recogida, Entrega }

public sealed record Arista(string Destino, int Metros);

public sealed record Parada(string Paquete, TipoParada Tipo, string Nodo);

public sealed record PasoRuta(
    int Numero,
    string Nodo,
    string Accion,
    int MetrosTramo,
    int MetrosAcumulados,
    IReadOnlyList<string> Camino)
{
    public double KmAcumulados => MetrosAcumulados / 1000.0;
}

public sealed record ResultadoRuta(IReadOnlyList<PasoRuta> Pasos, int TotalMetros)
{
    public double TotalKm => TotalMetros / 1000.0;
}
