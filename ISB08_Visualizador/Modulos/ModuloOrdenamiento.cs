using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ISB08_Visualizador.Algoritmos;

namespace ISB08_Visualizador.Modulos
{
    /// <summary>Módulo 5: Ordenamiento (burbuja, selección o inserción) paso a paso.</summary>
    public class ModuloOrdenamiento : ModuloBase
    {
        private readonly TextBox txtNumeros;
        private readonly ComboBox cmbAlgoritmo;

        private List<PasoOrdenamiento> pasos = new List<PasoOrdenamiento>();
        private int pasoActual = -1;            // paso que se está mostrando en el lienzo
        private string textoPreparado = "";     // para saber si hay que recalcular
        private string algoritmoPreparado = "";

        public ModuloOrdenamiento() : base("5. Ordenamiento",
            "Algoritmos escritos a mano (sin Array.Sort). Muestra el arreglo original, los pasos intermedios y el resultado ascendente.")
        {
            txtNumeros = AgregarCaja("Números:", 220, "8, 3, 5, 1, 9");
            EnterEjecuta(txtNumeros, OrdenarTodo);

            var lbl = new Label();
            lbl.Text = "Algoritmo:";
            lbl.AutoSize = true;
            lbl.Margin = new Padding(6, 10, 2, 0);
            barra.Controls.Add(lbl);

            cmbAlgoritmo = new ComboBox();
            cmbAlgoritmo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAlgoritmo.Items.AddRange(new object[] { "Burbuja", "Selección", "Inserción" });
            cmbAlgoritmo.SelectedIndex = 0;
            cmbAlgoritmo.Width = 110;
            cmbAlgoritmo.Margin = new Padding(2, 6, 8, 0);
            barra.Controls.Add(cmbAlgoritmo);

            AgregarBoton("Ordenar (todo el proceso)", Utilidades.Azul, (s, e) => OrdenarTodo());
            AgregarBoton("Siguiente paso ▶", Utilidades.Azul, (s, e) => SiguientePaso());
            AgregarBoton("Reiniciar", Utilidades.Gris, (s, e) => Reiniciar());
            AgregarBoton("▶ Prueba obligatoria", Utilidades.Verde, (s, e) => PruebaObligatoria());
        }

        // Calcula todos los pasos del algoritmo elegido. Devuelve false si hay datos inválidos.
        private bool Preparar(out int[] resultado)
        {
            resultado = null;

            if (!Utilidades.TryLeerNumeros(txtNumeros.Text, out int[] numeros, out string error))
            {
                Mensaje(error, false);
                return false;
            }

            pasos = new List<PasoOrdenamiento>();
            string algoritmo = cmbAlgoritmo.SelectedItem.ToString();

            switch (algoritmo)
            {
                case "Selección": resultado = Ordenamiento.Seleccion(numeros, pasos); break;
                case "Inserción": resultado = Ordenamiento.Insercion(numeros, pasos); break;
                default:          resultado = Ordenamiento.Burbuja(numeros, pasos); break;
            }

            textoPreparado = txtNumeros.Text;
            algoritmoPreparado = algoritmo;
            pasoActual = 0;
            return true;
        }

        /// <summary>Ejecuta el algoritmo completo y escribe todos los pasos en el registro.</summary>
        private void OrdenarTodo()
        {
            if (!Preparar(out int[] resultado))
                return;

            LimpiarRegistro();
            Escribir("Algoritmo: " + algoritmoPreparado);
            Escribir("Original:  " + Utilidades.Formato(pasos[0].Estado));
            Escribir("");

            for (int i = 1; i < pasos.Count - 1; i++)
                Escribir(i + ". " + pasos[i].Texto + "\n      " + Utilidades.Formato(pasos[i].Estado));

            Escribir("");
            Escribir("Resultado: " + Utilidades.Formato(resultado));

            pasoActual = pasos.Count - 1;
            Mensaje("Ordenado: " + Utilidades.Formato(resultado), true);
            lienzo.Invalidate();
        }

