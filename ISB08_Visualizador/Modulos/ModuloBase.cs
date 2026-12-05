using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ISB08_Visualizador.Modulos
{
    /// <summary>Panel de dibujo sin parpadeo (doble búfer).</summary>
    public class LienzoPanel : Panel
    {
        public LienzoPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }
    }

    /// <summary>
    /// Base común de los seis módulos. Arma la pantalla (título, barra de botones,
    /// lienzo para dibujar, registro de operaciones y mensaje de estado) para que
    /// cada módulo solo se preocupe por su estructura o algoritmo.
    /// La interfaz se crea por código (sin Designer) para que sea fácil de leer.
    /// </summary>
    public abstract class ModuloBase : UserControl
    {
        protected FlowLayoutPanel barra;     // botones y cajas de texto
        protected LienzoPanel lienzo;        // aquí se dibuja la estructura
        protected RichTextBox registro;      // historial de operaciones
        protected Label estado;              // mensaje de éxito o error

        protected ModuloBase(string titulo, string descripcion)
        {
            Dock = DockStyle.Fill;
            BackColor = Utilidades.Fondo;
            Font = new Font("Segoe UI", 10f);

            // ---- Contenedor principal: 5 filas ----
            var raiz = new TableLayoutPanel();
            raiz.Dock = DockStyle.Fill;
            raiz.ColumnCount = 1;
            raiz.RowCount = 5;
            raiz.Padding = new Padding(10);
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));    // título
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));    // descripción
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 92f));    // barra de controles
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));    // lienzo + registro
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 36f));    // estado

            var lblTitulo = new Label();
            lblTitulo.Text = titulo;
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI Semibold", 16f);
            lblTitulo.ForeColor = Utilidades.Azul;

            var lblDescripcion = new Label();
            lblDescripcion.Text = descripcion;
            lblDescripcion.Dock = DockStyle.Fill;
            lblDescripcion.ForeColor = Color.DimGray;

            barra = new FlowLayoutPanel();
            barra.Dock = DockStyle.Fill;
            barra.WrapContents = true;
            barra.BackColor = Color.White;
            barra.Padding = new Padding(4);

            // ---- Zona central: lienzo (izquierda) y registro (derecha) ----
            var centro = new TableLayoutPanel();
            centro.Dock = DockStyle.Fill;
            centro.ColumnCount = 2;
            centro.RowCount = 1;
            centro.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            centro.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 380f));

            lienzo = new LienzoPanel();
            lienzo.Dock = DockStyle.Fill;
            lienzo.BorderStyle = BorderStyle.FixedSingle;
            lienzo.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Dibujar(e.Graphics, lienzo.ClientRectangle);
            };

            registro = new RichTextBox();
            registro.Dock = DockStyle.Fill;
            registro.ReadOnly = true;
            registro.BackColor = Color.White;
            registro.Font = new Font("Consolas", 10f);
            registro.BorderStyle = BorderStyle.FixedSingle;

            centro.Controls.Add(lienzo, 0, 0);
            centro.Controls.Add(registro, 1, 0);

            estado = new Label();
            estado.Dock = DockStyle.Fill;
            estado.Font = new Font("Segoe UI Semibold", 11f);
            estado.TextAlign = ContentAlignment.MiddleLeft;
            estado.Text = "Listo. Use los botones de arriba o ejecute la prueba obligatoria.";
            estado.ForeColor = Utilidades.Gris;

            raiz.Controls.Add(lblTitulo, 0, 0);
            raiz.Controls.Add(lblDescripcion, 0, 1);
            raiz.Controls.Add(barra, 0, 2);
            raiz.Controls.Add(centro, 0, 3);
            raiz.Controls.Add(estado, 0, 4);
            Controls.Add(raiz);
        }

        /// <summary>Cada módulo dibuja su estructura aquí.</summary>
        protected abstract void Dibujar(Graphics g, Rectangle area);

        // ---------------- Ayudas para armar la barra ----------------

        protected TextBox AgregarCaja(string etiqueta, int ancho, string textoInicial)
        {
            var lbl = new Label();
            lbl.Text = etiqueta;
            lbl.AutoSize = true;
            lbl.Margin = new Padding(6, 10, 2, 0);
            barra.Controls.Add(lbl);

            var caja = new TextBox();
            caja.Width = ancho;
            caja.Text = textoInicial;
            caja.Margin = new Padding(2, 6, 8, 0);
            barra.Controls.Add(caja);
            return caja;
        }

        protected Button AgregarBoton(string texto, Color color, EventHandler accion)
        {
            var boton = new Button();
            boton.Text = texto;
            boton.AutoSize = true;
            boton.BackColor = color;
            boton.ForeColor = Color.White;
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.Margin = new Padding(3, 5, 3, 0);
            boton.Padding = new Padding(6, 1, 6, 1);
            boton.Cursor = Cursors.Hand;
            boton.Click += accion;
            barra.Controls.Add(boton);
            return boton;
        }

        /// <summary>Hace que al presionar Enter en la caja se ejecute una acción.</summary>
        protected void EnterEjecuta(TextBox caja, Action accion)
        {
            caja.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;     // evita el sonido de Windows
                    accion();
                }
            };
        }

        // ---------------- Ayudas de mensajes ----------------

        protected void Escribir(string texto)
        {
            registro.AppendText(texto + Environment.NewLine);
            registro.ScrollToCaret();
        }

        protected void Mensaje(string texto, bool correcto)
        {
            estado.Text = texto;
            estado.ForeColor = correcto ? Utilidades.Verde : Utilidades.Rojo;
        }

        protected void LimpiarRegistro()
        {
            registro.Clear();
        }
    }
}
