namespace SistemaEntregas.WinForms.HistorialRutaView
{
    partial class FrmHistorialLista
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
            dgvHistorial = new DataGridView();
            dtpDesde = new DateTimePicker();
            dtpHasta = new DateTimePicker();
            lblDEsde = new Label();
            lblHasta = new Label();
            btnFiltrar = new Button();
            btnLimpiarFiltro = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).BeginInit();
            SuspendLayout();
            // 
            // dgvHistorial
            // 
            dgvHistorial.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistorial.Location = new Point(35, 113);
            dgvHistorial.Name = "dgvHistorial";
            dgvHistorial.Size = new Size(703, 236);
            dgvHistorial.TabIndex = 0;
            // 
            // dtpDesde
            // 
            dtpDesde.Location = new Point(35, 51);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(155, 23);
            dtpDesde.TabIndex = 1;
            // 
            // dtpHasta
            // 
            dtpHasta.Location = new Point(221, 51);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(156, 23);
            dtpHasta.TabIndex = 2;
            // 
            // lblDEsde
            // 
            lblDEsde.AutoSize = true;
            lblDEsde.Font = new Font("Segoe UI", 12F);
            lblDEsde.Location = new Point(35, 27);
            lblDEsde.Name = "lblDEsde";
            lblDEsde.Size = new Size(53, 21);
            lblDEsde.TabIndex = 3;
            lblDEsde.Text = "Desde";
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Font = new Font("Segoe UI", 12F);
            lblHasta.Location = new Point(221, 27);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(49, 21);
            lblHasta.TabIndex = 4;
            lblHasta.Text = "Hasta";
            // 
            // btnFiltrar
            // 
            btnFiltrar.Font = new Font("Segoe UI", 15F);
            btnFiltrar.Location = new Point(427, 45);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(95, 39);
            btnFiltrar.TabIndex = 5;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // btnLimpiarFiltro
            // 
            btnLimpiarFiltro.Font = new Font("Segoe UI", 15F);
            btnLimpiarFiltro.Location = new Point(536, 45);
            btnLimpiarFiltro.Name = "btnLimpiarFiltro";
            btnLimpiarFiltro.Size = new Size(95, 39);
            btnLimpiarFiltro.TabIndex = 6;
            btnLimpiarFiltro.Text = "Limpiar";
            btnLimpiarFiltro.UseVisualStyleBackColor = true;
            btnLimpiarFiltro.Click += btnLimpiarFiltro_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI", 15F);
            btnCancelar.Location = new Point(643, 45);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(95, 39);
            btnCancelar.TabIndex = 7;
            btnCancelar.Text = "Regresar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmHistorialLista
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(769, 373);
            Controls.Add(btnCancelar);
            Controls.Add(btnLimpiarFiltro);
            Controls.Add(btnFiltrar);
            Controls.Add(lblHasta);
            Controls.Add(lblDEsde);
            Controls.Add(dtpHasta);
            Controls.Add(dtpDesde);
            Controls.Add(dgvHistorial);
            Name = "FrmHistorialLista";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmHistorialLista";
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvHistorial;
        private DateTimePicker dtpDesde;
        private DateTimePicker dtpHasta;
        private Label lblDEsde;
        private Label lblHasta;
        private Button btnFiltrar;
        private Button btnLimpiarFiltro;
        private Button btnCancelar;
    }
}