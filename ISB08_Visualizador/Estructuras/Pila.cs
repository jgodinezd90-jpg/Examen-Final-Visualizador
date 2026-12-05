using System;

namespace ISB08_Visualizador.Estructuras
{
    /// <summary>
    /// PILA (LIFO): el último elemento en entrar es el primero en salir.
    /// Implementada con un arreglo propio y un índice "tope" (no usa Stack de .NET).
    /// </summary>
    public class Pila
    {
        private string[] datos = new string[4];
        private int tope = -1;               // -1 significa pila vacía

        public int Cantidad { get { return tope + 1; } }
        public bool EstaVacia { get { return tope == -1; } }

        /// <summary>PUSH: inserta un elemento encima de la pila.</summary>
        public void Push(string valor)
        {
            // Si el arreglo se llenó, lo hacemos más grande
            if (tope == datos.Length - 1)
                Array.Resize(ref datos, datos.Length * 2);

            tope++;
            datos[tope] = valor;
        }

        /// <summary>POP: retira y devuelve el elemento del tope.</summary>
        public string Pop()
        {
            if (EstaVacia)
                throw new InvalidOperationException("La pila está vacía.");

            string valor = datos[tope];
            datos[tope] = null;
            tope--;
            return valor;
        }

        /// <summary>PEEK: consulta el tope sin retirarlo.</summary>
        public string Peek()
        {
            if (EstaVacia)
                throw new InvalidOperationException("La pila está vacía.");
            return datos[tope];
        }

        /// <summary>Copia los elementos de la base hacia el tope (para mostrarlos).</summary>
        public string[] ComoArreglo()
        {
            string[] copia = new string[Cantidad];
            for (int i = 0; i < Cantidad; i++)
                copia[i] = datos[i];
            return copia;
        }

        public void Vaciar()
        {
            datos = new string[4];
            tope = -1;
        }
    }
}
