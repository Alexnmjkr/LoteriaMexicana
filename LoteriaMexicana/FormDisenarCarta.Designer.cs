namespace LoteriaMexicana
{
    partial class FormDisenarCarta
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombreCarta = new System.Windows.Forms.TextBox();
            this.lblImagen = new System.Windows.Forms.Label();
            this.btnSeleccionarImagen = new System.Windows.Forms.Button();
            this.lblColor = new System.Windows.Forms.Label();
            this.btnColor = new System.Windows.Forms.Button();
            this.panelColor = new System.Windows.Forms.Panel();
            this.lblPreview = new System.Windows.Forms.Label();
            this.picPreview = new System.Windows.Forms.PictureBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).BeginInit();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(180, 30, 30);
            this.lblTitulo.Location = new System.Drawing.Point(12, 12);
            this.lblTitulo.Size = new System.Drawing.Size(360, 30);
            this.lblTitulo.Text = "🎨 Diseña tu Carta";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblNombre
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNombre.Location = new System.Drawing.Point(12, 55);
            this.lblNombre.Text = "Nombre de la carta:";

            // txtNombreCarta
            this.txtNombreCarta.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombreCarta.Location = new System.Drawing.Point(12, 75);
            this.txtNombreCarta.Size = new System.Drawing.Size(220, 25);
            this.txtNombreCarta.MaxLength = 20;
            this.txtNombreCarta.TextChanged += new System.EventHandler(this.txtNombreCarta_TextChanged);

            // lblImagen
            this.lblImagen.AutoSize = true;
            this.lblImagen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblImagen.Location = new System.Drawing.Point(12, 115);
            this.lblImagen.Text = "Imagen:";

            // btnSeleccionarImagen
            this.btnSeleccionarImagen.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            this.btnSeleccionarImagen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeleccionarImagen.ForeColor = System.Drawing.Color.White;
            this.btnSeleccionarImagen.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSeleccionarImagen.Location = new System.Drawing.Point(12, 135);
            this.btnSeleccionarImagen.Size = new System.Drawing.Size(180, 30);
            this.btnSeleccionarImagen.Text = "📁 Seleccionar imagen...";
            this.btnSeleccionarImagen.Click += new System.EventHandler(this.btnSeleccionarImagen_Click);

            // lblColor
            this.lblColor.AutoSize = true;
            this.lblColor.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblColor.Location = new System.Drawing.Point(12, 180);
            this.lblColor.Text = "Color de fondo:";

            // panelColor
            this.panelColor.BackColor = System.Drawing.Color.Wheat;
            this.panelColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelColor.Location = new System.Drawing.Point(12, 200);
            this.panelColor.Size = new System.Drawing.Size(40, 30);

            // btnColor
            this.btnColor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnColor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnColor.Location = new System.Drawing.Point(60, 200);
            this.btnColor.Size = new System.Drawing.Size(130, 30);
            this.btnColor.Text = "Elegir color...";
            this.btnColor.Click += new System.EventHandler(this.btnColor_Click);

            // lblPreview
            this.lblPreview.AutoSize = true;
            this.lblPreview.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPreview.Location = new System.Drawing.Point(250, 55);
            this.lblPreview.Text = "Vista previa:";

            // picPreview
            this.picPreview.BackColor = System.Drawing.Color.White;
            this.picPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPreview.Location = new System.Drawing.Point(250, 75);
            this.picPreview.Size = new System.Drawing.Size(120, 155);
            this.picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            // btnGuardar
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(180, 30, 30);
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.Location = new System.Drawing.Point(12, 255);
            this.btnGuardar.Size = new System.Drawing.Size(170, 40);
            this.btnGuardar.Text = "💾 Guardar Carta";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            // btnCancelar
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnCancelar.Location = new System.Drawing.Point(195, 255);
            this.btnCancelar.Size = new System.Drawing.Size(170, 40);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 243, 205);
            this.ClientSize = new System.Drawing.Size(390, 310);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Diseñar Carta";
            this.Load += new System.EventHandler(this.FormDisenarCarta_Load);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitulo, this.lblNombre, this.txtNombreCarta,
                this.lblImagen, this.btnSeleccionarImagen,
                this.lblColor, this.panelColor, this.btnColor,
                this.lblPreview, this.picPreview,
                this.btnGuardar, this.btnCancelar
            });
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombreCarta;
        private System.Windows.Forms.Label lblImagen;
        private System.Windows.Forms.Button btnSeleccionarImagen;
        private System.Windows.Forms.Label lblColor;
        private System.Windows.Forms.Button btnColor;
        private System.Windows.Forms.Panel panelColor;
        private System.Windows.Forms.Label lblPreview;
        private System.Windows.Forms.PictureBox picPreview;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
    }
}