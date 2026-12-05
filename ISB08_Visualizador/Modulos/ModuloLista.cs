using System;
using System.Collections.Generic;
using System.Drawing;
using ISB08_Visualizador.Estructuras;

namespace ISB08_Visualizador.Modulos
{
    /// <summary>Módulo 3: Lista simplemente enlazada.</summary>
    public class ModuloLista : ModuloBase
    {
        private readonly ListaEnlazada lista = new ListaEnlazada();
        private readonly System.Windows.Forms.TextBox txtValor;

        public ModuloLista() : base("3. Lista enlazada simple",
            "Cada nodo guarda un valor y una referencia al siguiente. Operaciones: insertar, eliminar por valor y recorrer.")
        {
            txtValor = AgregarCaja("Valor (entero):", 100, "");
            EnterEjecuta(txtValor, Insertar);

            AgregarBoton("Insertar al final", Utilidades.Azul, (s, e) => Insertar());
            AgregarBoton("Eliminar por valor", Utilidades.Rojo, (s, e) => Eliminar());
            AgregarBoton("Recorrer / mostrar enlaces", Utilidades.Azul, (s, e) => Recorrer());
            AgregarBoton("▶ Prueba obligatoria", Utilidades.Verde, (s, e) => PruebaObligatoria());
            AgregarBoton("Limpiar todo", Utilidades.Gris, (s, e) => Limpiar());
        }

        // Lee el entero de la caja y valida
        private bool LeerValor(out int valor)
        {
            if (!int.TryParse(txtValor.Text.Trim(), out valor))
            {
                Mensaje("Escriba un número entero válido (ejemplo: 10).", false);
                txtValor.Focus();
                return false;
            }
            return true;
        }

        private void Insertar()
        {
            if (!LeerValor(out int valor))
                return;

            lista.Insertar(valor);
            Escribir("insertar(" + valor + ")  →  " + TextoLista());
            Mensaje("Se insertó " + valor + " al final. Nodos: " + lista.Cantidad, true);
            txtValor.Clear();
            txtValor.Focus();
            lienzo.Invalidate();
        }

        private void Eliminar()
        {
            if (!LeerValor(out int valor))
                return;

            // Control de valores inexistentes: EliminarPorValor devuelve false
            if (!lista.EliminarPorValor(valor))
            {
                Escribir("eliminar(" + valor + ")  →  ERROR: el valor no existe en la lista");
                Mensaje("El valor " + valor + " no existe en la lista.", false);
                return;
            }

            Escribir("eliminar(" + valor + ")  →  " + TextoLista());
            Mensaje("Se eliminó el nodo " + valor + ".", true);
            txtValor.Clear();
            lienzo.Invalidate();
        }

        private void Recorrer()
        {
            List<Nodo> nodos = lista.Recorrer();
            if (nodos.Count == 0)
            {
                Escribir("recorrer()  →  (lista vacía)");
                Mensaje("La lista está vacía.", false);
                return;
            }

            Escribir("recorrer()  →  nodos y enlaces:");
            foreach (Nodo n in nodos)
            {
                string sig = n.Siguiente == null ? "null (final de la lista)" : n.Siguiente.Valor.ToString();
                Escribir("   Nodo " + n.Valor + "  →  siguiente: " + sig);
            }
            Mensaje("Recorrido terminado: " + nodos.Count + " nodo(s).", true);
        }

        /// <summary>Prueba del examen: insertar 10, 20, 30 y eliminar 20. Debe verse 10 → 30 → null.</summary>
        private void PruebaObligatoria()
        {
            lista.Vaciar();
            LimpiarRegistro();
            Escribir("=== PRUEBA OBLIGATORIA ===");

            lista.Insertar(10); Escribir("insertar(10)  →  " + TextoLista());
            lista.Insertar(20); Escribir("insertar(20)  →  " + TextoLista());
            lista.Insertar(30); Escribir("insertar(30)  →  " + TextoLista());

            bool eliminado = lista.EliminarPorValor(20);
            Escribir("eliminar(20)  →  " + TextoLista());

            Escribir("Enlace de 10 → " + (lista.Cabeza.Siguiente == null ? "null" : lista.Cabeza.Siguiente.Valor.ToString()));
            Escribir("El último nodo apunta a null (final de la lista)");

            bool ok = eliminado
                      && lista.Cabeza.Valor == 10
                      && lista.Cabeza.Siguiente != null
                      && lista.Cabeza.Siguiente.Valor == 30
                      && lista.Cabeza.Siguiente.Siguiente == null;

            Escribir(ok ? "RESULTADO: CORRECTO (10 → 30 → null)" : "RESULTADO: INCORRECTO");
            Mensaje(ok ? "Prueba superada: 10 enlaza directamente con 30 y el final es null." : "La prueba falló.", ok);
            lienzo.Invalidate();
        }

