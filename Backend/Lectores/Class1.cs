namespace Lectores;
using GrafoDirigido;
using Backend;
using System.Globalization;

//namespace RutaDomiciliario.Core;

public static class Lectores
{
    private static IEnumerable<(int Linea, string[] Campos)> LeerCsv(string ruta, int camposEsperados)
    {
        if (!File.Exists(ruta))
            throw new FileNotFoundException($"No se encontró el archivo '{ruta}'.");

        int numero = 0;
        foreach (var cruda in File.ReadLines(ruta))
        {
            numero++;
            var linea = cruda.Trim();
            if (linea.Length == 0 || linea.StartsWith('#')) continue;

            var campos = linea.Split(',').Select(c => c.Trim()).ToArray();
            if (campos.Length != camposEsperados || campos.Any(c => c.Length == 0))
                throw new FormatException(
                    $"{Path.GetFileName(ruta)}, línea {numero}: se esperaban {camposEsperados} campos y llegó '{linea}'.");

            yield return (numero, campos);
        }
    }

    public static GrafoDirigido CargarMapa(string ruta)
    {
        var grafo = new GrafoDirigido();

        foreach (var (linea, c) in LeerCsv(ruta, 4))
        {
            if (!int.TryParse(c[2], NumberStyles.None, CultureInfo.InvariantCulture, out int metros) || metros <= 0)
                throw new FormatException($"city.txt, línea {linea}: distancia inválida '{c[2]}'.");

            bool doble = c[3].ToLowerInvariant() switch
            {
                "twoway" => true,
                "oneway" => false,
                _ => throw new FormatException($"city.txt, línea {linea}: dirección inválida '{c[3]}' (use TwoWay u OneWay).")
            };

            grafo.AgregarCalle(c[0], c[1], metros, doble);
        }
        return grafo;
    }

    public static List<Parada> CargarParadas(string ruta, GrafoDirigido grafo)
    {
        var paradas = new List<Parada>();
        var conteo = new Dictionary<string, (int Rec, int Ent)>();

        foreach (var (linea, c) in LeerCsv(ruta, 3))
        {
            string nodo = c[0];
            string paquete = c[2];

            if (!grafo.Contiene(nodo))
                throw new FormatException($"packages.txt, línea {linea}: la ubicación '{nodo}' no existe en el mapa.");

            TipoParada tipo = c[1].ToLowerInvariant() switch
            {
                "pickup" => TipoParada.Recogida,
                "delivery" => TipoParada.Entrega,
                _ => throw new FormatException($"packages.txt, línea {linea}: acción inválida '{c[1]}' (use Pickup o Delivery).")
            };

            conteo.TryGetValue(paquete, out var t);
            conteo[paquete] = tipo == TipoParada.Recogida ? (t.Rec + 1, t.Ent) : (t.Rec, t.Ent + 1);
            paradas.Add(new Parada(paquete, tipo, nodo));
        }

        foreach (var (paquete, (rec, ent)) in conteo)
            if (rec != 1 || ent != 1)
                throw new FormatException(
                    $"Paquete {paquete}: debe tener exactamente 1 recogida y 1 entrega (tiene {rec} y {ent}).");

        return paradas;
    }
}
