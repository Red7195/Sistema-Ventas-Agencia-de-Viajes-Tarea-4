namespace Sistema_de_Agencia_de_Viajes.Aplicacion
{
    partial class FormAgregarPasaje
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
            this.cb_EstadoPasaje = new System.Windows.Forms.ComboBox();
            this.tb_PrecioUnitario = new System.Windows.Forms.TextBox();
            this.tb_idCliente = new System.Windows.Forms.TextBox();
            this.tb_idEjecutivo = new System.Windows.Forms.TextBox();
            this.tb_idPasaje = new System.Windows.Forms.TextBox();
            this.l_PrecioUnitario = new System.Windows.Forms.Label();
            this.l_EstadoPasaje = new System.Windows.Forms.Label();
            this.l_idCliente = new System.Windows.Forms.Label();
            this.l_idEjecutivo = new System.Windows.Forms.Label();
            this.l_idPasaje = new System.Windows.Forms.Label();
            this.b_Agregar = new System.Windows.Forms.Button();
            this.b_Restablecer = new System.Windows.Forms.Button();
            this.b_Cerrar = new System.Windows.Forms.Button();
            this.l_ZonaMensajes = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.Controls.Add(this.cb_EstadoPasaje);
            this.groupBox1.Controls.Add(this.tb_PrecioUnitario);
            this.groupBox1.Controls.Add(this.tb_idCliente);
            this.groupBox1.Controls.Add(this.tb_idEjecutivo);
            this.groupBox1.Controls.Add(this.tb_idPasaje);
            this.groupBox1.Controls.Add(this.l_PrecioUnitario);
            this.groupBox1.Controls.Add(this.l_EstadoPasaje);
            this.groupBox1.Controls.Add(this.l_idCliente);
            this.groupBox1.Controls.Add(this.l_idEjecutivo);
            this.groupBox1.Controls.Add(this.l_idPasaje);
            this.groupBox1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.Blue;
            this.groupBox1.Location = new System.Drawing.Point(31, 13);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(525, 272);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "[ INGRESE DATOS DEL PASAJE ]";
            // 
            // cb_EstadoPasaje
            // 
            this.cb_EstadoPasaje.BackColor = System.Drawing.SystemColors.Window;
            this.cb_EstadoPasaje.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_EstadoPasaje.FormattingEnabled = true;
            this.cb_EstadoPasaje.Location = new System.Drawing.Point(246, 132);
            this.cb_EstadoPasaje.Name = "cb_EstadoPasaje";
            this.cb_EstadoPasaje.Size = new System.Drawing.Size(164, 31);
            this.cb_EstadoPasaje.TabIndex = 10;
            this.cb_EstadoPasaje.SelectedIndexChanged += new System.EventHandler(this.Condiciones);
            // 
            // tb_PrecioUnitario
            // 
            this.tb_PrecioUnitario.Location = new System.Drawing.Point(246, 95);
            this.tb_PrecioUnitario.Name = "tb_PrecioUnitario";
            this.tb_PrecioUnitario.Size = new System.Drawing.Size(164, 30);
            this.tb_PrecioUnitario.TabIndex = 9;
            this.tb_PrecioUnitario.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.tb_PrecioUnitario.TextChanged += new System.EventHandler(this.Condiciones);
            // 
            // tb_idCliente
            // 
            this.tb_idCliente.Location = new System.Drawing.Point(246, 167);
            this.tb_idCliente.Name = "tb_idCliente";
            this.tb_idCliente.Size = new System.Drawing.Size(164, 30);
            this.tb_idCliente.TabIndex = 7;
            this.tb_idCliente.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.tb_idCliente.TextChanged += new System.EventHandler(this.Condiciones);
            // 
            // tb_idEjecutivo
            // 
            this.tb_idEjecutivo.Location = new System.Drawing.Point(246, 206);
            this.tb_idEjecutivo.Name = "tb_idEjecutivo";
            this.tb_idEjecutivo.Size = new System.Drawing.Size(164, 30);
            this.tb_idEjecutivo.TabIndex = 6;
            this.tb_idEjecutivo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.tb_idEjecutivo.TextChanged += new System.EventHandler(this.Condiciones);
            // 
            // tb_idPasaje
            // 
            this.tb_idPasaje.Location = new System.Drawing.Point(246, 57);
            this.tb_idPasaje.Name = "tb_idPasaje";
            this.tb_idPasaje.Size = new System.Drawing.Size(164, 30);
            this.tb_idPasaje.TabIndex = 5;
            this.tb_idPasaje.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.tb_idPasaje.TextChanged += new System.EventHandler(this.Condiciones);
            // 
            // l_PrecioUnitario
            // 
            this.l_PrecioUnitario.AutoSize = true;
            this.l_PrecioUnitario.ForeColor = System.Drawing.Color.Black;
            this.l_PrecioUnitario.Location = new System.Drawing.Point(25, 95);
            this.l_PrecioUnitario.Name = "l_PrecioUnitario";
            this.l_PrecioUnitario.Size = new System.Drawing.Size(146, 23);
            this.l_PrecioUnitario.TabIndex = 4;
            this.l_PrecioUnitario.Text = "PrecioUnitario";
            // 
            // l_EstadoPasaje
            // 
            this.l_EstadoPasaje.AutoSize = true;
            this.l_EstadoPasaje.ForeColor = System.Drawing.Color.Black;
            this.l_EstadoPasaje.Location = new System.Drawing.Point(25, 131);
            this.l_EstadoPasaje.Name = "l_EstadoPasaje";
            this.l_EstadoPasaje.Size = new System.Drawing.Size(75, 23);
            this.l_EstadoPasaje.TabIndex = 3;
            this.l_EstadoPasaje.Text = "Estado";
            // 
            // l_idCliente
            // 
            this.l_idCliente.AutoSize = true;
            this.l_idCliente.ForeColor = System.Drawing.Color.Black;
            this.l_idCliente.Location = new System.Drawing.Point(25, 170);
            this.l_idCliente.Name = "l_idCliente";
            this.l_idCliente.Size = new System.Drawing.Size(95, 23);
            this.l_idCliente.TabIndex = 2;
            this.l_idCliente.Text = "idCliente";
            // 
            // l_idEjecutivo
            // 
            this.l_idEjecutivo.AutoSize = true;
            this.l_idEjecutivo.ForeColor = System.Drawing.Color.Black;
            this.l_idEjecutivo.Location = new System.Drawing.Point(30, 206);
            this.l_idEjecutivo.Name = "l_idEjecutivo";
            this.l_idEjecutivo.Size = new System.Drawing.Size(117, 23);
            this.l_idEjecutivo.TabIndex = 1;
            this.l_idEjecutivo.Text = "idEjecutivo";
            // 
            // l_idPasaje
            // 
            this.l_idPasaje.AutoSize = true;
            this.l_idPasaje.ForeColor = System.Drawing.Color.Black;
            this.l_idPasaje.Location = new System.Drawing.Point(25, 55);
            this.l_idPasaje.Name = "l_idPasaje";
            this.l_idPasaje.Size = new System.Drawing.Size(90, 23);
            this.l_idPasaje.TabIndex = 0;
            this.l_idPasaje.Text = "idPasaje";
            // 
            // b_Agregar
            // 
            this.b_Agregar.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b_Agregar.Location = new System.Drawing.Point(31, 303);
            this.b_Agregar.Name = "b_Agregar";
            this.b_Agregar.Size = new System.Drawing.Size(136, 42);
            this.b_Agregar.TabIndex = 1;
            this.b_Agregar.Text = "Agregar";
            this.b_Agregar.UseVisualStyleBackColor = true;
            this.b_Agregar.Click += new System.EventHandler(this.b_Agregar_Click);
            // 
            // b_Restablecer
            // 
            this.b_Restablecer.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b_Restablecer.Location = new System.Drawing.Point(227, 303);
            this.b_Restablecer.Name = "b_Restablecer";
            this.b_Restablecer.Size = new System.Drawing.Size(136, 42);
            this.b_Restablecer.TabIndex = 2;
            this.b_Restablecer.Text = "Restablecer";
            this.b_Restablecer.UseVisualStyleBackColor = true;
            this.b_Restablecer.Click += new System.EventHandler(this.b_Restablecer_Click);
            // 
            // b_Cerrar
            // 
            this.b_Cerrar.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b_Cerrar.Location = new System.Drawing.Point(436, 303);
            this.b_Cerrar.Name = "b_Cerrar";
            this.b_Cerrar.Size = new System.Drawing.Size(136, 42);
            this.b_Cerrar.TabIndex = 3;
            this.b_Cerrar.Text = "Cerrar";
            this.b_Cerrar.UseVisualStyleBackColor = true;
            this.b_Cerrar.Click += new System.EventHandler(this.b_Cerrar_Click);
            // 
            // l_ZonaMensajes
            // 
            this.l_ZonaMensajes.AutoSize = true;
            this.l_ZonaMensajes.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l_ZonaMensajes.ForeColor = System.Drawing.Color.Red;
            this.l_ZonaMensajes.Location = new System.Drawing.Point(27, 357);
            this.l_ZonaMensajes.Name = "l_ZonaMensajes";
            this.l_ZonaMensajes.Size = new System.Drawing.Size(155, 19);
            this.l_ZonaMensajes.TabIndex = 4;
            this.l_ZonaMensajes.Text = "Zona de Mensajes";
            // 
            // FormAgregarPasaje
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(605, 481);
            this.Controls.Add(this.l_ZonaMensajes);
            this.Controls.Add(this.b_Cerrar);
            this.Controls.Add(this.b_Restablecer);
            this.Controls.Add(this.b_Agregar);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormAgregarPasaje";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema Agencia de Viajes - Agregar";
            this.Load += new System.EventHandler(this.FormAgregarPasaje_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox tb_PrecioUnitario;
        private System.Windows.Forms.TextBox tb_idCliente;
        private System.Windows.Forms.TextBox tb_idEjecutivo;
        private System.Windows.Forms.TextBox tb_idPasaje;
        private System.Windows.Forms.Label l_PrecioUnitario;
        private System.Windows.Forms.Label l_EstadoPasaje;
        private System.Windows.Forms.Label l_idCliente;
        private System.Windows.Forms.Label l_idEjecutivo;
        private System.Windows.Forms.Label l_idPasaje;
        private System.Windows.Forms.Button b_Agregar;
        private System.Windows.Forms.Button b_Restablecer;
        private System.Windows.Forms.Button b_Cerrar;
        private System.Windows.Forms.ComboBox cb_EstadoPasaje;
        private System.Windows.Forms.Label l_ZonaMensajes;
    }
}