using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LoteriaMexicana
{
    /// <summary>
    /// Permite al usuario diseñar una carta personalizada:
    /// elegir nombre, color de fondo y subir una imagen propia.
    /// La carta se guarda como archivo de imagen en la carpeta "imagenes".
    /// </summary>
    public partial class FormDisenarCarta : Form
    {
        public Carta CartaDiseñada { get; private set; }
        private Image _imagenSeleccionada;
        private Color _colorFondo = Color.Wheat;
        private const int ID_CARTA_CUSTOM = 99; // ID reservado para cartas personalizadas

        public FormDisenarCarta()
        {
            InitializeComponent();
        }

        private void FormDisenarCarta_Load(object sender, EventArgs e)
        {
            ActualizarPreview();
        }

        // ── Seleccionar imagen ────────────────────────────────────────────
        private void btnSeleccionarImagen_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                dlg.Title = "Selecciona la imagen de tu carta";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _imagenSeleccionada = Image.FromFile(dlg.FileName);
                        picPreview.Image = _imagenSeleccionada;
                        picPreview.SizeMode = PictureBoxSizeMode.Zoom;
                        ActualizarPreview();
                    }
                    catch
                    {
                        MessageBox.Show("No se pudo cargar la imagen.", "Error");
                    }
                }
            }
        }

        // ── Seleccionar color de fondo ─────────────────────────────────────
        private void btnColor_Click(object sender, EventArgs e)
        {
            using (var dlg = new ColorDialog())
            {
                dlg.Color = _colorFondo;
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    _colorFondo = dlg.Color;
                    panelColor.BackColor = _colorFondo;
                    ActualizarPreview();
                }
            }
        }

        // ── Preview en tiempo real ─────────────────────────────────────────
        private void txtNombreCarta_TextChanged(object sender, EventArgs e)
        {
            ActualizarPreview();
        }

        private void ActualizarPreview()
        {
            // Generar imagen preview de la carta
            var bmp = new Bitmap(100, 130);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(_colorFondo);
                g.DrawRectangle(Pens.DarkRed, 1, 1, 97, 127);

                if (_imagenSeleccionada != null)
                    g.DrawImage(_imagenSeleccionada, new Rectangle(5, 5, 90, 90));

                string nombre = txtNombreCarta.Text.Trim();
                if (!string.IsNullOrEmpty(nombre))
                {
                    var font = new Font("Segoe UI", 7F, FontStyle.Bold);
                    var rect = new RectangleF(2, 95, 96, 30);
                    var fmt = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    g.DrawString(nombre, font, Brushes.DarkRed, rect, fmt);
                }
            }
            picPreview.Image = bmp;
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;
        }

        // ── Guardar carta ──────────────────────────────────────────────────
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombreCarta.Text.Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Escribe el nombre de tu carta.", "Falta nombre");
                return;
            }

            // Guardar imagen en carpeta imagenes
            string dir = Path.Combine(Application.StartupPath, "imagenes");
            Directory.CreateDirectory(dir);
            string rutaImagen = Path.Combine(dir, $"{ID_CARTA_CUSTOM:D2}_{nombre}.png");

            try
            {
                // Crear imagen de la carta con fondo y texto
                var bmp = new Bitmap(200, 260);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.Clear(_colorFondo);
                    g.DrawRectangle(new Pen(Color.DarkRed, 3), 2, 2, 195, 255);

                    if (_imagenSeleccionada != null)
                        g.DrawImage(_imagenSeleccionada, new Rectangle(10, 10, 180, 180));

                    var font = new Font("Segoe UI", 12F, FontStyle.Bold);
                    var rect = new RectangleF(5, 200, 190, 50);
                    var fmt = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    g.DrawString(nombre, font, Brushes.DarkRed, rect, fmt);
                }
                bmp.Save(rutaImagen, System.Drawing.Imaging.ImageFormat.Png);

                // Crear la carta
                CartaDiseñada = new Carta(ID_CARTA_CUSTOM, nombre);
                MessageBox.Show($"¡Carta '{nombre}' guardada correctamente!", "Guardado");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error");
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}