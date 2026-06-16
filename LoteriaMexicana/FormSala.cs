// FormSala.cs — Sala de espera multijugador
// FIXES:
//   - Acepta _numTablas y lo pasa a FormJuegoRed (máx. 6)
//   - Bug del campo "i" (era un campo de clase, usaba índice 0 siempre en el loop)
//   - Bug del constructor sin conectar (OnFormClosing estaba desconectado)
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
        private int _numTablas;   // FIX: campo para pasar a FormJuegoRed
        private Panel panelConectar;
        private Label lblIP;
        private TextBox txtChat;

        public FormSala(string nombre, List<ModoGanar> modos, bool dobles, bool esHost, int numTablas = 1)
        {
            InitializeComponent();
            _nombreLocal = nombre;
            _modos = modos;
            _dobles = dobles;
            _esHost = esHost;
            _numTablas = Math.Max(1, Math.Min(6, numTablas));   // clampeado 1-6
        }

        private void FormSala_Load(object sender, EventArgs e)
        {
            Text = "Lotería Multijugador - Sala";
            BackColor = Color.FromArgb(255, 243, 205);
            lblTuNombre.Text = "Tu nombre: " + _nombreLocal;
            btnIniciar.Visible = _esHost;
            panelConectar.Visible = !_esHost;

            if (_esHost)
                IniciarComoHost();
        }

        // ── HOST ──────────────────────────────────────────────────────────
        private void IniciarComoHost()
        {
            _servidor = new ServidorLoteria();
            _servidor.JugadorUnido += n => InvocarUI(() => { Log($"✅ {n} se unió"); RefrescarLista(); });
            _servidor.JugadorSalio += n => InvocarUI(() => { Log($"❌ {n} salió"); RefrescarLista(); });
            _servidor.GritoLoteria += n => InvocarUI(() => Log($"🎉 {n} gritó ¡LOTERÍA!"));
            _servidor.ChatRecibido += d => InvocarUI(() => Log($"💬 {d.Remitente}: {d.Texto}"));
            _servidor.ModoSolicitado += (n, dm) => InvocarUI(() =>
            {
                _modos = dm.Modos;
                _dobles = dm.Dobles;
                _servidor.BroadcastModo(dm);
                Log($"🎲 {n} cambió el modo a: {string.Join(", ", dm.Modos)}");
            });

            _servidor.Iniciar();
            string ip = _servidor.ObtenerIPLocal();
            lblIP.Text = $"Tu IP: {ip}:7777  ← comparte con los demás";
            Log("Servidor iniciado. Esperando jugadores...");
            RefrescarLista();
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
                lblTuNombre.Text = "Tu nombre: " + n;
                Log($"Conectado como '{n}'");
            });
            _cliente.SalaActualizada += s => InvocarUI(() =>
            {
                lstJugadores.Items.Clear();
                lstJugadores.Items.Add("👑 Host");
                foreach (var j in s.Jugadores) lstJugadores.Items.Add("👤 " + j);
            });
            _cliente.JuegoIniciado += datos => InvocarUI(() => AbrirJuegoCliente(datos));
            _cliente.ModoActualizado += dm => InvocarUI(() =>
            {
                _modos = dm.Modos;
                Log($"🎲 Modo actualizado: {string.Join(", ", dm.Modos)}");
            });
            _cliente.ChatRecibido += d => InvocarUI(() => Log($"💬 {d.Remitente}: {d.Texto}"));
            _cliente.ErrorConexion += m => InvocarUI(() => { Log("Error: " + m); btnConectar.Enabled = true; });
            _cliente.Desconectado += () => InvocarUI(() => Log("Desconectado."));

            if (_cliente.Conectar(ip))
            {
                _cliente.IniciarEscucha();
                _cliente.EnviarUnirse(_nombreLocal);
            }
            else btnConectar.Enabled = true;
        }

        // ── INICIAR JUEGO (solo host) ─────────────────────────────────────
        private void btnIniciar_Click(object sender, EventArgs e)
        {
            // Modo aleatorio opcional
            if (chkModoAleatorio.Checked)
            {
                var todosLosModos = Enum.GetValues(typeof(ModoGanar)).Cast<ModoGanar>().ToList();
                var rnd = new Random();
                _modos = new List<ModoGanar> { todosLosModos[rnd.Next(todosLosModos.Count)] };
                _servidor.BroadcastModo(new DatosModo { Modos = _modos, Dobles = _dobles });
                Log($"🎲 Modo aleatorio elegido: {_modos[0]}");
            }

            var nombresClientes = _servidor.NombresJugadores;
            var todosJugadores = new List<string> { _nombreLocal };
            todosJugadores.AddRange(nombresClientes);

            // Crear gestor y repartir cartones (uno por jugador, no por tabla)
            var gestor = new GestorJuego(_modos, _dobles);
            var cartones = new List<Carton>();
            foreach (var nombre in todosJugadores)
            {
                var jug = new JugadorHumano(nombre);
                gestor.AgregarJugador(jug, cartones);
                cartones.Add(jug.Carton);
            }

            // Construir datos para cada cliente
            var datosClientes = new List<DatosIniciarJuego>();

            // FIX: índice 0 para el host (antes usaba campo "i" que valía 0 siempre pero era confuso)
            datosClientes.Add(new DatosIniciarJuego
            {
                Modos = _modos,
                Dobles = _dobles,
                Carton = new DatosCarton { NombreJugador = todosJugadores[0], IdsCartas = ObtenerIds(cartones[0]) },
                TodosJugadores = todosJugadores
            });

            // FIX: loop correcto desde 1, usando variable local "i" (no campo de clase)
            for (int i = 1; i < todosJugadores.Count; i++)
            {
                datosClientes.Add(new DatosIniciarJuego
                {
                    Modos = _modos,
                    Dobles = _dobles,
                    Carton = new DatosCarton { NombreJugador = todosJugadores[i], IdsCartas = ObtenerIds(cartones[i]) },
                    TodosJugadores = todosJugadores
                });
            }

            _servidor.EnviarInicioJuego(datosClientes);

            // FIX: pasar _numTablas al formulario del host
            var formJuego = new FormJuegoRed(
                _nombreLocal, _modos, _dobles,
                cartones[0], gestor, _servidor, null, todosJugadores, _numTablas);
            formJuego.Show();
            this.Hide();
        }

        private List<int> ObtenerIds(Carton carton)
        {
            var ids = new List<int>();
            for (int f = 0; f < Carton.FILAS; f++)
                for (int c = 0; c < Carton.COLUMNAS; c++)
                    ids.Add(carton.Celdas[f, c].Id);
            return ids;
        }

        private void AbrirJuegoCliente(DatosIniciarJuego datos)
        {
            var gestor = new GestorJuego(datos.Modos, datos.Dobles);
            var mazo = gestor.Mazo;
            var mapaCartas = mazo.ToDictionary(c => c.Id);
            var listaCartas = datos.Carton.IdsCartas.Select(id => mapaCartas[id]).ToList();
            var carton = new Carton(datos.Carton.NombreJugador, listaCartas);

            // El cliente siempre tiene 1 tabla (su propio cartón)
            var formJuego = new FormJuegoRed(
                _nombreLocal, datos.Modos, datos.Dobles,
                carton, null, null, _cliente, datos.TodosJugadores, 1);
            formJuego.Show();
            this.Hide();

            if (datos.Carton2 != null)
            {
                var listaCartas2 = datos.Carton2.IdsCartas.Select(id => mapaCartas[id]).ToList();
                var carton2 = new Carton(datos.Carton2.NombreJugador, listaCartas2);
                formJuego.AgregarSegundaTabla(carton2);
            }
        }

        // ── Chat desde sala ───────────────────────────────────────────────
        private void btnEnviarChat_Click(object sender, EventArgs e)
        {
            string texto = txtChat.Text.Trim();
            if (string.IsNullOrEmpty(texto)) return;
            _cliente?.EnviarChat(texto);
            Log($"💬 Tú: {texto}");
            txtChat.Clear();
        }

        private void txtChat_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) btnEnviarChat_Click(sender, e);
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

        // FIX: OnFormClosing con override correcto (antes tenía 0 referencias porque
        // el método no estaba conectado al evento; override garantiza que siempre se llama)
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _servidor?.Detener();
            _cliente?.Desconectar();
            base.OnFormClosing(e);
        }
    }
}