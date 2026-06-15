using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Newtonsoft.Json;

namespace LoteriaMexicana
{
    public class ServidorLoteria
    {
        private TcpListener _listener;
        private readonly List<ClienteConectado> _clientes = new List<ClienteConectado>();
        private readonly object _lock = new object();
        private bool _activo;
        private const int PUERTO = 7777;
        private const int MAX_JUGADORES = 4;

        public event Action<string> JugadorUnido;
        public event Action<string> JugadorSalio;
        public event Action<string> GritoLoteria;        // nombre
        public event Action<string, DatosModo> ModoSolicitado;  // nombre, nuevos modos
        public event Action<DatosChat> ChatRecibido;
        public event Action<string> LogEvento;

        // Nuevo: evento cuando se recibe un cartón desde un cliente
        public event Action<DatosCarton> CartonRecibido;

        public List<string> NombresJugadores
        {
            get { lock (_lock) return _clientes.Select(c => c.Nombre).ToList(); }
        }

        public string ObtenerIPLocal()
        {
            try
            {
                using (var s = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, 0))
                {
                    s.Connect("8.8.8.8", 65530);
                    return ((IPEndPoint)s.LocalEndPoint).Address.ToString();
                }
            }
            catch { return "127.0.0.1"; }
        }

        public void Iniciar()
        {
            _listener = new TcpListener(IPAddress.Any, PUERTO);
            _listener.Start();
            _activo = true;
            new Thread(AceptarClientes) { IsBackground = true }.Start();
        }

        public void Detener()
        {
            _activo = false;
            _listener?.Stop();
            lock (_lock) foreach (var c in _clientes) c.Cerrar();
            _clientes.Clear();
        }

        private void AceptarClientes()
        {
            while (_activo)
            {
                try
                {
                    var tcp = _listener.AcceptTcpClient();
                    lock (_lock)
                        if (_clientes.Count >= MAX_JUGADORES) { tcp.Close(); continue; }
                    var cliente = new ClienteConectado(tcp);
                    new Thread(() => ManejarCliente(cliente)) { IsBackground = true }.Start();
                }
                catch { break; }
            }
        }

        private void ManejarCliente(ClienteConectado cliente)
        {
            try
            {
                string linea;
                while ((linea = cliente.LeerLinea()) != null)
                    ProcesarMensaje(cliente, MensajeRed.Deserializar(linea));
            }
            catch { }
            finally
            {
                lock (_lock) _clientes.Remove(cliente);
                if (!string.IsNullOrEmpty(cliente.Nombre))
                {
                    JugadorSalio?.Invoke(cliente.Nombre);
                    BroadcastEstadoSala();
                }
            }
        }

        private void ProcesarMensaje(ClienteConectado cliente, MensajeRed msg)
        {
            switch (msg.Tipo)
            {
                case TipoMensaje.UnirsePartida:
                    var du = JsonConvert.DeserializeObject<DatosUnirse>(msg.Datos);
                    string nombre = AsignarNombre(du.NombreSolicitado);
                    cliente.Nombre = nombre;
                    lock (_lock) _clientes.Add(cliente);
                    cliente.Enviar(new MensajeRed
                    {
                        Tipo = TipoMensaje.BienvenidoJugador,
                        Datos = JsonConvert.SerializeObject(new DatosBienvenida
                        { NombreAsignado = nombre, IndiceJugador = _clientes.Count - 1 })
                    });
                    JugadorUnido?.Invoke(nombre);
                    BroadcastEstadoSala();
                    break;

                case TipoMensaje.GritarLoteria:
                    GritoLoteria?.Invoke(cliente.Nombre);
                    break;

                case TipoMensaje.CambiarModo:
                    var dm = JsonConvert.DeserializeObject<DatosModo>(msg.Datos);
                    ModoSolicitado?.Invoke(cliente.Nombre, dm);
                    break;

                case TipoMensaje.Chat:
                    var dc = JsonConvert.DeserializeObject<DatosChat>(msg.Datos);
                    dc.Remitente = cliente.Nombre;
                    ChatRecibido?.Invoke(dc);
                    BroadcastChat(dc);
                    break;

                case TipoMensaje.NuevoCarton:
                    // Cliente solicita agregar un cartón: propagar a todos y notificar al host
                    var datosCarton = JsonConvert.DeserializeObject<DatosCarton>(msg.Datos);
                    // Si el cliente no puso nombre, forzamos el nombre del socket
                    if (string.IsNullOrWhiteSpace(datosCarton.NombreJugador))
                        datosCarton.NombreJugador = cliente.Nombre;
                    CartonRecibido?.Invoke(datosCarton);
                    BroadcastCarton(datosCarton);
                    break;

                case TipoMensaje.SalirPartida:
                    cliente.Cerrar();
                    break;
            }
        }