        private void Limpiar()
        {
            lista.Vaciar();
            LimpiarRegistro();
            Mensaje("Lista vaciada.", true);
            lienzo.Invalidate();
        }

        // Texto como: 10 → 30 → null
        private string TextoLista()
        {
            var partes = new List<string>();
            foreach (Nodo n in lista.Recorrer())
                partes.Add(n.Valor.ToString());
            partes.Add("null");
            return string.Join(" → ", partes);
        }

        // ---------------- Dibujo ----------------

        protected override void Dibujar(Graphics g, Rectangle area)
        {
            List<Nodo> nodos = lista.Recorrer();
            using (var fuente = new Font("Segoe UI Semibold", 12f))
            using (var fuenteGrande = new Font("Segoe UI", 13f))
            using (var lapiz = new Pen(Color.DimGray, 2))
            {
                lapiz.EndCap = System.Drawing.Drawing2D.LineCap.ArrowAnchor;
                g.DrawString("LISTA ENLAZADA", fuenteGrande, Brushes.DimGray, 10, 8);

                if (nodos.Count == 0)
                {
                    Utilidades.TextoCentrado(g, "Lista vacía (cabeza = null)", area, fuenteGrande, Brushes.Gray);
                    return;
                }

                int anchoNodo = 100, altoNodo = 50, separacion = 55, altoFila = 120;
                int porFila = Math.Max(1, (area.Width - 40) / (anchoNodo + separacion));

                for (int i = 0; i < nodos.Count; i++)
                {
                    int fila = i / porFila;
                    int col = i % porFila;
                    int x = 25 + col * (anchoNodo + separacion);
                    int y = 70 + fila * altoFila;

                    // Parte del valor (ocupa 65 % de la caja) y parte del enlace (35 %)
                    int anchoValor = (int)(anchoNodo * 0.65);
                    var rectValor = new Rectangle(x, y, anchoValor, altoNodo);
                    var rectEnlace = new Rectangle(x + anchoValor, y, anchoNodo - anchoValor, altoNodo);

                    using (var relleno = new SolidBrush(i == 0 ? Utilidades.Naranja : Utilidades.Celeste))
                        g.FillRectangle(relleno, rectValor);
                    g.FillRectangle(Brushes.WhiteSmoke, rectEnlace);
                    g.DrawRectangle(Pens.DimGray, rectValor);
                    g.DrawRectangle(Pens.DimGray, rectEnlace);
                    Utilidades.TextoCentrado(g, nodos[i].Valor.ToString(), rectValor, fuente, Brushes.Black);

                    if (i == 0)
                        g.DrawString("CABEZA", fuente, Brushes.DarkOrange, x, y - 28);

                    // Punto de salida del enlace (centro de la parte derecha)
                    int sx = rectEnlace.X + rectEnlace.Width / 2;
                    int sy = y + altoNodo / 2;
                    g.FillEllipse(Brushes.DimGray, sx - 4, sy - 4, 8, 8);

                    bool esUltimo = i == nodos.Count - 1;
                    bool mismaFila = (i + 1) / porFila == fila;

                    if (!esUltimo && mismaFila)
                    {
                        // Flecha hacia el siguiente nodo
                        g.DrawLine(lapiz, sx, sy, x + anchoNodo + separacion - 3, sy);
                    }
                    else if (esUltimo)
                    {
                        // El último apunta a null
                        g.DrawLine(lapiz, sx, sy, x + anchoNodo + 28, sy);
                        g.DrawString("null", fuente, Brushes.Firebrick, x + anchoNodo + 30, sy - 12);
                    }
                    else
                    {
                        // Siguiente nodo en la fila de abajo: se indica con texto
                        g.DrawString("↓ sigue abajo", fuente, Brushes.DimGray, x + anchoNodo + 5, sy - 12);
                    }
                }
            }
        }
    }
}
