using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LoteriaMexicana
{
    public partial class FormSala : Form
    {
        private ServidorLoteria _servidor;
        private ClienteLoteria _cliente;
        private readonly bool _esHost;
        private string _nombreLocal;
        private List<ModoGanar> _modos;
        private bool _dobles;
        private bool _cartasDobles;

        public FormSala(string nombre, List<ModoGanar> modos, bool dobles,
                        bool esHost, bool cartasDobles = false)
        {
            InitializeComponent();
            _nombreLocal = nombre;
            _modos = modos;
            _dobles = dobles;
            _esHost = esHost;
            _cartasDobles = cartasDobles;
        }

        private void FormSala_Load(object sender, EventArgs e)
        {
            // Mostrar controles según rol
            if (_esHost)
            {
                this.Text = "Sala Multijugador — Host";
                lblTitulo.Text = "👑 Sala de Host";
                lblTitulo.ForeColor = Color.FromArgb(180, 30, 30);

                // Mostrar controles de host
                panelHost.Visible = true;
                panelCliente.Visible = false;

                lblTuNombre.Text = $"Tu nombre: {_nombreLocal}  (Host)";
                IniciarComoHost();
            }
            else
            {
                this.Text = "Sala Multijugador — Unirse";
                lblTitulo.Text = "🔗 Unirse a partida";
                lblTitulo.ForeColor = Color.FromArgb(30, 100, 180);

                // Mostrar controles de cliente
                panelHost.Visible = false;
                panelCliente.Visible = true;

                lblTuNombre.Text = $"Tu nombre: {_nombreLocal}";
            }
        }

        // ── HOST ──────────────────────────────────────────────────────────
        private void IniciarComoHost()
        {
            _servidor = new ServidorLoteria();
            _servidor.JugadorUnido += n => InvocarUI(() => { Log($"✅ {n} se unió"); RefrescarLista(); });
            _servidor.JugadorSalio += n => InvocarUI(() => { Log($"❌ {n} salió"); RefrescarLista(); });
            _servidor.GritoLoteria += n => InvocarUI(() => Log($"🎉 {n} gritó ¡LOTERÍA!"));
            _servidor.ChatRecibido += d => InvocarUI(() =>
            {
                Log($"💬 {d.Remitente}: {d.Texto}");
                lstChat.Items.Add($"[{DateTime.Now:HH:mm}] {d.Remitente}: {d.Texto}");
                lstChat.TopIndex = lstChat.Items.Count - 1;
            });
            _servidor.ModoSolicitado += (n, dm) => InvocarUI(() =>
            {
                _modos = dm.Modos;
                _dobles = dm.Dobles;
                _servidor.BroadcastModo(dm);
                Log($"🎲 {n} cambió el modo");
            });

            _servidor.Iniciar();
            string ip = _servidor.ObtenerIPLocal();
            lblIPHost.Text = $"Tu IP: {ip}:7777";
            lblIPHost.ForeColor = Color.DarkGreen;
            Log("Servidor iniciado. Esperando jugadores...");
            RefrescarLista();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            if (chkModoAleatorio.Checked)
            {
                var todosLosModos = Enum.GetValues(typeof(ModoGanar)).Cast<ModoGanar>().ToList();
                var rnd = new Random();
                _modos = new List<ModoGanar> { todosLosModos[rnd.Next(todosLosModos.Count)] };
                _servidor.BroadcastModo(new DatosModo { Modos = _modos, Dobles = _dobles });
                Log($"🎲 Modo aleatorio: {_modos[0]}");
            }

            var nombresClientes = _servidor.NombresJugadores;
            var todosJugadores = new List<string> { _nombreLocal };
            todosJugadores.AddRange(nombresClientes);

            bool cartasDobles = chkCartasDobles.Checked;

            var gestor = new GestorJuego(_modos[0], _dobles);
            var cartones = new List<Carton>();
            foreach (var nombre in todosJugadores)
            {
                var jug = new JugadorHumano(nombre);
                gestor.AgregarJugador(jug, cartasDobles);
                cartones.Add(jug.Carton);
            }

            // Enviar datos a clientes
            var datosClientes = new List<DatosIniciarJuego>();
            for (int i = 1; i < todosJugadores.Count; i++)
            {
                var ids = new List<int>();
                for (int f = 0; f < Carton.FILAS; f++)
                    for (int c = 0; c < Carton.COLUMNAS; c++)
                        ids.Add(cartones[i].Celdas[f, c].Id);

                datosClientes.Add(new DatosIniciarJuego
                {
                    Modos = _modos,
                    Dobles = _dobles,
                    Carton = new DatosCarton
                    { NombreJugador = todosJugadores[i], IdsCartas = ids },
                    TodosJugadores = todosJugadores,
                    CartasDobles = cartasDobles
                });
            }
            _servidor.EnviarInicioJuego(datosClientes);

            // Host abre su juego
            var formJuego = new FormJuegoRed(
                _nombreLocal, _modos, _dobles,
                cartones[0], gestor, _servidor, null,
                todosJugadores, numTablas: (int)nudTablas.Value);
            formJuego.Show();
            this.Hide();
        }

        // ── CLIENTE ───────────────────────────────────────────────────────
        private void btnConectar_Click(object sender, EventArgs e)
        {
            string ip = txtIP.Text.Trim();
            if (string.IsNullOrEmpty(ip)) { MessageBox.Show("Escribe la IP del host."); return; }
            btnConectar.Enabled = false;

            _cliente = new ClienteLoteria();
            _cliente.Bienvenido += n => InvocarUI(() =>
            {
                _nombreLocal = n;
                lblTuNombre.Text = $"Tu nombre: {n}";
                Log($"Conectado como '{n}'");
            });
            _cliente.SalaActualizada += s => InvocarUI(() =>
            {
                lstJugadores.Items.Clear();
                lstJugadores.Items.Add("👑 Host");
                foreach (var j in s.Jugadores)
                    lstJugadores.Items.Add("👤 " + j);
            });
            _cliente.JuegoIniciado += datos => InvocarUI(() => AbrirJuegoCliente(datos));
            _cliente.ModoActualizado += dm => InvocarUI(() =>
            {
                _modos = dm.Modos;
                Log($"🎲 Modo: {string.Join(", ", dm.Modos)}");
            });
            _cliente.ChatRecibido += d => InvocarUI(() =>
            {
                lstChat.Items.Add($"[{DateTime.Now:HH:mm}] {d.Remitente}: {d.Texto}");
                lstChat.TopIndex = lstChat.Items.Count - 1;
            });
            _cliente.ErrorConexion += m => InvocarUI(() =>
            { Log("Error: " + m); btnConectar.Enabled = true; });
            _cliente.Desconectado += () => InvocarUI(() => Log("Desconectado."));

            if (_cliente.Conectar(ip))
            {
                _cliente.IniciarEscucha();
                _cliente.EnviarUnirse(_nombreLocal);
            }
            else btnConectar.Enabled = true;
        }

        private void AbrirJuegoCliente(DatosIniciarJuego datos)
        {
            var gestorTemp = new GestorJuego(datos.Modos[0], datos.Dobles);
            var mapaCartas = gestorTemp.Mazo.ToDictionary(c => c.Id);
            var listaCartas = datos.Carton.IdsCartas.Select(id =>
                mapaCartas.ContainsKey(id) ? mapaCartas[id] : new Carta(id, $"Carta{id}")).ToList();

            // Reconstruir cartón respetando cartas dobles (los IDs ya vienen con duplicados si aplica)
            var carton = new Carton(datos.Carton.NombreJugador, listaCartas, false);

            var formJuego = new FormJuegoRed(
                _nombreLocal, datos.Modos, datos.Dobles,
                carton, null, null, _cliente,
                datos.TodosJugadores);
            formJuego.Show();
            this.Hide();
        }

        // ── Chat ──────────────────────────────────────────────────────────
        private void btnEnviarChat_Click(object sender, EventArgs e)
        {
            string texto = txtChatInput.Text.Trim();
            if (string.IsNullOrEmpty(texto)) return;
            if (_esHost)
            {
                lstChat.Items.Add($"[{DateTime.Now:HH:mm}] {_nombreLocal}: {texto}");
                lstChat.TopIndex = lstChat.Items.Count - 1;
            }
            else _cliente?.EnviarChat(texto);
            txtChatInput.Clear();
        }

        private void txtChatInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) btnEnviarChat_Click(sender, e);
        }

        // ── Diseñar carta ─────────────────────────────────────────────────
        private void btnDisenarCarta_Click(object sender, EventArgs e)
        {
            var form = new FormDisenarCarta();
            form.ShowDialog(this);
        }

        // ── Helpers ───────────────────────────────────────────────────────
        private void RefrescarLista()
        {
            lstJugadores.Items.Clear();
            lstJugadores.Items.Add($"👑 {_nombreLocal} (Tú - Host)");
            foreach (var n in _servidor.NombresJugadores)
                lstJugadores.Items.Add("👤 " + n);
        }

        private void Log(string msg)
        {
            lstLog.Items.Add($"[{DateTime.Now:HH:mm:ss}] {msg}");
            lstLog.TopIndex = lstLog.Items.Count - 1;
        }

        private void InvocarUI(Action a)
        {
            if (InvokeRequired) Invoke(a); else a();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            _servidor?.Detener();
            _cliente?.Desconectar();
            new FormInicio().Show();
            this.Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _servidor?.Detener();
            _cliente?.Desconectar();
            base.OnFormClosing(e);
        }
    }
}