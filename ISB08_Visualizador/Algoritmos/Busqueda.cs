using System.Collections.Generic;

namespace ISB08_Visualizador.Algoritmos
{
    /// <summary>Resultado de una búsqueda: posición, posiciones revisadas y explicación.</summary>
    public class ResultadoBusqueda
    {
        public int Posicion = -1;                                    // -1 = no encontrado
        public List<int> Examinadas = new List<int>();               // índices que se revisaron
        public List<string> Pasos = new List<string>();              // texto de cada comparación
        public bool Encontrado { get { return Posicion >= 0; } }
    }

    /// <summary>Búsqueda lineal y binaria escritas a mano.</summary>
    public static class Busqueda
    {
        /// <summary>LINEAL: revisa posición por posición desde el inicio.</summary>
        public static ResultadoBusqueda Lineal(int[] a, int buscado)
        {
            var r = new ResultadoBusqueda();

            for (int i = 0; i < a.Length; i++)
            {
                r.Examinadas.Add(i);

                if (a[i] == buscado)
                {
                    r.Posicion = i;
                    r.Pasos.Add("Posición " + i + ": " + a[i] + " = " + buscado + " → ¡encontrado!");
                    return r;
                }
                r.Pasos.Add("Posición " + i + ": " + a[i] + " ≠ " + buscado);
            }
            return r;
        }

        /// <summary>Indica si el arreglo está ordenado de menor a mayor.</summary>
        public static bool EstaOrdenado(int[] a)
        {
            for (int i = 0; i < a.Length - 1; i++)
                if (a[i] > a[i + 1])
                    return false;
            return true;
        }

        /// <summary>BINARIA: revisa el medio y descarta la mitad donde no puede estar (requiere orden).</summary>
        public static ResultadoBusqueda Binaria(int[] a, int buscado)
        {
            var r = new ResultadoBusqueda();
            int bajo = 0;
            int alto = a.Length - 1;

            while (bajo <= alto)
            {
                int medio = (bajo + alto) / 2;
                r.Examinadas.Add(medio);

                if (a[medio] == buscado)
                {
                    r.Posicion = medio;
                    r.Pasos.Add("Posición " + medio + " (rango " + bajo + "-" + alto + "): " + a[medio] + " = " + buscado + " → ¡encontrado!");
                    return r;
                }
                else if (a[medio] < buscado)
                {
                    r.Pasos.Add("Posición " + medio + " (rango " + bajo + "-" + alto + "): " + a[medio] + " < " + buscado + " → se descarta la mitad izquierda");
                    bajo = medio + 1;
                }
                else
                {
                    r.Pasos.Add("Posición " + medio + " (rango " + bajo + "-" + alto + "): " + a[medio] + " > " + buscado + " → se descarta la mitad derecha");
                    alto = medio - 1;
                }
            }
            return r;
        }
    }
}
