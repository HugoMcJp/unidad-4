using System;

// Representa cada hoja o rama del árbol binario
class nodo
{
    public int dato;
    public nodo izquierdo; // Apunta al hijo con valor menor
    public nodo derecho;   // Apunta al hijo con valor mayor

    public nodo(int dato)
    {
        // CORRECCIÓN 1: Faltaba 'this.' para asignar el número al nodo
        this.dato = dato;
        izquierdo = null;
        derecho = null;
    }
}

// Estructura de Árbol Binario de Búsqueda (ABB)
class arbolbinario
{
    public nodo raiz; // Nodo principal en la cima del árbol

    // Método público que inicia la inserción desde la raíz
    public void Insertar(int dato)
    {
        raiz = insertarnodo(raiz, dato);
    }

    // Inserta recursivamente respetando la regla: menores a la izquierda, mayores a la derecha
    private nodo insertarnodo(nodo actual, int dato)
    {
        if (actual == null)
            return new nodo(dato); // Encontró un espacio vacío y crea el nodo

        if (dato < actual.dato)
            actual.izquierdo = insertarnodo(actual.izquierdo, dato);
        else if (dato > actual.dato)
            actual.derecho = insertarnodo(actual.derecho, dato);
        else
            Console.WriteLine("El dato ya existe."); // No permite duplicados

        return actual;
    }

    // Recorre el árbol descartando la mitad de las ramas en cada paso hasta hallar el número
    public bool Buscar(int dato)
    {
        nodo actual = raiz;
        while (actual != null)
        {
            if (dato == actual.dato)
                return true;
            if (dato < actual.dato)
                actual = actual.izquierdo;
            else
                actual = actual.derecho;
        }
        return false;
    }

    // Método público que inicia la eliminación desde la raíz
    public void eliminar(int dato)
    {
        raiz = eliminarNodo(raiz, dato);
    }

    // Elimina un nodo manejando los 3 casos posibles: hoja, 1 hijo o 2 hijos
    private nodo eliminarNodo(nodo actual, int dato)
    {
        if (actual == null)
            return null;

        if (dato < actual.dato)
            actual.izquierdo = eliminarNodo(actual.izquierdo, dato);
        else if (dato > actual.dato)
            actual.derecho = eliminarNodo(actual.derecho, dato);
        else
        {
            // Caso 1 y 2: Tiene 0 o 1 hijo (se reemplaza directamente por su único hijo o null)
            if (actual.izquierdo == null)
                return actual.derecho;
            if (actual.derecho == null)
                return actual.izquierdo;

            // Caso 3: Tiene 2 hijos -> busca el sucesor (el valor más pequeño del subárbol derecho)
            nodo sucesor = actual.derecho;
            while (sucesor.izquierdo != null)
                sucesor = sucesor.izquierdo;

            // Copia el valor del sucesor en el nodo actual y borra el sucesor duplicado
            actual.dato = sucesor.dato;
            actual.derecho = eliminarNodo(actual.derecho, sucesor.dato);
        }

        return actual;
    }

    // Recorrido Preorden: Raíz -> Izquierda -> Derecha
    public void Preorden(nodo actual)
    {
        if (actual != null)
        {
            Console.Write(actual.dato + " ");
            Preorden(actual.izquierdo);
            Preorden(actual.derecho);
        }
    }

    // Recorrido Inorden: Izquierda -> Raíz -> Derecha (imprime los números ordenados de menor a mayor)
    public void Inorden(nodo actual)
    {
        if (actual != null)
        {
            Inorden(actual.izquierdo);
            Console.Write(actual.dato + " ");
            Inorden(actual.derecho);
        }
    }

    // CORRECCIÓN 2: Faltaba definir el recorrido Postorden (Izquierda -> Derecha -> Raíz)
    public void Postorden(nodo actual)
    {
        if (actual != null)
        {
            Postorden(actual.izquierdo);
            Postorden(actual.derecho);
            Console.Write(actual.dato + " ");
        }
    }
}

// Menú principal
class program
{
    static void Main()
    {
        arbolbinario arbol = new arbolbinario();
        // CORRECCIÓN 3: Se declaró 'Numero' junto con 'opcion' y 'dato'
        int opcion, dato, Numero;

        do
        {
            Console.WriteLine("\n=== ARBOL BINARIO ===");
            Console.WriteLine("1. Insertar");
            Console.WriteLine("2. Buscar");
            Console.WriteLine("3. Eliminar");
            Console.WriteLine("4. Recorrido Preordenado");
            Console.WriteLine("5. Recorrido Postorden");
            Console.WriteLine("6. Recorrido Inorden");
            Console.WriteLine("7. Salir");
            Console.Write("Selecciona una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Opción inválida.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.Write("Número a insertar: ");
                    if (int.TryParse(Console.ReadLine(), out dato))
                        arbol.Insertar(dato);
                    else
                        Console.WriteLine("Número inválido.");
                    break;

                case 2:
                    Console.Write("Número a buscar: ");
                    if (int.TryParse(Console.ReadLine(), out Numero))
                        Console.WriteLine(arbol.Buscar(Numero) ? "Número existe." : "Número no existe.");
                    else
                        Console.WriteLine("Número inválido.");
                    break;

                case 3:
                    Console.Write("Número a eliminar: ");
                    if (int.TryParse(Console.ReadLine(), out Numero))
                    {
                        if (arbol.Buscar(Numero))
                        {
                            arbol.eliminar(Numero);
                            Console.WriteLine("Número eliminado.");
                        }
                        else
                            Console.WriteLine("No se encontró el número.");
                    }
                    else
                        Console.WriteLine("Número inválido.");
                    break;

                case 4:
                    Console.WriteLine("Preordenado:");
                    arbol.Preorden(arbol.raiz);
                    Console.WriteLine();
                    break;

                // CORRECCIÓN 4: Se alinearon los casos 5 y 6 con el texto del menú
                case 5:
                    Console.WriteLine("Postorden:");
                    arbol.Postorden(arbol.raiz);
                    Console.WriteLine();
                    break;

                case 6:
                    Console.WriteLine("Inorden:");
                    arbol.Inorden(arbol.raiz);
                    Console.WriteLine();
                    break;
            }
        } while (opcion != 7);
    }
}


