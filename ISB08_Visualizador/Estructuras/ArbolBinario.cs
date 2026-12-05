using System.Collections.Generic;

namespace ISB08_Visualizador.Estructuras
{
    /// <summary>Nodo del árbol: valor + rama izquierda + rama derecha.</summary>
    public class NodoArbol
    {
        public int Valor;
        public NodoArbol Izq;
        public NodoArbol Der;

        public NodoArbol(int valor)
        {
            Valor = valor;
        }
    }

    /// <summary>
    /// ÁRBOL BINARIO DE BÚSQUEDA (ABB).
    /// Menores a la izquierda, mayores a la derecha.
    /// DUPLICADOS: no se permiten; si el valor ya existe, no se inserta.
    /// </summary>
    public class ArbolBinario
    {
        public NodoArbol Raiz { get; private set; }
        public int Cantidad { get; private set; }

        /// <summary>Inserta un número. Devuelve false si estaba repetido.</summary>
        public bool Insertar(int valor)
        {
            bool insertado = false;
            Raiz = InsertarRec(Raiz, valor, ref insertado);
            if (insertado)
                Cantidad++;
            return insertado;
        }

        // Inserción recursiva
        private NodoArbol InsertarRec(NodoArbol nodo, int valor, ref bool insertado)
        {
            if (nodo == null)                       // caso base: encontramos el hueco
            {
                insertado = true;
                return new NodoArbol(valor);
            }

            if (valor < nodo.Valor)
                nodo.Izq = InsertarRec(nodo.Izq, valor, ref insertado);
            else if (valor > nodo.Valor)
                nodo.Der = InsertarRec(nodo.Der, valor, ref insertado);
            // si es igual: duplicado, no se hace nada

            return nodo;
        }

        /// <summary>Recorrido INORDEN (izquierda, raíz, derecha) con recursividad.</summary>
        public List<int> Inorden()
        {
            var resultado = new List<int>();
            InordenRec(Raiz, resultado);
            return resultado;
        }

        private void InordenRec(NodoArbol nodo, List<int> resultado)
        {
            if (nodo == null)                // CASO BASE: rama vacía, se detiene
                return;

            InordenRec(nodo.Izq, resultado); // 1) toda la rama izquierda
            resultado.Add(nodo.Valor);       // 2) la raíz
            InordenRec(nodo.Der, resultado); // 3) toda la rama derecha
        }

        /// <summary>Describe cada nodo con sus ramas (preorden), para mostrarlo en texto.</summary>
        public List<string> DescribirRamas()
        {
            var lineas = new List<string>();
            DescribirRec(Raiz, lineas);
            return lineas;
        }

        private void DescribirRec(NodoArbol nodo, List<string> lineas)
        {
            if (nodo == null)
                return;

            string izq = nodo.Izq == null ? "-" : nodo.Izq.Valor.ToString();
            string der = nodo.Der == null ? "-" : nodo.Der.Valor.ToString();
            lineas.Add("Nodo " + nodo.Valor + "  →  izq: " + izq + " | der: " + der);

            DescribirRec(nodo.Izq, lineas);
            DescribirRec(nodo.Der, lineas);
        }

        public void Vaciar()
        {
            Raiz = null;
            Cantidad = 0;
        }
    }
}