        /// <summary>Avanza de a un paso para ver el proceso en el lienzo.</summary>
        private void SiguientePaso()
        {
            bool hayQueRecalcular = pasos.Count == 0
                                    || txtNumeros.Text != textoPreparado
                                    || cmbAlgoritmo.SelectedItem.ToString() != algoritmoPreparado;

            if (hayQueRecalcular)
            {
                if (!Preparar(out int[] _))
                    return;
                LimpiarRegistro();
                Escribir("Algoritmo: " + algoritmoPreparado);
                Escribir("Original:  " + Utilidades.Formato(pasos[0].Estado));
                Mensaje("Paso 0: arreglo original. Presione 'Siguiente paso' para continuar.", true);
                lienzo.Invalidate();
                return;
            }

            if (pasoActual >= pasos.Count - 1)
            {
                Mensaje("Ya se mostraron todos los pasos. Use 'Reiniciar' para empezar de nuevo.", true);
                return;
            }

            pasoActual++;
            PasoOrdenamiento p = pasos[pasoActual];
            Escribir(pasoActual + ". " + p.Texto + "  →  " + Utilidades.Formato(p.Estado));
            Mensaje(p.Texto, true);
            lienzo.Invalidate();
        }

        private void Reiniciar()
        {
            pasos = new List<PasoOrdenamiento>();
            pasoActual = -1;
            textoPreparado = "";
            LimpiarRegistro();
            Mensaje("Reiniciado. Escriba números y presione Ordenar.", true);
            lienzo.Invalidate();
        }

        /// <summary>Prueba del examen: ordenar 8, 3, 5, 1, 9 → 1, 3, 5, 8, 9.</summary>
        private void PruebaObligatoria()
        {
            txtNumeros.Text = "8, 3, 5, 1, 9";
            OrdenarTodo();

            int[] ultimo = pasos[pasos.Count - 1].Estado;
            bool ok = Utilidades.Formato(ultimo) == "[1, 3, 5, 8, 9]";
            Escribir(ok ? "RESULTADO: CORRECTO" : "RESULTADO: INCORRECTO");
            Mensaje(ok ? "Prueba superada: 1, 3, 5, 8, 9" : "La prueba falló.", ok);
        }

        // ---------------- Dibujo: barras proporcionales ----------------

        protected override void Dibujar(Graphics g, Rectangle area)
        {
            using (var fuente = new Font("Segoe UI Semibold", 12f))
            using (var fuenteGrande = new Font("Segoe UI", 13f))
            {
                g.DrawString("ORDENAMIENTO", fuenteGrande, Brushes.DimGray, 10, 8);

                if (pasos.Count == 0 || pasoActual < 0)
                {
                    Utilidades.TextoCentrado(g, "Escriba números y presione 'Ordenar'", area, fuenteGrande, Brushes.Gray);
                    return;
                }

                PasoOrdenamiento p = pasos[pasoActual];
                int n = p.Estado.Length;

                // Texto del paso actual
                g.DrawString(p.Texto, fuente, Brushes.SteelBlue, 10, 38);

                int min = int.MaxValue, max = int.MinValue;
                foreach (int v in p.Estado)
                {
                    if (v < min) min = v;
                    if (v > max) max = v;
                }

                int ancho = Math.Max(24, Math.Min(90, (area.Width - 60) / n - 8));
                int total = n * (ancho + 8) - 8;
                int x0 = Math.Max(20, (area.Width - total) / 2);
                int yBase = area.Height - 40;
                int altoMax = area.Height - 140;

                for (int i = 0; i < n; i++)
                {
                    // Altura proporcional al valor (se desplaza para soportar negativos)
                    double proporcion = (p.Estado[i] - min + 1.0) / (max - min + 1.0);
                    int alto = Math.Max(20, (int)(altoMax * proporcion));
                    var rect = new Rectangle(x0 + i * (ancho + 8), yBase - alto, ancho, alto);

                    bool resaltada = i == p.A || i == p.B;
                    bool finalizado = pasoActual == pasos.Count - 1;
                    Color color = resaltada ? Utilidades.Naranja : (finalizado ? Color.FromArgb(150, 205, 170) : Utilidades.Celeste);

                    using (var relleno = new SolidBrush(color))
                        g.FillRectangle(relleno, rect);
                    g.DrawRectangle(Pens.DimGray, rect);

                    Utilidades.TextoCentrado(g, p.Estado[i].ToString(), new Rectangle(rect.X, rect.Y - 26, rect.Width, 24), fuente, Brushes.Black);
                    Utilidades.TextoCentrado(g, i.ToString(), new Rectangle(rect.X, yBase + 4, rect.Width, 22), fuente, Brushes.Gray);
                }
            }
        }
    }
}
