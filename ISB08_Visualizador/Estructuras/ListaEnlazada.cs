using System.Collections.Generic;

namespace ISB08_Visualizador.Estructuras
{
    /// <summary>Un nodo guarda un valor y la referencia al siguiente nodo.</summary>
    public class Nodo
    {
        public int Valor;
        public Nodo Siguiente;     // null = no hay más nodos

        public Nodo(int valor)
        {
            Valor = valor;
            Siguiente = null;
        }
    }

    /// <summary>
    /// LISTA SIMPLEMENTE ENLAZADA (no usa LinkedList de .NET).
    /// </summary>
    public class ListaEnlazada
    {
        public Nodo Cabeza { get; private set; }
        public int Cantidad { get; private set; }

        /// <summary>Inserta un nuevo nodo al final de la lista.</summary>
        public void Insertar(int valor)
        {
            Nodo nuevo = new Nodo(valor);

            if (Cabeza == null)
            {
                Cabeza = nuevo;                 // lista vacía: el nuevo es la cabeza
            }
            else
            {
                Nodo actual = Cabeza;
                while (actual.Siguiente != null)    // avanzamos hasta el último nodo
                    actual = actual.Siguiente;
                actual.Siguiente = nuevo;           // el último apunta al nuevo
            }
            Cantidad++;
        }

        /// <summary>
        /// Elimina el primer nodo con ese valor.
        /// Devuelve false si el valor no existe (así se controla el error).
        /// </summary>
        public bool EliminarPorValor(int valor)
        {
            if (Cabeza == null)
                return false;

            // Caso 1: el nodo a eliminar es la cabeza
            if (Cabeza.Valor == valor)
            {
                Cabeza = Cabeza.Siguiente;
                Cantidad--;
                return true;
            }

            // Caso 2: buscamos el nodo ANTERIOR al que se quiere eliminar
            Nodo anterior = Cabeza;
            while (anterior.Siguiente != null && anterior.Siguiente.Valor != valor)
                anterior = anterior.Siguiente;

            if (anterior.Siguiente == null)
                return false;                       // no se encontró

            // El enlace clave: el anterior "salta" al nodo eliminado
            anterior.Siguiente = anterior.Siguiente.Siguiente;
            Cantidad--;
            return true;
        }

        /// <summary>Recorre la lista desde la cabeza y devuelve los nodos en orden.</summary>
        public List<Nodo> Recorrer()
        {
            var nodos = new List<Nodo>();
            Nodo actual = Cabeza;
            while (actual != null)
            {
                nodos.Add(actual);
                actual = actual.Siguiente;
            }
            return nodos;
        }

        public void Vaciar()
        {
            Cabeza = null;
            Cantidad = 0;
        }
    }
}
