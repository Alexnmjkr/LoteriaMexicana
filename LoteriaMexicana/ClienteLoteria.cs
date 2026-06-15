using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace LoteriaMexicana
{
    public class ClienteLoteria
    {
        private TcpClient _tcp;
        private System.IO.StreamReader _lector;
        private System.IO.StreamWriter _escritor;
        private readonly object _lockW = new object();
        private const int PUERTO = 7777;

        public string NombreAsignado { get; private set; }

        public event Action<string> Bienvenido;
        public event Action<DatosEstadoSala> SalaActualizada;
        public event Action<DatosIniciarJuego> JuegoIniciado;
        public event Action<DatosCartaRevelada> CartaRevelada;
        public event Action<DatosGanador> JugadorGano;
        public event Action<DatosModo> ModoActualizado;
        public event Action<DatosChat> ChatRecibido;
        public event Action<string> ErrorConexion;
        public event Action Desconectado;

        // Evento para cartones broadcast por host
        public event Action<DatosCarton> NuevoCarton;

        public bool Conectar(string ip)
        {
            try
            {
                _tcp = new TcpClient();
                _tcp.Connect(ip, PUERTO);
                var stream = _tcp.GetStream();
                _lector = new System.IO.StreamReader(stream, Encoding.UTF8);
                _escritor = new System.IO.StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
                return true;
            }
            catch (Exception ex)
            {
                ErrorConexion?.Invoke("No se pudo conectar: " + ex.Message);
                return false;
            }
        }

        public void IniciarEscucha()
        {
            new Thread(Escuchar) { IsBackground = true }.Start();
        }

        private void Escuchar()
        {
            try
            {
                string linea;
                while ((linea = _lector.ReadLine()) != null)
                    ProcesarMensaje(MensajeRed.Deserializar(linea));
            }
            catch { }
            finally { Desconectado?.Invoke(); }
        }

        private void ProcesarMensaje(MensajeRed msg)
        {
            switch (msg.Tipo)
            {
                case TipoMensaje.BienvenidoJugador:
                    var b = JsonConvert.DeserializeObject<DatosBienvenida>(msg.Datos);
                    NombreAsignado = b.NombreAsignado;
                    Bienvenido?.Invoke(NombreAsignado);
                    break;
                case TipoMensaje.EstadoSala:
                    SalaActualizada?.Invoke(JsonConvert.DeserializeObject<DatosEstadoSala>(msg.Datos));
                    break;
                case TipoMensaje.IniciarJuego:
                    JuegoIniciado?.Invoke(JsonConvert.DeserializeObject<DatosIniciarJuego>(msg.Datos));
                    break;
                case TipoMensaje.CartaRevelada:
                    CartaRevelada?.Invoke(JsonConvert.DeserializeObject<DatosCartaRevelada>(msg.Datos));
                    break;
                case TipoMensaje.JugadorGano:
                    JugadorGano?.Invoke(JsonConvert.DeserializeObject<DatosGanador>(msg.Datos));
                    break;
                case TipoMensaje.ModoActualizado:
                    ModoActualizado?.Invoke(JsonConvert.DeserializeObject<DatosModo>(msg.Datos));
                    break;
                case TipoMensaje.ChatMensaje:
                    ChatRecibido?.Invoke(JsonConvert.DeserializeObject<DatosChat>(msg.Datos));
                    break;
                case TipoMensaje.NuevoCarton:
                    NuevoCarton?.Invoke(JsonConvert.DeserializeObject<DatosCarton>(msg.Datos));
                    break;
            }
        }

        public void EnviarUnirse(string nombre) => Enviar(new MensajeRed
        {
            Tipo = TipoMensaje.UnirsePartida,
            Datos = JsonConvert.SerializeObject(new DatosUnirse { NombreSolicitado = nombre })
        });

        public void EnviarLoteria() => Enviar(new MensajeRed
        { Tipo = TipoMensaje.GritarLoteria, Datos = "" });

        public void EnviarCambioModo(List<ModoGanar> modos, bool dobles) => Enviar(new MensajeRed
        {
            Tipo = TipoMensaje.CambiarModo,
            Datos = JsonConvert.SerializeObject(new DatosModo { Modos = modos, Dobles = dobles })
        });

        public void EnviarChat(string texto) => Enviar(new MensajeRed
        {
            Tipo = TipoMensaje.Chat,
            Datos = JsonConvert.SerializeObject(new DatosChat { Remitente = NombreAsignado, Texto = texto })
        });

        // Enviar nuevo cartón al host
        public void EnviarNuevoCarton(DatosCarton datos) => Enviar(new MensajeRed
        {
            Tipo = TipoMensaje.NuevoCarton,
            Datos = JsonConvert.SerializeObject(datos)
        });

        public void Desconectar()
        {
            Enviar(new MensajeRed { Tipo = TipoMensaje.SalirPartida, Datos = "" });
            _tcp?.Close();
        }

        private void Enviar(MensajeRed msg)
        {
            lock (_lockW)
                try { _escritor?.Write(msg.Serializar()); } catch { }
        }
    }
}
