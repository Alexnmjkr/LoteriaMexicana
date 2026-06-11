using System;
using System.Drawing;
using System.Windows.Forms;

namespace LoteriaMexicana
{
    public partial class FormResultado : Form
    {
        public FormResultado(Jugador ganador, bool esHumano,string figura = "", string extra = "")
        {
            InitializeComponent();
            if (esHumano)
            {
                this.BackgroundImage = LoteriaMexicana.Properties.Resources.Marco_ganaste; // o como se llame
                lblTitulo.Text = "¡LOTERÍA!";
                lblTitulo.ForeColor = System.Drawing.Color.FromArgb(180, 30, 30);
                lblMensaje.Text = $"¡Felicidades, {ganador.Nombre}!\nGanaste con: {figura}\n{extra}";
            }
            else
            {
                this.BackgroundImage = Properties.Resources.Marco_perdiste;
                this.BackgroundImageLayout = ImageLayout.Stretch;

                lblTitulo.Text = "Te ganaron";
                lblTitulo.ForeColor = System.Drawing.Color.FromArgb(150, 0, 0);
                lblMensaje.Text = $"{ganador.Nombre} gritó ¡LOTERÍA! primero.\nMejor suerte la próxima vez.\n{extra}";
                btnJugarOtraVez.Text = "JUGAR DE NUEVO";
                btnJugarOtraVez.BackColor = Color.FromArgb(200, 50, 50);
            }
        }

        private void btnJugarOtraVez_Click(object sender, EventArgs e)
            => Application.Restart();

        private void btnSalir_Click(object sender, EventArgs e)
            => Application.Exit();
    }
}