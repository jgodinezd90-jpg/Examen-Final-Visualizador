using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ISB08_Visualizador.Algoritmos;

namespace ISB08_Visualizador.Modulos
{
    /// <summary>Módulo 6: Búsqueda lineal y binaria.</summary>
    public class ModuloBusqueda : ModuloBase
    {
        private readonly TextBox txtArreglo;
        private readonly TextBox txtBuscado;

        // Estado que se dibuja
        private int[] datosMostrados = new int[0];
        private ResultadoBusqueda ultimoResultado = null;
        private string ultimoMetodo = "";

        public ModuloBusqueda() : base("6. Búsqueda lineal y binaria",
            "Muestra las posiciones examinadas y el resultado. La búsqueda binaria exige que los datos estén ordenados.")
        {
            txtArreglo = AgregarCaja("Arreglo:", 220, "1, 3, 5, 8, 9");
            txtBuscado = AgregarCaja("Buscar:", 70, "");
            EnterEjecuta(txtBuscado, () => Buscar(false));

            AgregarBoton("Búsqueda lineal", Utilidades.Azul, (s, e) => Buscar(false));
            AgregarBoton("Búsqueda binaria", Utilidades.Azul, (s, e) => Buscar(true));
            AgregarBoton("Ordenar arreglo", Utilidades.Naranja, (s, e) => OrdenarArreglo());
            AgregarBoton("▶ Prueba obligatoria", Utilidades.Verde, (s, e) => PruebaObligatoria());
            AgregarBoton("Limpiar", Utilidades.Gris, (s, e) => Limpiar());

            // Mostrar el arreglo inicial desde el principio
            if (Utilidades.TryLeerNumeros(txtArreglo.Text, out int[] inicial, out string _))
                datosMostrados = inicial;
        }

        // Lee el arreglo y el valor buscado con validaciones
        private bool LeerEntradas(out int[] datos, out int buscado)
        {
            buscado = 0;
            if (!Utilidades.TryLeerNumeros(txtArreglo.Text, out datos, out string error))
            {
                Mensaje(error, false);
                return false;
            }
            if (!int.TryParse(txtBuscado.Text.Trim(), out buscado))
            {
                Mensaje("Escriba el número que desea buscar.", false);
                txtBuscado.Focus();
                return false;
            }
            return true;
        }

        private void Buscar(bool binaria)
        {
            if (!LeerEntradas(out int[] datos, out int buscado))
                return;

            // La binaria solo funciona con datos ordenados: se valida antes de buscar
            if (binaria && !Busqueda.EstaOrdenado(datos))
            {
                Escribir("Binaria: ERROR, el arreglo " + Utilidades.Formato(datos) + " NO está ordenado");
                Mensaje("La búsqueda binaria requiere datos ordenados. Use 'Ordenar arreglo' primero.", false);
                return;
            }

            EjecutarBusqueda(datos, buscado, binaria);
        }

        // Ejecuta, dibuja y escribe en el registro. Devuelve el resultado.
        private ResultadoBusqueda EjecutarBusqueda(int[] datos, int buscado, bool binaria)
        {
            ResultadoBusqueda r = binaria ? Busqueda.Binaria(datos, buscado) : Busqueda.Lineal(datos, buscado);
            string metodo = binaria ? "BINARIA" : "LINEAL";

            Escribir("--- Búsqueda " + metodo + " del " + buscado + " en " + Utilidades.Formato(datos) + " ---");
            foreach (string paso in r.Pasos)
                Escribir("   " + paso);
            Escribir("Posiciones examinadas: " + string.Join(", ", r.Examinadas) + "  (" + r.Examinadas.Count + " comparaciones)");
            Escribir(r.Encontrado
                ? "Resultado: encontrado en la posición (índice) " + r.Posicion
                : "Resultado: NO encontrado");
            Escribir("");

            datosMostrados = datos;
            ultimoResultado = r;
            ultimoMetodo = metodo;
            Mensaje(r.Encontrado
                ? "Búsqueda " + metodo + ": el " + buscado + " está en la posición " + r.Posicion + "."
                : "Búsqueda " + metodo + ": el " + buscado + " no se encontró.", r.Encontrado);
            lienzo.Invalidate();
            return r;
        }

