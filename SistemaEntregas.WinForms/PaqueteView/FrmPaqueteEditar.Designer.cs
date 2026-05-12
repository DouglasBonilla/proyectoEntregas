namespace SistemaEntregas.WinForms.PaqueteView
{
    partial class FrmPaqueteEditar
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
            cmbCliente = new ComboBox();
            cmbDepartamento = new ComboBox();
            txtCodigo = new TextBox();
            txtDescripcion = new TextBox();
            txtEstado = new TextBox();
            txtLatitud = new TextBox();
            txtLongitud = new TextBox();
            lblCodigo = new Label();
            lblDescripcion = new Label();
            lblEstado = new Label();
            lblLatitud = new Label();
            lblLongitud = new Label();
            lblCliente = new Label();
            lblDepartamento = new Label();
            btnGuardar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // cmbCliente
            // 
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(205, 170);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(132, 23);
            cmbCliente.TabIndex = 0;
            // 
            // cmbDepartamento
            // 
            cmbDepartamento.FormattingEnabled = true;
            cmbDepartamento.Location = new Point(359, 170);
            cmbDepartamento.Name = "cmbDepartamento";
            cmbDepartamento.Size = new Size(132, 23);
            cmbDepartamento.TabIndex = 1;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(53, 57);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(132, 23);
            txtCodigo.TabIndex = 2;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(205, 57);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(132, 23);
            txtDescripcion.TabIndex = 3;
            // 
            // txtEstado
            // 
            txtEstado.Location = new Point(359, 57);
            txtEstado.Name = "txtEstado";
            txtEstado.ReadOnly = true;
            txtEstado.Size = new Size(132, 23);
            txtEstado.TabIndex = 4;
            // 
            // txtLatitud
            // 
            txtLatitud.Location = new Point(516, 57);
            txtLatitud.Name = "txtLatitud";
            txtLatitud.Size = new Size(132, 23);
            txtLatitud.TabIndex = 5;
            // 
            // txtLongitud
            // 
            txtLongitud.Location = new Point(53, 170);
            txtLongitud.Name = "txtLongitud";
            txtLongitud.Size = new Size(131, 23);
            txtLongitud.TabIndex = 6;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Font = new Font("Segoe UI", 12F);
            lblCodigo.Location = new Point(53, 30);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(60, 21);
            lblCodigo.TabIndex = 7;
            lblCodigo.Text = "Codigo";
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Segoe UI", 12F);
            lblDescripcion.Location = new Point(205, 30);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(91, 21);
            lblDescripcion.TabIndex = 8;
            lblDescripcion.Text = "Descripcion";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 12F);
            lblEstado.Location = new Point(359, 34);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(56, 21);
            lblEstado.TabIndex = 9;
            lblEstado.Text = "Estado";
            // 
            // lblLatitud
            // 
            lblLatitud.AutoSize = true;
            lblLatitud.Font = new Font("Segoe UI", 12F);
            lblLatitud.Location = new Point(516, 34);
            lblLatitud.Name = "lblLatitud";
            lblLatitud.Size = new Size(58, 21);
            lblLatitud.TabIndex = 10;
            lblLatitud.Text = "Latitud";
            // 
            // lblLongitud
            // 
            lblLongitud.AutoSize = true;
            lblLongitud.Font = new Font("Segoe UI", 12F);
            lblLongitud.Location = new Point(53, 145);
            lblLongitud.Name = "lblLongitud";
            lblLongitud.Size = new Size(72, 21);
            lblLongitud.TabIndex = 11;
            lblLongitud.Text = "Longitud";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 12F);
            lblCliente.Location = new Point(205, 145);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(58, 21);
            lblCliente.TabIndex = 12;
            lblCliente.Text = "Cliente";
            // 
            // lblDepartamento
            // 
            lblDepartamento.AutoSize = true;
            lblDepartamento.Font = new Font("Segoe UI", 12F);
            lblDepartamento.Location = new Point(359, 145);
            lblDepartamento.Name = "lblDepartamento";
            lblDepartamento.Size = new Size(110, 21);
            lblDepartamento.TabIndex = 13;
            lblDepartamento.Text = "Departamento";
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnGuardar.Location = new Point(205, 261);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(106, 35);
            btnGuardar.TabIndex = 14;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCancelar.Location = new Point(354, 261);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(106, 35);
            btnCancelar.TabIndex = 15;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmPaqueteEditar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(687, 349);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(lblDepartamento);
            Controls.Add(lblCliente);
            Controls.Add(lblLongitud);
            Controls.Add(lblLatitud);
            Controls.Add(lblEstado);
            Controls.Add(lblDescripcion);
            Controls.Add(lblCodigo);
            Controls.Add(txtLongitud);
            Controls.Add(txtLatitud);
            Controls.Add(txtEstado);
            Controls.Add(txtDescripcion);
            Controls.Add(txtCodigo);
            Controls.Add(cmbDepartamento);
            Controls.Add(cmbCliente);
            Name = "FrmPaqueteEditar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmPaqueteEditar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbCliente;
        private ComboBox cmbDepartamento;
        private TextBox txtCodigo;
        private TextBox txtDescripcion;
        private TextBox txtEstado;
        private TextBox txtLatitud;
        private TextBox txtLongitud;
        private Label lblCodigo;
        private Label lblDescripcion;
        private Label lblEstado;
        private Label lblLatitud;
        private Label lblLongitud;
        private Label lblCliente;
        private Label lblDepartamento;
        private Button btnGuardar;
        private Button btnCancelar;
    }
}