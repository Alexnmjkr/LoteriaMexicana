// FormCrearCarton.cs — Personalizar el CARTÓN completo (seleccionar 25 cartas con vista visual)
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace LoteriaMexicana
{
    public partial class FormCrearCarton : Form
    {
        private readonly List<Carta> _mazo;
        private readonly List<Carta> _seleccionadas = new List<Carta>();

        // UI
        private Panel pnlGrilla;
        private Panel pnlPreview;
        private TextBox txtNombre;
        private Label lblContador;
        private Button btnOk;
        private Button btnCancelar;
        private Button btnLimpiar;
        private Button btnAleatorio;

        // Botones de la grilla del mazo (uno por carta del mazo)
        private readonly Dictionary<int, Button> _btnsMazo = new Dictionary<int, Button>();
        // Botones de la previsualización del cartón (posiciones 0-24)
        private readonly Button[] _btnsPreview = new Button[25];

        public Carton CartonCreado { get; private set; }

        // ── Constructor ──────────────────────────────────────────────────
        public FormCrearCarton(List<Carta> mazo, string nombreJugadorDefault = "Jugador")
        {
            _mazo = mazo ?? throw new ArgumentNullException(nameof(mazo));
            ConstruirUI();
            txtNombre.Text = nombreJugadorDefault;
        }

        // ── Construcción manual de UI (sin Designer) ─────────────────────
        private void ConstruirUI()
        {
            Text = "✏ Personalizar cartón — selecciona 25 cartas";
            FormBorderStyle = FormBorderStyle.Sizable;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(1020, 640);
            MinimumSize = new Size(900, 560);
            MaximizeBox = true;
            BackColor = Color.FromArgb(255, 243, 205);

            // ── Panel izquierdo: mazo completo ───────────────────────────
            var lblMazo = new Label
            {
                Text = "Mazo completo — haz clic en una carta para agregarla al cartón:",
                Location = new Point(8, 8),
                Size = new Size(560, 18),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 20, 20)
            };
            Controls.Add(lblMazo);

            pnlGrilla = new Panel
            {
                Location = new Point(8, 30),
                Size = new Size(570, 560),
                AutoScroll = true,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(245, 230, 200)
            };
            Controls.Add(pnlGrilla);

            // ── Panel derecho: nombre + previsualización + botones ────────
            int px = 592;

            var lblNombreLbl = new Label
            {
                Text = "Nombre del jugador:",
                Location = new Point(px, 8),
                AutoSize = true,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 20, 20)
            };
            Controls.Add(lblNombreLbl);

            txtNombre = new TextBox
            {
                Location = new Point(px, 28),
                Size = new Size(260, 24),
                Font = new Font("Segoe UI", 10f)
            };
            Controls.Add(txtNombre);

            lblContador = new Label
            {
                Text = "Seleccionadas: 0 / 25",
                Location = new Point(px, 58),
                AutoSize = true,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 30, 30)
            };
            Controls.Add(lblContador);

            var lblPreview = new Label
            {
                Text = "Vista previa del cartón:",
                Location = new Point(px, 82),
                AutoSize = true,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 20, 20)
            };
            Controls.Add(lblPreview);

            pnlPreview = new Panel
            {
                Location = new Point(px, 102),
                Size = new Size(415, 420),
                BackColor = Color.FromArgb(200, 170, 130),
                BorderStyle = BorderStyle.Fixed3D
            };
            Controls.Add(pnlPreview);

            // Construir las 25 celdas vacías del preview
            int bs = 75, mg = 4;
            for (int i = 0; i < 25; i++)
            {
                int f = i / 5, c = i % 5;
                var btn = new Button
                {
                    Size = new Size(bs, bs),
                    Location = new Point(6 + c * (bs + mg), 6 + f * (bs + mg)),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(255, 250, 230),
                    Font = new Font("Segoe UI", 6f),
                    TextAlign = ContentAlignment.BottomCenter,
                    ImageAlign = ContentAlignment.MiddleCenter,
                    TextImageRelation = TextImageRelation.ImageAboveText,
                    Tag = i          // posición 0-24
                };
                btn.FlatAppearance.BorderColor = Color.FromArgb(180, 120, 60);
                btn.FlatAppearance.BorderSize = 1;
                btn.Text = $"({i + 1})";
                btn.ForeColor = Color.Gray;
                btn.Click += BtnPreview_Click;
                pnlPreview.Controls.Add(btn);
                _btnsPreview[i] = btn;
            }

            // ── Botones de acción ─────────────────────────────────────────
            int by = 530;
            btnAleatorio = new Button
            {
                Text = "🎲 Aleatorio",
                Location = new Point(px, by),
                Size = new Size(100, 32),
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            btnAleatorio.FlatAppearance.BorderSize = 0;
            btnAleatorio.Click += BtnAleatorio_Click;
            Controls.Add(btnAleatorio);

            btnLimpiar = new Button
            {
                Text = "🗑 Limpiar",
                Location = new Point(px + 108, by),
                Size = new Size(90, 32),
                BackColor = Color.FromArgb(160, 80, 20),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Click += BtnLimpiar_Click;
            Controls.Add(btnLimpiar);

            btnOk = new Button
            {
                Text = "✅ Crear cartón",
                Location = new Point(px + 205, by),
                Size = new Size(115, 32),
                BackColor = Color.FromArgb(30, 140, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += BtnOk_Click;
            Controls.Add(btnOk);

            btnCancelar = new Button
            {
                Text = "Cancelar",
                Location = new Point(px + 325, by),
                Size = new Size(80, 32),
                DialogResult = DialogResult.Cancel
            };
            btnCancelar.Click += (s, e) => Close();
            Controls.Add(btnCancelar);

            // ── Poblar grilla del mazo ────────────────────────────────────
            PoblarGrillaMazo();
        }

        private void PoblarGrillaMazo()
        {
            pnlGrilla.Controls.Clear();
            _btnsMazo.Clear();

            int bs = 76, mg = 3;
            int cols = 7; // 7 columnas × 8 filas ≈ 54 cartas
            int idx = 0;

            foreach (var carta in _mazo)
            {
                int f = idx / cols, c = idx % cols;
                var btn = new Button
                {
                    Size = new Size(bs, bs),
                    Location = new Point(4 + c * (bs + mg), 4 + f * (bs + mg)),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    Font = new Font("Segoe UI", 6f),
                    TextAlign = ContentAlignment.BottomCenter,
                    ImageAlign = ContentAlignment.MiddleCenter,
                    TextImageRelation = TextImageRelation.ImageAboveText,
                    Tag = carta
                };
                btn.FlatAppearance.BorderColor = Color.FromArgb(180, 30, 30);
                btn.FlatAppearance.BorderSize = 2;

                CargarMiniImagen(btn, carta, bs - 4);
                btn.ToolTipText_SetText(carta.Nombre); // ver helper abajo

                btn.Click += BtnMazo_Click;
                pnlGrilla.Controls.Add(btn);
                _btnsMazo[carta.Id] = btn;
                idx++;
            }

            // Ajustar tamaño interno del panel para scroll
            int filas = (int)Math.Ceiling(_mazo.Count / (double)cols);
            pnlGrilla.AutoScrollMinSize = new Size(cols * (bs + mg) + 8, filas * (bs + mg) + 8);
        }

        // ── Clic en carta del mazo ────────────────────────────────────────
        private void BtnMazo_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            var carta = (Carta)btn.Tag;

            if (_seleccionadas.Any(c => c.Id == carta.Id))
            {
                // Deseleccionar
                QuitarCarta(carta);
            }
            else
            {
                if (_seleccionadas.Count >= 25)
                {
                    MessageBox.Show("Ya seleccionaste 25 cartas.\nQuita una del cartón antes de agregar otra.",
                        "Límite alcanzado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                AgregarCarta(carta);
            }
        }

        // ── Clic en celda del preview (quitar carta) ──────────────────────
        private void BtnPreview_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            int pos = (int)btn.Tag;
            if (pos < _seleccionadas.Count)
                QuitarCarta(_seleccionadas[pos]);
        }

        // ── Agregar carta ─────────────────────────────────────────────────
        private void AgregarCarta(Carta carta)
        {
            _seleccionadas.Add(carta);

            // Resaltar botón del mazo
            if (_btnsMazo.TryGetValue(carta.Id, out var btnMazo))
            {
                btnMazo.BackColor = Color.FromArgb(80, 160, 80);
                btnMazo.ForeColor = Color.White;
            }

            // Actualizar preview
            int pos = _seleccionadas.Count - 1;
            ActualizarCeldaPreview(pos, carta);
            ActualizarContador();
        }

        // ── Quitar carta ──────────────────────────────────────────────────
        private void QuitarCarta(Carta carta)
        {
            int pos = _seleccionadas.IndexOf(carta);
            if (pos < 0) return;
            _seleccionadas.RemoveAt(pos);

            // Restaurar botón del mazo
            if (_btnsMazo.TryGetValue(carta.Id, out var btnMazo))
            {
                btnMazo.BackColor = Color.White;
                btnMazo.ForeColor = Color.Black;
                CargarMiniImagen(btnMazo, carta, 72);
            }

            // Redibujar preview desde pos en adelante
            for (int i = pos; i < 25; i++)
            {
                if (i < _seleccionadas.Count)
                    ActualizarCeldaPreview(i, _seleccionadas[i]);
                else
                    LimpiarCeldaPreview(i);
            }
            ActualizarContador();
        }

        private void ActualizarCeldaPreview(int pos, Carta carta)
        {
            var btn = _btnsPreview[pos];
            btn.ForeColor = Color.Black;
            btn.Text = carta.Nombre;
            CargarMiniImagen(btn, carta, 55);
        }

        private void LimpiarCeldaPreview(int pos)
        {
            var btn = _btnsPreview[pos];
            btn.Image = null;
            btn.Text = $"({pos + 1})";
            btn.ForeColor = Color.Gray;
            btn.BackColor = Color.FromArgb(255, 250, 230);
        }

        // ── Botón Aleatorio ───────────────────────────────────────────────
        private void BtnAleatorio_Click(object sender, EventArgs e)
        {
            LimpiarTodo();
            var rnd = new Random();
            var pool = new List<Carta>(_mazo);
            for (int i = pool.Count - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                var t = pool[i]; pool[i] = pool[j]; pool[j] = t;
            }
            foreach (var carta in pool.Take(25))
                AgregarCarta(carta);
        }

        // ── Botón Limpiar ─────────────────────────────────────────────────
        private void BtnLimpiar_Click(object sender, EventArgs e) => LimpiarTodo();

        private void LimpiarTodo()
        {
            var copia = new List<Carta>(_seleccionadas);
            foreach (var c in copia) QuitarCarta(c);
        }

        // ── Botón OK ──────────────────────────────────────────────────────
        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (_seleccionadas.Count != 25)
            {
                MessageBox.Show($"Debes seleccionar exactamente 25 cartas.\nActualmente tienes {_seleccionadas.Count}.",
                    "Selección incompleta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string nombre = txtNombre.Text.Trim();
            if (string.IsNullOrEmpty(nombre)) nombre = "Jugador";

            try
            {
                // El constructor de Carton baraja la lista; le pasamos la lista en el orden
                // elegido pero usamos el constructor que acepta exactamente 25 y los posiciona
                CartonCreado = new Carton(nombre, new List<Carta>(_seleccionadas));
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo crear el cartón: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarContador()
        {
            lblContador.Text = $"Seleccionadas: {_seleccionadas.Count} / 25";
            lblContador.ForeColor = _seleccionadas.Count == 25
                ? Color.FromArgb(30, 130, 50)
                : Color.FromArgb(180, 30, 30);
        }

        // ── Cargar miniatura en botón ─────────────────────────────────────
        private void CargarMiniImagen(Button btn, Carta carta, int tamaño)
        {
            try
            {
                string ruta = Carton.ResolverRuta("imagenes", carta.Id, carta.RutaImagen);
                if (ruta != null && File.Exists(ruta))
                {
                    using (var img = Image.FromFile(ruta))
                        btn.Image = new Bitmap(img, new Size(tamaño - 16, tamaño - 16));
                    btn.TextImageRelation = TextImageRelation.ImageAboveText;
                    btn.Text = carta.Nombre;
                }
                else
                {
                    btn.Image = null;
                    btn.Text = carta.Nombre;
                }
            }
            catch
            {
                btn.Image = null;
                btn.Text = carta.Nombre;
            }
        }
    }

    // Helper de extensión para ToolTip sin Designer
    internal static class ButtonExtensions
    {
        private static readonly ToolTip _tip = new ToolTip();
        public static void ToolTipText_SetText(this Control ctrl, string text)
            => _tip.SetToolTip(ctrl, text);
    }
}