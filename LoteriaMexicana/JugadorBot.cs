using System;

namespace LoteriaMexicana
{
    public class JugadorBot : Jugador
    {
        private Random _rnd;
        private double _precision;

        public JugadorBot(string nombre, double precision = 0.85) : base(nombre)
        {
            _rnd = new Random(Guid.NewGuid().GetHashCode());
            _precision = precision;
        }

        public override void RecibirCarta(Carta carta)
        {
            if (_carton == null) return;
            if (_carton.IdsEnCarton().Contains(carta.Id) && _rnd.NextDouble() <= _precision)
                _carton.Marcar(carta.Id);
        }

        public override string TipoJugador() => "Bot";
    }
}