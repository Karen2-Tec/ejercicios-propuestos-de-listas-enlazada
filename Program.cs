using System;

// ==============================================
// CLASE NODO: Representa un elemento de la lista
// ==============================================
class Nodo
{
    public int Valor { get; set; }
    public Nodo Siguiente { get; set; }
    
    public Nodo(int valor)
    {
        Valor = valor;
        Siguiente = null;
    }
}

// ==============================================
// CLASE LISTA ENLAZADA: Implementa operaciones básicas
// ==============================================
class ListaEnlazada
{
    private Nodo cabeza;
    
    public ListaEnlazada()
    {
        cabeza = null;
    }
    
    // Método para agregar elementos al final
    public void Agregar(int valor)
    {
        Nodo nuevoNodo = new Nodo(valor);
        
        if (cabeza == null)
        {
            cabeza = nuevoNodo;
        }
        else
        {
            Nodo actual = cabeza;
            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }
            actual.Siguiente = nuevoNodo;
        }
    }
    
    // ==============================================
    // EJERCICIO 1: Calcular número de elementos
    // ==============================================
    public int ContarElementos()
    {
        int contador = 0;
        Nodo actual = cabeza;
        
        while (actual != null)
        {
            contador++;
            actual = actual.Siguiente;
        }
        
        return contador;
    }
    
    // ==============================================
    // EJERCICIO 3: Buscar y contar ocurrencias de un valor
    // ==============================================
    public int BuscarYContar(int valorBuscado)
    {
        int contador = 0;
        Nodo actual = cabeza;
        bool encontrado = false;
        
        while (actual != null)
        {
            if (actual.Valor == valorBuscado)
            {
                contador++;
                encontrado = true;
            }
            actual = actual.Siguiente;
        }
        
        if (!encontrado)
        {
            Console.WriteLine($"El dato {valorBuscado} no fue encontrado en la lista.");
        }
        
        return contador;
    }
    
    // Método para mostrar todos los elementos de la lista
    public void Mostrar()
    {
        Nodo actual = cabeza;
        if (actual == null)
        {
            Console.WriteLine("La lista está vacía.");
            return;
        }
        
        Console.Write("Lista: ");
        while (actual != null)
        {
            Console.Write(actual.Valor + " ");
            actual = actual.Siguiente;
        }
        Console.WriteLine();
    }
    
    // Método adicional: Mostrar información detallada
    public void MostrarDetalle()
    {
        Console.WriteLine("\n=== INFORMACIÓN DETALLADA DE LA LISTA ===");
        Mostrar();
        Console.WriteLine($"Total de elementos: {ContarElementos()}");
        Console.WriteLine("=========================================\n");
    }
}

// ==============================================
// PROGRAMA PRINCIPAL
// ==============================================
class Program
{
    static void Main()
    {
        Console.WriteLine("==============================================");
        Console.WriteLine("  EJERCICIOS DE LISTAS ENLAZADAS EN C#");
        Console.WriteLine("==============================================");
        
        // Crear una lista enlazada
        ListaEnlazada lista = new ListaEnlazada();
        
        // Agregar elementos a la lista
        Console.WriteLine("\n--- INICIALIZANDO LISTA ---");
        int[] elementos = {10, 20, 10, 30, 20, 10, 40, 50};
        
        Console.Write("Agregando elementos: ");
        foreach (int elemento in elementos)
        {
            Console.Write(elemento + " ");
            lista.Agregar(elemento);
        }
        Console.WriteLine();
        
        // Mostrar la lista completa
        lista.MostrarDetalle();
        
        // ==============================================
        // EJERCICIO 1: CONTAR ELEMENTOS
        // ==============================================
        Console.WriteLine("--- EJERCICIO 1: CONTAR ELEMENTOS ---");
        int totalElementos = lista.ContarElementos();
        Console.WriteLine($"Número total de elementos en la lista: {totalElementos}");
        
        // ==============================================
        // EJERCICIO 3: BUSCAR Y CONTAR OCURRENCIAS
        // ==============================================
        Console.WriteLine("\n--- EJERCICIO 3: BUSCAR Y CONTAR ---");
        Console.WriteLine("Búsqueda de elementos en la lista:");
        
        // Valores a buscar
        int[] valoresABuscar = {10, 20, 30, 50, 100};
        
        foreach (int valor in valoresABuscar)
        {
            int ocurrencias = lista.BuscarYContar(valor);
            if (ocurrencias > 0)
            {
                Console.WriteLine($"  ✓ El valor {valor} aparece {ocurrencias} vez/veces");
            }
        }
        
        // ==============================================
        // DEMOSTRACIÓN ADICIONAL
        // ==============================================
        Console.WriteLine("\n--- DEMOSTRACIÓN ADICIONAL ---");
        
        // Crear una segunda lista vacía
        ListaEnlazada lista2 = new ListaEnlazada();
        Console.WriteLine("\nCreando segunda lista (vacía):");
        lista2.MostrarDetalle();
        
        // Agregar elementos a la segunda lista
        Console.WriteLine("Agregando elementos a la segunda lista...");
        lista2.Agregar(5);
        lista2.Agregar(15);
        lista2.Agregar(25);
        lista2.MostrarDetalle();
        
        // Buscar en la segunda lista
        Console.WriteLine("Buscando en la segunda lista:");
        lista2.BuscarYContar(15);
        lista2.BuscarYContar(99);  // Este no existe
        
        // ==============================================
        // FIN DEL PROGRAMA
        // ==============================================
        Console.WriteLine("\n==============================================");
        Console.WriteLine("  PROGRAMA FINALIZADO CORRECTAMENTE");
        Console.WriteLine("==============================================");
        
        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}
