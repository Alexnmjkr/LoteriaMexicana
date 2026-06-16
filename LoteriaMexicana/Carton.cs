using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml;

namespace LoteriaMexicana
{
    public class Carton
    {
        private Carta[,] _celdas;    // 5 filas x 5 columnas
        private bool[,] _marcadas;
        private string _nombreJugador;
        private List<Carta> cartas;

        public Carta[,] Celdas { get { return _celdas; } }
        public bool[,] Marcadas { get { return _marcadas; } }
        public string NombreJugador { get { return _nombreJugador; } }

        public const int FILAS = 5;
        public const int COLUMNAS = 5;

        public Carton(string nombreJugador, List<Carta> cartasSeleccionadas, bool v)
        {
            _nombreJugador = nombreJugador;
            _celdas = new Carta[FILAS, COLUMNAS];
            _marcadas = new bool[FILAS, COLUMNAS];

            var rnd = new Random(Guid.NewGuid().GetHashCode());
            var lista = new List<Carta>(cartasSeleccionadas);
            for (int i = lista.Count - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                var t = lista[i]; lista[i] = lista[j]; lista[j] = t;
            }
            int idx = 0;
            for (int f = 0; f < FILAS; f++)
                for (int c = 0; c < COLUMNAS; c++)
                    _celdas[f, c] = lista[idx++];
        }

        private Carton(string nombreJugador)
        {
            _nombreJugador = nombreJugador;
            _celdas = new Carta[FILAS, COLUMNAS];
            _marcadas = new bool[FILAS, COLUMNAS];
        }

        // Constructor reparado: inicializa _celdas y _marcadas y rellena con las 25 cartas
        public Carton(string nombreJugador, List<Carta> cartas)
        {
            if (cartas == null) throw new ArgumentNullException(nameof(cartas));
            if (cartas.Count < FILAS * COLUMNAS)
                throw new ArgumentException($"Se requieren {FILAS * COLUMNAS} cartas para crear un cartón.", nameof(cartas));

            _nombreJugador = nombreJugador;
            _celdas = new Carta[FILAS, COLUMNAS];
            _marcadas = new bool[FILAS, COLUMNAS];

            // Copia las primeras 25 cartas (si vienen más) y las coloca en orden fila-por-fila
            this.cartas = new List<Carta>(cartas);
            int idx = 0;
            for (int f = 0; f < FILAS; f++)
                for (int c = 0; c < COLUMNAS; c++)
                    _celdas[f, c] = this.cartas[idx++];
        }

        public void Marcar(int id)
        {
            for (int f = 0; f < FILAS; f++)
                for (int c = 0; c < COLUMNAS; c++)
                    if (_celdas[f, c].Id == id) _marcadas[f, c] = true;
        }

        public bool ToggleMarcar(int id)
        {
            for (int f = 0; f < FILAS; f++)
                for (int c = 0; c < COLUMNAS; c++)
                    if (_celdas[f, c].Id == id)
                    {
                        _marcadas[f, c] = !_marcadas[f, c];
                        return _marcadas[f, c];
                    }
            return false;
        }

        public List<int> IdsEnCarton()
        {
            var ids = new List<int>();
            for (int f = 0; f < FILAS; f++)
                for (int c = 0; c < COLUMNAS; c++)
                    ids.Add(_celdas[f, c].Id);
            return ids;
        }

        // ── Verificar si dos cartones son idénticos ───────────────────────
        public bool EsIgualA(Carton otro)
        {
            for (int f = 0; f < FILAS; f++)
                for (int c = 0; c < COLUMNAS; c++)
                    if (_celdas[f, c].Id != otro._celdas[f, c].Id)
                        return false;
            return true;
        }

