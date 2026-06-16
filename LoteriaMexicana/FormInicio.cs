using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace LoteriaMexicana
{
    public partial class FormInicio : Form
    {
        private bool dobles;

        public FormInicio()
        {
            InitializeComponent();
            CargarHistorial();
        }

        private void CargarHistorial()
        {
            var historial = HistorialScore.Cargar();
            lstHistorial.Items.Clear();
            foreach (var e in historial)
                lstHistorial.Items.Add(
                    $"{e.Fecha:dd/MM/yy HH:mm} — {e.Jugador} — {e.Figura} ({e.Modo})");
        }

        private void btnJugar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Escribe tu nombre para jugar.", "Falta nombre",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var modos = new List<ModoGanar>();
            if (chkCartonLleno.Checked) modos.Add(ModoGanar.CartonLleno);
            if (chkPrimeraLinea.Checked) modos.Add(ModoGanar.PrimeraLinea);
            if (chkEsquinas.Checked) modos.Add(ModoGanar.CuatroEsquinas);
            if (chkCualquiera.Checked) modos.Add(ModoGanar.Cualquiera);

            if (modos.Count == 0)
            {
                MessageBox.Show("Selecciona al menos un modo de ganar.", "Falta modo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int numBots = (int)nudBots.Value;
            bool dobles = chkDobles.Checked;
            int numTablas = (int)nudTablas.Value;

            var formJuego = new FormJuego(nombre, modos, numBots, dobles, numTablas);
            formJuego.Show();
            this.Hide();
        }

        private List<ModoGanar> ObtenerModos()
        {
            var modos = new List<ModoGanar>();
            if (chkCartonLleno.Checked) modos.Add(ModoGanar.CartonLleno);
            if (chkPrimeraLinea.Checked) modos.Add(ModoGanar.PrimeraLinea);
            if (chkEsquinas.Checked) modos.Add(ModoGanar.CuatroEsquinas);
            if (chkCualquiera.Checked) modos.Add(ModoGanar.Cualquiera);
            return modos;
        }

        private void btnSalir_Click(object sender, EventArgs e) => Application.Exit();

        private void FormInicio_Load(object sender, EventArgs e) { }

        private void btnHostear_Click_1(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Escribe tu nombre.", "Falta nombre"); return;
            }

            var modos = ObtenerModos();
            if (modos.Count == 0)
            {
                MessageBox.Show("Selecciona al menos un modo.", "Falta modo"); return;
            }

            var sala = new FormSala(nombre, modos, dobles, true, (int)nudTablas.Value);
            sala.Show();
            this.Hide();
        }

        private void btnUnirse_Click_1(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Escribe tu nombre.", "Falta nombre"); return;
            }

            // Al unirse no importa el modo elegido aquí — lo define el host
            var sala = new FormSala(nombre, new List<ModoGanar> { ModoGanar.Cualquiera },
                chkDobles.Checked, esHost: false);
            sala.Show();
            this.Hide();
        }
    }
}