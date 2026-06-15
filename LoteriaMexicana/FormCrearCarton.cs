using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LoteriaMexicana
{
    public partial class FormCrearCarton : Form
    {
        private CheckedListBox clbCartas;
        private Button btnOk;
        private Button btnCancelar;
        private TextBox txtNombre;
        private Label lblInstrucciones;

        private readonly List<Carta> _mazo;

        public Carton CartonCreado { get; private set; }

        public FormCrearCarton(List<Carta> mazo, string nombreJugadorDefault = "Jugador")
        {
            _mazo = mazo ?? throw new ArgumentNullException(nameof(mazo));
            InicializarComponentesPersonalizados();
            txtNombre.Text = nombreJugadorDefault;
            CargarCartas();
        }

        private void InicializarComponentesPersonalizados()
        {
            this.Text = "Crear cartón personalizado";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = new Size(520, 520);
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            lblInstrucciones = new Label
            {
                Text = "Selecciona exactamente 25 cartas para tu cartón:",
                Location = new Point(10, 10),
                Size = new Size(480, 18)
            };
            Controls.Add(lblInstrucciones);

            txtNombre = new TextBox
            {
                Location = new Point(10, 34),
                Size = new Size(300, 22)
            };
            Controls.Add(txtNombre);

            clbCartas = new CheckedListBox
            {
                Location = new Point(10, 62),
                Size = new Size(500, 380),
                CheckOnClick = true
            };
            clbCartas.ItemCheck += ClbCartas_ItemCheck;
            Controls.Add(clbCartas);

            btnOk = new Button
            {
                Text = "OK",
                Location = new Point(330, 455),
                Size = new Size(80, 28),
                DialogResult = DialogResult.None
            };
            btnOk.Click += BtnOk_Click;
            Controls.Add(btnOk);

            btnCancelar = new Button
            {
                Text = "Cancelar",
                Location = new Point(430, 455),
                Size = new Size(80, 28),
                DialogResult = DialogResult.Cancel
            };
            btnCancelar.Click += (s, e) => this.Close();
            Controls.Add(btnCancelar);
        }

        private void CargarCartas()
        {
            clbCartas.BeginUpdate();
            clbCartas.Items.Clear();
            foreach (var c in _mazo)
            {
                clbCartas.Items.Add($"{c.Id:00} - {c.Nombre}", false);
            }
            clbCartas.EndUpdate();
        }

        // Evitar que el usuario marque más de 25 de forma visual (no bloquea selección con mouse+ctrl)
        private void ClbCartas_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (e.NewValue == CheckState.Checked)
            {
                int actuales = clbCartas.CheckedItems.Count;
                // cuando entra aquí el item aún no cuenta en CheckedItems, por eso comparamos con 25
                if (actuales >= 25)
                {
                    // cancelar la marca y avisar
                    e.NewValue = CheckState.Unchecked;
                    MessageBox.Show("Sólo puedes seleccionar 25 cartas exactamente.", "Límite", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            var seleccionado = clbCartas.CheckedIndices.Cast<int>().ToList();
            if (seleccionado.Count != 25)
            {
                MessageBox.Show("Debes seleccionar exactamente 25 cartas para crear un cartón.", "Selección incompleta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nombre = txtNombre.Text.Trim();
            if (string.IsNullOrEmpty(nombre)) nombre = "Jugador";

            var listaCartas = seleccionado.Select(i => _mazo[i]).ToList();

            try
            {
                CartonCreado = new Carton(nombre, listaCartas);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo crear el cartón: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