        // ── Guardar en JSON ───────────────────────────────────────────────
        public void GuardarJson(string rutaArchivo)
        {
            var datos = new CartonDatos
            {
                NombreJugador = _nombreJugador,
                Ids = new int[FILAS, COLUMNAS]
            };
            for (int f = 0; f < FILAS; f++)
                for (int c = 0; c < COLUMNAS; c++)
                    datos.Ids[f, c] = _celdas[f, c].Id;

            string json = JsonConvert.SerializeObject(datos, (Newtonsoft.Json.Formatting)System.Xml.Formatting.Indented);
            File.WriteAllText(rutaArchivo, json);
        }

        public static Carton CargarJson(string rutaArchivo, List<Carta> mazo)
        {
            try
            {
                string json = File.ReadAllText(rutaArchivo);
                var datos = JsonConvert.DeserializeObject<CartonDatos>(json);
                var carton = new Carton(datos.NombreJugador);
                var dict = new Dictionary<int, Carta>();
                foreach (var c in mazo) dict[c.Id] = c;

                for (int f = 0; f < FILAS; f++)
                    for (int c = 0; c < COLUMNAS; c++)
                        if (dict.ContainsKey(datos.Ids[f, c]))
                            carton._celdas[f, c] = dict[datos.Ids[f, c]];
                        else return null;
                return carton;
            }
            catch { return null; }
        }

        // ── Resolver ruta de imagen/audio ─────────────────────────────────
        public static string ResolverRuta(string carpeta, int id, string rutaRelExacta)
        {
            string baseDir = Application.StartupPath;
            string rutaExacta = Path.Combine(baseDir, rutaRelExacta ?? "");
            if (File.Exists(rutaExacta)) return rutaExacta;

            string dir = Path.Combine(baseDir, carpeta);
            if (!Directory.Exists(dir)) return null;

            var c1 = Directory.GetFiles(dir, $"carta{id}.*");
            if (c1.Length > 0) return c1[0];

            var c2 = Directory.GetFiles(dir, $"{id:D2}_*.*");
            if (c2.Length > 0) return c2[0];

            var c3 = Directory.GetFiles(dir, $"{id}_*.*");
            if (c3.Length > 0) return c3[0];

            return null;
        }

        // ── Cargar imagen en botón ────────────────────────────────────────
        public void CargarImagenBoton(Button btn, Carta carta)
        {
            try
            {
                string ruta = ResolverRuta("imagenes", carta.Id, carta.RutaImagen);
                if (ruta != null && File.Exists(ruta))
                {
                    using (var img = Image.FromFile(ruta))
                    {
                        // Tamaño dinámico según el botón, cuadrado y centrado
                        int imgSize = Math.Min(btn.Width, btn.Height) - 18;
                        imgSize = Math.Max(imgSize, 20); // mínimo 20px
                        btn.Image = new Bitmap(img, new Size(imgSize, imgSize));
                    }

                    btn.ImageAlign = ContentAlignment.TopCenter;  // ← TopCenter no MiddleCenter
                    btn.TextAlign = ContentAlignment.BottomCenter;
                    btn.TextImageRelation = TextImageRelation.ImageAboveText;
                    btn.Text = carta.Nombre;
                    btn.Padding = new Padding(0, 2, 0, 2);
                }
                else
                {
                    btn.Image = null;
                    btn.Text = carta.Nombre;
                    btn.TextAlign = ContentAlignment.MiddleCenter;
                    btn.BackColor = Color.FromArgb(255, 245, 200);
                }
            }
            catch
            {
                btn.Image = null;
                btn.Text = carta.Nombre;
                btn.TextAlign = ContentAlignment.MiddleCenter;
            }
        }

        // ── Reproducir audio ──────────────────────────────────────────────
        public void ReproducirAudio(Carta carta)
        {
            try
            {
                string ruta = ResolverRuta("audios", carta.Id, carta.RutaAudio);
                if (ruta == null || !File.Exists(ruta)) return;
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = ruta,
                    UseShellExecute = true,
                    WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden
                });
            }
            catch { }
        }
    }

    public class CartonDatos
    {
        public string NombreJugador { get; set; }
        public int[,] Ids { get; set; }
    }
}