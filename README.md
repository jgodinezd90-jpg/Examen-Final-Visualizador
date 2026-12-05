

Examen final programado · Organización de Archivos y Estructura de Datos (ISB-08)

## Cómo ejecutarlo

1. Instalar **Visual Studio 2022 (o superior)** con la carga de trabajo *Desarrollo de escritorio con .NET*.
2. Abrir `ISB08_Visualizador.sln`.
3. Presionar **F5** (o el botón verde ▶).
4. En cada pestaña hay un botón verde **"▶ Prueba obligatoria"** que ejecuta la prueba pedida en el examen.

Por consola: `dotnet run --project ISB08_Visualizador` (requiere Windows y .NET 8 SDK).

Antes de tomar los pantallazos, cambie el texto de la constante `NombreEstudiante` en `FormPrincipal.cs`.

## Dónde está cada ejercicio

| # | Ejercicio | Estructura / algoritmo (lógica) | Pantalla (módulo) |
|---|-----------|----------------------------------|-------------------|
| 1 | Pilas (LIFO) | `Estructuras/Pila.cs` | `Modulos/ModuloPila.cs` |
| 2 | Colas (FIFO) | `Estructuras/Cola.cs` | `Modulos/ModuloCola.cs` |
| 3 | Listas enlazadas | `Estructuras/ListaEnlazada.cs` | `Modulos/ModuloLista.cs` |
| 4 | Árboles (ABB, inorden recursivo) | `Estructuras/ArbolBinario.cs` | `Modulos/ModuloArbol.cs` |
| 5 | Ordenamiento (burbuja, selección, inserción) | `Algoritmos/Ordenamiento.cs` | `Modulos/ModuloOrdenamiento.cs` |
| 6 | Búsqueda lineal y binaria | `Algoritmos/Busqueda.cs` | `Modulos/ModuloBusqueda.cs` |

Otros archivos: `FormPrincipal.cs` (ventana con pestañas), `Modulos/ModuloBase.cs` (diseño común),
`Utilidades.cs` (colores y validación de números).

## Decisiones de diseño

- **Duplicados en el árbol:** no se insertan; el programa avisa al usuario.
- **Búsqueda binaria:** si el arreglo no está ordenado, se muestra un error y se ofrece el botón *Ordenar arreglo*.
- **Validaciones:** campos vacíos, texto no numérico, retirar de una pila/cola vacía y eliminar valores inexistentes.
- Los datos de prueba son ficticios.
