using System;
using System.Windows.Forms;

namespace LoteriaMexicana
{
    public partial class FormSelectorTabla : Form
    {
        public int TablaSeleccionada { get; private set; } = 0;

        public FormSelectorTabla(int numTablas)
        {
            this.Text = "¿Qué tabla personalizar?";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = new System.Drawing.Size(260, 60 + numTablas * 35);
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            var lbl = new Label
            {
                Text = "Selecciona la tabla a personalizar:",
                Location = new System.Drawing.Point(10, 10),
                AutoSize = true
            };
            Controls.Add(lbl);

            for (int i = 0; i < numTablas; i++)
            {
                int idx = i;
                var btn = new Button
                {
                    Text = $"Tabla {i + 1}",
                    Location = new System.Drawing.Point(10 + (i % 3) * 85, 35 + (i / 3) * 35),
                    Size = new System.Drawing.Size(80, 28),
                    DialogResult = DialogResult.OK
                };
                btn.Click += (s, e) => { TablaSeleccionada = idx; this.DialogResult = DialogResult.OK; this.Close(); };
                Controls.Add(btn);
            }
        }
    }
}