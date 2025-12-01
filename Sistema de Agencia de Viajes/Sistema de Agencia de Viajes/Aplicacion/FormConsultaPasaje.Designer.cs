namespace Sistema_de_Agencia_de_Viajes.Aplicacion
{
    partial class FormConsultaPasaje
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tb_idPasaje = new System.Windows.Forms.TextBox();
            this.l_idPasaje = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tb_EstadoPasaje = new System.Windows.Forms.TextBox();
            this.tb_PrecioUnitario = new System.Windows.Forms.TextBox();
            this.tb_idCliente = new System.Windows.Forms.TextBox();
            this.tb_idEjecutivo = new System.Windows.Forms.TextBox();
            this.l_PrecioUnitario = new System.Windows.Forms.Label();
            this.l_estadoPasaje = new System.Windows.Forms.Label();
            this.l_idCliente = new System.Windows.Forms.Label();
            this.l_idEjecutivo = new System.Windows.Forms.Label();
            this.b_Consultar = new System.Windows.Forms.Button();
            this.b_Restablecer = new System.Windows.Forms.Button();
            this.b_Cerrar = new System.Windows.Forms.Button();
            this.l_ZonaMensajes = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.groupBox1.Controls.Add(this.tb_idPasaje);
            this.groupBox1.Controls.Add(this.l_idPasaje);
            this.groupBox1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.Blue;
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(525, 126);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "[ CONSULTA DE PASAJE ]";
            // 
            // tb_idPasaje
            // 
            this.tb_idPasaje.Location = new System.Drawing.Point(246, 47);
            this.tb_idPasaje.Name = "tb_idPasaje";
            this.tb_idPasaje.Size = new System.Drawing.Size(164, 30);
            this.tb_idPasaje.TabIndex = 5;
            this.tb_idPasaje.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.tb_idPasaje.TextChanged += new System.EventHandler(this.Condiciones);
            // 
            // l_idPasaje
            // 
            this.l_idPasaje.AutoSize = true;
            this.l_idPasaje.ForeColor = System.Drawing.Color.Black;
            this.l_idPasaje.Location = new System.Drawing.Point(25, 47);
            this.l_idPasaje.Name = "l_idPasaje";
            this.l_idPasaje.Size = new System.Drawing.Size(90, 23);
            this.l_idPasaje.TabIndex = 3;
            this.l_idPasaje.Text = "idPasaje";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.groupBox2.Controls.Add(this.tb_EstadoPasaje);
            this.groupBox2.Controls.Add(this.tb_PrecioUnitario);
            this.groupBox2.Controls.Add(this.tb_idCliente);
            this.groupBox2.Controls.Add(this.tb_idEjecutivo);
            this.groupBox2.Controls.Add(this.l_PrecioUnitario);
            this.groupBox2.Controls.Add(this.l_estadoPasaje);
            this.groupBox2.Controls.Add(this.l_idCliente);
            this.groupBox2.Controls.Add(this.l_idEjecutivo);
            this.groupBox2.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.Red;
            this.groupBox2.Location = new System.Drawing.Point(12, 144);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(525, 235);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "[ DATOS DEL PASAJE ]";
            // 
            // tb_EstadoPasaje
            // 
            this.tb_EstadoPasaje.Location = new System.Drawing.Point(246, 95);
            this.tb_EstadoPasaje.Name = "tb_EstadoPasaje";
            this.tb_EstadoPasaje.Size = new System.Drawing.Size(164, 30);
            this.tb_EstadoPasaje.TabIndex = 10;
            this.tb_EstadoPasaje.TextChanged += new System.EventHandler(this.Condiciones);
            // 
            // tb_PrecioUnitario
            // 
            this.tb_PrecioUnitario.Location = new System.Drawing.Point(246, 46);
            this.tb_PrecioUnitario.Name = "tb_PrecioUnitario";
            this.tb_PrecioUnitario.Size = new System.Drawing.Size(164, 30);
            this.tb_PrecioUnitario.TabIndex = 9;
            this.tb_PrecioUnitario.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.tb_PrecioUnitario.TextChanged += new System.EventHandler(this.Condiciones);
            // 
            // tb_idCliente
            // 
            this.tb_idCliente.Location = new System.Drawing.Point(246, 138);
            this.tb_idCliente.Name = "tb_idCliente";
            this.tb_idCliente.Size = new System.Drawing.Size(164, 30);
            this.tb_idCliente.TabIndex = 7;
            this.tb_idCliente.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.tb_idCliente.TextChanged += new System.EventHandler(this.Condiciones);
            // 
            // tb_idEjecutivo
            // 
            this.tb_idEjecutivo.Location = new System.Drawing.Point(246, 174);
            this.tb_idEjecutivo.Name = "tb_idEjecutivo";
            this.tb_idEjecutivo.Size = new System.Drawing.Size(164, 30);
            this.tb_idEjecutivo.TabIndex = 6;
            this.tb_idEjecutivo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.tb_idEjecutivo.TextChanged += new System.EventHandler(this.Condiciones);
            // 
            // l_PrecioUnitario
            // 
            this.l_PrecioUnitario.AutoSize = true;
            this.l_PrecioUnitario.ForeColor = System.Drawing.Color.Black;
            this.l_PrecioUnitario.Location = new System.Drawing.Point(25, 46);
            this.l_PrecioUnitario.Name = "l_PrecioUnitario";
            this.l_PrecioUnitario.Size = new System.Drawing.Size(146, 23);
            this.l_PrecioUnitario.TabIndex = 4;
            this.l_PrecioUnitario.Text = "PrecioUnitario";
            // 
            // l_estadoPasaje
            // 
            this.l_estadoPasaje.AutoSize = true;
            this.l_estadoPasaje.ForeColor = System.Drawing.Color.Black;
            this.l_estadoPasaje.Location = new System.Drawing.Point(25, 95);
            this.l_estadoPasaje.Name = "l_estadoPasaje";
            this.l_estadoPasaje.Size = new System.Drawing.Size(75, 23);
            this.l_estadoPasaje.TabIndex = 3;
            this.l_estadoPasaje.Text = "Estado";
            // 
            // l_idCliente
            // 
            this.l_idCliente.AutoSize = true;
            this.l_idCliente.ForeColor = System.Drawing.Color.Black;
            this.l_idCliente.Location = new System.Drawing.Point(25, 138);
            this.l_idCliente.Name = "l_idCliente";
            this.l_idCliente.Size = new System.Drawing.Size(95, 23);
            this.l_idCliente.TabIndex = 2;
            this.l_idCliente.Text = "idCliente";
            // 
            // l_idEjecutivo
            // 
            this.l_idEjecutivo.AutoSize = true;
            this.l_idEjecutivo.ForeColor = System.Drawing.Color.Black;
            this.l_idEjecutivo.Location = new System.Drawing.Point(25, 174);
            this.l_idEjecutivo.Name = "l_idEjecutivo";
            this.l_idEjecutivo.Size = new System.Drawing.Size(117, 23);
            this.l_idEjecutivo.TabIndex = 1;
            this.l_idEjecutivo.Text = "idEjecutivo";
            // 
            // b_Consultar
            // 
            this.b_Consultar.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b_Consultar.Location = new System.Drawing.Point(12, 395);
            this.b_Consultar.Name = "b_Consultar";
            this.b_Consultar.Size = new System.Drawing.Size(136, 42);
            this.b_Consultar.TabIndex = 3;
            this.b_Consultar.Text = "Consultar";
            this.b_Consultar.UseVisualStyleBackColor = true;
            this.b_Consultar.Click += new System.EventHandler(this.b_Consultar_Click);
            // 
            // b_Restablecer
            // 
            this.b_Restablecer.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b_Restablecer.Location = new System.Drawing.Point(199, 395);
            this.b_Restablecer.Name = "b_Restablecer";
            this.b_Restablecer.Size = new System.Drawing.Size(136, 42);
            this.b_Restablecer.TabIndex = 4;
            this.b_Restablecer.Text = "Restablecer";
            this.b_Restablecer.UseVisualStyleBackColor = true;
            this.b_Restablecer.Click += new System.EventHandler(this.b_Restablecer_Click);
            // 
            // b_Cerrar
            // 
            this.b_Cerrar.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b_Cerrar.Location = new System.Drawing.Point(401, 395);
            this.b_Cerrar.Name = "b_Cerrar";
            this.b_Cerrar.Size = new System.Drawing.Size(136, 42);
            this.b_Cerrar.TabIndex = 5;
            this.b_Cerrar.Text = "Cerrar";
            this.b_Cerrar.UseVisualStyleBackColor = true;
            this.b_Cerrar.Click += new System.EventHandler(this.b_Cerrar_Click);
            // 
            // l_ZonaMensajes
            // 
            this.l_ZonaMensajes.AutoSize = true;
            this.l_ZonaMensajes.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l_ZonaMensajes.ForeColor = System.Drawing.Color.Red;
            this.l_ZonaMensajes.Location = new System.Drawing.Point(8, 455);
            this.l_ZonaMensajes.Name = "l_ZonaMensajes";
            this.l_ZonaMensajes.Size = new System.Drawing.Size(155, 19);
            this.l_ZonaMensajes.TabIndex = 6;
            this.l_ZonaMensajes.Text = "Zona de Mensajes";
            // 
            // FormConsultaPasaje
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(554, 509);
            this.Controls.Add(this.l_ZonaMensajes);
            this.Controls.Add(this.b_Cerrar);
            this.Controls.Add(this.b_Restablecer);
            this.Controls.Add(this.b_Consultar);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.MaximizeBox = false;
            this.Name = "FormConsultaPasaje";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema Agencia de Viajes - Consultar Pasaje";
            this.Load += new System.EventHandler(this.FormConsultaPasaje_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox tb_idPasaje;
        private System.Windows.Forms.Label l_idPasaje;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox tb_PrecioUnitario;
        private System.Windows.Forms.TextBox tb_idCliente;
        private System.Windows.Forms.TextBox tb_idEjecutivo;
        private System.Windows.Forms.Label l_PrecioUnitario;
        private System.Windows.Forms.Label l_estadoPasaje;
        private System.Windows.Forms.Label l_idCliente;
        private System.Windows.Forms.Label l_idEjecutivo;
        private System.Windows.Forms.TextBox tb_EstadoPasaje;
        private System.Windows.Forms.Button b_Consultar;
        private System.Windows.Forms.Button b_Restablecer;
        private System.Windows.Forms.Button b_Cerrar;
        private System.Windows.Forms.Label l_ZonaMensajes;
    }
}