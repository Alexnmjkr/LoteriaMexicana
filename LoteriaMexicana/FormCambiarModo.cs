using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace LoteriaMexicana
{
    public partial class FormCambiarModo : Form
    {
        public List<ModoGanar> ModosSeleccionados { get; private set; }
        public bool Dobles { get; private set; }

        public FormCambiarModo(List<ModoGanar> modosActuales, bool doblesActual)
        {
            InitializeComponent();
            chkCualquiera.Checked = modosActuales.Contains(ModoGanar.Cualquiera);
            chkLinea.Checked = modosActuales.Contains(ModoGanar.Linea);
            chkDobleLinea.Checked = modosActuales.Contains(ModoGanar.DobleLinea);
            chkLlena.Checked = modosActuales.Contains(ModoGanar.Llena);
            chkDobles.Checked = doblesActual;
        }
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            var modos = new List<ModoGanar>();
            if (chkCualquiera.Checked) modos.Add(ModoGanar.Cualquiera);
            if (chkLinea.Checked) modos.Add(ModoGanar.Linea);
            if (chkDobleLinea.Checked) modos.Add(ModoGanar.DobleLinea);
            if (chkLlena.Checked) modos.Add(ModoGanar.Llena);
            if (modos.Count == 0)
            {
                MessageBox.Show("Selecciona al menos un modo.");
                return;
            }
            ModosSeleccionados = modos;
            Dobles = chkDobles.Checked;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        public FormCambiarModo() : this(new List<ModoGanar> { ModoGanar.Cualquiera }, false) { }

        private void FormCambiarModo_Load(object sender, EventArgs e) { }
    }
}