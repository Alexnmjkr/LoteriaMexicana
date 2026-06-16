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
                for (int i = 1; i < numTablas && i < MAX_TABLAS; i++)
                {
                    var jugadorExtra = new JugadorHumano(_nombreLocal + $"_{i + 1}");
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

        // ── Dibujar cartón ────────────────────────────────────────────────
        private void DibujarCarton()
        {
            // Limpiar y preparar un FlowLayoutPanel dentro de pnlCarton para que las tablas se agrupen y hagan wrap automáticamente
            pnlCarton.Controls.Clear();

            var fl = new FlowLayoutPanel
            {
                Location = new Point(0, 0),
                Size = pnlCarton.ClientSize,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = pnlCarton.BackColor
            };
            pnlCarton.Controls.Add(fl);

            _botones = new Button[_cartones.Count, Carton.FILAS, Carton.COLUMNAS];
            int btnSize = 70, margen = 6;
            int maxCols = Math.Min(3, _cartones.Count); // Hasta 3 columnas por fila
            int anchoCarton = Carton.COLUMNAS * (btnSize + margen) + 20;
            int altoCarton = Carton.FILAS * (btnSize + margen) + 36;

            fl.SuspendLayout();

            for (int t = 0; t < _cartones.Count; t++)
            {
                // Panel contenedor por cartón (tiene su propio layout absoluto para mantener la apariencia)
                var panelCarton = new Panel
                {
                    Size = new Size(anchoCarton, altoCarton),
                    Margin = new Padding(8),
                    BackColor = Color.Transparent
                };
                fl.Controls.Add(panelCarton);

                var lblTabla = new Label
                {
                    AutoSize = false,
                    Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(180, 30, 30),
                    Location = new Point(4, 0),
                    Size = new Size(anchoCarton - 8, 18),
                    Text = $"Tabla {t + 1}"
                };
                panelCarton.Controls.Add(lblTabla);

                // Posicionar botones dentro del panelCarton
                for (int f = 0; f < Carton.FILAS; f++)
                {
                    for (int c = 0; c < Carton.COLUMNAS; c++)
                    {
                        var carta = _cartones[t].Celdas[f, c];
                        var btn = new Button
                        {
                            Size = new Size(btnSize, btnSize),
                            Location = new Point(6 + c * (btnSize + margen), 20 + f * (btnSize + margen)),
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
                        panelCarton.Controls.Add(btn);
                        _botones[t, f, c] = btn;
                    }
                }
            }

            fl.ResumeLayout();
            // Ajuste final: si el tamaño del panel cambia en tiempo de ejecución, mantiene scroll
            pnlCarton.Resize += (s, e) => fl.Size = pnlCarton.ClientSize;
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
