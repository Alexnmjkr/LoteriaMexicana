using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace LoteriaMexicana
{
    public class EntradaScore
    {
        public string Jugador { get; set; }
        public string Figura { get; set; }
        public string Modo { get; set; }
        public DateTime Fecha { get; set; }
    }

    public class HistorialScore
    {
        private static readonly string _ruta =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "historial.json");

        public static List<EntradaScore> Cargar()
        {
            try
            {
                if (!File.Exists(_ruta)) return new List<EntradaScore>();
                string json = File.ReadAllText(_ruta);
                return JsonConvert.DeserializeObject<List<EntradaScore>>(json)
                       ?? new List<EntradaScore>();
            }
            catch { return new List<EntradaScore>(); }
        }

        public static void Guardar(List<EntradaScore> historial)
        {
            try
            {
                string json = JsonConvert.SerializeObject(historial, (Newtonsoft.Json.Formatting)System.Xml.Formatting.Indented);
                File.WriteAllText(_ruta, json);
            }
            catch { }
        }

        public static void AgregarEntrada(string jugador, string figura, string modo)
        {
            var historial = Cargar();
            historial.Add(new EntradaScore
            {
                Jugador = jugador,
                Figura = figura,
                Modo = modo,
                Fecha = DateTime.Now
            });
            Guardar(historial);
        }
    }
}