namespace LoteriaMexicana
{
    public class JugadorHumano : Jugador
    {
        public JugadorHumano(string nombre) : base(nombre) { }
        public override void RecibirCarta(Carta carta) { }
        public override string TipoJugador() => "Jugador";
    }
}