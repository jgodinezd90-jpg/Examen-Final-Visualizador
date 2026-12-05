using System;
using System.Drawing;
using ISB08_Visualizador.Estructuras;

namespace ISB08_Visualizador.Modulos
{
    /// <summary>Módulo 2: Cola (FIFO).</summary>
    public class ModuloCola : ModuloBase
    {
        private readonly Cola cola = new Cola();
        private readonly System.Windows.Forms.TextBox txtValor;

        public ModuloCola() : base("2. Cola (FIFO)",
            "El primer elemento en entrar es el primero en salir. Operaciones: encolar, desencolar, frente, mostrar y vacía.")
        {
            txtValor = AgregarCaja("Valor:", 120, "");
            EnterEjecuta(txtValor, Encolar);

            AgregarBoton("Encolar", Utilidades.Azul, (s, e) => Encolar());
            AgregarBoton("Desencolar (atender)", Utilidades.Azul, (s, e) => Desencolar());
            AgregarBoton("Ver frente", Utilidades.Azul, (s, e) => VerFrente());
            AgregarBoton("¿Está vacía?", Utilidades.Azul, (s, e) => PreguntarVacia());
            AgregarBoton("Mostrar cola", Utilidades.Azul, (s, e) => Mostrar());
            AgregarBoton("▶ Prueba obligatoria", Utilidades.Verde, (s, e) => PruebaObligatoria());
            AgregarBoton("Limpiar todo", Utilidades.Gris, (s, e) => Limpiar());
        }

        private void Encolar()
        {
            string valor = txtValor.Text.Trim();
            if (valor.Length == 0)
            {
                Mensaje("Escriba un valor antes de encolar.", false);
                return;
            }

            cola.Encolar(valor);
            Escribir("encolar(" + valor + ")  →  frente = " + cola.Frente());
            Mensaje("Se encoló '" + valor + "'. Elementos en la cola: " + cola.Cantidad, true);
            txtValor.Clear();
            txtValor.Focus();
            lienzo.Invalidate();
        }

        private void Desencolar()
        {
            if (cola.EstaVacia)
            {
                Escribir("desencolar()  →  ERROR: la cola está vacía");
                Mensaje("No se puede atender: la cola está vacía.", false);
                return;
            }

            string sale = cola.Desencolar();
            string nuevoFrente = cola.EstaVacia ? "(vacía)" : cola.Frente();
            Escribir("desencolar()  →  sale '" + sale + "'  |  nuevo frente = " + nuevoFrente);
            Mensaje("Salió '" + sale + "'. Nuevo frente: " + nuevoFrente, true);
            lienzo.Invalidate();
        }

        private void VerFrente()
        {
            if (cola.EstaVacia)
            {
                Mensaje("La cola está vacía, no hay frente.", false);
                return;
            }
            Escribir("frente()  →  " + cola.Frente());
            Mensaje("El frente es '" + cola.Frente() + "' (no se retiró).", true);
        }

        private void PreguntarVacia()
        {
            bool vacia = cola.EstaVacia;
            Escribir("estaVacia()  →  " + (vacia ? "SÍ" : "NO"));
            Mensaje(vacia ? "La cola está vacía." : "La cola tiene " + cola.Cantidad + " elemento(s).", true);
        }

        private void Mostrar()
        {
            string[] items = cola.ComoArreglo();
            if (items.Length == 0)
            {
                Escribir("mostrar()  →  (cola vacía)");
                return;
            }
            Escribir("mostrar()  →  frente → final:  " + string.Join("  →  ", items));
        }

        /// <summary>Prueba del examen: encolar A, B, C y atender uno. Debe salir A y quedar B en el frente.</summary>
        private void PruebaObligatoria()
        {
            cola.Vaciar();
            LimpiarRegistro();
            Escribir("=== PRUEBA OBLIGATORIA ===");

            cola.Encolar("A"); Escribir("encolar(A)  →  frente = A");
            cola.Encolar("B"); Escribir("encolar(B)  →  frente = A");
            cola.Encolar("C"); Escribir("encolar(C)  →  frente = A");

            string sale = cola.Desencolar();
            string frente = cola.Frente();
            Escribir("desencolar()  →  sale '" + sale + "'");
            Escribir("frente()      →  el frente ahora es '" + frente + "'");

            bool ok = sale == "A" && frente == "B";
            Escribir(ok ? "RESULTADO: CORRECTO (salió A y B quedó en el frente)" : "RESULTADO: INCORRECTO");
            Mensaje(ok ? "Prueba superada: salió A y B quedó en el frente." : "La prueba falló.", ok);
            lienzo.Invalidate();
        }

        private void Limpiar()
        {
            cola.Vaciar();
            LimpiarRegistro();
            Mensaje("Cola vaciada.", true);
            lienzo.Invalidate();
        }

        // ---------------- Dibujo ----------------

        protected override void Dibujar(Graphics g, Rectangle area)
        {
            string[] items = cola.ComoArreglo();
            using (var fuente = new Font("Segoe UI Semibold", 12f))
            using (var fuenteGrande = new Font("Segoe UI", 13f))
            {
                g.DrawString("COLA (se atiende de izquierda a derecha)", fuenteGrande, Brushes.DimGray, 10, 8);

                int alto = 60;
                int y = area.Height / 2 - alto / 2;

                if (items.Length == 0)
                {
                    Utilidades.TextoCentrado(g, "Cola vacía", new Rectangle(0, y, area.Width, alto), fuenteGrande, Brushes.Gray);
                    return;
                }

                // El ancho de cada caja se ajusta para que quepan todas
                int ancho = Math.Max(40, Math.Min(110, (area.Width - 60) / items.Length - 8));
                int total = items.Length * (ancho + 8) - 8;
                int x = Math.Max(20, (area.Width - total) / 2);

                for (int i = 0; i < items.Length; i++)
                {
                    var rect = new Rectangle(x + i * (ancho + 8), y, ancho, alto);
                    bool esFrente = i == 0;
                    bool esFinal = i == items.Length - 1;

                    using (var relleno = new SolidBrush(esFrente ? Utilidades.Naranja : Utilidades.Celeste))
                        g.FillRectangle(relleno, rect);
                    g.DrawRectangle(Pens.DimGray, rect);
                    Utilidades.TextoCentrado(g, items[i], rect, fuente, Brushes.Black);

                    if (esFrente)
                        Utilidades.TextoCentrado(g, "FRENTE", new Rectangle(rect.X - 10, rect.Bottom + 6, rect.Width + 20, 24), fuente, Brushes.DarkOrange);
                    if (esFinal)
                        Utilidades.TextoCentrado(g, "FINAL", new Rectangle(rect.X - 10, rect.Y - 30, rect.Width + 20, 24), fuente, Brushes.SteelBlue);
                }
            }
        }
    }
}
