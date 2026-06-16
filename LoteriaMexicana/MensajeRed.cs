using System.Collections.Generic;
using Newtonsoft.Json;

namespace LoteriaMexicana
{
    public enum TipoMensaje
    {
        // Host → Clientes
        BienvenidoJugador,
        EstadoSala,
        IniciarJuego,
        CartaRevelada,
        JugadorGano,
        ModoActualizado,
        ChatMensaje,
        NuevoCarton,      // único valor para cartones (host ↔ clientes)

        // Clientes → Host
        UnirsePartida,
        GritarLoteria,
        CambiarModo,
        SalirPartida,
        Chat
    }

    public class MensajeRed
    {
        public TipoMensaje Tipo { get; set; }
        public string Datos { get; set; }

        public string Serializar() => JsonConvert.SerializeObject(this) + "\n";
        public static MensajeRed Deserializar(string json) =>
            JsonConvert.DeserializeObject<MensajeRed>(json);
    }

    public class DatosBienvenida
    {
        public string NombreAsignado { get; set; }
        public int IndiceJugador { get; set; }
    }

    public class DatosEstadoSala
    {
        public List<string> Jugadores { get; set; }
        public bool JuegoIniciado { get; set; }
    }

    public class DatosIniciarJuego
    {
        public List<ModoGanar> Modos { get; set; }
        public bool Dobles { get; set; }
        public DatosCarton Carton { get; set; }
        public DatosCarton Carton2 { get; set; }
        public List<string> TodosJugadores { get; set; }
        public bool CartasDobles { get; internal set; }
    }

    public class DatosCarton
    {
        public string NombreJugador { get; set; }
        public List<int> IdsCartas { get; set; }  // 25 ids, fila por fila
    }

    public class DatosCartaRevelada
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int CartasRestantes { get; set; }
    }

    public class DatosGanador
    {
        public string NombreGanador { get; set; }
        public string Figura { get; set; }
    }

    public class DatosUnirse
    {
        public string NombreSolicitado { get; set; }
    }

    public class DatosModo
    {
        public List<ModoGanar> Modos { get; set; }
        public bool Dobles { get; set; }
    }

    public class DatosChat
    {
        public string Remitente { get; set; }
        public string Texto { get; set; }
    }
}