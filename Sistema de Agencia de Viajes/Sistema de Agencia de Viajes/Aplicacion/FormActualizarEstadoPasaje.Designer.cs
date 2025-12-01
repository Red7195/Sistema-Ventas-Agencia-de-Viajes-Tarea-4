namespace Sistema_de_Agencia_de_Viajes.Aplicacion
{
    partial class FormActualizarEstadoPasaje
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
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cb_EstadoPasaje = new System.Windows.Forms.ComboBox();
            this.tb_idPasaje = new System.Windows.Forms.TextBox();
            this.l_estadoPasaje = new System.Windows.Forms.Label();
            this.l_idPasaje = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cb_EstadoActual = new System.Windows.Forms.ComboBox();
            this.l_EstadoActual = new System.Windows.Forms.Label();
            this.b_Actualizar = new System.Windows.Forms.Button();
            this.b_Restablecer = new System.Windows.Forms.Button();
            this.b_Cerrar = new System.Windows.Forms.Button();
            this.b_Consultar = new System.Windows.Forms.Button();
            this.l_ZonaMensajes = new System.Windows.Forms.Label();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.White;
            this.groupBox2.Controls.Add(this.cb_EstadoPasaje);
            this.groupBox2.Controls.Add(this.tb_idPasaje);
            this.groupBox2.Controls.Add(this.l_estadoPasaje);
            this.groupBox2.Controls.Add(this.l_idPasaje);
            this.groupBox2.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.Blue;
            this.groupBox2.Location = new System.Drawing.Point(12, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(562, 168);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "[ CONSULTAR PASAJE A ACTUALIZAR ]";
            // 
            // cb_EstadoPasaje
            // 
            this.cb_EstadoPasaje.BackColor = System.Drawing.SystemColors.Window;
            this.cb_EstadoPasaje.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_EstadoPasaje.FormattingEnabled = true;
            this.cb_EstadoPasaje.Location = new System.Drawing.Point(246, 95);
            this.cb_EstadoPasaje.Name = "cb_EstadoPasaje";
            this.cb_EstadoPasaje.Size = new System.Drawing.Size(164, 31);
            this.cb_EstadoPasaje.TabIndex = 11;
            this.cb_EstadoPasaje.SelectedIndexChanged += new System.EventHandler(this.Condiciones);
            // 
            // tb_idPasaje
            // 
            this.tb_idPasaje.Location = new System.Drawing.Point(246, 46);
            this.tb_idPasaje.Name = "tb_idPasaje";
            this.tb_idPasaje.Size = new System.Drawing.Size(164, 30);
            this.tb_idPasaje.TabIndex = 9;
            this.tb_idPasaje.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.tb_idPasaje.TextChanged += new System.EventHandler(this.Condiciones);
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
            // l_idPasaje
            // 
            this.l_idPasaje.AutoSize = true;
            this.l_idPasaje.ForeColor = System.Drawing.Color.Black;
            this.l_idPasaje.Location = new System.Drawing.Point(25, 53);
            this.l_idPasaje.Name = "l_idPasaje";
            this.l_idPasaje.Size = new System.Drawing.Size(90, 23);
            this.l_idPasaje.TabIndex = 0;
            this.l_idPasaje.Text = "idPasaje";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.Controls.Add(this.cb_EstadoActual);
            this.groupBox1.Controls.Add(this.l_EstadoActual);
            this.groupBox1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.Red;
            this.groupBox1.Location = new System.Drawing.Point(12, 186);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(562, 130);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "[ ESTADO DEL PASAJE ]";
            // 
            // cb_EstadoActual
            // 
            this.cb_EstadoActual.BackColor = System.Drawing.SystemColors.Window;
            this.cb_EstadoActual.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple;
            this.cb_EstadoActual.Enabled = false;
            this.cb_EstadoActual.FormattingEnabled = true;
            this.cb_EstadoActual.Location = new System.Drawing.Point(246, 64);
            this.cb_EstadoActual.Name = "cb_EstadoActual";
            this.cb_EstadoActual.Size = new System.Drawing.Size(164, 31);
            this.cb_EstadoActual.TabIndex = 10;
            // 
            // l_EstadoActual
            // 
            this.l_EstadoActual.AutoSize = true;
            this.l_EstadoActual.ForeColor = System.Drawing.Color.Black;
            this.l_EstadoActual.Location = new System.Drawing.Point(25, 64);
            this.l_EstadoActual.Name = "l_EstadoActual";
            this.l_EstadoActual.Size = new System.Drawing.Size(75, 23);
            this.l_EstadoActual.TabIndex = 3;
            this.l_EstadoActual.Text = "Estado";
            // 
            // b_Actualizar
            // 
            this.b_Actualizar.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b_Actualizar.Location = new System.Drawing.Point(12, 338);
            this.b_Actualizar.Name = "b_Actualizar";
            this.b_Actualizar.Size = new System.Drawing.Size(136, 42);
            this.b_Actualizar.TabIndex = 5;
            this.b_Actualizar.Text = "Actualizar";
            this.b_Actualizar.UseVisualStyleBackColor = true;
            this.b_Actualizar.Click += new System.EventHandler(this.b_Actualizar_Click);
            // 
            // b_Restablecer
            // 
            this.b_Restablecer.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b_Restablecer.Location = new System.Drawing.Point(154, 338);
            this.b_Restablecer.Name = "b_Restablecer";
            this.b_Restablecer.Size = new System.Drawing.Size(136, 42);
            this.b_Restablecer.TabIndex = 6;
            this.b_Restablecer.Text = "Restablecer";
            this.b_Restablecer.UseVisualStyleBackColor = true;
            this.b_Restablecer.Click += new System.EventHandler(this.b_Restablecer_Click);
            // 
            // b_Cerrar
            // 
            this.b_Cerrar.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b_Cerrar.Location = new System.Drawing.Point(438, 338);
            this.b_Cerrar.Name = "b_Cerrar";
            this.b_Cerrar.Size = new System.Drawing.Size(136, 42);
            this.b_Cerrar.TabIndex = 7;
            this.b_Cerrar.Text = "Cerrar";
            this.b_Cerrar.UseVisualStyleBackColor = true;
            this.b_Cerrar.Click += new System.EventHandler(this.b_Cerrar_Click);
            // 
            // b_Consultar
            // 
            this.b_Consultar.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b_Consultar.Location = new System.Drawing.Point(296, 338);
            this.b_Consultar.Name = "b_Consultar";
            this.b_Consultar.Size = new System.Drawing.Size(136, 42);
            this.b_Consultar.TabIndex = 8;
            this.b_Consultar.Text = "Consultar";
            this.b_Consultar.UseVisualStyleBackColor = true;
            this.b_Consultar.Click += new System.EventHandler(this.b_Consultar_Click);
            // 
            // l_ZonaMensajes
            // 
            this.l_ZonaMensajes.AutoSize = true;
            this.l_ZonaMensajes.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l_ZonaMensajes.ForeColor = System.Drawing.Color.Red;
            this.l_ZonaMensajes.Location = new System.Drawing.Point(12, 395);
            this.l_ZonaMensajes.Name = "l_ZonaMensajes";
            this.l_ZonaMensajes.Size = new System.Drawing.Size(155, 19);
            this.l_ZonaMensajes.TabIndex = 9;
            this.l_ZonaMensajes.Text = "Zona de Mensajes";
            // 
            // FormActualizarEstadoPasaje
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(591, 466);
            this.Controls.Add(this.l_ZonaMensajes);
            this.Controls.Add(this.b_Consultar);
            this.Controls.Add(this.b_Cerrar);
            this.Controls.Add(this.b_Restablecer);
            this.Controls.Add(this.b_Actualizar);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.Name = "FormActualizarEstadoPasaje";
            this.Text = "Sistema Agencia de Viajes - Actualizar estado";
            this.Load += new System.EventHandler(this.FormActualizarEstadoPasaje_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox tb_idPasaje;
        private System.Windows.Forms.Label l_estadoPasaje;
        private System.Windows.Forms.Label l_idPasaje;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cb_EstadoActual;
        private System.Windows.Forms.Label l_EstadoActual;
        private System.Windows.Forms.ComboBox cb_EstadoPasaje;
        private System.Windows.Forms.Button b_Actualizar;
        private System.Windows.Forms.Button b_Restablecer;
        private System.Windows.Forms.Button b_Cerrar;
        private System.Windows.Forms.Button b_Consultar;
        private System.Windows.Forms.Label l_ZonaMensajes;
    }
}