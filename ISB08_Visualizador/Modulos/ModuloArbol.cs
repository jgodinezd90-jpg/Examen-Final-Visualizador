using System;
using System.Collections.Generic;
using System.Drawing;
using ISB08_Visualizador.Estructuras;

namespace ISB08_Visualizador.Modulos
{
    /// <summary>Módulo 4: Árbol binario de búsqueda con recorrido inorden recursivo.</summary>
    public class ModuloArbol : ModuloBase
    {
        private readonly ArbolBinario arbol = new ArbolBinario();
        private readonly System.Windows.Forms.TextBox txtValor;

        public ModuloArbol() : base("4. Árbol binario de búsqueda",
            "Menores a la izquierda, mayores a la derecha. Duplicados: no se insertan (se avisa al usuario). Recorrido inorden recursivo.")
        {
            txtValor = AgregarCaja("Número:", 100, "");
            EnterEjecuta(txtValor, Insertar);

            AgregarBoton("Insertar", Utilidades.Azul, (s, e) => Insertar());
            AgregarBoton("Mostrar nodos y ramas", Utilidades.Azul, (s, e) => MostrarRamas());
            AgregarBoton("Recorrido inorden", Utilidades.Azul, (s, e) => MostrarInorden());
            AgregarBoton("▶ Prueba obligatoria", Utilidades.Verde, (s, e) => PruebaObligatoria());
            AgregarBoton("Limpiar todo", Utilidades.Gris, (s, e) => Limpiar());
        }

        private void Insertar()
        {
            if (!int.TryParse(txtValor.Text.Trim(), out int valor))
            {
                Mensaje("Escriba un número entero válido (ejemplo: 50).", false);
                txtValor.Focus();
                return;
            }

            if (arbol.Insertar(valor))
            {
                Escribir("insertar(" + valor + ")  →  nodos: " + arbol.Cantidad);
                Mensaje("Se insertó " + valor + " en el árbol.", true);
            }
            else
            {
                Escribir("insertar(" + valor + ")  →  DUPLICADO, no se inserta");
                Mensaje("El valor " + valor + " ya existe: los duplicados no se insertan.", false);
            }

            txtValor.Clear();
            txtValor.Focus();
            lienzo.Invalidate();
        }

        private void MostrarRamas()
        {
            if (arbol.Raiz == null)
            {
                Mensaje("El árbol está vacío.", false);
                return;
            }
            Escribir("Nodos y ramas (raíz primero):");
            foreach (string linea in arbol.DescribirRamas())
                Escribir("   " + linea);
            Mensaje("Se mostraron " + arbol.Cantidad + " nodo(s) con sus ramas.", true);
        }

        private void MostrarInorden()
        {
            if (arbol.Raiz == null)
            {
                Mensaje("El árbol está vacío.", false);
                return;
            }
            Escribir("Inorden: " + string.Join(", ", arbol.Inorden()));
            Mensaje("Inorden: " + string.Join(", ", arbol.Inorden()), true);
        }

        /// <summary>Prueba del examen: insertar 50, 30, 70, 20, 40. Inorden esperado: 20, 30, 40, 50, 70.</summary>
        private void PruebaObligatoria()
        {
            arbol.Vaciar();
            LimpiarRegistro();
            Escribir("=== PRUEBA OBLIGATORIA ===");

            int[] valores = { 50, 30, 70, 20, 40 };
            foreach (int v in valores)
            {
                arbol.Insertar(v);
                Escribir("insertar(" + v + ")");
            }

            Escribir("");
            Escribir("Nodos y ramas:");
            foreach (string linea in arbol.DescribirRamas())
                Escribir("   " + linea);

            string inorden = string.Join(", ", arbol.Inorden());
            Escribir("");
            Escribir("Inorden: " + inorden);

            bool ok = inorden == "20, 30, 40, 50, 70";
            Escribir(ok ? "RESULTADO: CORRECTO" : "RESULTADO: INCORRECTO");
            Mensaje(ok ? "Prueba superada. Inorden: " + inorden : "La prueba falló.", ok);
            lienzo.Invalidate();
        }

        private void Limpiar()
        {
            arbol.Vaciar();
            LimpiarRegistro();
            Mensaje("Árbol vaciado.", true);
            lienzo.Invalidate();
        }

        // ---------------- Dibujo ----------------

        // Calcula la posición de cada nodo: x según el orden inorden, y según la profundidad
        private void Posicionar(NodoArbol nodo, int profundidad, ref int contador,
                                Dictionary<NodoArbol, Point> posiciones, int pasoX, int pasoY, int margenX)
        {
            if (nodo == null)
                return;

            Posicionar(nodo.Izq, profundidad + 1, ref contador, posiciones, pasoX, pasoY, margenX);
            posiciones[nodo] = new Point(margenX + contador * pasoX, 70 + profundidad * pasoY);
            contador++;
            Posicionar(nodo.Der, profundidad + 1, ref contador, posiciones, pasoX, pasoY, margenX);
        }

        protected override void Dibujar(Graphics g, Rectangle area)
        {
            using (var fuente = new Font("Segoe UI Semibold", 12f))
            using (var fuenteGrande = new Font("Segoe UI", 13f))
            {
                g.DrawString("ÁRBOL BINARIO DE BÚSQUEDA", fuenteGrande, Brushes.DimGray, 10, 8);

                if (arbol.Raiz == null)
                {
                    Utilidades.TextoCentrado(g, "Árbol vacío", area, fuenteGrande, Brushes.Gray);
                    return;
                }

                int pasoX = Math.Max(26, Math.Min(80, (area.Width - 80) / Math.Max(arbol.Cantidad - 1, 1)));
                int pasoY = 75;
                int margenX = 40;
                int contador = 0;
                var posiciones = new Dictionary<NodoArbol, Point>();
                Posicionar(arbol.Raiz, 0, ref contador, posiciones, pasoX, pasoY, margenX);

                // Primero las ramas (líneas) para que queden detrás de los círculos
                using (var lapiz = new Pen(Color.DimGray, 2))
                {
                    foreach (var par in posiciones)
                    {
                        if (par.Key.Izq != null)
                            g.DrawLine(lapiz, par.Value, posiciones[par.Key.Izq]);
                        if (par.Key.Der != null)
                            g.DrawLine(lapiz, par.Value, posiciones[par.Key.Der]);
                    }
                }

                // Luego los nodos
                int radio = 20;
                foreach (var par in posiciones)
                {
                    var centro = par.Value;
                    var rect = new Rectangle(centro.X - radio, centro.Y - radio, radio * 2, radio * 2);
                    bool esRaiz = par.Key == arbol.Raiz;

                    using (var relleno = new SolidBrush(esRaiz ? Utilidades.Naranja : Utilidades.Celeste))
                        g.FillEllipse(relleno, rect);
                    g.DrawEllipse(Pens.DimGray, rect);
                    Utilidades.TextoCentrado(g, par.Key.Valor.ToString(), rect, fuente, Brushes.Black);
                }
            }
        }
    }
}
