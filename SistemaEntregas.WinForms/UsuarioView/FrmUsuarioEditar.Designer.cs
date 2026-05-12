namespace SistemaEntregas.WinForms.UsuarioView
{
    partial class FrmUsuarioEditar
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
            txtNombreUsuario = new TextBox();
            txtClave = new TextBox();
            txtNombreCompleto = new TextBox();
            lblUsuario = new Label();
            lblClave = new Label();
            lblNombre = new Label();
            lblRol = new Label();
            cmbRoles = new ComboBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // txtNombreUsuario
            // 
            txtNombreUsuario.Location = new Point(66, 143);
            txtNombreUsuario.Name = "txtNombreUsuario";
            txtNombreUsuario.Size = new Size(155, 23);
            txtNombreUsuario.TabIndex = 1;
            // 
            // txtClave
            // 
            txtClave.Location = new Point(305, 143);
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(155, 23);
            txtClave.TabIndex = 2;
            // 
            // txtNombreCompleto
            // 
            txtNombreCompleto.Location = new Point(66, 69);
            txtNombreCompleto.Name = "txtNombreCompleto";
            txtNombreCompleto.Size = new Size(155, 23);
            txtNombreCompleto.TabIndex = 3;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 12F);
            lblUsuario.Location = new Point(66, 110);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(64, 21);
            lblUsuario.TabIndex = 4;
            lblUsuario.Text = "Usuario";
            // 
            // lblClave
            // 
            lblClave.AutoSize = true;
            lblClave.Font = new Font("Segoe UI", 12F);
            lblClave.Location = new Point(305, 110);
            lblClave.Name = "lblClave";
            lblClave.Size = new Size(48, 21);
            lblClave.TabIndex = 5;
            lblClave.Text = "Clave";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 12F);
            lblNombre.Location = new Point(66, 41);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(140, 21);
            lblNombre.TabIndex = 6;
            lblNombre.Text = "Nombre Completo";
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.Font = new Font("Segoe UI", 12F);
            lblRol.Location = new Point(305, 41);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(33, 21);
            lblRol.TabIndex = 7;
            lblRol.Text = "Rol";
            // 
            // cmbRoles
            // 
            cmbRoles.FormattingEnabled = true;
            cmbRoles.Location = new Point(305, 68);
            cmbRoles.Name = "cmbRoles";
            cmbRoles.Size = new Size(155, 23);
            cmbRoles.TabIndex = 8;
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnGuardar.Location = new Point(153, 199);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(96, 41);
            btnGuardar.TabIndex = 9;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCancelar.Location = new Point(279, 199);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(96, 41);
            btnCancelar.TabIndex = 10;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmUsuarioEditar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(515, 314);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(cmbRoles);
            Controls.Add(lblRol);
            Controls.Add(lblNombre);
            Controls.Add(lblClave);
            Controls.Add(lblUsuario);
            Controls.Add(txtNombreCompleto);
            Controls.Add(txtClave);
            Controls.Add(txtNombreUsuario);
            Name = "FrmUsuarioEditar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmUsuarioEditar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombreUsuario;
        private TextBox txtClave;
        private TextBox txtNombreCompleto;
        private Label lblUsuario;
        private Label lblClave;
        private Label lblNombre;
        private Label lblRol;
        private ComboBox cmbRoles;
        private Button btnGuardar;
        private Button btnCancelar;
    }
}