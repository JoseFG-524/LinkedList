using Backend;
namespace GrafoDirigido;
//namespace RutaDomiciliario.Core;
/// <summary>Resultado de correr Dijkstra desde un nodo origen hacia todos los demás.</summary>
public sealed class ResultadoDijkstra
{
    public string Origen { get; }
    private readonly Dictionary<string, int> _dist;
    private readonly Dictionary<string, string> _previo;

    public ResultadoDijkstra(string origen, Dictionary<string, int> dist, Dictionary<string, string> previo)
    {
        Origen = origen;
        _dist = dist;
        _previo = previo;
    }

    public bool Alcanzable(string destino) =>
        _dist.TryGetValue(destino, out var d) && d != int.MaxValue;

    public int Distancia(string destino) => _dist[destino];

    public List<string> Camino(string destino)
    {
        var camino = new List<string>();
        string actual = destino;
        camino.Add(actual);
        while (actual != Origen)
        {
            actual = _previo[actual];
            camino.Add(actual);
        }
        camino.Reverse();
        return camino;
    }
}

public sealed class GrafoDirigido
{
    private readonly Dictionary<string, List<Arista>> _ady = new();
    private readonly Dictionary<string, ResultadoDijkstra> _cache = new();

    public int CantidadNodos => _ady.Count;
    public int CantidadAristas => _ady.Values.Sum(l => l.Count);
    public bool Contiene(string nodo) => _ady.ContainsKey(nodo);

    public void AgregarCalle(string origen, string destino, int metros, bool dobleSentido)
    {
        if (metros <= 0)
            throw new ArgumentOutOfRangeException(nameof(metros), "La distancia debe ser positiva.");

        AgregarArista(origen, destino, metros);
        if (dobleSentido)
            AgregarArista(destino, origen, metros);
        _cache.Clear();
    }

    private void AgregarArista(string origen, string destino, int metros)
    {
        if (!_ady.TryGetValue(origen, out var lista))
            _ady[origen] = lista = new List<Arista>();
        lista.Add(new Arista(destino, metros));
        _ady.TryAdd(destino, new List<Arista>());
    }

    /// <summary>Dijkstra completo desde 'origen' (con caché: cada origen se calcula una sola vez).</summary>
    public ResultadoDijkstra Dijkstra(string origen)
    {
        if (_cache.TryGetValue(origen, out var cacheado))
            return cacheado;
        if (!_ady.ContainsKey(origen))
            throw new InvalidOperationException($"La ubicación '{origen}' no existe en el mapa.");

        var dist = _ady.Keys.ToDictionary(k => k, _ => int.MaxValue);
        var previo = new Dictionary<string, string>();
        var cola = new PriorityQueue<string, int>();

        dist[origen] = 0;
        cola.Enqueue(origen, 0);

        while (cola.TryDequeue(out var u, out var d))
        {
            if (d > dist[u]) continue; // entrada obsoleta

            foreach (var arista in _ady[u])
            {
                int nuevo = d + arista.Metros;
                if (nuevo < dist[arista.Destino])
                {
                    dist[arista.Destino] = nuevo;
                    previo[arista.Destino] = u;
                    cola.Enqueue(arista.Destino, nuevo);
                }
            }
        }

        var resultado = new ResultadoDijkstra(origen, dist, previo);
        _cache[origen] = resultado;
        return resultado;
    }
}
