using System;
using System.Drawing;
using ISB08_Visualizador.Estructuras;

namespace ISB08_Visualizador.Modulos
{
    /// <summary>Módulo 1: Pila (LIFO).</summary>
    public class ModuloPila : ModuloBase
    {
        private readonly Pila pila = new Pila();
        private readonly System.Windows.Forms.TextBox txtValor;

        public ModuloPila() : base("1. Pila (LIFO)",
            "El último elemento en entrar es el primero en salir. Operaciones: push, pop, tope, mostrar y vacía.")
        {
            txtValor = AgregarCaja("Valor:", 120, "");
            EnterEjecuta(txtValor, Push);

            AgregarBoton("Push (insertar)", Utilidades.Azul, (s, e) => Push());
            AgregarBoton("Pop (retirar)", Utilidades.Azul, (s, e) => Pop());
            AgregarBoton("Ver tope", Utilidades.Azul, (s, e) => VerTope());
            AgregarBoton("¿Está vacía?", Utilidades.Azul, (s, e) => PreguntarVacia());
            AgregarBoton("Mostrar pila", Utilidades.Azul, (s, e) => Mostrar());
            AgregarBoton("▶ Prueba obligatoria", Utilidades.Verde, (s, e) => PruebaObligatoria());
            AgregarBoton("Limpiar todo", Utilidades.Gris, (s, e) => Limpiar());
        }

        private void Push()
        {
            string valor = txtValor.Text.Trim();
            if (valor.Length == 0)
            {
                Mensaje("Escriba un valor antes de hacer push.", false);
                return;
            }

            pila.Push(valor);
            Escribir("push(" + valor + ")  →  tope = " + pila.Peek());
            Mensaje("Se insertó '" + valor + "'. Elementos en la pila: " + pila.Cantidad, true);
            txtValor.Clear();
            txtValor.Focus();
            lienzo.Invalidate();
        }

        private void Pop()
        {
            if (pila.EstaVacia)
            {
                Escribir("pop()  →  ERROR: la pila está vacía");
                Mensaje("No se puede retirar: la pila está vacía.", false);
                return;
            }

            string sale = pila.Pop();
            string nuevoTope = pila.EstaVacia ? "(vacía)" : pila.Peek();
            Escribir("pop()  →  sale '" + sale + "'  |  nuevo tope = " + nuevoTope);
            Mensaje("Salió '" + sale + "'. Nuevo tope: " + nuevoTope, true);
            lienzo.Invalidate();
        }

        private void VerTope()
        {
            if (pila.EstaVacia)
            {
                Mensaje("La pila está vacía, no hay tope.", false);
                return;
            }
            Escribir("peek()  →  tope = " + pila.Peek());
            Mensaje("El tope es '" + pila.Peek() + "' (no se retiró).", true);
        }

        private void PreguntarVacia()
        {
            bool vacia = pila.EstaVacia;
            Escribir("estaVacia()  →  " + (vacia ? "SÍ" : "NO"));
            Mensaje(vacia ? "La pila está vacía." : "La pila tiene " + pila.Cantidad + " elemento(s).", true);
        }

        private void Mostrar()
        {
            string[] items = pila.ComoArreglo();
            if (items.Length == 0)
            {
                Escribir("mostrar()  →  (pila vacía)");
                return;
            }

            // Se muestra del tope hacia la base, como se vería la pila
            Escribir("mostrar()  →  tope → base:");
            for (int i = items.Length - 1; i >= 0; i--)
                Escribir("   " + items[i] + (i == items.Length - 1 ? "   ← tope" : ""));
        }

        /// <summary>Prueba del examen: insertar A, B, C y retirar uno. Debe salir C y quedar B en el tope.</summary>
        private void PruebaObligatoria()
        {
            pila.Vaciar();
            LimpiarRegistro();
            Escribir("=== PRUEBA OBLIGATORIA ===");

            pila.Push("A"); Escribir("push(A)  →  tope = A");
            pila.Push("B"); Escribir("push(B)  →  tope = B");
            pila.Push("C"); Escribir("push(C)  →  tope = C");

            string sale = pila.Pop();
            string tope = pila.Peek();
            Escribir("pop()    →  sale '" + sale + "'");
            Escribir("peek()   →  el tope ahora es '" + tope + "'");

            bool ok = sale == "C" && tope == "B";
            Escribir(ok ? "RESULTADO: CORRECTO (salió C y B quedó en el tope)" : "RESULTADO: INCORRECTO");
            Mensaje(ok ? "Prueba superada: salió C y B quedó en el tope." : "La prueba falló.", ok);
            lienzo.Invalidate();
        }

        private void Limpiar()
        {
            pila.Vaciar();
            LimpiarRegistro();
            Mensaje("Pila vaciada.", true);
            lienzo.Invalidate();
        }

        // ---------------- Dibujo ----------------

        protected override void Dibujar(Graphics g, Rectangle area)
        {
            string[] items = pila.ComoArreglo();
            using (var fuente = new Font("Segoe UI Semibold", 12f))
            using (var fuenteGrande = new Font("Segoe UI", 13f))
            {
                g.DrawString("PILA (vista lateral)", fuenteGrande, Brushes.DimGray, 10, 8);

                int ancho = 190;
                int x = (area.Width - ancho) / 2;
                int yBase = area.Height - 30;

                // Altura de cada caja: se achica si hay muchos elementos
                int alto = 44;
                if (items.Length > 0)
                    alto = Math.Max(14, Math.Min(44, (area.Height - 90) / items.Length - 4));

                using (var lapiz = new Pen(Color.Gray, 4))
                    g.DrawLine(lapiz, x - 25, yBase, x + ancho + 25, yBase);

                if (items.Length == 0)
                {
                    Utilidades.TextoCentrado(g, "Pila vacía", new Rectangle(x, yBase - 60, ancho, 40), fuenteGrande, Brushes.Gray);
                    return;
                }

                for (int i = 0; i < items.Length; i++)
                {
                    int y = yBase - (i + 1) * (alto + 4);
                    bool esTope = i == items.Length - 1;
                    var rect = new Rectangle(x, y, ancho, alto);

                    using (var relleno = new SolidBrush(esTope ? Utilidades.Naranja : Utilidades.Celeste))
                        g.FillRectangle(relleno, rect);
                    g.DrawRectangle(Pens.DimGray, rect);
                    Utilidades.TextoCentrado(g, items[i], rect, fuente, Brushes.Black);

                    if (esTope)
                    {
                        g.DrawString("← TOPE", fuente, Brushes.DarkOrange, x + ancho + 10, y + Math.Max(0, (alto - 20) / 2));
                    }
                    if (i == 0)
                    {
                        g.DrawString("BASE", fuente, Brushes.Gray, x - 70, y + Math.Max(0, (alto - 20) / 2));
                    }
                }
            }
        }
    }
}
