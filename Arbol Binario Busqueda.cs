using System;

class nodo
{
    public int dato;
    public nodo izquierdo;
    public nodo derecho;

    public nodo(int dato)
    {
        dato = dato;
        izquierdo = null;
        derecho = null;
    }
}

class arbolbinario
{
    public nodo raiz;
    public void Insertar(int dato)
    {
        raiz = insertarnodo(raiz, dato);
    }
    //insertar nodo
    private nodo insertarnodo(nodo actual, int dato)
    {
        if (actual == null)
            return new nodo(dato);

        if (dato < actual.dato)
            actual.izquierdo = insertarnodo(actual.izquierdo, dato);
        else if (dato > actual.dato)
            actual.derecho = insertarnodo(actual.derecho, dato);
        else
            Console.WriteLine("El dato ya existe.");

        return actual;
    }

    //buscar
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

    public void eliminar(int dato)
    {
        raiz = eliminarNodo(raiz, dato);
    }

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
            if (actual.izquierdo == null)
                return actual.derecho;
            if (actual.derecho == null)
                return actual.izquierdo;

            nodo sucesor = actual.derecho;

            while (sucesor.izquierdo != null)
                sucesor = sucesor.izquierdo;

            actual.dato = sucesor.dato;

            actual.derecho = eliminarNodo(actual.derecho, sucesor.dato);
        }

        return actual;
    }
    //preorden 
    public void Preorden(nodo actual)
    {
        if (actual != null)
        {
            Console.Write(actual.dato + " ");
            Preorden(actual.izquierdo);
            Preorden(actual.derecho);
        }
    }
    //inorden
    public void Inorden(nodo actual)
    {
        if (actual != null)
        {
            Inorden(actual.izquierdo);
            Console.Write(actual.dato + " ");
            Inorden(actual.derecho);
        }
    }
}

// menu principal 
class program
{
    static void Main()
    {
        arbolbinario arbol = new arbolbinario();
        int opcion, dato;
        do
        {
            Console.WriteLine("\n===ARBOL BINARIO===");
            Console.WriteLine("1. Insertar");
            Console.WriteLine("2. Buscar");
            Console.WriteLine("3. Eliminar");
            Console.WriteLine("4.Recorrido Preordenado");
            Console.WriteLine("5.Recorrido postorden");
            console.WriteLine("6.Recorrido inorden");
            console.WriteLine("7. Salir");
            console.Write("selecciona una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("opcion invalida.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.Write("Numero Insertar: ");
                    if (int.TryParse(Console.ReadLine(), out dato))
                        arbol.Insertar(dato);
                    else
                        Console.WriteLine("Numero invalido.");
                    break;
                case 2:
                    Console.Write("Numero a buscar: ");
                    if (int.TryParse(Console.ReadLine(), out Numero))
                        console.WriteLine(arbol.Buscar(Numero) ? "Numero Existe." : "Numero no Existe.");
                    else
                        Console.WriteLine("Numero invalido.");
                    break;
                case 3:
                    Console.Write("Numero a eliminar: ");
                    if (int.TryParse(Console.ReadLine(), out Numero))
                    {
                        if (arbol.Buscar(Numero))
                        {
                            arbol.eliminar(Numero);
                            Console.WriteLine("Numero eliminado.");
                        }
                        else
                            Console.WriteLine("No se encontro el numero.");
                    }
                    else
                        Console.WriteLine("Numero invalido.");
                    break;
                case 4:
                    Console.WriteLine("Preordenado:");
                    arbol.Preorden(arbol.raiz);
                    console.WriteLine();
                    break;
                case 5:
                    Console.WriteLine("Inorden:");
                    arbol.Inorden(arbol.raiz);
                    console.WriteLine();
                    break;
                case 6:
                    Console.WriteLine("Postorden:");
                    arbol.Postorden(arbol.raiz);
                    console.WriteLine();
                    break;
            }
        } while (opcion != 7);
    }
}



            








