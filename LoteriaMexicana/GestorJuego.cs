using System;
using System.Collections.Generic;
using System.Linq;

namespace LoteriaMexicana
{
    public class GestorJuego
    {
        private List<Carta> _mazo;
        private List<Carta> _mazoBarajado;
        private List<Jugador> _jugadores;
        private List<int> _cartasReveladas;
        private int _indiceActual;
        private List<ModoGanar> _modos;
        private bool _juegoTerminado;
        private bool _dobles;
        private ModoGanar modoGanar;

        public List<Carta> Mazo { get { return _mazo; } }
        public List<Jugador> Jugadores { get { return _jugadores; } }
        public List<int> CartasReveladas { get { return _cartasReveladas; } }
        public List<ModoGanar> Modos { get { return _modos; } }
        public bool JuegoTerminado { get { return _juegoTerminado; } }
        public bool HayCartasRestantes { get { return _indiceActual < _mazoBarajado.Count; } }
        public int CartasRestantes { get { return _mazoBarajado.Count - _indiceActual; } }
        public Carta CartaActual { get { return _indiceActual < _mazoBarajado.Count ? _mazoBarajado[_indiceActual] : null; } }

        // Constructor principal (lista de modos)
        public GestorJuego(List<ModoGanar> modos, bool dobles = false)
        {
            _modos = modos ?? new List<ModoGanar> { ModoGanar.Linea };
            _dobles = dobles;
            _juegoTerminado = false;
            _cartasReveladas = new List<int>();
            _jugadores = new List<Jugador>();
            _mazo = CrearMazo();
            _mazoBarajado = Barajar(_mazo);
            if (_dobles) _mazoBarajado.AddRange(Barajar(_mazo));
            _indiceActual = 0;
        }

        // Conveniencia: constructor con un solo modo
        public GestorJuego(ModoGanar modoGanar, bool dobles)
            : this(new List<ModoGanar> { modoGanar }, dobles)
        {
        }

        private List<Carta> CrearMazo()
        {
            var nombres = new string[]
            {
                "El Gallo","El Diablo","La Dama","El Catrín","El Paraguas",
                "La Sirena","La Escalera","La Botella","El Barril","El Arbol",
                "El Melón","El Valiente","El Gorrito","La Muerte","La Pera",
                "La Bandera","El Bandolón","El Violoncello","La Garza","El Pájaro",
                "La Mano","La Bota","La Luna","El Cotorro","El Borracho","El Negrito",
                "El Corazón","La Sandía","El Tambor","El Camarón","Las Jaras",
                "El Músico","La Araña","El Soldado","La Estrella","El Cazo",
                "El Mundo","El Apache","El Nopal","El Alacrán","La Rosa",
                "La Calavera","La Campana","El Cantarito","El Venado","El Sol",
                "La Corona","La Chalupa","El Pino","El Pescado","La Palma",
                "La Maceta","El Arpa","La Rana"
            };
            var mazo = new List<Carta>();
            for (int i = 0; i < nombres.Length; i++)
                mazo.Add(new Carta(i + 1, nombres[i]));
            return mazo;
        }

        private List<Carta> Barajar(List<Carta> lista)
        {
            var rnd = new Random(Guid.NewGuid().GetHashCode());
            var copia = new List<Carta>(lista);
            for (int i = copia.Count - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                var t = copia[i]; copia[i] = copia[j]; copia[j] = t;
            }
            return copia;
        }

        // Firma usada por la mayor parte del código; lista de modos ya está en el gestor.
        // cartonesExistentes sirve para evitar crear cartones idénticos en partidas multijugador.
        public bool AgregarJugador(Jugador jugador, bool cartasDobles = false, List<Carton> cartonesExistentes = null)
        {
            // Verificar nombre único
            foreach (var j in _jugadores)
                if (j.Nombre.Equals(jugador.Nombre, StringComparison.OrdinalIgnoreCase))
                    return false;

            var rnd = new Random(Guid.NewGuid().GetHashCode());
            var seleccion = new List<Carta>(_mazo);
            for (int i = seleccion.Count - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                var t = seleccion[i]; seleccion[i] = seleccion[j]; seleccion[j] = t;
            }

            Carton nuevoCarton;
            int intentos = 0;
            do
            {
                nuevoCarton = new Carton(jugador.Nombre, seleccion.GetRange(0, 25));
                intentos++;
                if (intentos > 100) break;
            }
            while (cartonesExistentes != null &&
                cartonesExistentes.Any(c => c != null && c.EsIgualA(nuevoCarton)));

            jugador.Carton = nuevoCarton;
            _jugadores.Add(jugador);
            return true;
        }

        internal bool AgregarJugador(JugadorHumano humano, bool cartasDobles)
        {
            return AgregarJugador((Jugador)humano, cartasDobles, null);
        }

        internal bool AgregarJugador(JugadorHumano humano, List<Carton> cartonesExistentes)
        {
            return AgregarJugador((Jugador)humano, false, cartonesExistentes);
        }

        internal bool AgregarJugador(JugadorBot bot, object value)
        {
            return AgregarJugador((Jugador)bot, false, null);
        }

        public Carta SiguienteCarta()
        {
            if (_indiceActual >= _mazoBarajado.Count) return null;
            var carta = _mazoBarajado[_indiceActual++];
            _cartasReveladas.Add(carta.Id);
            foreach (var j in _jugadores) j.RecibirCarta(carta);
            return carta;
        }

        public string ObtenerFiguraGanada(Jugador jugador)
            => VerificadorGanador.ObtenerFiguraGanada(jugador.Carton, _modos, _cartasReveladas);

        public List<Jugador> ObtenerGanadores()
        {
            var ganadores = new List<Jugador>();
            foreach (var j in _jugadores)
                if (ObtenerFiguraGanada(j) != "" && ObtenerFiguraGanada(j) != "TRAMPA")
                    ganadores.Add(j);
            return ganadores;
        }

        public Jugador DesempatarPorCartaMayor(List<Jugador> empatados)
        {
            Jugador ganador = null;
            int maxCarta = 0;
            foreach (var j in empatados)
            {
                int carta = VerificadorGanador.CartaMasAltaMarcada(j.Carton, _cartasReveladas);
                if (carta > maxCarta) { maxCarta = carta; ganador = j; }
            }
            return ganador;
        }

        public Jugador BotQueGano()
        {
            foreach (var j in _jugadores)
                if (j is JugadorBot)
                {
                    string fig = ObtenerFiguraGanada(j);
                    if (fig != "" && fig != "TRAMPA")
                    { j.Gano = true; _juegoTerminado = true; return j; }
                }
            return null;
        }

        public string FiguraEnProgreso(Jugador jugador)
            => VerificadorGanador.ObtenerCualquierFigura(jugador.Carton.Marcadas);
    }
}