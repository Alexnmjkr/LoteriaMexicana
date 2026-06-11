namespace LoteriaMexicana
{
    public class Carta
    {
        private int _id;
        private string _nombre;
        private string _rutaImagen;
        private string _rutaAudio;

        public int Id { get { return _id; } }
        public string Nombre { get { return _nombre; } }
        public string RutaImagen { get { return _rutaImagen; } }
        public string RutaAudio { get { return _rutaAudio; } }

        public Carta(int id, string nombre)
        {
            _id = id;
            _nombre = nombre;
            // Rutas relativas — se buscan desde Application.StartupPath
            _rutaImagen = $"imagenes\\{id:D2}_{nombre}.png";
            _rutaAudio = $"audios\\{id:D2}_{nombre}.wav";
        }

        public override string ToString() => $"[{_id}] {_nombre}";
    }
}