        private void OrdenarArreglo()
        {
            if (!Utilidades.TryLeerNumeros(txtArreglo.Text, out int[] datos, out string error))
            {
                Mensaje(error, false);
                return;
            }

            // Se usa el ordenamiento propio del módulo 5 (burbuja)
            int[] ordenado = Ordenamiento.Burbuja(datos, new List<PasoOrdenamiento>());
            txtArreglo.Text = string.Join(", ", ordenado);
            datosMostrados = ordenado;
            ultimoResultado = null;
            Escribir("Arreglo ordenado: " + Utilidades.Formato(ordenado));
            Mensaje("Arreglo ordenado. Ya puede usar la búsqueda binaria.", true);
            lienzo.Invalidate();
        }

        /// <summary>Prueba del examen: con 1, 3, 5, 8, 9 buscar 8 y 7 con ambos métodos.</summary>
        private void PruebaObligatoria()
        {
            LimpiarRegistro();
            Escribir("=== PRUEBA OBLIGATORIA ===");
            txtArreglo.Text = "1, 3, 5, 8, 9";
            int[] datos = { 1, 3, 5, 8, 9 };

            ResultadoBusqueda l8 = EjecutarBusqueda(datos, 8, false);
            ResultadoBusqueda b8 = EjecutarBusqueda(datos, 8, true);
            ResultadoBusqueda l7 = EjecutarBusqueda(datos, 7, false);
            ResultadoBusqueda b7 = EjecutarBusqueda(datos, 7, true);

            bool ok = l8.Posicion == 3 && b8.Posicion == 3 && !l7.Encontrado && !b7.Encontrado;
            Escribir(ok ? "RESULTADO: CORRECTO (8 en la posición 3 con ambos; 7 no existe)" : "RESULTADO: INCORRECTO");
            Mensaje(ok ? "Prueba superada: 8 está en la posición 3 (ambos métodos) y 7 no se encontró." : "La prueba falló.", ok);
        }

        private void Limpiar()
        {
            LimpiarRegistro();
            ultimoResultado = null;
            if (Utilidades.TryLeerNumeros(txtArreglo.Text, out int[] datos, out string _))
                datosMostrados = datos;
            Mensaje("Registro limpiado.", true);
            lienzo.Invalidate();
        }

        // ---------------- Dibujo: casillas con índices ----------------

        protected override void Dibujar(Graphics g, Rectangle area)
        {
            using (var fuente = new Font("Segoe UI Semibold", 13f))
            using (var fuenteGrande = new Font("Segoe UI", 13f))
            {
                g.DrawString("BÚSQUEDA" + (ultimoMetodo.Length > 0 ? "  ·  " + ultimoMetodo : ""), fuenteGrande, Brushes.DimGray, 10, 8);

                int n = datosMostrados.Length;
                if (n == 0)
                {
                    Utilidades.TextoCentrado(g, "Escriba un arreglo para empezar", area, fuenteGrande, Brushes.Gray);
                    return;
                }

                int ancho = Math.Max(36, Math.Min(90, (area.Width - 60) / n - 6));
                int alto = 70;
                int total = n * (ancho + 6) - 6;
                int x0 = Math.Max(20, (area.Width - total) / 2);
                int y = area.Height / 2 - alto / 2;

                for (int i = 0; i < n; i++)
                {
                    var rect = new Rectangle(x0 + i * (ancho + 6), y, ancho, alto);

                    // Colores: verde = encontrado, amarillo = examinada, celeste = sin revisar
                    Color color = Utilidades.Celeste;
                    if (ultimoResultado != null)
                    {
                        if (ultimoResultado.Examinadas.Contains(i)) color = Color.FromArgb(255, 230, 140);
                        if (ultimoResultado.Posicion == i) color = Color.FromArgb(140, 205, 160);
                    }

                    using (var relleno = new SolidBrush(color))
                        g.FillRectangle(relleno, rect);
                    g.DrawRectangle(Pens.DimGray, rect);
                    Utilidades.TextoCentrado(g, datosMostrados[i].ToString(), rect, fuente, Brushes.Black);
                    Utilidades.TextoCentrado(g, i.ToString(), new Rectangle(rect.X, rect.Bottom + 4, rect.Width, 22), fuente, Brushes.Gray);
                }

                // Leyenda
                if (ultimoResultado != null)
                    g.DrawString("Verde = encontrado   ·   Amarillo = posición examinada   ·   Celeste = no revisada",
                        fuente, Brushes.DimGray, 10, area.Height - 34);
            }
        }
    }
}
