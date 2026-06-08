using System;
using System.Collections.Generic;
using System.Linq;

namespace proyecto_estructura.vecino_mas_cercano
{
    public class Grafo
    {
        public Dictionary<string, List<Conexion>> Adyacencia = new Dictionary<string, List<Conexion>>();

        public void AgregarCiudad(string nombre)
        {
            if (!Adyacencia.ContainsKey(nombre))
                Adyacencia[nombre] = new List<Conexion>();
        }

        public void AgregarRuta(string origen, string destino, int distancia)
        {
            Adyacencia[origen].Add(new Conexion { Ciudad_Destino = destino, Distancia_km = distancia });
            Adyacencia[destino].Add(new Conexion { Ciudad_Destino = origen, Distancia_km = distancia });
        }

        public void MostrarListaAdyacencia()
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("\n****** LISTA DE CIUDADES Y DISTANCIA EN KM  ******");
            Console.WriteLine();
            foreach (var nodo in Adyacencia)
            {
                Console.Write($"{nodo.Key.PadRight(15)} -> ");

                var conexiones = nodo.Value.Select(c =>
                    $"{c.Ciudad_Destino}({c.Distancia_km}km)");

                Console.WriteLine(string.Join(", ", conexiones));
            }
        }

        public void EjecutarVecinoMasCercano(string ciudadInicial)
        {
            HashSet<string> visitadas = new HashSet<string>();
            string actual = ciudadInicial;
            int distanciaTotal = 0;

            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("\n****** LA RUTA VECINO MAS CERCANO MAS OPTIMA ES: ******");
            Console.WriteLine();

            Console.Write(actual);

            visitadas.Add(actual);

            while (visitadas.Count < Adyacencia.Count)
            {
                Conexion proxima = Adyacencia[actual]
                    .Where(c => !visitadas.Contains(c.Ciudad_Destino))
                    .OrderBy(c => c.Distancia_km)
                    .FirstOrDefault();

                if (proxima == null)
                {
                    Console.WriteLine("\nNo se pudo completar la ruta (grafo no conectado)");
                    break;
                }

                distanciaTotal += proxima.Distancia_km;
                actual = proxima.Ciudad_Destino;
                visitadas.Add(actual);

                Console.Write($" -> {actual}");
            }
            Console.WriteLine();
            Console.WriteLine($"\n\nDistancia total: {distanciaTotal} km");
        }
    }
}