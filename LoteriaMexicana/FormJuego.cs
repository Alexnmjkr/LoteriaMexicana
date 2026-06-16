using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace LoteriaMexicana
{
    public partial class FormJuego : Form
    {
        private GestorJuego _gestor;
        private JugadorHumano _humano;
        private List<JugadorBot> _bots;
        private List<Carton> _cartones;
        private Button[][,] _botonesCarton;
        private Carta _cartaActual;
        private System.Windows.Forms.Timer _timerGriton;
        private string _nombreJugador;
        private List<ModoGanar> _modos;
        private int _numBots;
        private bool _dobles;
        private int _numTablas;
        private bool _pausado;
        private int _velocidad = 3000;
        private List<Carta> _historialCartas = new List<Carta>(); // ← solo UNA lista
        private bool _cartasDobles;
        private readonly string _carpetaGuardados = "cartones_guardados";

        public FormJuego(string nombreJugador, List<ModoGanar> modos,
                         int numBots, bool dobles, int numTablas)
        {
            InitializeComponent();
            _nombreJugador = nombreJugador;
            _modos = modos;
            _numBots = numBots;
            _dobles = dobles;
            _numTablas = numTablas;
            Directory.CreateDirectory(_carpetaGuardados);
            IniciarJuego();
            ActualizarListaGuardados();
        }

        // ── Iniciar / Reiniciar ───────────────────────────────────────────
        private void IniciarJuego()
        {
            _historialCartas.Clear();
            if (flpHistorial != null) flpHistorial.Controls.Clear();

            _gestor = new GestorJuego(_modos, _dobles);
            _bots = new List<JugadorBot>();
            _cartones = new List<Carton>();
            _humano = new JugadorHumano(_nombreJugador);
            _gestor.AgregarJugador(_humano, _cartasDobles);

            // Tabla 0: cartón del humano — solo UNA vez
            _cartones.Add(_humano.Carton);

            // Tablas extra 1..N
            for (int t = 1; t < _numTablas; t++)
            {
                var seleccion = ObtenerSeleccionAleatoria(_gestor.Mazo, 25, _cartones);
                var extra = new Carton(_nombreJugador + $"_{t + 1}", seleccion);
                _cartones.Add(extra);
            }

            // Bots
            string[] nombresBots = { "Bot Rosa", "Bot Azul", "Bot Verde" };
            double[] precisiones = { 0.80, 0.90, 0.85 };
            for (int i = 0; i < _numBots; i++)
            {
                var bot = new JugadorBot(nombresBots[i], precisiones[i]);
                _gestor.AgregarJugador(bot, null);
                _bots.Add(bot);
            }

            _timerGriton = new System.Windows.Forms.Timer();
            _timerGriton.Interval = _velocidad;
            _timerGriton.Tick += TimerGriton_Tick;
            _pausado = true;

            // Sincronizar _numTablas con los cartones reales
            _numTablas = _cartones.Count;

            DibujarTodosLosCartones(GetButtons());
            ActualizarInfoBots();
            ActualizarListaJugadores();

            string modosStr = string.Join(", ", _modos.Select(m => m.ToString()));
            lblModo.Text = "Modo: " + modosStr;
            lblJugador.Text = "Jugador: " + _nombreJugador;
            lblDobles.Text = _dobles ? "🃏 DOBLES activo" : "";
            lblCartasRestantes.Text = $"Cartas restantes: {_gestor.CartasRestantes}";
            lblFigura.Text = "";
            _cartaActual = null;
            picCartaActual.Image = null;
            lblCartaActual.Text = "Presiona 'Siguiente'";
            btnGane.Enabled = true;
            btnSiguienteCarta.Enabled = true;
            btnPausar.Text = "▶ Iniciar Auto";
            lblEstado.Text = "";
            btnPersonalizarTabla.Visible = true;
            btnPersonalizarTabla.Enabled = true;
        }

        private List<Carta> ObtenerSeleccionAleatoria(List<Carta> mazo, int cantidad,
                                                        List<Carton> existentes)
        {
            var rnd = new Random(Guid.NewGuid().GetHashCode());
            List<Carta> sel;
            int intentos = 0;
            do
            {
                var copia = new List<Carta>(mazo);
                for (int i = copia.Count - 1; i > 0; i--)
                {
                    int j = rnd.Next(i + 1);
                    var t = copia[i]; copia[i] = copia[j]; copia[j] = t;
                }
                sel = copia.GetRange(0, cantidad);
                intentos++;
            }
            while (intentos < 100 && existentes != null &&
                   existentes.Any(c => c.IdsEnCarton().SequenceEqual(sel.Select(x => x.Id))));
            return sel;
        }

        // Reemplaza el método GetButtons() para corregir el tipo de retorno y evitar el error CS0029
        private Button[][,] GetButtons()
        {
            return new Button[_numTablas][,];
        }

        // ── Dibujar todos los cartones ────────────────────────────────────
        private void DibujarTodosLosCartones(Button[][,] botonesCarton)
        {
            pnlCartones.Controls.Clear();
            _botonesCarton = botonesCarton;

            int btnSize = _numTablas <= 2 ? 70 : _numTablas <= 4 ? 55 : 44;
            int margen = _numTablas <= 2 ? 5 : 3;

            int anchoCarton = Carton.COLUMNAS * (btnSize + margen) + 10;
            int altoCarton = Carton.FILAS * (btnSize + margen) + 30;

            int cols = _numTablas == 1 ? 1 : _numTablas <= 4 ? 2 : 3;
            int rows = (int)Math.Ceiling(_numTablas / (double)cols);

            AjustarLayoutSegunTablas(cols, rows, anchoCarton, altoCarton);

            // Usar _cartones.Count en vez de _numTablas para evitar index out of range
            int totalTablas = Math.Min(_numTablas, _cartones.Count);

            for (int t = 0; t < totalTablas; t++)
            {
                int col = t % cols;
                int row = t / cols;
                int ox = 10 + col * (anchoCarton + 10);
                int oy = 10 + row * (altoCarton + 10);

                var lblTabla = new Label
                {
                    AutoSize = true,
                    Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(180, 30, 30),
                    Location = new Point(ox, oy),
                    Text = $"Tabla {t + 1}"
                };
                pnlCartones.Controls.Add(lblTabla);

                _botonesCarton[t] = new Button[Carton.FILAS, Carton.COLUMNAS];
                var carton = _cartones[t];

                for (int f = 0; f < Carton.FILAS; f++)
                    for (int c = 0; c < Carton.COLUMNAS; c++)
                    {
                        var carta = carton.Celdas[f, c];
                        var btn = new Button
                        {
                            Size = new Size(btnSize, btnSize),
                            Location = new Point(
                                ox + c * (btnSize + margen),
                                oy + 20 + f * (btnSize + margen)),
                            Tag = new int[] { t, f, c },
                            FlatStyle = FlatStyle.Flat,
                            BackColor = Color.White,
                            Font = new Font("Segoe UI", btnSize > 55 ? 6F : 5F),
                            Text = carta.Nombre,
                            TextImageRelation = TextImageRelation.ImageAboveText,
                            ImageAlign = ContentAlignment.TopCenter,
                            TextAlign = ContentAlignment.BottomCenter,
                            Padding = new Padding(0, 2, 0, 0)
                        };
                        btn.FlatAppearance.BorderColor = Color.FromArgb(180, 30, 30);
                        btn.FlatAppearance.BorderSize = 2;
                        carton.CargarImagenBoton(btn, carta);
                        btn.Click += BtnCarta_Click;
                        pnlCartones.Controls.Add(btn);
                        _botonesCarton[t][f, c] = btn;
                    }
            }

            pnlCartones.PerformLayout();
            pnlCartones.Invalidate(true);
        }

        ///
        private void AjustarLayoutSegunTablas(int cols, int rows, int anchoCarton, int altoCarton)
        {
            int anchoTotal = cols * (anchoCarton + 10) + 10;
            int altoTotal = rows * (altoCarton + 10) + 10;

            // Ajustar picCartaActual
            if (_numTablas >= 5)
            {
                picCartaActual.Size = new Size(110, 160);
                picCartaActual.Location = new Point(12, 24);
            }
            else if (_numTablas >= 3)
            {
                picCartaActual.Size = new Size(130, 195);
                picCartaActual.Location = new Point(18, 24);
            }
            else
            {
                picCartaActual.Size = new Size(155, 226);
                picCartaActual.Location = new Point(24, 24);
            }

            // Usar coordenadas reales: panel izquierdo termina ~210, panel derecho empieza ~1100
            int xInicio = picCartaActual.Right + 10;
            int xFin = 1100; // donde empieza el panel derecho — ajusta si es diferente
            int espacioLibre = xFin - xInicio;

            // Centrar horizontalmente
            int panelX = xInicio + Math.Max(0, (espacioLibre - anchoTotal) / 2);
            int panelY = 41; // mismo Y que el Designer

            pnlCartones.Location = new Point(panelX, panelY);
            pnlCartones.Size = new Size(anchoTotal, altoTotal);

            // Expandir ventana si hace falta
            int anchoNecesario = xFin + 240;
            int altoNecesario = panelY + altoTotal + 80;
            this.ClientSize = new Size(
                Math.Max(this.ClientSize.Width, anchoNecesario),
                Math.Max(this.ClientSize.Height, altoNecesario));
        }
        /// 

        // ── Click en carta ────────────────────────────────────────────────
        private void BtnCarta_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            var pos = (int[])btn.Tag;
            int t = pos[0], f = pos[1], c = pos[2];
            var carton = _cartones[t];
            var carta = carton.Celdas[f, c];

            bool ahora = carton.ToggleMarcar(carta.Id);
            if (ahora) MarcarVisualmente(btn);
            else DesmarcarVisualmente(btn, carton, carta);

            // Figura en progreso
            string figura = _gestor.FiguraEnProgreso(_humano);
            lblFigura.Text = figura != "" ? $"Figura: {figura}" : "";
        }

        private void MarcarVisualmente(Button btn)
        {
            btn.BackColor = Color.FromArgb(120, 60, 60);
            btn.ForeColor = Color.White;
            string rutaFicha = Path.Combine(Application.StartupPath, "imagenes", "ficha.png");
            if (File.Exists(rutaFicha))
            {
                using (var img = Image.FromFile(rutaFicha))
                    btn.Image = new Bitmap(img, new Size(50, 50));
                btn.ImageAlign = ContentAlignment.MiddleCenter;
                btn.Text = "";
            }
            else
            {
                btn.Image = null;
                btn.FlatAppearance.BorderColor = Color.Gold;
            }
        }

        private void DesmarcarVisualmente(Button btn, Carton carton, Carta carta)
        {
            btn.BackColor = Color.White;
            btn.ForeColor = Color.Black;
            btn.FlatAppearance.BorderColor = Color.FromArgb(180, 30, 30);
            btn.Image = null;
            carton.CargarImagenBoton(btn, carta);
            btn.Text = carta.Nombre;
        }

        // ── Siguiente carta (manual) ──────────────────────────────────────
        private void btnSiguienteCarta_Click(object sender, EventArgs e)
        {
            SacarSiguienteCarta();
        }

        private void TimerGriton_Tick(object sender, EventArgs e)
        {
            if (!SacarSiguienteCarta())
                _timerGriton.Stop();
        }

        private bool SacarSiguienteCarta()
        {
            if (_gestor.JuegoTerminado) return false;
            if (!_gestor.HayCartasRestantes)
            {
                MessageBox.Show("¡Se acabaron todas las cartas!\nNadie ganó esta vez.",
                    "Sin más cartas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnSiguienteCarta.Enabled = false;
                _timerGriton.Stop();
                return false;
            }

            _cartaActual = _gestor.SiguienteCarta();
            MostrarCartaRevelada(_cartaActual);
            _cartones[0].ReproducirAudio(_cartaActual);
            _historialCartas.Add(_cartaActual);
            ActualizarHistorial();

            lblCartasRestantes.Text = $"Cartas restantes: {_gestor.CartasRestantes}";
            if (_gestor.CartasRestantes == 0)
                lblCartasRestantes.ForeColor = Color.Red;

            // Verificar bots
            var botGanador = _gestor.BotQueGano();
            if (botGanador != null)
            {
                _timerGriton.Stop();
                MostrarResultado(new List<Jugador> { botGanador }, false);
            }
            return true;
        }

        private void ActualizarHistorial()
        {
            flpHistorial.Controls.Clear();

            foreach (var carta in _historialCartas)
            {
                var pic = new PictureBox();
                pic.Size = new Size(35, 35);
                pic.SizeMode = PictureBoxSizeMode.Zoom;
                pic.BorderStyle = BorderStyle.FixedSingle;
                pic.BackColor = Color.White;

                // Buscar imagen de la carta
                string dir = Path.Combine(Application.StartupPath, "imagenes");
                string ruta = null;
                if (Directory.Exists(dir))
                {
                    var c1 = Directory.GetFiles(dir, $"carta{carta.Id}.*");
                    if (c1.Length > 0) ruta = c1[0];
                    if (ruta == null)
                    {
                        var c2 = Directory.GetFiles(dir, $"{carta.Id:D2}_*.*");
                        if (c2.Length > 0) ruta = c2[0];
                    }
                }

                if (ruta != null && File.Exists(ruta))
                {
                    using (var img = Image.FromFile(ruta))
                        pic.Image = new Bitmap(img);
                }

                // Tooltip con el nombre
                var tip = new ToolTip();
                tip.SetToolTip(pic, carta.Nombre);

                flpHistorial.Controls.Add(pic);
                flpHistorial.Controls.SetChildIndex(pic, 0);
            }

            // Auto-scroll al último
            if (flpHistorial.Controls.Count > 0)
                flpHistorial.ScrollControlIntoView(
                    flpHistorial.Controls[flpHistorial.Controls.Count - 1]);
        }

        // ── Pausar / Reanudar gritón ──────────────────────────────────────
        private void btnPausar_Click(object sender, EventArgs e)
        {
            if (_pausado)
            {
                _timerGriton.Start();
                _pausado = false;
                btnPausar.Text = "⏸ Pausar";
            }
            else
            {
                _timerGriton.Stop();
                _pausado = true;
                btnPausar.Text = "▶ Reanudar";
            }
        }

        // ── Velocidad del gritón ──────────────────────────────────────────
        private void btnMasRapido_Click(object sender, EventArgs e)
        {
            if (_velocidad > 500)
            {
                _velocidad -= 500;
                _timerGriton.Interval = _velocidad;
                lblVelocidad.Text = $"Velocidad: {_velocidad / 1000.0:0.0}s";
            }
        }

        private void btnMasLento_Click(object sender, EventArgs e)
        {
            if (_velocidad < 8000)
            {
                _velocidad += 500;
                _timerGriton.Interval = _velocidad;
                lblVelocidad.Text = $"Velocidad: {_velocidad / 1000.0:0.0}s";
            }
        }

        // ── Mostrar carta revelada ────────────────────────────────────────
        private void MostrarCartaRevelada(Carta carta)
        {
            lblCartaActual.Text = carta.Nombre;
            string baseDir = Application.StartupPath;
            string dir = Path.Combine(baseDir, "imagenes");
            string ruta = null;

            if (Directory.Exists(dir))
            {
                var c1 = Directory.GetFiles(dir, $"carta{carta.Id}.*");
                if (c1.Length > 0) ruta = c1[0];
                if (ruta == null)
                {
                    var c2 = Directory.GetFiles(dir, $"{carta.Id:D2}_*.*");
                    if (c2.Length > 0) ruta = c2[0];
                }
            }

            if (ruta != null && File.Exists(ruta))
            {
                using (var img = Image.FromFile(ruta))
                    picCartaActual.Image = new Bitmap(img);
                picCartaActual.SizeMode = PictureBoxSizeMode.Zoom;
            }
            else
            {
                picCartaActual.Image = null;
                lblCartaActual.Text = carta.Nombre + "\n(sin imagen)";
            }
            ActualizarInfoBots();
        }

        // ── ¡LOTERÍA! ─────────────────────────────────────────────────────
        private void btnGane_Click(object sender, EventArgs e)
        {
            _timerGriton.Stop();
            _pausado = true;
            btnPausar.Text = "▶ Reanudar";

            // Revisar todas las tablas del humano
            var tablasGanadoras = new List<int>();
            for (int t = 0; t < _numTablas; t++)
            {
                var fig = VerificadorGanador.ObtenerFiguraGanada(
                    _cartones[t], _modos, _gestor.CartasReveladas);
                if (fig == "TRAMPA")
                {
                    // Marcar celdas inválidas en rojo
                    MarcarCeldasInvalidas(t);
                    lblEstado.Text = $"Tabla {t + 1}: ¡Trampa detectada!";
                    return;
                }
                if (fig != "") tablasGanadoras.Add(t);
            }

            if (tablasGanadoras.Count == 0)
            {
                // Marcar celdas inválidas en todas las tablas
                for (int t = 0; t < _numTablas; t++)
                    MarcarCeldasInvalidas(t);
                MessageBox.Show("No tienes ninguna figura ganadora todavía.",
                    "Sigue jugando", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string figuraGanada = VerificadorGanador.ObtenerFiguraGanada(
                _cartones[tablasGanadoras[0]], _modos, _gestor.CartasReveladas);

            _humano.Gano = true;
            HistorialScore.AgregarEntrada(_nombreJugador, figuraGanada,
                string.Join("+", _modos.Select(m => m.ToString())));

            MostrarResultado(new List<Jugador> { _humano }, true, figuraGanada);
        }

        private void MarcarCeldasInvalidas(int tablaIdx)
        {
            var invalidas = VerificadorGanador.CeldasInvalidas(
                _cartones[tablaIdx], _gestor.CartasReveladas);

            foreach (var (f, c) in invalidas)
            {
                var btn = _botonesCarton[tablaIdx][f, c];
                btn.BackColor = Color.Red;
            }

            // Restaurar color después de 2 segundos
            var timer = new System.Windows.Forms.Timer();
            timer.Interval = 2000;
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                foreach (var (f, c) in invalidas)
                {
                    var btn = _botonesCarton[tablaIdx][f, c];
                    btn.BackColor = Color.FromArgb(120, 60, 60);
                }
            };
            timer.Start();
        }

        // ── Mostrar resultado / desempate ─────────────────────────────────
        private void MostrarResultado(List<Jugador> ganadores, bool incluyeHumano,
                                       string figura = "")
        {
            btnGane.Enabled = false;
            btnSiguienteCarta.Enabled = false;
            _timerGriton.Stop();

            if (ganadores.Count > 1)
            {
                // Empate — preguntar modo de desempate
                var dr = MessageBox.Show(
                    $"¡Empate entre {string.Join(", ", ganadores.Select(g => g.Nombre))}!\n\n" +
                    "¿Desempatar por carta mayor?\n(No = volver a jugar con las tablas empatadas)",
                    "¡Empate!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    var ganador = _gestor.DesempatarPorCartaMayor(ganadores);
                    string fig2 = ganador != null
                        ? _gestor.ObtenerFiguraGanada(ganador) : "";
                    var formRes = new FormResultado(
                        ganador ?? ganadores[0], ganador == _humano, fig2,
                        $"Desempate por carta mayor");
                    formRes.ShowDialog(this);
                }
                else
                {
                    MessageBox.Show("Ronda de desempate: solo jugarán con las tablas empatadas.",
                        "Desempate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Reiniciar solo con los empatados — simplificado
                    IniciarJuego();
                    return;
                }
            }
            else
            {
                bool esHumano = ganadores.Count > 0 && ganadores[0] == _humano;
                if (esHumano && figura == "")
                    figura = _gestor.ObtenerFiguraGanada(_humano);
                var formRes = new FormResultado(ganadores[0], esHumano, figura);
                formRes.ShowDialog(this);
            }
        }

        // ── Guardar cartón en JSON ────────────────────────────────────────
        private void btnGuardarCarton_Click(object sender, EventArgs e)
        {
            string nombre = _nombreJugador + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string safe = string.Concat(nombre.Split(Path.GetInvalidFileNameChars()));
            string ruta = Path.Combine(_carpetaGuardados, safe + ".json");
            _cartones[0].GuardarJson(ruta);
            ActualizarListaGuardados();
            lblEstado.Text = $"Cartón guardado: {safe}";
        }

        // ── Cargar cartón desde JSON ──────────────────────────────────────
        private void btnCargarCarton_Click(object sender, EventArgs e)
        {
            if (lstGuardados.SelectedItem == null)
            { MessageBox.Show("Selecciona un cartón.", "Sin selección"); return; }

            string nombre = lstGuardados.SelectedItem.ToString();
            string ruta = Path.Combine(_carpetaGuardados, nombre + ".json");
            var carton = Carton.CargarJson(ruta, _gestor.Mazo);
            if (carton == null) { MessageBox.Show("No se pudo cargar.", "Error"); return; }

            _cartones[0] = carton;
            _humano.Carton = carton;
            DibujarTodosLosCartones(GetButtons());
            lblEstado.Text = $"Cartón '{nombre}' cargado.";
        }

        private void ActualizarListaGuardados()
        {
            lstGuardados.Items.Clear();
            if (!Directory.Exists(_carpetaGuardados)) return;
            foreach (var f in Directory.GetFiles(_carpetaGuardados, "*.json"))
                lstGuardados.Items.Add(Path.GetFileNameWithoutExtension(f));
        }

        // ── Lista de jugadores ────────────────────────────────────────────
        private void ActualizarListaJugadores()
        {
            lstJugadores.Items.Clear();
            lstJugadores.Items.Add($"👤 {_nombreJugador} (Tú)");
            foreach (var bot in _bots)
                lstJugadores.Items.Add($"🤖 {bot.Nombre}");
        }

        private void ActualizarInfoBots()
        {
            string info = "";
            foreach (var bot in _bots)
            {
                int m = ContarMarcadas(bot.Carton);
                info += $"{bot.Nombre}: {m}/25 marcadas\n";
            }
            lblInfoBots.Text = info;
        }

        private int ContarMarcadas(Carton carton)
        {
            int cnt = 0;
            for (int f = 0; f < Carton.FILAS; f++)
                for (int c = 0; c < Carton.COLUMNAS; c++)
                    if (carton.Marcadas[f, c]) cnt++;
            return cnt;
        }

        // ── Reiniciar ─────────────────────────────────────────────────────
        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Reiniciar la partida?", "Reiniciar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _timerGriton?.Stop();
                IniciarJuego();
            }
        }

        // ── Menú principal ────────────────────────────────────────────────
        private void btnMenu_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Volver al menú principal?", "Menú",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _timerGriton?.Stop();
                this.FormClosed -= FormJuego_FormClosed;
                new FormInicio().Show();
                this.Close();
            }
        }

        private void FormJuego_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Application.OpenForms.Count == 0)
                Application.Exit();
        }

        private void lblCartaActual_Click(object sender, EventArgs e)
        {

        }

        private void FormJuego_Load(object sender, EventArgs e)
        {
            pnlCartones.Controls.Clear();
            pnlCartones.Size = new Size(10, 10);
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnPersonalizarTabla_Click(object sender, EventArgs e)
        {
            // Solo permitir personalizar antes de empezar
            if (!_pausado || _historialCartas.Count > 0)
            {
                MessageBox.Show("Solo puedes personalizar las tablas antes de iniciar el juego.",
                    "No disponible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Preguntar cuántas tablas quiere personalizar
            int tablaIdx = 0;
            if (_numTablas > 1)
            {
                using (var selector = new FormSelectorTabla(_numTablas))
                {
                    if (selector.ShowDialog(this) != DialogResult.OK) return;
                    tablaIdx = selector.TablaSeleccionada;
                }
            }

            // Abrir el editor de cartón
            var form = new FormCrearCarton(_gestor.Mazo, _nombreJugador);
            if (form.ShowDialog(this) == DialogResult.OK && form.CartonCreado != null)
            {
                _cartones[tablaIdx] = form.CartonCreado;
                DibujarTodosLosCartones(GetButtons());
                lblEstado.Text = $"Tabla {tablaIdx + 1} personalizada ✓";
            }
        }

        private void picCartaActual_Click(object sender, EventArgs e)
        {

        }
    }
}