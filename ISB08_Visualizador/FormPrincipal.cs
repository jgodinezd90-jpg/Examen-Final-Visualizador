using System;
using System.Drawing;
using System.Windows.Forms;
using ISB08_Visualizador.Modulos;

namespace ISB08_Visualizador
{
    /// <summary>
    /// Ventana principal: una sola aplicación con seis módulos independientes,
    /// cada uno en su propia pestaña.
    /// </summary>
    public class FormPrincipal : Form
    {
        // CAMBIE ESTE TEXTO por su nombre completo; se muestra en el encabezado
        private const string NombreEstudiante = "Nombre del estudiante";

        public FormPrincipal()
        {
            Text = "Visualizador de estructuras de datos y algoritmos - ISB-08";
            Size = new Size(1280, 820);
            MinimumSize = new Size(1000, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Utilidades.Fondo;

            // ---- Encabezado azul ----
            var encabezado = new Panel();
            encabezado.Dock = DockStyle.Top;
            encabezado.Height = 70;
            encabezado.BackColor = Utilidades.Azul;

            var titulo = new Label();
            titulo.Text = "Visualizador de estructuras de datos y algoritmos";
            titulo.ForeColor = Color.White;
            titulo.Font = new Font("Segoe UI Semibold", 18f);
            titulo.AutoSize = true;
            titulo.Location = new Point(16, 8);

            var subtitulo = new Label();
            subtitulo.Text = "ISB-08 · Examen final programado · " + NombreEstudiante;
            subtitulo.ForeColor = Color.FromArgb(200, 215, 240);
            subtitulo.Font = new Font("Segoe UI", 10.5f);
            subtitulo.AutoSize = true;
            subtitulo.Location = new Point(18, 42);

            encabezado.Controls.Add(titulo);
            encabezado.Controls.Add(subtitulo);

            // ---- Pestañas, una por módulo ----
            var pestanas = new TabControl();
            pestanas.Dock = DockStyle.Fill;
            pestanas.Font = new Font("Segoe UI Semibold", 10.5f);
            pestanas.Padding = new Point(14, 6);

            AgregarPestana(pestanas, "1. Pilas", new ModuloPila());
            AgregarPestana(pestanas, "2. Colas", new ModuloCola());
            AgregarPestana(pestanas, "3. Listas", new ModuloLista());
            AgregarPestana(pestanas, "4. Árboles", new ModuloArbol());
            AgregarPestana(pestanas, "5. Ordenamiento", new ModuloOrdenamiento());
            AgregarPestana(pestanas, "6. Búsqueda", new ModuloBusqueda());

            // Primero el control que llena, luego el que se acopla arriba
            Controls.Add(pestanas);
            Controls.Add(encabezado);
        }

        private void AgregarPestana(TabControl pestanas, string texto, UserControl modulo)
        {
            var pagina = new TabPage(texto);
            pagina.BackColor = Utilidades.Fondo;
            pagina.Controls.Add(modulo);
            pestanas.TabPages.Add(pagina);
        }
    }
}
