using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace LoteriaMexicana
{
    public partial class FormJuegoRed : Form
    {
        // Red
        private readonly ServidorLoteria _servidor;
        private readonly ClienteLoteria _cliente;
        private readonly bool _esHost;

        // Juego
        private readonly GestorJuego _gestor;
        private List<Carton> _cartones;
        private Button[,,] _botones;
        private readonly string _nombreLocal;
        private List<ModoGanar> _modos;
        private bool _dobles;
        private readonly List<string> _todosJugadores;
        private System.Windows.Forms.Timer _timerGriton;
        private int _velocidad = 3000;
        private bool _pausado = true;
        private readonly List<Carta> _historialCartas = new List<Carta>();
        private readonly string _carpetaGuardados = "cartones_guardados";
        private readonly int _numTablas;
        private Carta _cartaActual;
        private ListBox lstHistorial;

        public FormJuegoRed(
            string nombreLocal, List<ModoGanar> modos, bool dobles,
            Carton carton, GestorJuego gestor, ServidorLoteria servidor,
            ClienteLoteria cliente, List<string> todosJugadores, int numTablas = 1)
        {
            InitializeComponent();
            _nombreLocal = nombreLocal;
            _modos = modos;
            _dobles = dobles;
            _numTablas = numTablas;
            _gestor = gestor;
            _servidor = servidor;
            _cliente = cliente;
            _esHost = servidor != null;
            _todosJugadores = todosJugadores ?? new List<string>();
            _cartones = new List<Carton> { carton };

            if (_numTablas > 1 && _gestor != null)
            {
                var jugadorExtra = new JugadorHumano(_nombreLocal + "_2");
                _gestor.AgregarJugador(jugadorExtra, _cartones);
                _cartones.Add(jugadorExtra.Carton);
            }
        }

        private void FormJuegoRed_Load(object sender, EventArgs e)
        {
            Directory.CreateDirectory(_carpetaGuardados);
            lblJugador.Text = $"Jugador: {_nombreLocal}";
            lblModo.Text = "Modo: " + string.Join(", ", _modos.Select(m => m.ToString()));
            lblRol.Text = _esHost ? "👑 Host (Gritón)" : "👤 Cliente";

            ActualizarListaJugadores();
            DibujarCarton();

            if (_esHost)
            {
                _timerGriton = new System.Windows.Forms.Timer { Interval = _velocidad };
                _timerGriton.Tick += (s, ev) => SacarSiguienteCarta();
                btnSiguienteCarta.Visible = true;
                btnPausar.Visible = true;
                btnMasRapido.Visible = true;
                btnMasLento.Visible = true;

                _servidor.GritoLoteria += n => InvocarUI(() => ProcesarGritoLoteria(n));
                _servidor.ModoSolicitado += (n, dm) => InvocarUI(() => AplicarCambioModo(dm, n));
                _servidor.ChatRecibido += d => InvocarUI(() => AgregarChat(d.Remitente, d.Texto));
            }
            else
            {
                btnSiguienteCarta.Visible = false;
                btnPausar.Visible = false;
                btnMasRapido.Visible = false;
                btnMasLento.Visible = false;

                // FIX: el cliente recibe la carta por evento y actualiza UI
                _cliente.CartaRevelada += d => InvocarUI(() => RecibirCarta(d));
                _cliente.JugadorGano += d => InvocarUI(() => MostrarResultadoRed(d));
                _cliente.ModoActualizado += dm => InvocarUI(() => AplicarCambioModo(dm, "el gritón"));
                _cliente.ChatRecibido += d => InvocarUI(() => AgregarChat(d.Remitente, d.Texto));
                _cliente.Desconectado += () => InvocarUI(() =>
                    MessageBox.Show("Desconectado del servidor.", "Red"));
            }
        }

        // ── Dibujar cartón ────────────────────────────────────────────────
        private void DibujarCarton()
        {
            pnlCarton.Controls.Clear();
            _botones = new Button[_cartones.Count, Carton.FILAS, Carton.COLUMNAS];
            int btnSize = 70, margen = 4;
            int anchoCarton = Carton.COLUMNAS * (btnSize + margen) + 10;
            int altoCarton = Carton.FILAS * (btnSize + margen) + 30;

            for (int t = 0; t < _cartones.Count; t++)
            {
                int ox = 10 + t * (anchoCarton + 10);
                int oy = 10;

                var lblTabla = new Label
                {
                    AutoSize = true,
                    Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(180, 30, 30),
                    Location = new Point(ox, oy),
                    Text = $"Tabla {t + 1}"
                };
                pnlCarton.Controls.Add(lblTabla);




                for (int f = 0; f < Carton.FILAS; f++)
                    for (int c = 0; c < Carton.COLUMNAS; c++)
                    {
                        var carta = _cartones[t].Celdas[f, c];
                        var btn = new Button
                        {
                            Size = new Size(btnSize, btnSize),
                            Location = new Point(ox + c * (btnSize + margen),
                                                          oy + 20 + f * (btnSize + margen)),
                            Tag = new int[] { t, f, c },
                            FlatStyle = FlatStyle.Flat,
                            BackColor = Color.White,
                            Font = new Font("Segoe UI", 6F),
                            TextImageRelation = TextImageRelation.ImageAboveText,
                            ImageAlign = ContentAlignment.MiddleCenter,
                            TextAlign = ContentAlignment.BottomCenter,
                            Padding = new Padding(0, 2, 0, 0)
                        };
                        btn.FlatAppearance.BorderColor = Color.FromArgb(180, 30, 30);
                        btn.FlatAppearance.BorderSize = 2;
                        btn.FlatAppearance.MouseDownBackColor = Color.Transparent;
                        btn.FlatAppearance.MouseOverBackColor = Color.Transparent;
                        _cartones[t].CargarImagenBoton(btn, carta);
                        btn.Click += BtnCarta_Click;
                        pnlCarton.Controls.Add(btn);
                        _botones[t, f, c] = btn;
                    }
            }

            pnlCarton.Size = new Size(
                _cartones.Count * (anchoCarton + 10) + 10,
                altoCarton + 20);
        }

        // ── Click en carta ────────────────────────────────────────────────
        private void BtnCarta_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            var pos = (int[])btn.Tag;
            int t = pos[0], f = pos[1], c = pos[2];
            var carta = _cartones[t].Celdas[f, c];
            bool marcada = _cartones[t].ToggleMarcar(carta.Id);
            if (marcada) MarcarVisualmente(btn);
            else DesmarcarVisualmente(btn, carta, t);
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
                btn.Text = "";
            }
            else { btn.Image = null; btn.Text = "✔"; }
        }

        private void DesmarcarVisualmente(Button btn, Carta carta, int tablaIdx)
        {
            btn.BackColor = Color.White;
            btn.ForeColor = Color.Black;
            btn.Image = null;
            btn.FlatAppearance.BorderColor = Color.FromArgb(180, 30, 30);
            _cartones[tablaIdx].CargarImagenBoton(btn, carta);
        }

        // ── HOST: sacar carta ─────────────────────────────────────────────
        private bool SacarSiguienteCarta()
        {
            if (_gestor.JuegoTerminado) return false;
            if (!_gestor.HayCartasRestantes)
            {
                MessageBox.Show("¡Se acabaron todas las cartas!\nNadie ganó esta vez.",
                    "Sin más cartas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnSiguienteCarta.Enabled = false;
                _timerGriton?.Stop();
                return false;
            }

            _cartaActual = _gestor.SiguienteCarta();

            // FIX: llamar MostrarCarta (que actualiza imagen + historial) en vez de la versión vacía
            MostrarCarta(_cartaActual);

            lblCartasRestantes.Text = $"Cartas restantes: {_gestor.CartasRestantes}";
            if (_gestor.CartasRestantes == 0)
                lblCartasRestantes.ForeColor = Color.Red;

            var botGanador = _gestor.BotQueGano();
            if (botGanador != null)
            {
                _timerGriton?.Stop();
                var datos = new DatosGanador
                {
                    NombreGanador = botGanador.Nombre,
                    Figura = _gestor.ObtenerFiguraGanada(botGanador)
                };
                MostrarResultadoRed(datos);
            }
            return true;
        }

        // ── CLIENTE: recibir carta del servidor ───────────────────────────
        private void RecibirCarta(DatosCartaRevelada datos)
        {
            // Buscar la carta en el mazo local para tener el objeto completo
            var gestorTemp = new GestorJuego(_modos, false);
            var carta = gestorTemp.Mazo.FirstOrDefault(c => c.Id == datos.Id)
                        ?? new Carta(datos.Id, datos.Nombre);

            // FIX: usar MostrarCarta para actualizar imagen e historial igual que el host
            MostrarCarta(carta);

            lblCartasRestantes.Text = $"Cartas restantes: {datos.CartasRestantes}";

            // Marcar automáticamente en todos los cartones del cliente
            for (int t = 0; t < _cartones.Count; t++)
            {
                _cartones[t].Marcar(datos.Id);
                for (int f = 0; f < Carton.FILAS; f++)
                    for (int c = 0; c < Carton.COLUMNAS; c++)
                        if (_cartones[t].Celdas[f, c].Id == datos.Id && _cartones[t].Marcadas[f, c])
                            MarcarVisualmente(_botones[t, f, c]);
            }
        }

        // ── Mostrar carta actual + historial (HOST y CLIENTE) ─────────────
        // FIX: este es el método central que antes estaba vacío en el host
        private void MostrarCarta(Carta carta)
        {
            _cartaActual = carta;
            _historialCartas.Add(carta);

            // 1. Nombre en label
            lblCartaActual.Text = carta.Nombre;

            // 2. Imagen en picCartaActual
            string ruta = BuscarRutaImagen(carta);
            if (ruta != null && File.Exists(ruta))
            {
                try
                {
                    using (var img = Image.FromFile(ruta))
                        picCartaActual.Image = new Bitmap(img);
                    picCartaActual.SizeMode = PictureBoxSizeMode.Zoom;
                }
                catch { picCartaActual.Image = null; }
            }
            else
            {
                picCartaActual.Image = null;
            }

            // 3. Sonido
            ReproducirSonido(carta);

            // 4. Historial — FIX: usar lstHistorial del Designer directamente
            ActualizarHistorial();
        }

        private string BuscarRutaImagen(Carta carta)
        {
            string dir = Path.Combine(Application.StartupPath, "imagenes");
            if (!Directory.Exists(dir)) return null;
            var f1 = Directory.GetFiles(dir, $"carta{carta.Id}.*");
            if (f1.Length > 0) return f1[0];
            var f2 = Directory.GetFiles(dir, $"{carta.Id:D2}_*.*");
            if (f2.Length > 0) return f2[0];
            var f3 = Directory.GetFiles(dir, $"{carta.Id}_*.*");
            return f3.Length > 0 ? f3[0] : null;
        }

        private void ReproducirSonido(Carta carta)
        {
            try
            {
                string dir = Path.Combine(Application.StartupPath, "audios");
                if (!Directory.Exists(dir)) return;
                string[] archivos = Directory.GetFiles(dir, $"{carta.Id:D2}_*.*");
                if (archivos.Length == 0)
                    archivos = Directory.GetFiles(dir, $"carta{carta.Id}.*");
                if (archivos.Length == 0)
                    archivos = Directory.GetFiles(dir, $"{carta.Id}_*.*");
                if (archivos.Length == 0) return;

                string ext = Path.GetExtension(archivos[0]).ToLower();
                if (ext == ".wav")
                {
                    var sp = new System.Media.SoundPlayer(archivos[0]);
                    sp.Play();
                }
                else
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = archivos[0],
                        UseShellExecute = true,
                        WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden
                    });
                }
            }
            catch { }
        }

        // FIX: usar lstHistorial del Designer (no un campo local nunca asignado)
        private void ActualizarHistorial()
        {
            if (lstHistorial == null || lstHistorial.IsDisposed) return;

            lstHistorial.BeginUpdate();
            lstHistorial.Items.Clear();

            // Mostrar en orden inverso: la más reciente arriba
            for (int i = _historialCartas.Count - 1; i >= 0; i--)
            {
                var c = _historialCartas[i];
                lstHistorial.Items.Add($"{i + 1}. {c.Nombre}");
            }

            lstHistorial.EndUpdate();

            // La carta más reciente queda al inicio (índice 0), no hace falta scroll
        }

        // ── ¡LOTERÍA! ─────────────────────────────────────────────────────
        private void btnGane_Click(object sender, EventArgs e)
        {
            if (_esHost)
            {
                _timerGriton?.Stop();
                _pausado = true;
                if (btnPausar != null) btnPausar.Text = "▶ Reanudar";

                string figuraGanada = "";
                for (int t = 0; t < _cartones.Count; t++)
                {
                    var fig = VerificadorGanador.ObtenerFiguraGanada(
                        _cartones[t], _modos, _gestor.CartasReveladas);
                    if (fig != "" && fig != "TRAMPA") { figuraGanada = fig; break; }
                }

                if (figuraGanada == "")
                {
                    MessageBox.Show("No tienes figura ganadora aún.", "Sigue jugando",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var datos = new DatosGanador { NombreGanador = _nombreLocal, Figura = figuraGanada };
                _servidor.BroadcastGanador(datos);
                MostrarResultadoRed(datos);
            }
            else
            {
                _cliente.EnviarLoteria();
            }
        }

        private void ProcesarGritoLoteria(string nombre)
        {
            MessageBox.Show($"¡{nombre} gritó LOTERÍA! Verificando...", "¡LOTERÍA!");
        }

        private void MostrarResultadoRed(DatosGanador datos)
        {
            bool esYo = datos.NombreGanador.Equals(_nombreLocal, StringComparison.OrdinalIgnoreCase);
            var jugadorGanador = new JugadorHumano(datos.NombreGanador);
            var formRes = new FormResultado(jugadorGanador, esYo, datos.Figura);
            formRes.ShowDialog(this);
        }

        // ── Cambiar modo ──────────────────────────────────────────────────
        private void btnCambiarModo_Click(object sender, EventArgs e)
        {
            _timerGriton?.Stop();
            _pausado = true;
            if (_esHost && btnPausar != null) btnPausar.Text = "▶ Reanudar";

            var form = new FormCambiarModo(_modos, _dobles);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _modos = form.ModosSeleccionados;
                _dobles = form.Dobles;
                var dm = new DatosModo { Modos = _modos, Dobles = _dobles };

                if (_esHost)
                {
                    _servidor.BroadcastModo(dm);
                    AplicarCambioModo(dm, _nombreLocal);
                }
                else
                {
                    _cliente.EnviarCambioModo(_modos, _dobles);
                    AplicarCambioModo(dm, _nombreLocal);
                }
            }
        }

        private void AplicarCambioModo(DatosModo dm, string quien)
        {
            _modos = dm.Modos;
            _dobles = dm.Dobles;
            lblModo.Text = "Modo: " + string.Join(", ", _modos.Select(m => m.ToString()));
            AgregarChat("Sistema", $"{quien} cambió el modo a: {string.Join(", ", _modos)}");
        }

        // ── Chat ──────────────────────────────────────────────────────────
        private void btnEnviarChat_Click(object sender, EventArgs e)
        {
            string texto = txtChatInput.Text.Trim();
            if (string.IsNullOrEmpty(texto)) return;

            if (_esHost)
            {
                // El host ve su propio mensaje y lo broadcast a los clientes
                AgregarChat(_nombreLocal, texto);
                _servidor?.BroadcastChat(new DatosChat { Remitente = _nombreLocal, Texto = texto });
            }
            else
            {
                _cliente?.EnviarChat(texto);
                // El cliente no se agrega localmente: espera el echo del servidor
            }
            txtChatInput.Clear();
            txtChatInput.Focus();
        }

        private void txtChatInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnEnviarChat_Click(sender, e);
            }
        }

        private void AgregarChat(string remitente, string texto)
        {
            lstChat.Items.Add($"[{DateTime.Now:HH:mm}] {remitente}: {texto}");
            lstChat.TopIndex = lstChat.Items.Count - 1;
        }

        // ── Controles del gritón ──────────────────────────────────────────
        private void btnSiguienteCarta_Click(object sender, EventArgs e) => SacarSiguienteCarta();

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

        private void btnMasRapido_Click(object sender, EventArgs e)
        {
            if (_velocidad > 500) _velocidad -= 500;
            _timerGriton.Interval = _velocidad;
            lblVelocidad.Text = $"Velocidad: {_velocidad / 1000.0:0.0}s";
        }

        private void btnMasLento_Click(object sender, EventArgs e)
        {
            if (_velocidad < 8000) _velocidad += 500;
            _timerGriton.Interval = _velocidad;
            lblVelocidad.Text = $"Velocidad: {_velocidad / 1000.0:0.0}s";
        }

        // ── Guardar / Cargar cartón ───────────────────────────────────────
        private void btnGuardarCarton_Click(object sender, EventArgs e)
        {
            string nombre = _nombreLocal + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string safe = string.Concat(nombre.Split(Path.GetInvalidFileNameChars()));
            string ruta = Path.Combine(_carpetaGuardados, safe + ".json");
            _cartones[0].GuardarJson(ruta);
            MessageBox.Show($"Cartón guardado: {safe}", "Guardado",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCargarCarton_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.InitialDirectory = Path.GetFullPath(_carpetaGuardados);
                dlg.Filter = "JSON|*.json";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    var gestorTemp = new GestorJuego(_modos, _dobles);
                    var carton = Carton.CargarJson(dlg.FileName, gestorTemp.Mazo);
                    if (carton != null)
                    {
                        _cartones[0] = carton;
                        DibujarCarton();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo cargar el cartón.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // ── Segunda tabla (llamado desde FormSala) ────────────────────────
        public void AgregarSegundaTabla(Carton carton2)
        {
            _cartones.Add(carton2);
            DibujarCarton();
        }

        // ── Lista de jugadores ────────────────────────────────────────────
        private void ActualizarListaJugadores()
        {
            lstJugadores.Items.Clear();
            foreach (var j in _todosJugadores)
                lstJugadores.Items.Add(j == _nombreLocal ? $"👤 {j} (Tú)" : $"👥 {j}");
        }

        // ── Menú ──────────────────────────────────────────────────────────
        private void btnMenu_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Volver al menú?", "Menú",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _timerGriton?.Stop();
                _servidor?.Detener();
                _cliente?.Desconectar();
                new FormInicio().Show();
                this.Close();
            }
        }

        // ── Helpers ──────────────────────────────────────────────────────
        private void InvocarUI(Action a)
        {
            if (InvokeRequired) Invoke(a); else a();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _timerGriton?.Stop();
            _servidor?.Detener();
            _cliente?.Desconectar();
            base.OnFormClosing(e);
        }
    }
}