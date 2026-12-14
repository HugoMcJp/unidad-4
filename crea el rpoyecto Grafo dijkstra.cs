using System;

class Grafo
{
    private int[,] matriz;      // Tabla 2D (filas x columnas) que guarda las distancias entre ciudades
    private string[] ciudades;  // Arreglo con los nombres de los nodos (vértices) del grafo
    private int cantidad;       // Número total de ciudades (5)

    public Grafo()
    {
        cantidad = 5;

        // Cada ciudad corresponde a un índice del 0 al 4
        ciudades = new string[]
        {
           "Durango",       // Índice 0
           "Gómez Palacio", // Índice 1
           "Lerdo",         // Índice 2
           "Torreón",       // Índice 3
           "Zacatecas"      // Índice 4
        };

        // CORRECCIÓN 1: Faltaba el ';' al final de la declaración de la matriz
        matriz = new int[cantidad, cantidad];

        // Inicializa la matriz: 0 en la diagonal (distancia a sí misma) y -1 donde no hay carretera
        for (int i = 0; i < cantidad; i++)
        {
            for (int j = 0; j < cantidad; j++)
            {
                matriz[i, j] = (i == j) ? 0 : -1;
            }
        }

        // Define las carreteras (aristas) y sus distancias en kilómetros (pesos)
        agregararista(0, 1, 220); // Durango <-> Gómez Palacio (220 km)
        agregararista(1, 2, 10);  // Gómez Palacio <-> Lerdo (10 km)
        agregararista(1, 3, 20);  // Gómez Palacio <-> Torreón (20 km)
        agregararista(0, 4, 290); // Durango <-> Zacatecas (290 km)
        agregararista(4, 3, 310); // Zacatecas <-> Torreón (310 km)
        agregararista(2, 3, 15);  // Lerdo <-> Torreón (15 km)
    }

    // Conecta dos ciudades en ambos sentidos (grafo no dirigido: ida y vuelta miden lo mismo)
    public void agregararista(int origen, int destino, int peso)
    {
        matriz[origen, destino] = peso;
        matriz[destino, origen] = peso;
    }

    // Imprime la matriz de adyacencia en consola con columnas alineadas
    public void mostrargrafo()
    {
        Console.WriteLine("\n=== MATRIZ DE ADYACENCIA (km) ===");
        Console.WriteLine("0: Durango | 1: Gómez P. | 2: Lerdo | 3: Torreón | 4: Zacatecas\n");

        for (int i = 0; i < cantidad; i++)
        {
            Console.Write($"{ciudades[i],-15}: "); // Imprime el nombre de la ciudad de la fila
            for (int j = 0; j < cantidad; j++)
            {
                // PadLeft(6) alinea cada número a 6 espacios para que forme una tabla recta
                Console.Write(matriz[i, j].ToString().PadLeft(6));
            }
            Console.WriteLine();
        }
    }
} // CORRECCIÓN 2: Se cerró la llave de la clase Grafo

// CORRECCIÓN 3: Se agregó la clase Program con Main para poder ejecutar y probar el grafo
class Program
{
    static void Main()
    {
        Grafo mapa = new Grafo();
        mapa.mostrargrafo();
        Console.ReadKey();
    }
}

