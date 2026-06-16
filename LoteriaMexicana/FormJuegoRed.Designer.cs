using System;
using System.IO;
using System.Windows.Forms;

namespace LoteriaMexicana
{
    partial class FormJuegoRed
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.picCartaActual = new System.Windows.Forms.PictureBox();
            this.lblCartaActual = new System.Windows.Forms.Label();
            this.flpHistorial = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlCarton = new System.Windows.Forms.Panel();
            this.lblJugador = new System.Windows.Forms.Label();
            this.lblModo = new System.Windows.Forms.Label();
            this.lblRol = new System.Windows.Forms.Label();
            this.lblCartasRestantes = new System.Windows.Forms.Label();
            this.lblVelocidad = new System.Windows.Forms.Label();
            this.btnSiguienteCarta = new System.Windows.Forms.Button();
            this.btnPausar = new System.Windows.Forms.Button();
            this.btnMasRapido = new System.Windows.Forms.Button();
            this.btnMasLento = new System.Windows.Forms.Button();
            this.btnGane = new System.Windows.Forms.Button();
            this.btnCambiarModo = new System.Windows.Forms.Button();
            this.btnGuardarCarton = new System.Windows.Forms.Button();
            this.btnCargarCarton = new System.Windows.Forms.Button();
            this.btnCrearTabla = new System.Windows.Forms.Button();
            this.btnMenu = new System.Windows.Forms.Button();
            this.lstJugadores = new System.Windows.Forms.ListBox();
            this.lstChat = new System.Windows.Forms.ListBox();
            this.txtChatInput = new System.Windows.Forms.TextBox();
            this.btnEnviarChat = new System.Windows.Forms.Button();
            this.lblHistorial = new System.Windows.Forms.Label();
            this.lblJugadoresLbl = new System.Windows.Forms.Label();
            this.lblChatLbl = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picCartaActual)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            this.SuspendLayout();
            // 
            // picCartaActual
            // 
            this.picCartaActual.BackColor = System.Drawing.Color.SaddleBrown;
            this.picCartaActual.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCartaActual.Location = new System.Drawing.Point(69, 114);
            this.picCartaActual.Name = "picCartaActual";
            this.picCartaActual.Size = new System.Drawing.Size(150, 200);
            this.picCartaActual.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCartaActual.TabIndex = 0;
            this.picCartaActual.TabStop = false;
            // 
            // lblCartaActual
            // 
            this.lblCartaActual.BackColor = System.Drawing.Color.Maroon;
            this.lblCartaActual.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCartaActual.ForeColor = System.Drawing.Color.White;
            this.lblCartaActual.Location = new System.Drawing.Point(68, 333);
            this.lblCartaActual.Name = "lblCartaActual";
            this.lblCartaActual.Size = new System.Drawing.Size(150, 30);
            this.lblCartaActual.TabIndex = 1;
            this.lblCartaActual.Text = "Presiona Iniciar";
            this.lblCartaActual.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flpHistorial
            // 
            this.flpHistorial.AutoScroll = true;
            this.flpHistorial.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(200)))));
            this.flpHistorial.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpHistorial.Location = new System.Drawing.Point(68, 430);
            this.flpHistorial.Name = "flpHistorial";
            this.flpHistorial.Size = new System.Drawing.Size(150, 74);
            this.flpHistorial.TabIndex = 3;
            // 
            // pnlCarton
            // 
            this.pnlCarton.AutoScroll = true;
            this.pnlCarton.BackColor = System.Drawing.Color.Peru;
            this.pnlCarton.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCarton.Location = new System.Drawing.Point(331, 57);
            this.pnlCarton.Name = "pnlCarton";
            this.pnlCarton.Size = new System.Drawing.Size(356, 480);
            this.pnlCarton.TabIndex = 4;
            // 
            // lblJugador
            // 
            this.lblJugador.AutoSize = true;
            this.lblJugador.BackColor = System.Drawing.Color.DimGray;
            this.lblJugador.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblJugador.ForeColor = System.Drawing.Color.White;
            this.lblJugador.Location = new System.Drawing.Point(365, 30);
            this.lblJugador.Name = "lblJugador";
            this.lblJugador.Size = new System.Drawing.Size(84, 20);
            this.lblJugador.TabIndex = 5;
            this.lblJugador.Text = "Jugador: ";
            // 
            // lblModo
            // 
            this.lblModo.AutoSize = true;
            this.lblModo.BackColor = System.Drawing.Color.DimGray;
            this.lblModo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblModo.ForeColor = System.Drawing.Color.White;
            this.lblModo.Location = new System.Drawing.Point(568, 32);
            this.lblModo.Name = "lblModo";
            this.lblModo.Size = new System.Drawing.Size(57, 17);
            this.lblModo.TabIndex = 6;
            this.lblModo.Text = "Modo: ";
            // 
            // lblRol
            // 
            this.lblRol.AutoSize = true;
            this.lblRol.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRol.ForeColor = System.Drawing.Color.DarkGoldenrod;
            this.lblRol.Location = new System.Drawing.Point(135, 55);
            this.lblRol.Name = "lblRol";
            this.lblRol.Size = new System.Drawing.Size(0, 15);
            this.lblRol.TabIndex = 7;
            // 
            // lblCartasRestantes
            // 
            this.lblCartasRestantes.AutoSize = true;
            this.lblCartasRestantes.BackColor = System.Drawing.Color.DimGray;
            this.lblCartasRestantes.ForeColor = System.Drawing.Color.White;
            this.lblCartasRestantes.Location = new System.Drawing.Point(52, 60);
            this.lblCartasRestantes.Name = "lblCartasRestantes";
            this.lblCartasRestantes.Size = new System.Drawing.Size(101, 13);
            this.lblCartasRestantes.TabIndex = 13;
            this.lblCartasRestantes.Text = "Cartas restantes: 54";
            // 
            // lblVelocidad
            // 
            this.lblVelocidad.AutoSize = true;
            this.lblVelocidad.BackColor = System.Drawing.Color.Tan;
            this.lblVelocidad.Location = new System.Drawing.Point(99, 520);
            this.lblVelocidad.Name = "lblVelocidad";
            this.lblVelocidad.Size = new System.Drawing.Size(80, 13);
            this.lblVelocidad.TabIndex = 10;
            this.lblVelocidad.Text = "Velocidad: 3.0s";
            // 
            // btnSiguienteCarta
            // 
            this.btnSiguienteCarta.BackColor = System.Drawing.Color.Tan;
            this.btnSiguienteCarta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSiguienteCarta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.btnSiguienteCarta.ForeColor = System.Drawing.Color.Maroon;
            this.btnSiguienteCarta.Location = new System.Drawing.Point(68, 80);
            this.btnSiguienteCarta.Name = "btnSiguienteCarta";
            this.btnSiguienteCarta.Size = new System.Drawing.Size(150, 25);
            this.btnSiguienteCarta.TabIndex = 8;
            this.btnSiguienteCarta.Text = "Siguiente Carta";
            this.btnSiguienteCarta.UseVisualStyleBackColor = false;
            this.btnSiguienteCarta.Click += new System.EventHandler(this.btnSiguienteCarta_Click);
            // 
            // btnPausar
            // 
            this.btnPausar.BackColor = System.Drawing.Color.Sienna;
            this.btnPausar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPausar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnPausar.ForeColor = System.Drawing.Color.White;
            this.btnPausar.Location = new System.Drawing.Point(69, 366);
            this.btnPausar.Name = "btnPausar";
            this.btnPausar.Size = new System.Drawing.Size(150, 25);
            this.btnPausar.TabIndex = 9;
            this.btnPausar.Text = "▶ Iniciar Auto";
            this.btnPausar.UseVisualStyleBackColor = false;
            this.btnPausar.Click += new System.EventHandler(this.btnPausar_Click);
            // 
            // btnMasRapido
            // 
            this.btnMasRapido.Location = new System.Drawing.Point(70, 539);
            this.btnMasRapido.Name = "btnMasRapido";
            this.btnMasRapido.Size = new System.Drawing.Size(70, 23);
            this.btnMasRapido.TabIndex = 11;
            this.btnMasRapido.Text = "Más Rápido";
            this.btnMasRapido.Click += new System.EventHandler(this.btnMasRapido_Click);
            // 
            // btnMasLento
            // 
            this.btnMasLento.Location = new System.Drawing.Point(148, 539);
            this.btnMasLento.Name = "btnMasLento";
            this.btnMasLento.Size = new System.Drawing.Size(70, 23);
            this.btnMasLento.TabIndex = 12;
            this.btnMasLento.Text = "Más Lento";
            this.btnMasLento.Click += new System.EventHandler(this.btnMasLento_Click);
            // 
            // btnGane
            // 
            this.btnGane.BackColor = System.Drawing.Color.Goldenrod;
            this.btnGane.FlatAppearance.BorderColor = System.Drawing.Color.Peru;
            this.btnGane.FlatAppearance.BorderSize = 3;
            this.btnGane.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGane.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnGane.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnGane.Location = new System.Drawing.Point(807, 501);
            this.btnGane.Name = "btnGane";
            this.btnGane.Size = new System.Drawing.Size(160, 55);
            this.btnGane.TabIndex = 14;
            this.btnGane.Text = "¡LOTERÍA!";
            this.btnGane.UseVisualStyleBackColor = false;
            this.btnGane.Click += new System.EventHandler(this.btnGane_Click);
            // 
            // btnCambiarModo
            // 
            this.btnCambiarModo.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnCambiarModo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCambiarModo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCambiarModo.ForeColor = System.Drawing.Color.White;
            this.btnCambiarModo.Location = new System.Drawing.Point(807, 161);
            this.btnCambiarModo.Name = "btnCambiarModo";
            this.btnCambiarModo.Size = new System.Drawing.Size(160, 35);
            this.btnCambiarModo.TabIndex = 17;
            this.btnCambiarModo.Text = "Cambiar Modo";
            this.btnCambiarModo.UseVisualStyleBackColor = false;
            this.btnCambiarModo.Click += new System.EventHandler(this.btnCambiarModo_Click);
            // 
            // btnGuardarCarton
            // 
            this.btnGuardarCarton.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnGuardarCarton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarCarton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnGuardarCarton.ForeColor = System.Drawing.Color.White;
            this.btnGuardarCarton.Location = new System.Drawing.Point(807, 200);
            this.btnGuardarCarton.Name = "btnGuardarCarton";
            this.btnGuardarCarton.Size = new System.Drawing.Size(160, 35);
            this.btnGuardarCarton.TabIndex = 18;
            this.btnGuardarCarton.Text = "Guardar Cartón";
            this.btnGuardarCarton.UseVisualStyleBackColor = false;
            this.btnGuardarCarton.Click += new System.EventHandler(this.btnGuardarCarton_Click);
            // 
            // btnCargarCarton
            // 
            this.btnCargarCarton.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnCargarCarton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCargarCarton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCargarCarton.ForeColor = System.Drawing.Color.White;
            this.btnCargarCarton.Location = new System.Drawing.Point(807, 241);
            this.btnCargarCarton.Name = "btnCargarCarton";
            this.btnCargarCarton.Size = new System.Drawing.Size(160, 35);
            this.btnCargarCarton.TabIndex = 19;
            this.btnCargarCarton.Text = "Cargar Cartón";
            this.btnCargarCarton.UseVisualStyleBackColor = false;
            this.btnCargarCarton.Click += new System.EventHandler(this.btnCargarCarton_Click);
            // 
            // btnCrearTabla
            // 
            this.btnCrearTabla.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnCrearTabla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCrearTabla.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCrearTabla.ForeColor = System.Drawing.Color.White;
            this.btnCrearTabla.Location = new System.Drawing.Point(807, 282);
            this.btnCrearTabla.Name = "btnCrearTabla";
            this.btnCrearTabla.Size = new System.Drawing.Size(160, 35);
            this.btnCrearTabla.TabIndex = 21;
            this.btnCrearTabla.Text = "Crear Tabla (Personalizada)";
            this.btnCrearTabla.UseVisualStyleBackColor = false;
            this.btnCrearTabla.Click += new System.EventHandler(this.btnCrearTabla_Click);
            // 
            // btnMenu
            // 
            this.btnMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(90)))), ((int)(((byte)(43)))));
            this.btnMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnMenu.ForeColor = System.Drawing.Color.White;
            this.btnMenu.Location = new System.Drawing.Point(807, 320);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(160, 35);
            this.btnMenu.TabIndex = 20;
            this.btnMenu.Text = "Ir al Menú";
            this.btnMenu.UseVisualStyleBackColor = false;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // lstJugadores
            // 
            this.lstJugadores.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lstJugadores.Location = new System.Drawing.Point(807, 78);
            this.lstJugadores.Name = "lstJugadores";
            this.lstJugadores.Size = new System.Drawing.Size(160, 69);
            this.lstJugadores.TabIndex = 16;
            // 
            // lstChat
            // 
            this.lstChat.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lstChat.ItemHeight = 12;
            this.lstChat.Location = new System.Drawing.Point(807, 346);
            this.lstChat.Name = "lstChat";
            this.lstChat.Size = new System.Drawing.Size(160, 112);
            this.lstChat.TabIndex = 22;
            // 
            // txtChatInput
            // 
            this.txtChatInput.Location = new System.Drawing.Point(807, 464);
            this.txtChatInput.Name = "txtChatInput";
            this.txtChatInput.Size = new System.Drawing.Size(120, 20);
            this.txtChatInput.TabIndex = 23;
            this.txtChatInput.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtChatInput_KeyDown);
            // 
            // btnEnviarChat
            // 
            this.btnEnviarChat.BackColor = System.Drawing.Color.Crimson;
            this.btnEnviarChat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnviarChat.Location = new System.Drawing.Point(933, 463);
            this.btnEnviarChat.Name = "btnEnviarChat";
            this.btnEnviarChat.Size = new System.Drawing.Size(34, 23);
            this.btnEnviarChat.TabIndex = 24;
            this.btnEnviarChat.Text = "▶";
            this.btnEnviarChat.UseVisualStyleBackColor = false;
            this.btnEnviarChat.Click += new System.EventHandler(this.btnEnviarChat_Click);
            // 
            // lblHistorial
            // 
            this.lblHistorial.AutoSize = true;
            this.lblHistorial.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblHistorial.Location = new System.Drawing.Point(68, 412);
            this.lblHistorial.Name = "lblHistorial";
            this.lblHistorial.Size = new System.Drawing.Size(53, 13);
            this.lblHistorial.TabIndex = 2;
            this.lblHistorial.Text = "Historial:";
            // 
            // lblJugadoresLbl
            // 
            this.lblJugadoresLbl.AutoSize = true;
            this.lblJugadoresLbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblJugadoresLbl.Location = new System.Drawing.Point(846, 58);
            this.lblJugadoresLbl.Name = "lblJugadoresLbl";
            this.lblJugadoresLbl.Size = new System.Drawing.Size(82, 15);
            this.lblJugadoresLbl.TabIndex = 15;
            this.lblJugadoresLbl.Text = "👥 Jugadores:";
            // 
            // lblChatLbl
            // 
            this.lblChatLbl.AutoSize = true;
            this.lblChatLbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblChatLbl.Location = new System.Drawing.Point(858, 326);
            this.lblChatLbl.Name = "lblChatLbl";
            this.lblChatLbl.Size = new System.Drawing.Size(51, 15);
            this.lblChatLbl.TabIndex = 21;
            this.lblChatLbl.Text = "💬 Chat:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::LoteriaMexicana.Properties.Resources.Fondo_Tabla;
            this.pictureBox1.Location = new System.Drawing.Point(39, 37);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(207, 539);
            this.pictureBox1.TabIndex = 25;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.MidnightBlue;
            this.pictureBox2.Image = global::LoteriaMexicana.Properties.Resources.Fondo_Tabla;
            this.pictureBox2.Location = new System.Drawing.Point(782, 37);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(207, 533);
            this.pictureBox2.TabIndex = 26;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::LoteriaMexicana.Properties.Resources.marcocafe;
            this.pictureBox3.Location = new System.Drawing.Point(286, 15);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(449, 562);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 27;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackColor = System.Drawing.Color.SaddleBrown;
            this.pictureBox4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox4.Location = new System.Drawing.Point(800, 320);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(176, 172);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 28;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox5
            // 
            this.pictureBox5.BackColor = System.Drawing.Color.SaddleBrown;
            this.pictureBox5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox5.Location = new System.Drawing.Point(799, 51);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(176, 105);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox5.TabIndex = 29;
            this.pictureBox5.TabStop = false;
            // 
            // pictureBox6
            // 
            this.pictureBox6.Image = global::LoteriaMexicana.Properties.Resources.madera;
            this.pictureBox6.Location = new System.Drawing.Point(-4, -2);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(1070, 596);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox6.TabIndex = 30;
            this.pictureBox6.TabStop = false;
            // 
            // FormJuegoRed
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(170)))), ((int)(((byte)(120)))));
            this.ClientSize = new System.Drawing.Size(1066, 589);
            this.Controls.Add(this.lstJugadores);
            this.Controls.Add(this.lblJugadoresLbl);
            this.Controls.Add(this.pictureBox5);
            this.Controls.Add(this.btnEnviarChat);
            this.Controls.Add(this.txtChatInput);
            this.Controls.Add(this.lblChatLbl);
            this.Controls.Add(this.lstChat);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.picCartaActual);
            this.Controls.Add(this.lblCartaActual);
            this.Controls.Add(this.lblHistorial);
            this.Controls.Add(this.flpHistorial);
            this.Controls.Add(this.pnlCarton);
            this.Controls.Add(this.lblJugador);
            this.Controls.Add(this.lblModo);
            this.Controls.Add(this.lblRol);
            this.Controls.Add(this.btnSiguienteCarta);
            this.Controls.Add(this.btnPausar);
            this.Controls.Add(this.lblVelocidad);
            this.Controls.Add(this.btnMasRapido);
            this.Controls.Add(this.btnMasLento);
            this.Controls.Add(this.lblCartasRestantes);
            this.Controls.Add(this.btnGane);
            this.Controls.Add(this.btnCambiarModo);
            this.Controls.Add(this.btnGuardarCarton);
            this.Controls.Add(this.btnCargarCarton);
            this.Controls.Add(this.btnCrearTabla);
            this.Controls.Add(this.btnMenu);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pictureBox6);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormJuegoRed";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lotería Multijugador";
            this.Load += new System.EventHandler(this.FormJuegoRed_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picCartaActual)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void btnCrearTabla_Click(object sender, EventArgs e)
        {
            var form = new FormDisenarCarta();
            form.ShowDialog(this);
        }

        private void txtChatInput_KeyDown(object sender, KeyEventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnPausar_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnMasRapido_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnMasLento_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnGuardarCarton_Click(object sender, EventArgs e)
        {
            string nombre = _nombreLocal + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string safe = string.Concat(nombre.Split(Path.GetInvalidFileNameChars()));
            string ruta = Path.Combine(_carpetaGuardados, safe + ".json");
            _cartones[0].GuardarJson(ruta);
            MessageBox.Show($"Cartón guardado: {safe}", "Guardado");
        }

        private void btnGane_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnEnviarChat_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnCargarCarton_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.InitialDirectory = Path.GetFullPath(_carpetaGuardados);
                dlg.Filter = "JSON|*.json";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    var gestorTemp = new GestorJuego(_modos[0], _dobles);
                    var carton = Carton.CargarJson(dlg.FileName, gestorTemp.Mazo);
                    if (carton != null) { _cartones[0] = carton; DibujarCarton(); }
                    else MessageBox.Show("No se pudo cargar el cartón.", "Error");
                }
            }
        }

        private void btnSiguienteCarta_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnCambiarModo_Click(object sender, EventArgs e)
        {
            _timerGriton?.Stop();
            _pausado = true;
            if (_esHost) btnPausar.Text = "▶ Reanudar";

            var form = new FormCambiarModo(_modos, _dobles);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _modos = form.ModosSeleccionados;
                _dobles = form.Dobles;
                var dm = new DatosModo { Modos = _modos, Dobles = _dobles };
                if (_esHost) { _servidor.BroadcastModo(dm); AplicarCambioModo(dm, _nombreLocal); }
                else { _cliente.EnviarCambioModo(_modos, _dobles); AplicarCambioModo(dm, _nombreLocal); }
            }
        }

        private System.Windows.Forms.PictureBox picCartaActual;
        private System.Windows.Forms.Label lblCartaActual;
        private System.Windows.Forms.FlowLayoutPanel flpHistorial;
        private System.Windows.Forms.Panel pnlCarton;
        private System.Windows.Forms.Label lblJugador;
        private System.Windows.Forms.Label lblModo;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.Label lblCartasRestantes;
        private System.Windows.Forms.Label lblVelocidad;
        private System.Windows.Forms.Button btnSiguienteCarta;
        private System.Windows.Forms.Button btnPausar;
        private System.Windows.Forms.Button btnMasRapido;
        private System.Windows.Forms.Button btnMasLento;
        private System.Windows.Forms.Button btnGane;
        private System.Windows.Forms.Button btnCambiarModo;
        private System.Windows.Forms.Button btnGuardarCarton;
        private System.Windows.Forms.Button btnCargarCarton;
        private System.Windows.Forms.Button btnCrearTabla;
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.ListBox lstJugadores;
        private System.Windows.Forms.ListBox lstChat;
        private System.Windows.Forms.TextBox txtChatInput;
        private System.Windows.Forms.Button btnEnviarChat;
        private System.Windows.Forms.Label lblHistorial;
        private System.Windows.Forms.Label lblJugadoresLbl;
        private System.Windows.Forms.Label lblChatLbl;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.PictureBox pictureBox6;
    }
}