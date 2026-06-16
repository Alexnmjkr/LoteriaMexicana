using System;

namespace LoteriaMexicana
{
    partial class FormJuego
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlCartones;
        private System.Windows.Forms.PictureBox picCartaActual;
        private System.Windows.Forms.Label lblCartaActual;
        private System.Windows.Forms.Button btnSiguienteCarta;
        private System.Windows.Forms.Button btnGane;
        private System.Windows.Forms.Button btnPausar;
        private System.Windows.Forms.Button btnMasRapido;
        private System.Windows.Forms.Button btnMasLento;
        private System.Windows.Forms.Button btnGuardarCarton;
        private System.Windows.Forms.Button btnCargarCarton;
        private System.Windows.Forms.Button btnReiniciar;
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.Label lblCartasRestantes;
        private System.Windows.Forms.Label lblModo;
        private System.Windows.Forms.Label lblDobles;
        private System.Windows.Forms.Label lblFigura;
        private System.Windows.Forms.Label lblInfoBots;
        private System.Windows.Forms.Label lblVelocidad;
        private System.Windows.Forms.Label lblTituloGuardados;
        private System.Windows.Forms.Label lblTituloJugadores;
        private System.Windows.Forms.ListBox lstGuardados;
        private System.Windows.Forms.ListBox lstJugadores;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblCartaActual = new System.Windows.Forms.Label();
            this.btnSiguienteCarta = new System.Windows.Forms.Button();
            this.btnGane = new System.Windows.Forms.Button();
            this.btnMasRapido = new System.Windows.Forms.Button();
            this.btnMasLento = new System.Windows.Forms.Button();
            this.btnGuardarCarton = new System.Windows.Forms.Button();
            this.btnCargarCarton = new System.Windows.Forms.Button();
            this.btnReiniciar = new System.Windows.Forms.Button();
            this.btnMenu = new System.Windows.Forms.Button();
            this.lblCartasRestantes = new System.Windows.Forms.Label();
            this.lblModo = new System.Windows.Forms.Label();
            this.lblDobles = new System.Windows.Forms.Label();
            this.lblFigura = new System.Windows.Forms.Label();
            this.lblInfoBots = new System.Windows.Forms.Label();
            this.lblVelocidad = new System.Windows.Forms.Label();
            this.lblTituloGuardados = new System.Windows.Forms.Label();
            this.lblTituloJugadores = new System.Windows.Forms.Label();
            this.lstGuardados = new System.Windows.Forms.ListBox();
            this.lstJugadores = new System.Windows.Forms.ListBox();
            this.pnlCartones = new System.Windows.Forms.Panel();
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblJugador = new System.Windows.Forms.Label();
            this.flpHistorial = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPersonalizarTablabtnPersonalizarTabla = new System.Windows.Forms.Button();
            this.btnPersonalizarTabla = new System.Windows.Forms.Button();
            this.btnPausar = new System.Windows.Forms.Button();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.picCartaActual = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCartaActual)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCartaActual
            // 
            this.lblCartaActual.BackColor = System.Drawing.Color.Brown;
            this.lblCartaActual.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCartaActual.ForeColor = System.Drawing.Color.Black;
            this.lblCartaActual.Location = new System.Drawing.Point(33, 303);
            this.lblCartaActual.Name = "lblCartaActual";
            this.lblCartaActual.Size = new System.Drawing.Size(136, 26);
            this.lblCartaActual.TabIndex = 2;
            this.lblCartaActual.Text = "Presiona \"Iniciar\"";
            this.lblCartaActual.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCartaActual.Click += new System.EventHandler(this.lblCartaActual_Click);
            // 
            // btnSiguienteCarta
            // 
            this.btnSiguienteCarta.BackColor = System.Drawing.Color.Tan;
            this.btnSiguienteCarta.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnSiguienteCarta.FlatAppearance.BorderSize = 0;
            this.btnSiguienteCarta.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnSiguienteCarta.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnSiguienteCarta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSiguienteCarta.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSiguienteCarta.ForeColor = System.Drawing.Color.Maroon;
            this.btnSiguienteCarta.Location = new System.Drawing.Point(43, 397);
            this.btnSiguienteCarta.Name = "btnSiguienteCarta";
            this.btnSiguienteCarta.Size = new System.Drawing.Size(115, 22);
            this.btnSiguienteCarta.TabIndex = 3;
            this.btnSiguienteCarta.Text = "Siguiente Carta";
            this.btnSiguienteCarta.UseVisualStyleBackColor = false;
            this.btnSiguienteCarta.Click += new System.EventHandler(this.btnSiguienteCarta_Click);
            // 
            // btnGane
            // 
            this.btnGane.BackColor = System.Drawing.Color.Goldenrod;
            this.btnGane.FlatAppearance.BorderColor = System.Drawing.Color.Peru;
            this.btnGane.FlatAppearance.BorderSize = 5;
            this.btnGane.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGane.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGane.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnGane.Location = new System.Drawing.Point(1163, 346);
            this.btnGane.Name = "btnGane";
            this.btnGane.Size = new System.Drawing.Size(122, 48);
            this.btnGane.TabIndex = 4;
            this.btnGane.Text = "BUENAS!!";
            this.btnGane.UseVisualStyleBackColor = false;
            this.btnGane.Click += new System.EventHandler(this.btnGane_Click);
            // 
            // btnMasRapido
            // 
            this.btnMasRapido.Location = new System.Drawing.Point(20, 521);
            this.btnMasRapido.Name = "btnMasRapido";
            this.btnMasRapido.Size = new System.Drawing.Size(75, 23);
            this.btnMasRapido.TabIndex = 7;
            this.btnMasRapido.Text = "Mas Rapido";
            this.btnMasRapido.Click += new System.EventHandler(this.btnMasRapido_Click);
            // 
            // btnMasLento
            // 
            this.btnMasLento.Location = new System.Drawing.Point(106, 522);
            this.btnMasLento.Name = "btnMasLento";
            this.btnMasLento.Size = new System.Drawing.Size(75, 23);
            this.btnMasLento.TabIndex = 8;
            this.btnMasLento.Text = "Mas Lento";
            this.btnMasLento.Click += new System.EventHandler(this.btnMasLento_Click);
            // 
            // btnGuardarCarton
            // 
            this.btnGuardarCarton.BackColor = System.Drawing.Color.Tan;
            this.btnGuardarCarton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardarCarton.Location = new System.Drawing.Point(1226, 400);
            this.btnGuardarCarton.Name = "btnGuardarCarton";
            this.btnGuardarCarton.Size = new System.Drawing.Size(80, 62);
            this.btnGuardarCarton.TabIndex = 20;
            this.btnGuardarCarton.Text = "Guardar Tabla";
            this.btnGuardarCarton.UseVisualStyleBackColor = false;
            this.btnGuardarCarton.Click += new System.EventHandler(this.btnGuardarCarton_Click);
            // 
            // btnCargarCarton
            // 
            this.btnCargarCarton.BackColor = System.Drawing.Color.Tan;
            this.btnCargarCarton.Font = new System.Drawing.Font("Segoe UI", 10.25F, System.Drawing.FontStyle.Bold);
            this.btnCargarCarton.Location = new System.Drawing.Point(1140, 467);
            this.btnCargarCarton.Name = "btnCargarCarton";
            this.btnCargarCarton.Size = new System.Drawing.Size(80, 60);
            this.btnCargarCarton.TabIndex = 19;
            this.btnCargarCarton.Text = "Cargar Carton";
            this.btnCargarCarton.UseVisualStyleBackColor = false;
            this.btnCargarCarton.Click += new System.EventHandler(this.btnCargarCarton_Click);
            // 
            // btnReiniciar
            // 
            this.btnReiniciar.BackColor = System.Drawing.Color.Tan;
            this.btnReiniciar.Font = new System.Drawing.Font("Segoe UI", 10.25F, System.Drawing.FontStyle.Bold);
            this.btnReiniciar.Location = new System.Drawing.Point(1226, 467);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.Size = new System.Drawing.Size(80, 60);
            this.btnReiniciar.TabIndex = 21;
            this.btnReiniciar.Text = "Reiniciar";
            this.btnReiniciar.UseVisualStyleBackColor = false;
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);
            // 
            // btnMenu
            // 
            this.btnMenu.FlatAppearance.BorderColor = System.Drawing.Color.SaddleBrown;
            this.btnMenu.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SaddleBrown;
            this.btnMenu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(49)))), ((int)(((byte)(30)))));
            this.btnMenu.Font = new System.Drawing.Font("Segoe UI", 10.25F, System.Drawing.FontStyle.Bold);
            this.btnMenu.ForeColor = System.Drawing.Color.Black;
            this.btnMenu.Location = new System.Drawing.Point(1140, 401);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(80, 60);
            this.btnMenu.TabIndex = 22;
            this.btnMenu.Text = "Ir a Menú";
            this.btnMenu.UseVisualStyleBackColor = false;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // lblCartasRestantes
            // 
            this.lblCartasRestantes.AutoSize = true;
            this.lblCartasRestantes.BackColor = System.Drawing.Color.DimGray;
            this.lblCartasRestantes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCartasRestantes.Location = new System.Drawing.Point(825, 3);
            this.lblCartasRestantes.Name = "lblCartasRestantes";
            this.lblCartasRestantes.Size = new System.Drawing.Size(108, 15);
            this.lblCartasRestantes.TabIndex = 10;
            this.lblCartasRestantes.Text = "Cartas restantes: 54";
            // 
            // lblModo
            // 
            this.lblModo.AutoSize = true;
            this.lblModo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(49)))), ((int)(((byte)(30)))));
            this.lblModo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblModo.ForeColor = System.Drawing.Color.White;
            this.lblModo.Location = new System.Drawing.Point(510, 18);
            this.lblModo.Name = "lblModo";
            this.lblModo.Size = new System.Drawing.Size(63, 20);
            this.lblModo.TabIndex = 11;
            this.lblModo.Text = "Modo: ";
            // 
            // lblDobles
            // 
            this.lblDobles.AutoSize = true;
            this.lblDobles.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblDobles.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblDobles.Location = new System.Drawing.Point(1320, 522);
            this.lblDobles.Name = "lblDobles";
            this.lblDobles.Size = new System.Drawing.Size(0, 13);
            this.lblDobles.TabIndex = 13;
            // 
            // lblFigura
            // 
            this.lblFigura.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(49)))), ((int)(((byte)(30)))));
            this.lblFigura.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFigura.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblFigura.Location = new System.Drawing.Point(854, 18);
            this.lblFigura.Name = "lblFigura";
            this.lblFigura.Size = new System.Drawing.Size(173, 20);
            this.lblFigura.TabIndex = 9;
            // 
            // lblInfoBots
            // 
            this.lblInfoBots.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(27)))), ((int)(((byte)(17)))));
            this.lblInfoBots.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.lblInfoBots.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblInfoBots.ForeColor = System.Drawing.Color.Tan;
            this.lblInfoBots.Location = new System.Drawing.Point(1138, 193);
            this.lblInfoBots.Name = "lblInfoBots";
            this.lblInfoBots.Size = new System.Drawing.Size(163, 60);
            this.lblInfoBots.TabIndex = 16;
            // 
            // lblVelocidad
            // 
            this.lblVelocidad.AutoSize = true;
            this.lblVelocidad.BackColor = System.Drawing.Color.Tan;
            this.lblVelocidad.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblVelocidad.Location = new System.Drawing.Point(61, 498);
            this.lblVelocidad.Name = "lblVelocidad";
            this.lblVelocidad.Size = new System.Drawing.Size(83, 13);
            this.lblVelocidad.TabIndex = 6;
            this.lblVelocidad.Text = "Velocidad: 3.0s";
            // 
            // lblTituloGuardados
            // 
            this.lblTituloGuardados.AutoSize = true;
            this.lblTituloGuardados.BackColor = System.Drawing.Color.White;
            this.lblTituloGuardados.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTituloGuardados.Location = new System.Drawing.Point(1143, 107);
            this.lblTituloGuardados.Name = "lblTituloGuardados";
            this.lblTituloGuardados.Size = new System.Drawing.Size(148, 19);
            this.lblTituloGuardados.TabIndex = 17;
            this.lblTituloGuardados.Text = "Cartones guardados:";
            // 
            // lblTituloJugadores
            // 
            this.lblTituloJugadores.AutoSize = true;
            this.lblTituloJugadores.BackColor = System.Drawing.Color.White;
            this.lblTituloJugadores.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloJugadores.ForeColor = System.Drawing.Color.Blue;
            this.lblTituloJugadores.Location = new System.Drawing.Point(1143, 21);
            this.lblTituloJugadores.Name = "lblTituloJugadores";
            this.lblTituloJugadores.Size = new System.Drawing.Size(145, 17);
            this.lblTituloJugadores.TabIndex = 14;
            this.lblTituloJugadores.Text = "👥 Jugadores en sala:";
            // 
            // lstGuardados
            // 
            this.lstGuardados.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(27)))), ((int)(((byte)(17)))));
            this.lstGuardados.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstGuardados.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lstGuardados.ForeColor = System.Drawing.Color.Tan;
            this.lstGuardados.Location = new System.Drawing.Point(1138, 131);
            this.lstGuardados.Name = "lstGuardados";
            this.lstGuardados.Size = new System.Drawing.Size(161, 52);
            this.lstGuardados.TabIndex = 18;
            // 
            // lstJugadores
            // 
            this.lstJugadores.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(27)))), ((int)(((byte)(17)))));
            this.lstJugadores.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstJugadores.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lstJugadores.ForeColor = System.Drawing.Color.Tan;
            this.lstJugadores.Location = new System.Drawing.Point(1138, 44);
            this.lstJugadores.Name = "lstJugadores";
            this.lstJugadores.Size = new System.Drawing.Size(160, 52);
            this.lstJugadores.TabIndex = 15;
            // 
            // pnlCartones
            // 
            this.pnlCartones.AutoScroll = true;
            this.pnlCartones.BackColor = System.Drawing.Color.Peru;
            this.pnlCartones.BackgroundImage = global::LoteriaMexicana.Properties.Resources.fondojuego;
            this.pnlCartones.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCartones.Location = new System.Drawing.Point(250, 41);
            this.pnlCartones.Name = "pnlCartones";
            this.pnlCartones.Size = new System.Drawing.Size(786, 416);
            this.pnlCartones.TabIndex = 0;
            // 
            // lblEstado
            // 
            this.lblEstado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(49)))), ((int)(((byte)(30)))));
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblEstado.ForeColor = System.Drawing.Color.DimGray;
            this.lblEstado.Location = new System.Drawing.Point(731, 18);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(126, 20);
            this.lblEstado.TabIndex = 23;
            // 
            // lblJugador
            // 
            this.lblJugador.AutoSize = true;
            this.lblJugador.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(49)))), ((int)(((byte)(30)))));
            this.lblJugador.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblJugador.ForeColor = System.Drawing.Color.White;
            this.lblJugador.Location = new System.Drawing.Point(251, 18);
            this.lblJugador.Name = "lblJugador";
            this.lblJugador.Size = new System.Drawing.Size(84, 20);
            this.lblJugador.TabIndex = 12;
            this.lblJugador.Text = "Jugador: ";
            // 
            // flpHistorial
            // 
            this.flpHistorial.BackColor = System.Drawing.Color.SaddleBrown;
            this.flpHistorial.Location = new System.Drawing.Point(16, 434);
            this.flpHistorial.Name = "flpHistorial";
            this.flpHistorial.Size = new System.Drawing.Size(173, 46);
            this.flpHistorial.TabIndex = 0;
            this.flpHistorial.Paint += new System.Windows.Forms.PaintEventHandler(this.flowLayoutPanel1_Paint);
            // 
            // btnPersonalizarTablabtnPersonalizarTabla
            // 
            this.btnPersonalizarTablabtnPersonalizarTabla.Location = new System.Drawing.Point(0, 0);
            this.btnPersonalizarTablabtnPersonalizarTabla.Name = "btnPersonalizarTablabtnPersonalizarTabla";
            this.btnPersonalizarTablabtnPersonalizarTabla.Size = new System.Drawing.Size(75, 23);
            this.btnPersonalizarTablabtnPersonalizarTabla.TabIndex = 0;
            // 
            // btnPersonalizarTabla
            // 
            this.btnPersonalizarTabla.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.btnPersonalizarTabla.FlatAppearance.BorderSize = 0;
            this.btnPersonalizarTabla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPersonalizarTabla.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnPersonalizarTabla.ForeColor = System.Drawing.Color.White;
            this.btnPersonalizarTabla.Location = new System.Drawing.Point(1158, 278);
            this.btnPersonalizarTabla.Name = "btnPersonalizarTabla";
            this.btnPersonalizarTabla.Size = new System.Drawing.Size(122, 30);
            this.btnPersonalizarTabla.TabIndex = 30;
            this.btnPersonalizarTabla.Text = "Personalizar Tabla";
            this.btnPersonalizarTabla.UseVisualStyleBackColor = false;
            this.btnPersonalizarTabla.Click += new System.EventHandler(this.btnPersonalizarTabla_Click);
            // 
            // btnPausar
            // 
            this.btnPausar.BackColor = System.Drawing.Color.Sienna;
            this.btnPausar.BackgroundImage = global::LoteriaMexicana.Properties.Resources.fondojuego;
            this.btnPausar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ScrollBar;
            this.btnPausar.FlatAppearance.BorderSize = 2;
            this.btnPausar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnPausar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPausar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPausar.Location = new System.Drawing.Point(40, 348);
            this.btnPausar.Name = "btnPausar";
            this.btnPausar.Size = new System.Drawing.Size(122, 31);
            this.btnPausar.TabIndex = 5;
            this.btnPausar.Text = "Pausar";
            this.btnPausar.UseVisualStyleBackColor = false;
            this.btnPausar.Click += new System.EventHandler(this.btnPausar_Click);
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackColor = System.Drawing.Color.SaddleBrown;
            this.pictureBox4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox4.Image = global::LoteriaMexicana.Properties.Resources.FondoTablas;
            this.pictureBox4.Location = new System.Drawing.Point(1125, 326);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(195, 224);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 27;
            this.pictureBox4.TabStop = false;
            // 
            // picCartaActual
            // 
            this.picCartaActual.BackColor = System.Drawing.Color.Transparent;
            this.picCartaActual.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCartaActual.Image = global::LoteriaMexicana.Properties.Resources.FondoTablas;
            this.picCartaActual.Location = new System.Drawing.Point(14, 31);
            this.picCartaActual.Name = "picCartaActual";
            this.picCartaActual.Size = new System.Drawing.Size(175, 255);
            this.picCartaActual.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picCartaActual.TabIndex = 1;
            this.picCartaActual.TabStop = false;
            this.picCartaActual.Click += new System.EventHandler(this.picCartaActual_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Tan;
            this.pictureBox1.Image = global::LoteriaMexicana.Properties.Resources.Fondo_Tabla;
            this.pictureBox1.Location = new System.Drawing.Point(8, 18);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(189, 549);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 24;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Tan;
            this.pictureBox2.Image = global::LoteriaMexicana.Properties.Resources.Fondo_Tabla;
            this.pictureBox2.Location = new System.Drawing.Point(1109, 12);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(223, 555);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 25;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = global::LoteriaMexicana.Properties.Resources.madera;
            this.pictureBox5.Location = new System.Drawing.Point(-1, 0);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(1343, 585);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox5.TabIndex = 28;
            this.pictureBox5.TabStop = false;
            // 
            // FormJuego
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Tan;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1340, 584);
            this.Controls.Add(this.btnPersonalizarTabla);
            this.Controls.Add(this.btnPausar);
            this.Controls.Add(this.btnReiniciar);
            this.Controls.Add(this.btnCargarCarton);
            this.Controls.Add(this.btnGuardarCarton);
            this.Controls.Add(this.btnMenu);
            this.Controls.Add(this.btnGane);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.flpHistorial);
            this.Controls.Add(this.lblFigura);
            this.Controls.Add(this.lblModo);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.lblJugador);
            this.Controls.Add(this.pnlCartones);
            this.Controls.Add(this.picCartaActual);
            this.Controls.Add(this.lblCartaActual);
            this.Controls.Add(this.btnSiguienteCarta);
            this.Controls.Add(this.lblVelocidad);
            this.Controls.Add(this.btnMasRapido);
            this.Controls.Add(this.btnMasLento);
            this.Controls.Add(this.lblCartasRestantes);
            this.Controls.Add(this.lblDobles);
            this.Controls.Add(this.lblTituloJugadores);
            this.Controls.Add(this.lstJugadores);
            this.Controls.Add(this.lblInfoBots);
            this.Controls.Add(this.lblTituloGuardados);
            this.Controls.Add(this.lstGuardados);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox5);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormJuego";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lotería Mexicana";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormJuego_FormClosed);
            this.Load += new System.EventHandler(this.FormJuego_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCartaActual)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void EstiloBtn(System.Windows.Forms.Button b, string txt,
            int x, int y, int w, int h, System.Drawing.Color col)
        {
            b.Text = txt;
            b.Location = new System.Drawing.Point(x, y);
            b.Size = new System.Drawing.Size(w, h);
            b.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            b.BackColor = col;
            b.ForeColor = System.Drawing.Color.White;
            b.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
        }

        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lblJugador;
        private System.Windows.Forms.FlowLayoutPanel flpHistorial;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.Button btnPersonalizarTablabtnPersonalizarTabla;
        private System.Windows.Forms.Button btnPersonalizarTabla;
    }
}