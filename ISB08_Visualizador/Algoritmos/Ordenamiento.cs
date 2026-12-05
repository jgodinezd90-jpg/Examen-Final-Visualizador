using System.Collections.Generic;

namespace ISB08_Visualizador.Algoritmos
{
    /// <summary>Una "foto" del arreglo en un momento del algoritmo.</summary>
    public class PasoOrdenamiento
    {
        public int[] Estado;     // cómo está el arreglo en este paso
        public int A = -1;       // posiciones que se resaltan en pantalla
        public int B = -1;
        public string Texto;     // explicación del paso
    }

    /// <summary>
    /// Algoritmos de ordenamiento escritos a mano (no usa Array.Sort ni OrderBy).
    /// Cada uno guarda sus pasos para poder mostrarlos.
    /// </summary>
    public static class Ordenamiento
    {
        private static PasoOrdenamiento Foto(int[] a, int i, int j, string texto)
        {
            return new PasoOrdenamiento { Estado = (int[])a.Clone(), A = i, B = j, Texto = texto };
        }

        /// <summary>BURBUJA: compara vecinos y los intercambia si están al revés.</summary>
        public static int[] Burbuja(int[] original, List<PasoOrdenamiento> pasos)
        {
            int[] a = (int[])original.Clone();
            int n = a.Length;
            pasos.Add(Foto(a, -1, -1, "Arreglo original"));

            for (int i = 0; i < n - 1; i++)
            {
                bool huboCambio = false;
                for (int j = 0; j < n - 1 - i; j++)
                {
                    if (a[j] > a[j + 1])
                    {
                        int x = a[j], y = a[j + 1];
                        a[j] = y;
                        a[j + 1] = x;
                        huboCambio = true;
                        pasos.Add(Foto(a, j, j + 1,
                            "Pasada " + (i + 1) + ": " + x + " > " + y + " → se intercambian las posiciones " + j + " y " + (j + 1)));
                    }
                }
                if (!huboCambio)        // si una pasada no cambió nada, ya está ordenado
                    break;
            }

            pasos.Add(Foto(a, -1, -1, "Arreglo ordenado"));
            return a;
        }

        /// <summary>SELECCIÓN: busca el menor del resto y lo coloca en su posición.</summary>
        public static int[] Seleccion(int[] original, List<PasoOrdenamiento> pasos)
        {
            int[] a = (int[])original.Clone();
            int n = a.Length;
            pasos.Add(Foto(a, -1, -1, "Arreglo original"));

            for (int i = 0; i < n - 1; i++)
            {
                int menor = i;
                for (int j = i + 1; j < n; j++)
                    if (a[j] < a[menor])
                        menor = j;

                if (menor != i)
                {
                    int x = a[i], y = a[menor];
                    a[i] = y;
                    a[menor] = x;
                    pasos.Add(Foto(a, i, menor,
                        "Posición " + i + ": el menor restante es " + y + " → se intercambia con " + x));
                }
            }

            pasos.Add(Foto(a, -1, -1, "Arreglo ordenado"));
            return a;
        }

        /// <summary>INSERCIÓN: toma cada elemento y lo inserta en la parte ya ordenada.</summary>
        public static int[] Insercion(int[] original, List<PasoOrdenamiento> pasos)
        {
            int[] a = (int[])original.Clone();
            int n = a.Length;
            pasos.Add(Foto(a, -1, -1, "Arreglo original"));

            for (int i = 1; i < n; i++)
            {
                int clave = a[i];
                int j = i - 1;

                while (j >= 0 && a[j] > clave)
                {
                    a[j + 1] = a[j];        // desplazamos a la derecha
                    j--;
                }
                a[j + 1] = clave;

                if (j + 1 != i)
                    pasos.Add(Foto(a, j + 1, i,
                        "Se inserta " + clave + " en la posición " + (j + 1) + " de la parte ordenada"));
            }

            pasos.Add(Foto(a, -1, -1, "Arreglo ordenado"));
            return a;
        }
    }
}
