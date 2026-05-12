namespace SistemaEntregas.WinForms.RepartidorView
{
    partial class FrmRepartidorEditar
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
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtTelefono = new TextBox();
            txtVehiculo = new TextBox();
            txtMatricula = new TextBox();
            chkActivo = new CheckBox();
            lblNombre = new Label();
            lblApellido = new Label();
            lblTelefono = new Label();
            lblVehiculo = new Label();
            lblMatricula = new Label();
            btnGuardar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(24, 65);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(116, 23);
            txtNombre.TabIndex = 0;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(158, 65);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(116, 23);
            txtApellido.TabIndex = 1;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(303, 65);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(116, 23);
            txtTelefono.TabIndex = 2;
            // 
            // txtVehiculo
            // 
            txtVehiculo.Location = new Point(26, 158);
            txtVehiculo.Name = "txtVehiculo";
            txtVehiculo.Size = new Size(116, 23);
            txtVehiculo.TabIndex = 3;
            // 
            // txtMatricula
            // 
            txtMatricula.Location = new Point(160, 158);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(116, 23);
            txtMatricula.TabIndex = 4;
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Font = new Font("Segoe UI", 12F);
            chkActivo.Location = new Point(303, 158);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(75, 25);
            chkActivo.TabIndex = 5;
            chkActivo.Text = "Estado";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 12F);
            lblNombre.Location = new Point(24, 38);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(68, 21);
            lblNombre.TabIndex = 6;
            lblNombre.Text = "Nombre";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Font = new Font("Segoe UI", 12F);
            lblApellido.Location = new Point(158, 38);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(67, 21);
            lblApellido.TabIndex = 7;
            lblApellido.Text = "Apellido";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Segoe UI", 12F);
            lblTelefono.Location = new Point(303, 38);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(68, 21);
            lblTelefono.TabIndex = 8;
            lblTelefono.Text = "Telefono";
            // 
            // lblVehiculo
            // 
            lblVehiculo.AutoSize = true;
            lblVehiculo.Font = new Font("Segoe UI", 12F);
            lblVehiculo.Location = new Point(26, 134);
            lblVehiculo.Name = "lblVehiculo";
            lblVehiculo.Size = new Size(69, 21);
            lblVehiculo.TabIndex = 9;
            lblVehiculo.Text = "Vehiculo";
            // 
            // lblMatricula
            // 
            lblMatricula.AutoSize = true;
            lblMatricula.Font = new Font("Segoe UI", 12F);
            lblMatricula.Location = new Point(160, 134);
            lblMatricula.Name = "lblMatricula";
            lblMatricula.Size = new Size(75, 21);
            lblMatricula.TabIndex = 10;
            lblMatricula.Text = "Matricula";
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnGuardar.Location = new Point(103, 225);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(96, 37);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click_1;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCancelar.Location = new Point(240, 225);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(96, 37);
            btnCancelar.TabIndex = 12;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmRepartidorEditar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(461, 298);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(lblMatricula);
            Controls.Add(lblVehiculo);
            Controls.Add(lblTelefono);
            Controls.Add(lblApellido);
            Controls.Add(lblNombre);
            Controls.Add(chkActivo);
            Controls.Add(txtMatricula);
            Controls.Add(txtVehiculo);
            Controls.Add(txtTelefono);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Name = "FrmRepartidorEditar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmReparditorEditar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtTelefono;
        private TextBox txtVehiculo;
        private TextBox txtMatricula;
        private CheckBox chkActivo;
        private Label lblNombre;
        private Label lblApellido;
        private Label lblTelefono;
        private Label lblVehiculo;
        private Label lblMatricula;
        private Button btnGuardar;
        private Button btnCancelar;
    }
}