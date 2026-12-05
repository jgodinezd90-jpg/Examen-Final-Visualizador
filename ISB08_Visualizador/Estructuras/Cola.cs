using System;

namespace ISB08_Visualizador.Estructuras
{
    /// <summary>
    /// COLA (FIFO): el primer elemento en entrar es el primero en salir.
    /// Implementada con un arreglo circular propio (no usa Queue de .NET).
    /// </summary>
    public class Cola
    {
        private string[] datos = new string[4];
        private int frente = 0;      // posición del primer elemento
        private int cantidad = 0;    // cuántos elementos hay

        public int Cantidad { get { return cantidad; } }
        public bool EstaVacia { get { return cantidad == 0; } }

        /// <summary>ENCOLAR: agrega un elemento al final de la cola.</summary>
        public void Encolar(string valor)
        {
            if (cantidad == datos.Length)
                Crecer();

            int posicionFinal = (frente + cantidad) % datos.Length;
            datos[posicionFinal] = valor;
            cantidad++;
        }

        /// <summary>DESENCOLAR: retira y devuelve el elemento del frente.</summary>
        public string Desencolar()
        {
            if (EstaVacia)
                throw new InvalidOperationException("La cola está vacía.");

            string valor = datos[frente];
            datos[frente] = null;
            frente = (frente + 1) % datos.Length;
            cantidad--;
            return valor;
        }

        /// <summary>FRENTE: consulta el primer elemento sin retirarlo.</summary>
        public string Frente()
        {
            if (EstaVacia)
                throw new InvalidOperationException("La cola está vacía.");
            return datos[frente];
        }

        /// <summary>Copia los elementos del frente hacia el final (para mostrarlos).</summary>
        public string[] ComoArreglo()
        {
            string[] copia = new string[cantidad];
            for (int i = 0; i < cantidad; i++)
                copia[i] = datos[(frente + i) % datos.Length];
            return copia;
        }

        public void Vaciar()
        {
            datos = new string[4];
            frente = 0;
            cantidad = 0;
        }

        // Duplica el tamaño del arreglo reordenando los elementos desde el índice 0
        private void Crecer()
        {
            string[] nuevo = new string[datos.Length * 2];
            for (int i = 0; i < cantidad; i++)
                nuevo[i] = datos[(frente + i) % datos.Length];
            datos = nuevo;
            frente = 0;
        }
    }
}
