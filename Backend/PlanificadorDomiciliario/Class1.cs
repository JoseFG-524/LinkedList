namespace PlanificadorDomiciliario;

namespace RutaDomiciliario.Core;

public sealed class PlanificadorDomiciliario
{
    private readonly GrafoDirigido _grafo;

    public PlanificadorDomiciliario(GrafoDirigido grafo) => _grafo = grafo;

    private int Dist(string a, string b) => _grafo.Dijkstra(a).Distancia(b);

    public ResultadoRuta CalcularRuta(string inicio, IReadOnlyList<Parada> paradas)
    {
        if (!_grafo.Contiene(inicio))
            throw new InvalidOperationException($"El punto de inicio '{inicio}' no existe en el mapa.");

        // Con calles de un solo sentido, un punto podría no ser alcanzable: se detecta antes de planear.
        foreach (var p in paradas)
        {
            if (!_grafo.Dijkstra(inicio).Alcanzable(p.Nodo))
                throw new InvalidOperationException($"'{p.Nodo}' no es alcanzable desde '{inicio}'.");
            if (!_grafo.Dijkstra(p.Nodo).Alcanzable(inicio))
                throw new InvalidOperationException($"No hay forma de llegar de '{p.Nodo}' a '{inicio}'.");
        }

        // 1) Vecino más cercano probando cada recogida como primera parada,
        // 2) mejora local (relocate) respetando "recoger antes de entregar",
        // 3) nos quedamos con la mejor de todas.
        List<Parada>? mejorSecuencia = null;
        int mejorCosto = int.MaxValue;

        var primeras = paradas.Where(p => p.Tipo == TipoParada.Recogida).ToList();
        primeras.Add(null!); // null = sin forzar la primera parada (vecino más cercano puro)

        foreach (var primera in primeras)
        {
            var secuencia = Voraz(inicio, paradas, primera);
            secuencia = MejorarRelocate(inicio, secuencia, out int costo);
            if (costo < mejorCosto)
            {
                mejorCosto = costo;
                mejorSecuencia = secuencia;
            }
        }

        return ConstruirResultado(inicio, mejorSecuencia!);
    }

    private List<Parada> Voraz(string inicio, IReadOnlyList<Parada> paradas, Parada? primera)
    {
        var pendientes = paradas.ToList();
        var recogidos = new HashSet<string>();
        var secuencia = new List<Parada>();
        string actual = inicio;

        while (pendientes.Count > 0)
        {
            // Una entrega solo es candidata si su paquete ya fue recogido.
            var candidatos = pendientes
                .Where(p => p.Tipo == TipoParada.Recogida || recogidos.Contains(p.Paquete));

            if (primera != null && secuencia.Count == 0)
                candidatos = candidatos.Where(p => p == primera);

            var elegida = candidatos.MinBy(p => Dist(actual, p.Nodo))!;
            secuencia.Add(elegida);
            pendientes.Remove(elegida);
            if (elegida.Tipo == TipoParada.Recogida) recogidos.Add(elegida.Paquete);
            actual = elegida.Nodo;
        }
        return secuencia;
    }

    private int Costo(string inicio, List<Parada> secuencia)
    {
        int total = 0;
        string actual = inicio;
        foreach (var p in secuencia)
        {
            total += Dist(actual, p.Nodo);
            actual = p.Nodo;
        }
        return total;
    }

    private static bool EsValida(List<Parada> secuencia)
    {
        var recogidos = new HashSet<string>();
        foreach (var p in secuencia)
        {
            if (p.Tipo == TipoParada.Recogida) recogidos.Add(p.Paquete);
            else if (!recogidos.Contains(p.Paquete)) return false;
        }
        return true;
    }

    /// <summary>Mueve una parada a otra posición mientras eso acorte la ruta.</summary>
    private List<Parada> MejorarRelocate(string inicio, List<Parada> secuencia, out int costoFinal)
    {
        int mejor = Costo(inicio, secuencia);
        bool mejoro = true;

        while (mejoro)
        {
            mejoro = false;
            for (int i = 0; i < secuencia.Count && !mejoro; i++)
            {
                var parada = secuencia[i];
                var resto = new List<Parada>(secuencia);
                resto.RemoveAt(i);

                for (int j = 0; j <= resto.Count; j++)
                {
                    if (j == i) continue;
                    var candidata = new List<Parada>(resto);
                    candidata.Insert(j, parada);
                    if (!EsValida(candidata)) continue;

                    int c = Costo(inicio, candidata);
                    if (c < mejor)
                    {
                        mejor = c;
                        secuencia = candidata;
                        mejoro = true;
                        break;
                    }
                }
            }
        }
        costoFinal = mejor;
        return secuencia;
    }

    private ResultadoRuta ConstruirResultado(string inicio, List<Parada> secuencia)
    {
        var pasos = new List<PasoRuta>
        {
            new(0, inicio, "Inicio del recorrido", 0, 0, new[] { inicio })
        };

        string actual = inicio;
        int acumulado = 0;
        int n = 1;

        foreach (var parada in secuencia)
        {
            var dij = _grafo.Dijkstra(actual);
            int metros = dij.Distancia(parada.Nodo);
            var camino = dij.Camino(parada.Nodo);
            acumulado += metros;

            string accion = parada.Tipo == TipoParada.Recogida
                ? $"Recoger paquete {parada.Paquete}"
                : $"Entregar paquete {parada.Paquete}";

            pasos.Add(new PasoRuta(n++, parada.Nodo, accion, metros, acumulado, camino));
            actual = parada.Nodo;
        }

        return new ResultadoRuta(pasos, acumulado);
    }
}