        private string AsignarNombre(string solicitado)
        {
            string base_ = string.IsNullOrWhiteSpace(solicitado) ? "Jugador" : solicitado.Trim();
            string nombre = base_; int n = 2;
            lock (_lock)
                while (_clientes.Any(c => c.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)))
                    nombre = base_ + n++;
            return nombre;
        }

        public void BroadcastEstadoSala()
        {
            Broadcast(new MensajeRed
            {
                Tipo = TipoMensaje.EstadoSala,
                Datos = JsonConvert.SerializeObject(new DatosEstadoSala
                { Jugadores = NombresJugadores, JuegoIniciado = false })
            });
        }

        public void EnviarInicioJuego(List<DatosIniciarJuego> datosClientes)
        {
            lock (_lock)
                for (int i = 0; i < _clientes.Count && i < datosClientes.Count; i++)
                    _clientes[i].Enviar(new MensajeRed
                    {
                        Tipo = TipoMensaje.IniciarJuego,
                        Datos = JsonConvert.SerializeObject(datosClientes[i])
                    });
        }

        public void BroadcastCarta(DatosCartaRevelada datos) =>
            Broadcast(new MensajeRed
            {
                Tipo = TipoMensaje.CartaRevelada,
                Datos = JsonConvert.SerializeObject(datos)
            });

        public void BroadcastGanador(DatosGanador datos) =>
            Broadcast(new MensajeRed
            {
                Tipo = TipoMensaje.JugadorGano,
                Datos = JsonConvert.SerializeObject(datos)
            });

        public void BroadcastModo(DatosModo datos) =>
            Broadcast(new MensajeRed
            {
                Tipo = TipoMensaje.ModoActualizado,
                Datos = JsonConvert.SerializeObject(datos)
            });

        // Nuevo: enviar cartón a todos los clientes
        public void BroadcastCarton(DatosCarton datos)
        {
            Broadcast(new MensajeRed
            {
                Tipo = TipoMensaje.NuevoCarton,
                Datos = JsonConvert.SerializeObject(datos)
            });
        }

        private void BroadcastChat(DatosChat datos) =>
            Broadcast(new MensajeRed
            {
                Tipo = TipoMensaje.ChatMensaje,
                Datos = JsonConvert.SerializeObject(datos)
            });

        private void Broadcast(MensajeRed msg)
        {
            lock (_lock)
                foreach (var c in _clientes.ToList())
                    try { c.Enviar(msg); } catch { }
        }
    }

    public class ClienteConectado
    {
        private readonly TcpClient _tcp;
        private readonly System.IO.StreamReader _lector;
        private readonly System.IO.StreamWriter _escritor;
        private readonly object _lockW = new object();

        public string Nombre { get; set; } = "";

        public ClienteConectado(TcpClient tcp)
        {
            _tcp = tcp;
            var stream = tcp.GetStream();
            _lector = new System.IO.StreamReader(stream, Encoding.UTF8);
            _escritor = new System.IO.StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
        }

        public string LeerLinea() => _lector.ReadLine();

        public void Enviar(MensajeRed msg)
        {
            lock (_lockW) _escritor.Write(msg.Serializar());
        }

        public void Cerrar() => _tcp?.Close();
    }
}
