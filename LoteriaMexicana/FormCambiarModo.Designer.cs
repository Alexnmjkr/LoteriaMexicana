namespace LoteriaMexicana
{
    partial class FormCambiarModo
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.CheckBox chkCualquiera;
        private System.Windows.Forms.CheckBox chkLinea;
        private System.Windows.Forms.CheckBox chkDobleLinea;
        private System.Windows.Forms.CheckBox chkLlena;
        private System.Windows.Forms.CheckBox chkDobles;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.chkCualquiera = new System.Windows.Forms.CheckBox();
            this.chkLinea = new System.Windows.Forms.CheckBox();
            this.chkDobleLinea = new System.Windows.Forms.CheckBox();
            this.chkLlena = new System.Windows.Forms.CheckBox();
            this.chkDobles = new System.Windows.Forms.CheckBox();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // chkCualquiera
            // 
            this.chkCualquiera.AutoSize = true;
            this.chkCualquiera.BackColor = System.Drawing.Color.BurlyWood;
            this.chkCualquiera.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkCualquiera.Location = new System.Drawing.Point(106, 100);
            this.chkCualquiera.Name = "chkCualquiera";
            this.chkCualquiera.Size = new System.Drawing.Size(93, 23);
            this.chkCualquiera.TabIndex = 0;
            this.chkCualquiera.Text = "Cualquiera";
            this.chkCualquiera.UseVisualStyleBackColor = false;
            // 
            // chkLinea
            // 
            this.chkLinea.AutoSize = true;
            this.chkLinea.BackColor = System.Drawing.Color.BurlyWood;
            this.chkLinea.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkLinea.Location = new System.Drawing.Point(106, 130);
            this.chkLinea.Name = "chkLinea";
            this.chkLinea.Size = new System.Drawing.Size(60, 23);
            this.chkLinea.TabIndex = 1;
            this.chkLinea.Text = "Línea";
            this.chkLinea.UseVisualStyleBackColor = false;
            // 
            // chkDobleLinea
            // 
            this.chkDobleLinea.AutoSize = true;
            this.chkDobleLinea.BackColor = System.Drawing.Color.BurlyWood;
            this.chkDobleLinea.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkDobleLinea.Location = new System.Drawing.Point(106, 160);
            this.chkDobleLinea.Name = "chkDobleLinea";
            this.chkDobleLinea.Size = new System.Drawing.Size(100, 23);
            this.chkDobleLinea.TabIndex = 2;
            this.chkDobleLinea.Text = "Doble Línea";
            this.chkDobleLinea.UseVisualStyleBackColor = false;
            // 
            // chkLlena
            // 
            this.chkLlena.AutoSize = true;
            this.chkLlena.BackColor = System.Drawing.Color.BurlyWood;
            this.chkLlena.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkLlena.Location = new System.Drawing.Point(106, 190);
            this.chkLlena.Name = "chkLlena";
            this.chkLlena.Size = new System.Drawing.Size(94, 23);
            this.chkLlena.TabIndex = 3;
            this.chkLlena.Text = "Tabla Llena";
            this.chkLlena.UseVisualStyleBackColor = false;
            // 
            // chkDobles
            // 
            this.chkDobles.AutoSize = true;
            this.chkDobles.BackColor = System.Drawing.Color.BurlyWood;
            this.chkDobles.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkDobles.Location = new System.Drawing.Point(106, 225);
            this.chkDobles.Name = "chkDobles";
            this.chkDobles.Size = new System.Drawing.Size(116, 23);
            this.chkDobles.TabIndex = 4;
            this.chkDobles.Text = "Activar Dobles";
            this.chkDobles.UseVisualStyleBackColor = false;
            // 
            // btnAceptar
            // 
            this.btnAceptar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnAceptar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAceptar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAceptar.ForeColor = System.Drawing.Color.White;
            this.btnAceptar.Location = new System.Drawing.Point(70, 269);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(90, 35);
            this.btnAceptar.TabIndex = 5;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = false;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.Silver;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.Location = new System.Drawing.Point(175, 269);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(90, 35);
            this.btnCancelar.TabIndex = 6;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::LoteriaMexicana.Properties.Resources.FondoTablas;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(339, 368);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.BurlyWood;
            this.label1.Font = new System.Drawing.Font("Modern No. 20", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Firebrick;
            this.label1.Location = new System.Drawing.Point(77, 53);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(188, 29);
            this.label1.TabIndex = 8;
            this.label1.Text = "Cambiar Modo";
            // 
            // FormCambiarModo
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(243)))), ((int)(((byte)(205)))));
            this.ClientSize = new System.Drawing.Size(334, 366);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.chkCualquiera);
            this.Controls.Add(this.chkLinea);
            this.Controls.Add(this.chkDobleLinea);
            this.Controls.Add(this.chkLlena);
            this.Controls.Add(this.chkDobles);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FormCambiarModo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cambiar Modo de Juego";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
    }
}