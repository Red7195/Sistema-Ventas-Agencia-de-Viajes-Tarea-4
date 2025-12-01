namespace Sistema_de_Agencia_de_Viajes.Aplicacion
{
    partial class FormTodosLosPasajes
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.recargarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dgv_Pasajes = new System.Windows.Forms.DataGridView();
            this.l_ZonaMensajes = new System.Windows.Forms.Label();
            this.agregarPasajeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.actualizarEstadoPasajeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Pasajes)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.recargarToolStripMenuItem,
            this.agregarPasajeToolStripMenuItem,
            this.actualizarEstadoPasajeToolStripMenuItem,
            this.salirToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // recargarToolStripMenuItem
            // 
            this.recargarToolStripMenuItem.Name = "recargarToolStripMenuItem";
            this.recargarToolStripMenuItem.Size = new System.Drawing.Size(65, 20);
            this.recargarToolStripMenuItem.Text = "Recargar";
            this.recargarToolStripMenuItem.Click += new System.EventHandler(this.recargarToolStripMenuItem_Click);
            // 
            // dgv_Pasajes
            // 
            this.dgv_Pasajes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_Pasajes.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.dgv_Pasajes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Pasajes.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.dgv_Pasajes.Location = new System.Drawing.Point(12, 40);
            this.dgv_Pasajes.Name = "dgv_Pasajes";
            this.dgv_Pasajes.ReadOnly = true;
            this.dgv_Pasajes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Pasajes.Size = new System.Drawing.Size(776, 433);
            this.dgv_Pasajes.TabIndex = 1;
            // 
            // l_ZonaMensajes
            // 
            this.l_ZonaMensajes.AutoSize = true;
            this.l_ZonaMensajes.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l_ZonaMensajes.ForeColor = System.Drawing.Color.Red;
            this.l_ZonaMensajes.Location = new System.Drawing.Point(12, 513);
            this.l_ZonaMensajes.Name = "l_ZonaMensajes";
            this.l_ZonaMensajes.Size = new System.Drawing.Size(155, 19);
            this.l_ZonaMensajes.TabIndex = 10;
            this.l_ZonaMensajes.Text = "Zona de Mensajes";
            // 
            // agregarPasajeToolStripMenuItem
            // 
            this.agregarPasajeToolStripMenuItem.Name = "agregarPasajeToolStripMenuItem";
            this.agregarPasajeToolStripMenuItem.Size = new System.Drawing.Size(97, 20);
            this.agregarPasajeToolStripMenuItem.Text = "Agregar Pasaje";
            this.agregarPasajeToolStripMenuItem.Click += new System.EventHandler(this.agregarPasajeToolStripMenuItem_Click);
            // 
            // actualizarEstadoPasajeToolStripMenuItem
            // 
            this.actualizarEstadoPasajeToolStripMenuItem.Name = "actualizarEstadoPasajeToolStripMenuItem";
            this.actualizarEstadoPasajeToolStripMenuItem.Size = new System.Drawing.Size(145, 20);
            this.actualizarEstadoPasajeToolStripMenuItem.Text = "Actualizar estado Pasaje";
            this.actualizarEstadoPasajeToolStripMenuItem.Click += new System.EventHandler(this.actualizarEstadoPasajeToolStripMenuItem_Click);
            // 
            // salirToolStripMenuItem
            // 
            this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            this.salirToolStripMenuItem.Size = new System.Drawing.Size(41, 20);
            this.salirToolStripMenuItem.Text = "Salir";
            this.salirToolStripMenuItem.Click += new System.EventHandler(this.salirToolStripMenuItem_Click_1);
            // 
            // FormTodosLosPasajes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(800, 541);
            this.Controls.Add(this.l_ZonaMensajes);
            this.Controls.Add(this.dgv_Pasajes);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "FormTodosLosPasajes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema Agencia dee Viajes - Todos Los Pasajes";
            this.Load += new System.EventHandler(this.FormTodosLosPasajes_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Pasajes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.DataGridView dgv_Pasajes;
        private System.Windows.Forms.Label l_ZonaMensajes;
        private System.Windows.Forms.ToolStripMenuItem recargarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem agregarPasajeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem actualizarEstadoPasajeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
    }
}