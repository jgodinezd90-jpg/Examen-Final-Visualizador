using System;
using System.Collections.Generic;
using System.Drawing;

namespace ISB08_Visualizador
{
    /// <summary>
    /// Colores del tema y funciones de ayuda compartidas por los seis módulos.
    /// </summary>
    public static class Utilidades
    {
        // ---------- Paleta de colores ----------
        public static readonly Color Azul     = Color.FromArgb(31, 56, 100);
        public static readonly Color Celeste  = Color.FromArgb(189, 215, 238);
        public static readonly Color Naranja  = Color.FromArgb(244, 176, 84);
        public static readonly Color Verde    = Color.FromArgb(46, 139, 87);
        public static readonly Color Rojo     = Color.FromArgb(192, 57, 43);
        public static readonly Color Gris     = Color.FromArgb(108, 117, 125);
        public static readonly Color Fondo    = Color.FromArgb(244, 247, 251);

        /// <summary>
        /// Convierte un texto como "8, 3, 5, 1, 9" en un arreglo de enteros.
        /// Acepta comas, punto y coma o espacios como separador.
        /// Si algo está mal devuelve false y explica el error.
        /// </summary>
        public static bool TryLeerNumeros(string texto, out int[] numeros, out string error)
        {
            numeros = null;
            error = null;

            if (string.IsNullOrWhiteSpace(texto))
            {
                error = "Escriba al menos un número (separados por coma).";
                return false;
            }

            string[] partes = texto.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var lista = new List<int>();

            foreach (string parte in partes)
            {
                if (!int.TryParse(parte, out int n))
                {
                    error = "'" + parte + "' no es un número entero válido.";
                    return false;
                }
                lista.Add(n);
            }

            numeros = lista.ToArray();
            return true;
        }

        /// <summary>Devuelve un arreglo como texto: [8, 3, 5]</summary>
        public static string Formato(int[] a)
        {
            return "[" + string.Join(", ", a) + "]";
        }

        /// <summary>Dibuja un texto centrado dentro de un rectángulo.</summary>
        public static void TextoCentrado(Graphics g, string texto, Rectangle r, Font fuente, Brush pincel)
        {
            using (var formato = new StringFormat())
            {
                formato.Alignment = StringAlignment.Center;
                formato.LineAlignment = StringAlignment.Center;
                g.DrawString(texto, fuente, pincel, r, formato);
            }
        }
    }
}
