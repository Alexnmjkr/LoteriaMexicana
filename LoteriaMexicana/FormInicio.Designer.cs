namespace LoteriaMexicana
{
    partial class FormInicio
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.CheckBox chkCartonLleno;
        private System.Windows.Forms.CheckBox chkPrimeraLinea;
        private System.Windows.Forms.CheckBox chkEsquinas;
        private System.Windows.Forms.CheckBox chkCualquiera;
        private System.Windows.Forms.CheckBox chkDobles;
        private System.Windows.Forms.Label lblBots;
        private System.Windows.Forms.NumericUpDown nudBots;
        private System.Windows.Forms.Label lblTablas;
        private System.Windows.Forms.NumericUpDown nudTablas;
        private System.Windows.Forms.Button btnJugar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label lblModos;
        private System.Windows.Forms.Label lblHistorial;
        private System.Windows.Forms.ListBox lstHistorial;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.chkCartonLleno = new System.Windows.Forms.CheckBox();
            this.chkPrimeraLinea = new System.Windows.Forms.CheckBox();
            this.chkEsquinas = new System.Windows.Forms.CheckBox();
            this.chkCualquiera = new System.Windows.Forms.CheckBox();
            this.chkDobles = new System.Windows.Forms.CheckBox();
            this.lblBots = new System.Windows.Forms.Label();
            this.nudBots = new System.Windows.Forms.NumericUpDown();
            this.lblTablas = new System.Windows.Forms.Label();
            this.nudTablas = new System.Windows.Forms.NumericUpDown();
            this.btnJugar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.lblModos = new System.Windows.Forms.Label();
            this.lblHistorial = new System.Windows.Forms.Label();
            this.lstHistorial = new System.Windows.Forms.ListBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.btnHostear = new System.Windows.Forms.Button();
            this.btnUnirse = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudBots)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTablas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.BackColor = System.Drawing.Color.BurlyWood;
            this.lblTitulo.Font = new System.Drawing.Font("Stencil", 30F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.lblTitulo.Location = new System.Drawing.Point(141, 49);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(402, 47);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "LOTERÍA MEXICANA";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.BackColor = System.Drawing.Color.BurlyWood;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblNombre.Location = new System.Drawing.Point(53, 118);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(111, 28);
            this.lblNombre.TabIndex = 2;
            this.lblNombre.Text = "Tu nombre:";
            // 
            // txtNombre
            // 
            this.txtNombre.BackColor = System.Drawing.Color.Tan;
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtNombre.Location = new System.Drawing.Point(176, 118);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(220, 27);
            this.txtNombre.TabIndex = 3;
            // 
            // chkCartonLleno
            // 
            this.chkCartonLleno.AutoSize = true;
            this.chkCartonLleno.BackColor = System.Drawing.Color.BurlyWood;
            this.chkCartonLleno.Checked = true;
            this.chkCartonLleno.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCartonLleno.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.chkCartonLleno.Location = new System.Drawing.Point(54, 196);
            this.chkCartonLleno.Name = "chkCartonLleno";
            this.chkCartonLleno.Size = new System.Drawing.Size(114, 25);
            this.chkCartonLleno.TabIndex = 5;
            this.chkCartonLleno.Text = "Cartón lleno";
            this.chkCartonLleno.UseVisualStyleBackColor = false;
            // 
            // chkPrimeraLinea
            // 
            this.chkPrimeraLinea.AutoSize = true;
            this.chkPrimeraLinea.BackColor = System.Drawing.Color.BurlyWood;
            this.chkPrimeraLinea.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.chkPrimeraLinea.Location = new System.Drawing.Point(54, 218);
            this.chkPrimeraLinea.Name = "chkPrimeraLinea";
            this.chkPrimeraLinea.Size = new System.Drawing.Size(224, 25);
            this.chkPrimeraLinea.TabIndex = 6;
            this.chkPrimeraLinea.Text = "Primera línea (cualquier fila)";
            this.chkPrimeraLinea.UseVisualStyleBackColor = false;
            // 
            // chkEsquinas
            // 
            this.chkEsquinas.AutoSize = true;
            this.chkEsquinas.BackColor = System.Drawing.Color.BurlyWood;
            this.chkEsquinas.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.chkEsquinas.Location = new System.Drawing.Point(54, 240);
            this.chkEsquinas.Name = "chkEsquinas";
            this.chkEsquinas.Size = new System.Drawing.Size(130, 25);
            this.chkEsquinas.TabIndex = 7;
            this.chkEsquinas.Text = "Las 4 esquinas";
            this.chkEsquinas.UseVisualStyleBackColor = false;
            // 
            // chkCualquiera
            // 
            this.chkCualquiera.AutoSize = true;
            this.chkCualquiera.BackColor = System.Drawing.Color.BurlyWood;
            this.chkCualquiera.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.chkCualquiera.Location = new System.Drawing.Point(54, 262);
            this.chkCualquiera.Name = "chkCualquiera";
            this.chkCualquiera.Size = new System.Drawing.Size(367, 25);
            this.chkCualquiera.TabIndex = 8;
            this.chkCualquiera.Text = "Cualquier figura (línea, cruz, tachita, L, T, marco...)";
            this.chkCualquiera.UseVisualStyleBackColor = false;
            // 
            // chkDobles
            // 
            this.chkDobles.AutoSize = true;
            this.chkDobles.BackColor = System.Drawing.Color.BurlyWood;
            this.chkDobles.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.chkDobles.Location = new System.Drawing.Point(54, 292);
            this.chkDobles.Name = "chkDobles";
            this.chkDobles.Size = new System.Drawing.Size(290, 25);
            this.chkDobles.TabIndex = 9;
            this.chkDobles.Text = "Dobles (se barajan 2 mazos seguidos)";
            this.chkDobles.UseVisualStyleBackColor = false;
            // 
            // lblBots
            // 
            this.lblBots.AutoSize = true;
            this.lblBots.BackColor = System.Drawing.Color.BurlyWood;
            this.lblBots.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBots.ForeColor = System.Drawing.Color.DarkRed;
            this.lblBots.Location = new System.Drawing.Point(81, 330);
            this.lblBots.Name = "lblBots";
            this.lblBots.Size = new System.Drawing.Size(140, 17);
            this.lblBots.TabIndex = 10;
            this.lblBots.Text = "Número de bots (1-3):";
            // 
            // nudBots
            // 
            this.nudBots.BackColor = System.Drawing.Color.BurlyWood;
            this.nudBots.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudBots.Location = new System.Drawing.Point(261, 327);
            this.nudBots.Maximum = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nudBots.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudBots.Name = "nudBots";
            this.nudBots.Size = new System.Drawing.Size(50, 25);
            this.nudBots.TabIndex = 11;
            this.nudBots.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblTablas
            // 
            this.lblTablas.AutoSize = true;
            this.lblTablas.BackColor = System.Drawing.Color.BurlyWood;
            this.lblTablas.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTablas.ForeColor = System.Drawing.Color.DarkRed;
            this.lblTablas.Location = new System.Drawing.Point(81, 360);
            this.lblTablas.Name = "lblTablas";
            this.lblTablas.Size = new System.Drawing.Size(149, 17);
            this.lblTablas.TabIndex = 12;
            this.lblTablas.Text = "Número de tablas (1-2):\r\n";
            // 
            // nudTablas
            // 
            this.nudTablas.BackColor = System.Drawing.Color.BurlyWood;
            this.nudTablas.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudTablas.Location = new System.Drawing.Point(261, 357);
            this.nudTablas.Maximum = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.nudTablas.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudTablas.Name = "nudTablas";
            this.nudTablas.Size = new System.Drawing.Size(50, 25);
            this.nudTablas.TabIndex = 13;
            this.nudTablas.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnJugar
            // 
            this.btnJugar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnJugar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnJugar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnJugar.ForeColor = System.Drawing.Color.White;
            this.btnJugar.Location = new System.Drawing.Point(86, 439);
            this.btnJugar.Name = "btnJugar";
            this.btnJugar.Size = new System.Drawing.Size(150, 45);
            this.btnJugar.TabIndex = 14;
            this.btnJugar.Text = "JUGAR";
            this.btnJugar.UseVisualStyleBackColor = false;
            this.btnJugar.Click += new System.EventHandler(this.btnJugar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.DimGray;
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSalir.ForeColor = System.Drawing.Color.White;
            this.btnSalir.Location = new System.Drawing.Point(246, 439);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(150, 45);
            this.btnSalir.TabIndex = 15;
            this.btnSalir.Text = "SALIR";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // lblModos
            // 
            this.lblModos.AutoSize = true;
            this.lblModos.BackColor = System.Drawing.Color.BurlyWood;
            this.lblModos.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblModos.ForeColor = System.Drawing.Color.SaddleBrown;
            this.lblModos.Location = new System.Drawing.Point(53, 161);
            this.lblModos.Name = "lblModos";
            this.lblModos.Size = new System.Drawing.Size(380, 28);
            this.lblModos.TabIndex = 4;
            this.lblModos.Text = "Modos de ganar (puedes elegir varios):";
            // 
            // lblHistorial
            // 
            this.lblHistorial.AutoSize = true;
            this.lblHistorial.BackColor = System.Drawing.Color.BurlyWood;
            this.lblHistorial.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Bold);
            this.lblHistorial.ForeColor = System.Drawing.Color.SaddleBrown;
            this.lblHistorial.Location = new System.Drawing.Point(463, 130);
            this.lblHistorial.Name = "lblHistorial";
            this.lblHistorial.Size = new System.Drawing.Size(170, 19);
            this.lblHistorial.TabIndex = 16;
            this.lblHistorial.Text = "Historial de ganadores:";
            // 
            // lstHistorial
            // 
            this.lstHistorial.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.lstHistorial.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lstHistorial.Location = new System.Drawing.Point(462, 152);
            this.lstHistorial.Name = "lstHistorial";
            this.lstHistorial.Size = new System.Drawing.Size(172, 225);
            this.lstHistorial.TabIndex = 17;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::LoteriaMexicana.Properties.Resources.FondoTablas;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(686, 537);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 21;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.SaddleBrown;
            this.pictureBox2.Location = new System.Drawing.Point(451, 121);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(194, 267);
            this.pictureBox2.TabIndex = 22;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.SaddleBrown;
            this.pictureBox3.Location = new System.Drawing.Point(462, 402);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(172, 90);
            this.pictureBox3.TabIndex = 23;
            this.pictureBox3.TabStop = false;
            // 
            // btnHostear
            // 
            this.btnHostear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnHostear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHostear.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnHostear.ForeColor = System.Drawing.Color.White;
            this.btnHostear.Location = new System.Drawing.Point(484, 411);
            this.btnHostear.Name = "btnHostear";
            this.btnHostear.Size = new System.Drawing.Size(125, 32);
            this.btnHostear.TabIndex = 14;
            this.btnHostear.Text = "Multijugador";
            this.btnHostear.UseVisualStyleBackColor = false;
            this.btnHostear.Click += new System.EventHandler(this.btnHostear_Click_1);
            // 
            // btnUnirse
            // 
            this.btnUnirse.BackColor = System.Drawing.Color.DimGray;
            this.btnUnirse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUnirse.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnUnirse.ForeColor = System.Drawing.Color.White;
            this.btnUnirse.Location = new System.Drawing.Point(485, 452);
            this.btnUnirse.Name = "btnUnirse";
            this.btnUnirse.Size = new System.Drawing.Size(125, 32);
            this.btnUnirse.TabIndex = 15;
            this.btnUnirse.Text = "Unirse";
            this.btnUnirse.UseVisualStyleBackColor = false;
            this.btnUnirse.Click += new System.EventHandler(this.btnUnirse_Click_1);
            // 
            // FormInicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(220)))));
            this.ClientSize = new System.Drawing.Size(685, 537);
            this.Controls.Add(this.btnHostear);
            this.Controls.Add(this.btnUnirse);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.lstHistorial);
            this.Controls.Add(this.lblHistorial);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblModos);
            this.Controls.Add(this.chkCartonLleno);
            this.Controls.Add(this.chkPrimeraLinea);
            this.Controls.Add(this.chkEsquinas);
            this.Controls.Add(this.chkCualquiera);
            this.Controls.Add(this.chkDobles);
            this.Controls.Add(this.lblBots);
            this.Controls.Add(this.nudBots);
            this.Controls.Add(this.lblTablas);
            this.Controls.Add(this.nudTablas);
            this.Controls.Add(this.btnJugar);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormInicio";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lotería Mexicana";
            this.Load += new System.EventHandler(this.FormInicio_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudBots)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTablas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Button btnHostear;
        private System.Windows.Forms.Button btnUnirse;
    }
}