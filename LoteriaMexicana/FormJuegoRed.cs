using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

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
        private int oy;
        private const int MAX_TABLAS = 6;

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
            _cartones = new List<Carton>();
            if (carton != null) _cartones.Add(carton);

            if (_numTablas > 1 && _gestor != null)
            {
                for (int t = 1; t < _numTablas; t++)
                {
                    var jugadorExtra = new JugadorHumano(_nombreLocal + $"_{t + 1}");
                    _gestor.AgregarJugador(jugadorExtra, _cartones);
                    _cartones.Add(jugadorExtra.Carton);
                }
            }
        }

        private void FormJuegoRed_Load(object sender, EventArgs e)
        {
            Directory.CreateDirectory(_carpetaGuardados);
            lblJugador.Text = $"Jugador: {_nombreLocal}";
            lblModo.Text = "Modo: " + string.Join(", ", _modos.Select(m => m.ToString()));
            lblRol.Text = _esHost ? "👑 Host (Gritón)" : "👤 Cliente";

            // Configuración del panel de historial: flujo vertical y scroll
            if (flpHistorial != null)
            {
                flpHistorial.FlowDirection = FlowDirection.TopDown;
                flpHistorial.WrapContents = false;
                flpHistorial.AutoScroll = true;
            }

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

                // El servidor notifica cuando un cliente envía un cartón
                _servidor.CartonRecibido += datos => InvocarUI(() => ProcesarCartonRecibido(datos));
            }
            else
            {
                btnSiguienteCarta.Visible = false;
                btnPausar.Visible = false;
                btnMasRapido.Visible = false;
                btnMasLento.Visible = false;

                // El cliente recibe la carta por evento y actualiza UI
                _cliente.CartaRevelada += d => InvocarUI(() => RecibirCarta(d));
                _cliente.JugadorGano += d => InvocarUI(() => MostrarResultadoRed(d));
                _cliente.ModoActualizado += dm => InvocarUI(() => AplicarCambioModo(dm, "el gritón"));
                _cliente.ChatRecibido += d => InvocarUI(() => AgregarChat(d.Remitente, d.Texto));

                // Recibir cartón nuevo broadcast por el host
                _cliente.NuevoCarton += datos => InvocarUI(() => AgregarTablaDesdeDatos(datos));

                _cliente.Desconectado += () => InvocarUI(() =>
                    MessageBox.Show("Desconectado del servidor.", "Red"));
            }
        }

        private void ActualizarListaJugadores()
        {
        }

        private void AgregarTablaDesdeDatos(DatosCarton datos)
        {
            throw new NotImplementedException();
        }

        private void ProcesarCartonRecibido(DatosCarton datos)
        {
            throw new NotImplementedException();
        }

        private void AgregarChat(string remitente, string texto)
        {
            throw new NotImplementedException();
        }

        private void InvocarUI(Action value)
        {
            throw new NotImplementedException();
        }

        private void MostrarResultadoRed(DatosGanador d)
        {
            throw new NotImplementedException();
        }

        private void AplicarCambioModo(DatosModo dm, string n)
        {
            throw new NotImplementedException();
        }

        private void ProcesarGritoLoteria(string n)
        {
            throw new NotImplementedException();
        }

        //////////
        // ── Dibujar cartón ────────────────────────────────────────────────
        private void DibujarCarton()
        {
            pnlCarton.Controls.Clear();
            _botones = new Button[_cartones.Count, Carton.FILAS, Carton.COLUMNAS];

            int btnSize = _cartones.Count <= 2 ? 70 : _cartones.Count <= 4 ? 55 : 44;
            int margen = _cartones.Count <= 2 ? 4 : 3;

            int anchoCarton = Carton.COLUMNAS * (btnSize + margen) + 10;
            int altoCarton = Carton.FILAS * (btnSize + margen) + 30;

            int cols = _cartones.Count == 1 ? 1 : _cartones.Count <= 4 ? 2 : 3;
            int rows = (int)Math.Ceiling(_cartones.Count / (double)cols);

            pnlCarton.Size = new System.Drawing.Size(
                cols * (anchoCarton + 10) + 10,
                rows * (altoCarton + 10) + 10);

            // Ajustar picCartaActual según número de tablas
            if (_cartones.Count >= 5)
                picCartaActual.Size = new System.Drawing.Size(110, 160);
            else if (_cartones.Count >= 3)
                picCartaActual.Size = new System.Drawing.Size(130, 195);
            else
                picCartaActual.Size = new System.Drawing.Size(155, 226);

            for (int t = 0; t < _cartones.Count; t++)
            {
                int col = t % cols;
                int row = t / cols;
                int ox = 10 + col * (anchoCarton + 10);
                int oy = 10 + row * (altoCarton + 10);

                var lblTabla = new Label
                {
                    AutoSize = true,
                    Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold),
                    ForeColor = System.Drawing.Color.FromArgb(180, 30, 30),
                    Location = new System.Drawing.Point(ox, oy),
                    Text = $"Tabla {t + 1}"
                };
                pnlCarton.Controls.Add(lblTabla);

                for (int f = 0; f < Carton.FILAS; f++)
                    for (int c = 0; c < Carton.COLUMNAS; c++)
                    {
                        var carta = _cartones[t].Celdas[f, c];
                        var btn = new Button
                        {
                            Size = new System.Drawing.Size(btnSize, btnSize),
                            Location = new System.Drawing.Point(ox + c * (btnSize + margen),
                                                                oy + 20 + f * (btnSize + margen)),
                            Tag = new int[] { t, f, c },
                            FlatStyle = FlatStyle.Flat,
                            BackColor = System.Drawing.Color.White,
                            Font = new System.Drawing.Font("Segoe UI", btnSize > 55 ? 6F : 5F),
                            Text = carta.Nombre,
                            TextImageRelation = TextImageRelation.ImageAboveText,
                            ImageAlign = ContentAlignment.MiddleCenter,
                            TextAlign = ContentAlignment.BottomCenter,
                            Padding = new Padding(0, 2, 0, 0)
                        };
                        btn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(180, 30, 30);
                        btn.FlatAppearance.BorderSize = 2;
                        _cartones[t].CargarImagenBoton(btn, carta);
                        btn.Click += BtnCarta_Click;
                        pnlCarton.Controls.Add(btn);
                        _botones[t, f, c] = btn;
                    }
            }
            int xDesdeImg = picCartaActual.Right + 8;
            int espacioPnl = this.ClientSize.Width - 230 - xDesdeImg;
            int centradoX = xDesdeImg + Math.Max(0, (espacioPnl - pnlCarton.Width) / 2);
            pnlCarton.Location = new Point(centradoX, pnlCarton.Location.Y);
        }
        //////////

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
            if (_gestor == null || _gestor.JuegoTerminado) return false;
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

            // 4. Historial — ahora usa flpHistorial (FlowLayoutPanel) para miniaturas
            ActualizarHistorial();
        }

        private void ReproducirSonido(Carta carta)
        {
            throw new NotImplementedException();
        }

        private void ActualizarHistorial()
        {
            throw new NotImplementedException();
        }

        private string BuscarRutaImagen(Carta carta)
        {
            string dir = Path.Combine(Application.StartupPath, ("imageninternal void AgregarSegundaTabla(Carton carton2"));
            {
                throw new NotImplementedException();
            }
        }

        internal void AgregarSegundaTabla(Carton carton2)
        {
            throw new NotImplementedException();
        }
    }
}
