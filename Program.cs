

class Programa
{
    static void Main()
    {
        int[] notas = { 55, 60, 65, 70, 75, 80, 85, 90, 95 };

        Console.Write("Ingresa la nota a buscar: ");
        int notaBuscada = int.Parse(Console.ReadLine()!);

        int comparaciones;
        int posicion = BusquedaBinaria(notas, notaBuscada, out comparaciones);

        if (posicion != -1)
        {
            Console.WriteLine("La nota " + notaBuscada + " está en la posición " + posicion + ".");
        }
        else
        {
            Console.WriteLine("La nota no se encontró.");
        }

        Console.WriteLine("Comparaciones realizadas: " + comparaciones);
    }

    static int BusquedaBinaria(int[] arreglo, int valor, out int comparaciones)
    {
        int inicio = 0;
        int fin = arreglo.Length - 1;
        comparaciones = 0;

        while (inicio <= fin)
        {
            int medio = (inicio + fin) / 2;
            comparaciones++;

            if (arreglo[medio] == valor)
            {
                return medio;
            }

            if (arreglo[medio] < valor)
            {
                inicio = medio + 1;
            }
            else
            {
                fin = medio - 1;
            }
        }

        return -1;
    }
}