using System.Data;
using System.Drawing;
using System.Drawing.Printing;

namespace SistemaSuperior
{
    public static class HelperImpresion
    {
        private static DataTable? _datos;
        private static string _titulo = "";
        private static Image? _logo;
        private static Font _fuenteTitulo = new Font("Arial", 16, FontStyle.Bold);
        private static Font _fuenteEncabezado = new Font("Arial", 10, FontStyle.Bold);
        private static Font _fuenteCuerpo = new Font("Arial", 9);
        private static Brush _brochaTexto = Brushes.Black;
        private static Brush _brochaFondo = Brushes.LightGray;
        private static int _alturaFila = 25;
        private static int _margenSuperior = 135;
        private static int _margenIzquierdo = 40;
        private static float[] _anchosColumnas;
        private static int _filaActual = 0;

        //--------------------------------------------------------------------------------------
        public static void CargarLogo()
        {
            string rutaLogo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Img", "R-removebg-preview (1).png");
            if (File.Exists(rutaLogo))
            {
                using (var stream = new FileStream(rutaLogo, FileMode.Open, FileAccess.Read))
                {
                    _logo = Image.FromStream(stream);
                }
            }
        }
        //--------------------------------------------------------------------------------------
        public static void ImprimirListado(DataTable datos, string titulo)
        {
            if (datos == null || datos.Columns.Count == 0)
            {
                System.Windows.Forms.MessageBox.Show("No hay datos para imprimir.", "Atención", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                return;
            }

            _datos = datos;
            _titulo = titulo;
            _filaActual = 0;

            if (_logo == null) CargarLogo();

            //Calcular anchos de columna proporcionales
            int cantidadColumnas = datos.Columns.Count;
            float anchoDisponible = 750f;
            _anchosColumnas = new float[cantidadColumnas];

            for (int i = 0; i < cantidadColumnas; i++)
            {
                _anchosColumnas[i] = anchoDisponible / cantidadColumnas;
            }

            using (PrintDocument printDoc = new PrintDocument())
            {
                printDoc.PrintPage += PrintDoc_PrintPage;

                using (PrintPreviewDialog preview = new PrintPreviewDialog())
                {
                    preview.Document = printDoc;
                    preview.Width = 900;
                    preview.Height = 700;
                    preview.ShowDialog();
                }
            }
        }

        //--------------------------------------------------------------------------------------
        private static void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (_datos == null) return;

            Graphics g = e.Graphics;
            float posicionY = _margenSuperior;
            float anchoPagina = e.PageBounds.Width;
            float logoAncho = 130;

            //Dibujar logo arriba a la izquierda (si existe)
            if (_logo != null)
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                float logoAlto = 100;
                g.DrawImage(_logo, _margenIzquierdo, 5, logoAncho, logoAlto);
            }

            //Dibujar título (centrado en la página)
            float anchoTitulo = g.MeasureString(_titulo, _fuenteTitulo).Width;
            g.DrawString(_titulo, _fuenteTitulo, _brochaTexto, (anchoPagina - anchoTitulo) / 2, 40);

            //Dibujar fecha de impresión (a la derecha del logo, debajo del título)
            string fechaImpresion = $"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}";
            g.DrawString(fechaImpresion, _fuenteCuerpo, _brochaTexto, _margenIzquierdo, 112);

            //Dibujar encabezados de columna
            float posicionX = _margenIzquierdo;
            for (int i = 0; i < _datos.Columns.Count; i++)
            {
                g.FillRectangle(_brochaFondo, posicionX, posicionY, _anchosColumnas[i], _alturaFila);
                g.DrawRectangle(Pens.Black, posicionX, posicionY, _anchosColumnas[i], _alturaFila);

                string textoEncabezado = _datos.Columns[i].ColumnName;
                g.DrawString(textoEncabezado, _fuenteEncabezado, _brochaTexto, posicionX + 5, posicionY + 5);

                posicionX += _anchosColumnas[i];
            }
            posicionY += _alturaFila;

            //Dibujar filas desde _filaActual
            bool ultimaPagina = true;
            for (int fila = _filaActual; fila < _datos.Rows.Count; fila++)
            {
                //Control de salto de página
                if (posicionY + _alturaFila > e.PageBounds.Height - 50)
                {
                    _filaActual = fila;
                    e.HasMorePages = true;
                    ultimaPagina = false;
                    break;
                }

                posicionX = _margenIzquierdo;
                for (int col = 0; col < _datos.Columns.Count; col++)
                {
                    g.DrawRectangle(Pens.Black, posicionX, posicionY, _anchosColumnas[col], _alturaFila);

                    string valorCelda = _datos.Rows[fila][col]?.ToString() ?? "";
                    g.DrawString(valorCelda, _fuenteCuerpo, _brochaTexto, posicionX + 5, posicionY + 5);

                    posicionX += _anchosColumnas[col];
                }
                posicionY += _alturaFila;
            }

            //Dibujar cantidad total solo en la última página
            if (ultimaPagina)
            {
                posicionY += 10;
                g.DrawString($"Total: {_datos.Rows.Count} registros", _fuenteEncabezado, _brochaTexto, _margenIzquierdo, posicionY);
                e.HasMorePages = false;
                _filaActual = 0;
            }
        }
        //--------------------------------------------------------------------------------------
    }
}
