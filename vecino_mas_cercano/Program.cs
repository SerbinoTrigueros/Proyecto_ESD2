using System;

namespace proyecto_estructura.vecino_mas_cercano
{
    internal class Program
    {
        static void Main()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine(" ALGORITMO DE APROXIMADOS EN PROBELMAS DE OPTIMIZACION COMPLEJOS COMO RUTAS LOGISTICAS ");
            Console.WriteLine("");
            Console.WriteLine("                    Vecino Más Cercano (Nearest Neighbor)                    ");
            Console.WriteLine("");
            Console.WriteLine("");
            Grafo miGrafo = new Grafo();

            int n;

            do
            {
                Console.Write("\nIngrese la cantidad de ciudades: ");
                
            } while (!int.TryParse(Console.ReadLine(), out n) || n < 2);

            Console.WriteLine();
            string[] ciudades = new string[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Ciudad {i + 1}: ");
                ciudades[i] = Console.ReadLine();
                miGrafo.AgregarCiudad(ciudades[i]);
            }
            Console.WriteLine();
            Console.WriteLine("\n****** DISTANCIAS ******");
            Console.WriteLine();

            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    int dist;

                    do
                    {
                        Console.WriteLine();
                        Console.Write($"Distancia entre ----> {ciudades[i]} y ----> {ciudades[j]}: ");
                        
                    } while (!int.TryParse(Console.ReadLine(), out dist) || dist < 0);

                    miGrafo.AgregarRuta(ciudades[i], ciudades[j], dist);
                }
            }

            miGrafo.MostrarListaAdyacencia();
            miGrafo.EjecutarVecinoMasCercano(ciudades[0]);

            Console.WriteLine();
            Console.WriteLine("\nPresiona una tecla para salir...");
            Console.ReadKey();
        }
    }
}