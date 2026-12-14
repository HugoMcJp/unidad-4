using System;
class Grafo
{
    private int[,] matriz;
    private string[] ciudades;
    private int cantidad;

    public Grafo()
    {
        cantidad = 5;

        ciudades = new string[]
       {
           "Durango",
           "Gómez Palacio",
           "Lerdo",
           "Torreón",
           "Zacatecas"
       };

        matriz = new int[cantidad, cantidad]

        for (int i = 0; i < cantidad; i++)
        {
            for (int j = 0; j < cantidad; j++)
            {
                matriz[i, j] = i == j ? 0 : -1;
            }
        }

        //conexiones y distancias en kilometros
        agregararista(0, 1, 220);
        agregararista(1, 2, 10);
        agregararista(1, 3, 20);
        agregararista(0, 4, 290);
        agregararista(4, 3, 310);
        agregararista(2, 3, 15);
    }

    public void agregararista(int origen, int destino, int peso)
    {
        matriz[origen, destino] = peso;
        matriz[destino, origen] = peso;
    }

    public void mostrargrafo()
    {
        Console.WriteLine("\n===MATRIZ DE ADYACENCIA===");
        for (int i = 0; i < cantidad; i++)
        {
            for (int j = 0; j < cantidad; j++)
            {
                Console.Write(matriz[i, j].ToString().PadLeft(6));
            }
            Console.WriteLine();
        }
    }
        


