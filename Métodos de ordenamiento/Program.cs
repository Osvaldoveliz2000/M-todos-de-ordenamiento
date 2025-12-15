using System;

class Program
{
    static void Main()
    {
        int opcion;
        int[] datos = { 10, 3, 7, 1, 9, 4 };

        do
        {
            Console.Clear();
            Console.WriteLine("METODOS DE ORDENAMIENTO");
            Console.WriteLine("1. Burbuja");
            Console.WriteLine("2. Selección");
            Console.WriteLine("3. Inserción");
            Console.WriteLine("4. QuickSort");
            Console.WriteLine("5. Salir");
            Console.Write("Elige una opción: ");
            opcion = int.Parse(Console.ReadLine());

            int[] copia = (int[])datos.Clone();

            switch (opcion)
            {
                case 1:
                    Burbuja(copia);
                    break;

                case 2:
                    Seleccion(copia);
                    break;

                case 3:
                    Insercion(copia);
                    break;

                case 4:
                    QuickSort(copia, 0, copia.Length - 1);
                    Console.WriteLine("\nOrdenado con QuickSort:");
                    Mostrar(copia);
                    Console.ReadKey();
                    break;
            }

        } while (opcion != 5);
    }

    static void Burbuja(int[] arr)
    {
        for (int i = 0; i < arr.Length - 1; i++)
        {
            for (int j = 0; j < arr.Length - 1; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }

        Console.WriteLine("\nOrdenado con burbuja:");
        Mostrar(arr);
        Console.ReadKey();
    }

    static void Seleccion(int[] arr)
    {
        for (int i = 0; i < arr.Length - 1; i++)
        {
            int menor = i;

            for (int j = i + 1; j < arr.Length; j++)
            {
                if (arr[j] < arr[menor])
                {
                    menor = j;
                }
            }

            int temp = arr[i];
            arr[i] = arr[menor];
            arr[menor] = temp;
        }

        Console.WriteLine("\nOrdenado con selección:");
        Mostrar(arr);
        Console.ReadKey();
    }

    static void Insercion(int[] arr)
    {
        for (int i = 1; i < arr.Length; i++)
        {
            int actual = arr[i];
            int j = i - 1;

            while (j >= 0 && arr[j] > actual)
            {
                arr[j + 1] = arr[j];
                j--;
            }

            arr[j + 1] = actual;
        }

        Console.WriteLine("\nOrdenado con inserción:");
        Mostrar(arr);
        Console.ReadKey();
    }

    static void QuickSort(int[] arr, int inicio, int fin)
    {
        if (inicio < fin)
        {
            int p = Particion(arr, inicio, fin);
            QuickSort(arr, inicio, p - 1);
            QuickSort(arr, p + 1, fin);
        }
    }

    static int Particion(int[] arr, int inicio, int fin)
    {
        int pivote = arr[fin];
        int i = inicio - 1;

        for (int j = inicio; j < fin; j++)
        {
            if (arr[j] < pivote)
            {
                i++;
                int temp = arr[i];
                arr[i] = arr[j];
                arr[j] = temp;
            }
        }

        int temp2 = arr[i + 1];
        arr[i + 1] = arr[fin];
        arr[fin] = temp2;

        return i + 1;
    }

    static void Mostrar(int[] arr)
    {
        foreach (int valor in arr)
        {
            Console.Write(valor + " ");
        }
        Console.WriteLine();
    }
}
