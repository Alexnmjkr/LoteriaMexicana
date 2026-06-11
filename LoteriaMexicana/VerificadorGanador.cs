using System.Collections.Generic;

namespace LoteriaMexicana
{
    public class VerificadorGanador
    {
        private const int F = Carton.FILAS;
        private const int C = Carton.COLUMNAS;

        public static string ObtenerFiguraGanada(Carton carton, List<ModoGanar> modos,
                                                  List<int> cartasReveladas)
        {
            bool[,] m = carton.Marcadas;
            if (!ValidarNoTrampa(carton, cartasReveladas)) return "TRAMPA";

            foreach (var modo in modos)
            {
                string r = VerificarModo(m, modo);
                if (r != "") return r;
            }
            return "";
        }

        private static string VerificarModo(bool[,] m, ModoGanar modo)
        {
            switch (modo)
            {
                case ModoGanar.CartonLleno: return VerificarCartonLleno(m) ? "¡Cartón lleno!" : "";
                case ModoGanar.PrimeraLinea: return VerificarLineas(m);
                case ModoGanar.CuatroEsquinas: return VerificarEsquinas(m) ? "Las 4 esquinas" : "";
                case ModoGanar.Cualquiera: return ObtenerCualquierFigura(m);
                default: return "";
            }
        }

        public static string ObtenerCualquierFigura(bool[,] m)
        {
            // Líneas horizontales
            for (int f = 0; f < F; f++)
            {
                bool ok = true;
                for (int c = 0; c < C; c++) if (!m[f, c]) { ok = false; break; }
                if (ok) return $"Línea horizontal fila {f + 1}";
            }
            // Líneas verticales
            for (int c = 0; c < C; c++)
            {
                bool ok = true;
                for (int f = 0; f < F; f++) if (!m[f, c]) { ok = false; break; }
                if (ok) return $"Línea vertical columna {c + 1}";
            }
            // 4 esquinas
            if (m[0, 0] && m[0, C - 1] && m[F - 1, 0] && m[F - 1, C - 1])
                return "Las 4 esquinas";
            // Cartón lleno
            if (VerificarCartonLleno(m)) return "¡Cartón lleno!";
            return "";
        }

        // Obtener la carta marcada más alta (para desempate)
        public static int CartaMasAltaMarcada(Carton carton, List<int> cartasReveladas)
        {
            int max = 0;
            for (int f = 0; f < F; f++)
                for (int c = 0; c < C; c++)
                    if (carton.Marcadas[f, c] && cartasReveladas.Contains(carton.Celdas[f, c].Id))
                        if (carton.Celdas[f, c].Id > max)
                            max = carton.Celdas[f, c].Id;
            return max;
        }

        // Celdas marcadas incorrectamente (para resaltar en rojo)
        public static List<(int f, int c)> CeldasInvalidas(Carton carton, List<int> cartasReveladas)
        {
            var lista = new List<(int, int)>();
            for (int f = 0; f < F; f++)
                for (int c = 0; c < C; c++)
                    if (carton.Marcadas[f, c] &&
                        !cartasReveladas.Contains(carton.Celdas[f, c].Id))
                        lista.Add((f, c));
            return lista;
        }

        private static string VerificarLineas(bool[,] m)
        {
            for (int f = 0; f < F; f++)
            {
                bool ok = true;
                for (int c = 0; c < C; c++) if (!m[f, c]) { ok = false; break; }
                if (ok) return $"Línea fila {f + 1}";
            }
            return "";
        }

        private static bool VerificarCartonLleno(bool[,] m)
        {
            for (int f = 0; f < F; f++)
                for (int c = 0; c < C; c++)
                    if (!m[f, c]) return false;
            return true;
        }

        private static bool VerificarEsquinas(bool[,] m)
            => m[0, 0] && m[0, C - 1] && m[F - 1, 0] && m[F - 1, C - 1];

        private static bool ValidarNoTrampa(Carton carton, List<int> cartasReveladas)
        {
            for (int f = 0; f < F; f++)
                for (int c = 0; c < C; c++)
                    if (carton.Marcadas[f, c])
                        if (!cartasReveladas.Contains(carton.Celdas[f, c].Id))
                            return false;
            return true;
        }
    }
}
