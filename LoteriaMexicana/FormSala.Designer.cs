namespace LoteriaMexicana
{
    partial class FormSala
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
            this.lblTuNombre = new System.Windows.Forms.Label();
            this.lblIP = new System.Windows.Forms.Label();
            this.lstJugadores = new System.Windows.Forms.ListBox();
            this.lstLog = new System.Windows.Forms.ListBox();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.btnVolver = new System.Windows.Forms.Button();
            this.chkModoAleatorio = new System.Windows.Forms.CheckBox();
            this.panelConectar = new System.Windows.Forms.Panel();
            this.lblIPConectar = new System.Windows.Forms.Label();
            this.txtIP = new System.Windows.Forms.TextBox();
            this.btnConectar = new System.Windows.Forms.Button();
            this.txtChat = new System.Windows.Forms.TextBox();
            this.btnEnviarChat = new System.Windows.Forms.Button();
            this.lblChat = new System.Windows.Forms.Label();
            this.lblJugadores = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelConectar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.BackColor = System.Drawing.Color.BurlyWood;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.lblTitulo.Location = new System.Drawing.Point(177, 39);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(244, 35);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "🎲 Sala Multijugador";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTuNombre
            // 
            this.lblTuNombre.AutoSize = true;
            this.lblTuNombre.BackColor = System.Drawing.Color.BurlyWood;
            this.lblTuNombre.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTuNombre.Location = new System.Drawing.Point(41, 101);
            this.lblTuNombre.Name = "lblTuNombre";
            this.lblTuNombre.Size = new System.Drawing.Size(89, 19);
            this.lblTuNombre.TabIndex = 1;
            this.lblTuNombre.Text = "Tu nombre: ";
            // 
            // lblIP
            // 
            this.lblIP.AutoSize = true;
            this.lblIP.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblIP.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblIP.Location = new System.Drawing.Point(12, 80);
            this.lblIP.Name = "lblIP";
            this.lblIP.Size = new System.Drawing.Size(0, 15);
            this.lblIP.TabIndex = 2;
            // 
            // lstJugadores
            // 
            this.lstJugadores.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstJugadores.ItemHeight = 15;
            this.lstJugadores.Location = new System.Drawing.Point(45, 145);
            this.lstJugadores.Name = "lstJugadores";
            this.lstJugadores.Size = new System.Drawing.Size(168, 124);
            this.lstJugadores.TabIndex = 4;
            // 
            // lstLog
            // 
            this.lstLog.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lstLog.Location = new System.Drawing.Point(280, 145);
            this.lstLog.Name = "lstLog";
            this.lstLog.Size = new System.Drawing.Size(304, 212);
            this.lstLog.TabIndex = 9;
            // 
            // btnIniciar
            // 
            this.btnIniciar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnIniciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIniciar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnIniciar.ForeColor = System.Drawing.Color.White;
            this.btnIniciar.Location = new System.Drawing.Point(64, 318);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(126, 45);
            this.btnIniciar.TabIndex = 6;
            this.btnIniciar.Text = "▶ Iniciar Juego";
            this.btnIniciar.UseVisualStyleBackColor = false;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // btnVolver
            // 
            this.btnVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVolver.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnVolver.Location = new System.Drawing.Point(64, 369);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(126, 35);
            this.btnVolver.TabIndex = 7;
            this.btnVolver.Text = "Volver al Menú";
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // chkModoAleatorio
            // 
            this.chkModoAleatorio.AutoSize = true;
            this.chkModoAleatorio.BackColor = System.Drawing.Color.BurlyWood;
            this.chkModoAleatorio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkModoAleatorio.Location = new System.Drawing.Point(45, 279);
            this.chkModoAleatorio.Name = "chkModoAleatorio";
            this.chkModoAleatorio.Size = new System.Drawing.Size(186, 19);
            this.chkModoAleatorio.TabIndex = 5;
            this.chkModoAleatorio.Text = "Elegir modo aleatorio al iniciar";
            this.chkModoAleatorio.UseVisualStyleBackColor = false;
            // 
            // panelConectar
            // 
            this.panelConectar.BackColor = System.Drawing.Color.BurlyWood;
            this.panelConectar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelConectar.Controls.Add(this.lblIPConectar);
            this.panelConectar.Controls.Add(this.txtIP);
            this.panelConectar.Controls.Add(this.btnConectar);
            this.panelConectar.Location = new System.Drawing.Point(280, 101);
            this.panelConectar.Name = "panelConectar";
            this.panelConectar.Size = new System.Drawing.Size(304, 38);
            this.panelConectar.TabIndex = 8;
            // 
            // lblIPConectar
            // 
            this.lblIPConectar.AutoSize = true;
            this.lblIPConectar.Location = new System.Drawing.Point(12, 13);
            this.lblIPConectar.Name = "lblIPConectar";
            this.lblIPConectar.Size = new System.Drawing.Size(60, 13);
            this.lblIPConectar.TabIndex = 0;
            this.lblIPConectar.Text = "IP del host:";
            // 
            // txtIP
            // 
            this.txtIP.Location = new System.Drawing.Point(87, 10);
            this.txtIP.Name = "txtIP";
            this.txtIP.Size = new System.Drawing.Size(116, 20);
            this.txtIP.TabIndex = 1;
            this.txtIP.Text = "192.168.1.";
            // 
            // btnConectar
            // 
            this.btnConectar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnConectar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConectar.ForeColor = System.Drawing.Color.White;
            this.btnConectar.Location = new System.Drawing.Point(214, 5);
            this.btnConectar.Name = "btnConectar";
            this.btnConectar.Size = new System.Drawing.Size(80, 27);
            this.btnConectar.TabIndex = 2;
            this.btnConectar.Text = "Conectar";
            this.btnConectar.UseVisualStyleBackColor = false;
            this.btnConectar.Click += new System.EventHandler(this.btnConectar_Click);
            // 
            // txtChat
            // 
            this.txtChat.Location = new System.Drawing.Point(261, 387);
            this.txtChat.Name = "txtChat";
            this.txtChat.Size = new System.Drawing.Size(260, 20);
            this.txtChat.TabIndex = 11;
            this.txtChat.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtChat_KeyDown);
            // 
            // btnEnviarChat
            // 
            this.btnEnviarChat.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnEnviarChat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnviarChat.Location = new System.Drawing.Point(527, 383);
            this.btnEnviarChat.Name = "btnEnviarChat";
            this.btnEnviarChat.Size = new System.Drawing.Size(72, 27);
            this.btnEnviarChat.TabIndex = 12;
            this.btnEnviarChat.Text = "Enviar";
            this.btnEnviarChat.UseVisualStyleBackColor = false;
            this.btnEnviarChat.Click += new System.EventHandler(this.btnEnviarChat_Click);
            // 
            // lblChat
            // 
            this.lblChat.AutoSize = true;
            this.lblChat.BackColor = System.Drawing.Color.BurlyWood;
            this.lblChat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblChat.Location = new System.Drawing.Point(262, 369);
            this.lblChat.Name = "lblChat";
            this.lblChat.Size = new System.Drawing.Size(35, 15);
            this.lblChat.TabIndex = 10;
            this.lblChat.Text = "Chat:";
            // 
            // lblJugadores
            // 
            this.lblJugadores.AutoSize = true;
            this.lblJugadores.BackColor = System.Drawing.Color.BurlyWood;
            this.lblJugadores.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblJugadores.Location = new System.Drawing.Point(42, 127);
            this.lblJugadores.Name = "lblJugadores";
            this.lblJugadores.Size = new System.Drawing.Size(106, 15);
            this.lblJugadores.TabIndex = 3;
            this.lblJugadores.Text = "Jugadores en sala:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::LoteriaMexicana.Properties.Resources.FondoTablas;
            this.pictureBox1.Location = new System.Drawing.Point(1, 1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(636, 442);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 13;
            this.pictureBox1.TabStop = false;
            // 
            // FormSala
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(243)))), ((int)(((byte)(205)))));
            this.ClientSize = new System.Drawing.Size(638, 442);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblTuNombre);
            this.Controls.Add(this.lblIP);
            this.Controls.Add(this.lblJugadores);
            this.Controls.Add(this.lstJugadores);
            this.Controls.Add(this.chkModoAleatorio);
            this.Controls.Add(this.btnIniciar);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.panelConectar);
            this.Controls.Add(this.lstLog);
            this.Controls.Add(this.lblChat);
            this.Controls.Add(this.txtChat);
            this.Controls.Add(this.btnEnviarChat);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormSala";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sala Multijugador";
            this.Load += new System.EventHandler(this.FormSala_Load);
            this.panelConectar.ResumeLayout(false);
            this.panelConectar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblTuNombre;
        private System.Windows.Forms.Label lblIP;
        private System.Windows.Forms.Label lblJugadores;
        private System.Windows.Forms.ListBox lstJugadores;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.CheckBox chkModoAleatorio;
        private System.Windows.Forms.Panel panelConectar;
        private System.Windows.Forms.Label lblIPConectar;
        private System.Windows.Forms.TextBox txtIP;
        private System.Windows.Forms.Button btnConectar;
        private System.Windows.Forms.Label lblChat;
        private System.Windows.Forms.TextBox txtChat;
        private System.Windows.Forms.Button btnEnviarChat;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}