using System;
using System.Windows.Forms;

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
            this.lblJugadoresLbl = new System.Windows.Forms.Label();
            this.lstJugadores = new System.Windows.Forms.ListBox();
            this.lstLog = new System.Windows.Forms.ListBox();
            this.lblLogLbl = new System.Windows.Forms.Label();
            this.lblChatLbl = new System.Windows.Forms.Label();
            this.lstChat = new System.Windows.Forms.ListBox();
            this.txtChatInput = new System.Windows.Forms.TextBox();
            this.btnEnviarChat = new System.Windows.Forms.Button();
            this.btnDisenarCarta = new System.Windows.Forms.Button();
            this.btnVolver = new System.Windows.Forms.Button();
            this.panelHost = new System.Windows.Forms.Panel();
            this.lblIPHostLbl = new System.Windows.Forms.Label();
            this.lblIPHost = new System.Windows.Forms.Label();
            this.chkModoAleatorio = new System.Windows.Forms.CheckBox();
            this.chkCartasDobles = new System.Windows.Forms.CheckBox();
            this.lblTablas = new System.Windows.Forms.Label();
            this.nudTablas = new System.Windows.Forms.NumericUpDown();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.panelCliente = new System.Windows.Forms.Panel();
            this.lblIPClienteLbl = new System.Windows.Forms.Label();
            this.txtIP = new System.Windows.Forms.TextBox();
            this.btnConectar = new System.Windows.Forms.Button();
            this.panelHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTablas)).BeginInit();
            this.panelCliente.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(202, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(380, 35);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTuNombre
            // 
            this.lblTuNombre.AutoSize = true;
            this.lblTuNombre.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTuNombre.Location = new System.Drawing.Point(10, 52);
            this.lblTuNombre.Name = "lblTuNombre";
            this.lblTuNombre.Size = new System.Drawing.Size(89, 19);
            this.lblTuNombre.TabIndex = 1;
            this.lblTuNombre.Text = "Tu nombre: ";
            // 
            // lblJugadoresLbl
            // 
            this.lblJugadoresLbl.AutoSize = true;
            this.lblJugadoresLbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblJugadoresLbl.Location = new System.Drawing.Point(10, 78);
            this.lblJugadoresLbl.Name = "lblJugadoresLbl";
            this.lblJugadoresLbl.Size = new System.Drawing.Size(106, 15);
            this.lblJugadoresLbl.TabIndex = 2;
            this.lblJugadoresLbl.Text = "Jugadores en sala:";
            // 
            // lstJugadores
            // 
            this.lstJugadores.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstJugadores.ItemHeight = 15;
            this.lstJugadores.Location = new System.Drawing.Point(10, 96);
            this.lstJugadores.Name = "lstJugadores";
            this.lstJugadores.Size = new System.Drawing.Size(180, 94);
            this.lstJugadores.TabIndex = 3;
            // 
            // lstLog
            // 
            this.lstLog.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lstLog.Location = new System.Drawing.Point(200, 96);
            this.lstLog.Name = "lstLog";
            this.lstLog.Size = new System.Drawing.Size(185, 95);
            this.lstLog.TabIndex = 5;
            // 
            // lblLogLbl
            // 
            this.lblLogLbl.AutoSize = true;
            this.lblLogLbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLogLbl.Location = new System.Drawing.Point(200, 78);
            this.lblLogLbl.Name = "lblLogLbl";
            this.lblLogLbl.Size = new System.Drawing.Size(62, 15);
            this.lblLogLbl.TabIndex = 4;
            this.lblLogLbl.Text = "Actividad:";
            // 
            // lblChatLbl
            // 
            this.lblChatLbl.AutoSize = true;
            this.lblChatLbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblChatLbl.Location = new System.Drawing.Point(10, 205);
            this.lblChatLbl.Name = "lblChatLbl";
            this.lblChatLbl.Size = new System.Drawing.Size(51, 15);
            this.lblChatLbl.TabIndex = 6;
            this.lblChatLbl.Text = "💬 Chat:";
            // 
            // lstChat
            // 
            this.lstChat.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lstChat.Location = new System.Drawing.Point(10, 222);
            this.lstChat.Name = "lstChat";
            this.lstChat.Size = new System.Drawing.Size(375, 69);
            this.lstChat.TabIndex = 7;
            // 
            // txtChatInput
            // 
            this.txtChatInput.Location = new System.Drawing.Point(10, 308);
            this.txtChatInput.Name = "txtChatInput";
            this.txtChatInput.Size = new System.Drawing.Size(300, 20);
            this.txtChatInput.TabIndex = 8;
            this.txtChatInput.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtChatInput_KeyDown);
            // 
            // btnEnviarChat
            // 
            this.btnEnviarChat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnviarChat.Location = new System.Drawing.Point(316, 306);
            this.btnEnviarChat.Name = "btnEnviarChat";
            this.btnEnviarChat.Size = new System.Drawing.Size(69, 27);
            this.btnEnviarChat.TabIndex = 9;
            this.btnEnviarChat.Text = "Enviar";
            this.btnEnviarChat.Click += new System.EventHandler(this.btnEnviarChat_Click);
            // 
            // btnDisenarCarta
            // 
            this.btnDisenarCarta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(60)))), ((int)(((byte)(140)))));
            this.btnDisenarCarta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisenarCarta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDisenarCarta.ForeColor = System.Drawing.Color.White;
            this.btnDisenarCarta.Location = new System.Drawing.Point(402, 96);
            this.btnDisenarCarta.Name = "btnDisenarCarta";
            this.btnDisenarCarta.Size = new System.Drawing.Size(185, 30);
            this.btnDisenarCarta.TabIndex = 10;
            this.btnDisenarCarta.Text = "🎨 Diseñar Carta";
            this.btnDisenarCarta.UseVisualStyleBackColor = false;
            this.btnDisenarCarta.Click += new System.EventHandler(this.btnDisenarCarta_Click);
            // 
            // btnVolver
            // 
            this.btnVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVolver.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnVolver.Location = new System.Drawing.Point(592, 96);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(185, 30);
            this.btnVolver.TabIndex = 11;
            this.btnVolver.Text = "← Volver al Menú";
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // panelHost
            // 
            this.panelHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(250)))), ((int)(((byte)(220)))));
            this.panelHost.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelHost.Controls.Add(this.lblIPHostLbl);
            this.panelHost.Controls.Add(this.lblIPHost);
            this.panelHost.Controls.Add(this.chkModoAleatorio);
            this.panelHost.Controls.Add(this.chkCartasDobles);
            this.panelHost.Controls.Add(this.lblTablas);
            this.panelHost.Controls.Add(this.nudTablas);
            this.panelHost.Controls.Add(this.btnIniciar);
            this.panelHost.Location = new System.Drawing.Point(402, 136);
            this.panelHost.Name = "panelHost";
            this.panelHost.Size = new System.Drawing.Size(375, 200);
            this.panelHost.TabIndex = 12;
            // 
            // lblIPHostLbl
            // 
            this.lblIPHostLbl.AutoSize = true;
            this.lblIPHostLbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblIPHostLbl.Location = new System.Drawing.Point(8, 8);
            this.lblIPHostLbl.Name = "lblIPHostLbl";
            this.lblIPHostLbl.Size = new System.Drawing.Size(203, 15);
            this.lblIPHostLbl.TabIndex = 0;
            this.lblIPHostLbl.Text = "Comparte esta IP con los jugadores:";
            // 
            // lblIPHost
            // 
            this.lblIPHost.AutoSize = true;
            this.lblIPHost.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblIPHost.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblIPHost.Location = new System.Drawing.Point(8, 28);
            this.lblIPHost.Name = "lblIPHost";
            this.lblIPHost.Size = new System.Drawing.Size(106, 25);
            this.lblIPHost.TabIndex = 1;
            this.lblIPHost.Text = "Iniciando...";
            // 
            // chkModoAleatorio
            // 
            this.chkModoAleatorio.AutoSize = true;
            this.chkModoAleatorio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkModoAleatorio.Location = new System.Drawing.Point(8, 60);
            this.chkModoAleatorio.Name = "chkModoAleatorio";
            this.chkModoAleatorio.Size = new System.Drawing.Size(201, 19);
            this.chkModoAleatorio.TabIndex = 2;
            this.chkModoAleatorio.Text = "🎲 Elegir modo aleatorio al iniciar";
            // 
            // chkCartasDobles
            // 
            this.chkCartasDobles.AutoSize = true;
            this.chkCartasDobles.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkCartasDobles.Location = new System.Drawing.Point(8, 82);
            this.chkCartasDobles.Name = "chkCartasDobles";
            this.chkCartasDobles.Size = new System.Drawing.Size(183, 19);
            this.chkCartasDobles.TabIndex = 3;
            this.chkCartasDobles.Text = "🃏 Cartones con cartas dobles";
            // 
            // lblTablas
            // 
            this.lblTablas.AutoSize = true;
            this.lblTablas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTablas.Location = new System.Drawing.Point(8, 108);
            this.lblTablas.Name = "lblTablas";
            this.lblTablas.Size = new System.Drawing.Size(136, 15);
            this.lblTablas.TabIndex = 4;
            this.lblTablas.Text = "Tablas por jugador (1-2):";
            // 
            // nudTablas
            // 
            this.nudTablas.Location = new System.Drawing.Point(185, 105);
            this.nudTablas.Maximum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudTablas.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudTablas.Name = "nudTablas";
            this.nudTablas.Size = new System.Drawing.Size(50, 20);
            this.nudTablas.TabIndex = 5;
            this.nudTablas.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnIniciar
            // 
            this.btnIniciar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnIniciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIniciar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnIniciar.ForeColor = System.Drawing.Color.White;
            this.btnIniciar.Location = new System.Drawing.Point(8, 145);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(355, 45);
            this.btnIniciar.TabIndex = 6;
            this.btnIniciar.Text = "▶ INICIAR JUEGO";
            this.btnIniciar.UseVisualStyleBackColor = false;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // panelCliente
            // 
            this.panelCliente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.panelCliente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCliente.Controls.Add(this.lblIPClienteLbl);
            this.panelCliente.Controls.Add(this.txtIP);
            this.panelCliente.Controls.Add(this.btnConectar);
            this.panelCliente.Location = new System.Drawing.Point(402, 136);
            this.panelCliente.Name = "panelCliente";
            this.panelCliente.Size = new System.Drawing.Size(375, 100);
            this.panelCliente.TabIndex = 13;
            // 
            // lblIPClienteLbl
            // 
            this.lblIPClienteLbl.AutoSize = true;
            this.lblIPClienteLbl.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblIPClienteLbl.Location = new System.Drawing.Point(8, 12);
            this.lblIPClienteLbl.Name = "lblIPClienteLbl";
            this.lblIPClienteLbl.Size = new System.Drawing.Size(83, 19);
            this.lblIPClienteLbl.TabIndex = 0;
            this.lblIPClienteLbl.Text = "IP del host:";
            // 
            // txtIP
            // 
            this.txtIP.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtIP.Location = new System.Drawing.Point(100, 8);
            this.txtIP.Name = "txtIP";
            this.txtIP.Size = new System.Drawing.Size(160, 27);
            this.txtIP.TabIndex = 1;
            this.txtIP.Text = "192.168.1.";
            // 
            // btnConectar
            // 
            this.btnConectar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.btnConectar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConectar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnConectar.ForeColor = System.Drawing.Color.White;
            this.btnConectar.Location = new System.Drawing.Point(270, 6);
            this.btnConectar.Name = "btnConectar";
            this.btnConectar.Size = new System.Drawing.Size(95, 31);
            this.btnConectar.TabIndex = 2;
            this.btnConectar.Text = "Conectar";
            this.btnConectar.UseVisualStyleBackColor = false;
            this.btnConectar.Click += new System.EventHandler(this.btnConectar_Click);
            // 
            // FormSala
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(243)))), ((int)(((byte)(205)))));
            this.ClientSize = new System.Drawing.Size(793, 374);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblTuNombre);
            this.Controls.Add(this.lblJugadoresLbl);
            this.Controls.Add(this.lstJugadores);
            this.Controls.Add(this.lblLogLbl);
            this.Controls.Add(this.lstLog);
            this.Controls.Add(this.lblChatLbl);
            this.Controls.Add(this.lstChat);
            this.Controls.Add(this.txtChatInput);
            this.Controls.Add(this.btnEnviarChat);
            this.Controls.Add(this.btnDisenarCarta);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.panelHost);
            this.Controls.Add(this.panelCliente);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormSala";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sala Multijugador";
            this.Load += new System.EventHandler(this.FormSala_Load);
            this.panelHost.ResumeLayout(false);
            this.panelHost.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTablas)).EndInit();
            this.panelCliente.ResumeLayout(false);
            this.panelCliente.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void txtChatInput_KeyDown(object sender, KeyEventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnDisenarCarta_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        // Controles comunes
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblTuNombre;
        private System.Windows.Forms.Label lblJugadoresLbl;
        private System.Windows.Forms.ListBox lstJugadores;
        private System.Windows.Forms.Label lblLogLbl;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.Label lblChatLbl;
        private System.Windows.Forms.ListBox lstChat;
        private System.Windows.Forms.TextBox txtChatInput;
        private System.Windows.Forms.Button btnEnviarChat;
        private System.Windows.Forms.Button btnDisenarCarta;
        private System.Windows.Forms.Button btnVolver;

        // Panel HOST
        private System.Windows.Forms.Panel panelHost;
        private System.Windows.Forms.Label lblIPHostLbl;
        private System.Windows.Forms.Label lblIPHost;
        private System.Windows.Forms.CheckBox chkModoAleatorio;
        private System.Windows.Forms.CheckBox chkCartasDobles;
        private System.Windows.Forms.Label lblTablas;
        private System.Windows.Forms.NumericUpDown nudTablas;
        private System.Windows.Forms.Button btnIniciar;

        // Panel CLIENTE
        private System.Windows.Forms.Panel panelCliente;
        private System.Windows.Forms.Label lblIPClienteLbl;
        private System.Windows.Forms.TextBox txtIP;
        private System.Windows.Forms.Button btnConectar;
    }
}