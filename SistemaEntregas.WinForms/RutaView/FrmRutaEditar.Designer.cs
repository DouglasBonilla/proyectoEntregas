namespace SistemaEntregas.WinForms.RutaView
{
    partial class FrmRutaEditar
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
            dtpFecha = new DateTimePicker();
            cmbDepartamento = new ComboBox();
            cmbRepartidor = new ComboBox();
            dgvPaquetesDisponibles = new DataGridView();
            btnGuardar = new Button();
            btnCancelar = new Button();
            lblFecha = new Label();
            lblDepartamento = new Label();
            lblRepartidor = new Label();
            txtGoogleMaps = new TextBox();
            lblLink = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPaquetesDisponibles).BeginInit();
            SuspendLayout();
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(38, 69);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(200, 23);
            dtpFecha.TabIndex = 0;
            // 
            // cmbDepartamento
            // 
            cmbDepartamento.FormattingEnabled = true;
            cmbDepartamento.Location = new Point(401, 69);
            cmbDepartamento.Name = "cmbDepartamento";
            cmbDepartamento.Size = new Size(121, 23);
            cmbDepartamento.TabIndex = 1;
            cmbDepartamento.SelectedIndexChanged += cmbDepartamento_SelectedIndexChanged;
            // 
            // cmbRepartidor
            // 
            cmbRepartidor.FormattingEnabled = true;
            cmbRepartidor.Location = new Point(558, 69);
            cmbRepartidor.Name = "cmbRepartidor";
            cmbRepartidor.Size = new Size(121, 23);
            cmbRepartidor.TabIndex = 2;
            // 
            // dgvPaquetesDisponibles
            // 
            dgvPaquetesDisponibles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPaquetesDisponibles.Location = new Point(38, 120);
            dgvPaquetesDisponibles.Name = "dgvPaquetesDisponibles";
            dgvPaquetesDisponibles.Size = new Size(641, 150);
            dgvPaquetesDisponibles.TabIndex = 3;
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnGuardar.Location = new Point(218, 310);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(103, 37);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCancelar.Location = new Point(386, 310);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(103, 37);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI", 12F);
            lblFecha.Location = new Point(38, 37);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(86, 21);
            lblFecha.TabIndex = 6;
            lblFecha.Text = "Fecha Ruta";
            // 
            // lblDepartamento
            // 
            lblDepartamento.AutoSize = true;
            lblDepartamento.Font = new Font("Segoe UI", 12F);
            lblDepartamento.Location = new Point(401, 36);
            lblDepartamento.Name = "lblDepartamento";
            lblDepartamento.Size = new Size(110, 21);
            lblDepartamento.TabIndex = 7;
            lblDepartamento.Text = "Departamento";
            // 
            // lblRepartidor
            // 
            lblRepartidor.AutoSize = true;
            lblRepartidor.Font = new Font("Segoe UI", 12F);
            lblRepartidor.Location = new Point(558, 37);
            lblRepartidor.Name = "lblRepartidor";
            lblRepartidor.Size = new Size(84, 21);
            lblRepartidor.TabIndex = 8;
            lblRepartidor.Text = "Repartidor";
            // 
            // txtGoogleMaps
            // 
            txtGoogleMaps.Location = new Point(254, 69);
            txtGoogleMaps.Name = "txtGoogleMaps";
            txtGoogleMaps.Size = new Size(117, 23);
            txtGoogleMaps.TabIndex = 9;
            // 
            // lblLink
            // 
            lblLink.AutoSize = true;
            lblLink.Font = new Font("Segoe UI", 12F);
            lblLink.Location = new Point(253, 37);
            lblLink.Name = "lblLink";
            lblLink.Size = new Size(39, 21);
            lblLink.TabIndex = 10;
            lblLink.Text = "Link";
            // 
            // FrmRutaEditar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(724, 376);
            Controls.Add(lblLink);
            Controls.Add(txtGoogleMaps);
            Controls.Add(lblRepartidor);
            Controls.Add(lblDepartamento);
            Controls.Add(lblFecha);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(dgvPaquetesDisponibles);
            Controls.Add(cmbRepartidor);
            Controls.Add(cmbDepartamento);
            Controls.Add(dtpFecha);
            Name = "FrmRutaEditar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmRutaEditar";
            ((System.ComponentModel.ISupportInitialize)dgvPaquetesDisponibles).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtpFecha;
        private ComboBox cmbDepartamento;
        private ComboBox cmbRepartidor;
        private DataGridView dgvPaquetesDisponibles;
        private Button btnGuardar;
        private Button btnCancelar;
        private Label lblFecha;
        private Label lblDepartamento;
        private Label lblRepartidor;
        private TextBox txtGoogleMaps;
        private Label lblLink;
    }
}