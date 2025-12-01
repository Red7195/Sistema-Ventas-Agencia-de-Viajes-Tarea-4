namespace Sistema_de_Agencia_de_Viajes.Aplicacion
{
    partial class FormMostrarVentasYCantidad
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgv_CantidadVentas = new System.Windows.Forms.DataGridView();
            this.dgv_IngresosVentas = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.b_Cerrar = new System.Windows.Forms.Button();
            this.l_ZonaMensajes = new System.Windows.Forms.Label();
            this.b_Recargar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_CantidadVentas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_IngresosVentas)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_CantidadVentas
            // 
            this.dgv_CantidadVentas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_CantidadVentas.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_CantidadVentas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_CantidadVentas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_CantidadVentas.Location = new System.Drawing.Point(12, 38);
            this.dgv_CantidadVentas.Name = "dgv_CantidadVentas";
            this.dgv_CantidadVentas.ReadOnly = true;
            this.dgv_CantidadVentas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_CantidadVentas.Size = new System.Drawing.Size(702, 111);
            this.dgv_CantidadVentas.TabIndex = 0;
            // 
            // dgv_IngresosVentas
            // 
            this.dgv_IngresosVentas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_IngresosVentas.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.dgv_IngresosVentas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_IngresosVentas.Location = new System.Drawing.Point(12, 180);
            this.dgv_IngresosVentas.Name = "dgv_IngresosVentas";
            this.dgv_IngresosVentas.ReadOnly = true;
            this.dgv_IngresosVentas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_IngresosVentas.Size = new System.Drawing.Size(702, 111);
            this.dgv_IngresosVentas.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(13, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(258, 23);
            this.label1.TabIndex = 2;
            this.label1.Text = "[ CANTIDAD DE VENTAS ]";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(13, 152);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(258, 23);
            this.label2.TabIndex = 3;
            this.label2.Text = "[ INGRESOS DE VENTAS ]";
            // 
            // b_Cerrar
            // 
            this.b_Cerrar.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b_Cerrar.Location = new System.Drawing.Point(385, 297);
            this.b_Cerrar.Name = "b_Cerrar";
            this.b_Cerrar.Size = new System.Drawing.Size(136, 42);
            this.b_Cerrar.TabIndex = 4;
            this.b_Cerrar.Text = "Cerrar";
            this.b_Cerrar.UseVisualStyleBackColor = true;
            this.b_Cerrar.Click += new System.EventHandler(this.b_Cerrar_Click);
            // 
            // l_ZonaMensajes
            // 
            this.l_ZonaMensajes.AutoSize = true;
            this.l_ZonaMensajes.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l_ZonaMensajes.ForeColor = System.Drawing.Color.Red;
            this.l_ZonaMensajes.Location = new System.Drawing.Point(14, 351);
            this.l_ZonaMensajes.Name = "l_ZonaMensajes";
            this.l_ZonaMensajes.Size = new System.Drawing.Size(155, 19);
            this.l_ZonaMensajes.TabIndex = 11;
            this.l_ZonaMensajes.Text = "Zona de Mensajes";
            // 
            // b_Recargar
            // 
            this.b_Recargar.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b_Recargar.Location = new System.Drawing.Point(243, 297);
            this.b_Recargar.Name = "b_Recargar";
            this.b_Recargar.Size = new System.Drawing.Size(136, 42);
            this.b_Recargar.TabIndex = 12;
            this.b_Recargar.Text = "Recargar";
            this.b_Recargar.UseVisualStyleBackColor = true;
            this.b_Recargar.Click += new System.EventHandler(this.b_Recargar_Click);
            // 
            // FormMostrarVentasYCantidad
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(735, 389);
            this.Controls.Add(this.b_Recargar);
            this.Controls.Add(this.l_ZonaMensajes);
            this.Controls.Add(this.b_Cerrar);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgv_IngresosVentas);
            this.Controls.Add(this.dgv_CantidadVentas);
            this.Name = "FormMostrarVentasYCantidad";
            this.Text = "Sistema Agencia de Viajes - Mostrar Ventas e Ingresos";
            this.Load += new System.EventHandler(this.FormMostrarVentasYCantidad_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_CantidadVentas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_IngresosVentas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_CantidadVentas;
        private System.Windows.Forms.DataGridView dgv_IngresosVentas;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button b_Cerrar;
        private System.Windows.Forms.Label l_ZonaMensajes;
        private System.Windows.Forms.Button b_Recargar;
    }
}