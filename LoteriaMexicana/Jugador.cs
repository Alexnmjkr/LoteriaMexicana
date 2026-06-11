namespace LoteriaMexicana
{
    public abstract class Jugador
    {
        protected string _nombre;
        protected Carton _carton;
        protected bool _gano;

        public string Nombre { get { return _nombre; } }
        public Carton Carton { get { return _carton; } set { _carton = value; } }
        public bool Gano { get { return _gano; } set { _gano = value; } }

        public Jugador(string nombre)
        {
            _nombre = nombre;
            _gano = false;
        }

        public abstract void RecibirCarta(Carta carta);
        public abstract string TipoJugador();
        public override string ToString() => $"{TipoJugador()}: {_nombre}";
    }
}