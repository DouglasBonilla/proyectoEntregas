namespace SistemaEntregas.WinForms.ClienteView
{
    partial class FrmClienteEditar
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
            txtCorreo = new TextBox();
            txtDireccion = new TextBox();
            lblNombre = new Label();
            label2 = new Label();
            lblTelefono = new Label();
            lblCorreo = new Label();
            lblDireccion = new Label();
            lblApellido = new Label();
            btnGuardar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(25, 49);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(171, 23);
            txtNombre.TabIndex = 0;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(223, 49);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(170, 23);
            txtApellido.TabIndex = 1;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(427, 49);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(131, 23);
            txtTelefono.TabIndex = 2;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(25, 110);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(171, 23);
            txtCorreo.TabIndex = 3;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(222, 110);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(171, 23);
            txtDireccion.TabIndex = 4;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 12F);
            lblNombre.Location = new Point(25, 25);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(68, 21);
            lblNombre.TabIndex = 5;
            lblNombre.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(255, 25);
            label2.Name = "label2";
            label2.Size = new Size(0, 21);
            label2.TabIndex = 6;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Segoe UI", 12F);
            lblTelefono.Location = new Point(427, 25);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(68, 21);
            lblTelefono.TabIndex = 7;
            lblTelefono.Text = "Telefono";
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Font = new Font("Segoe UI", 12F);
            lblCorreo.Location = new Point(25, 83);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(58, 21);
            lblCorreo.TabIndex = 8;
            lblCorreo.Text = "Correo";
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Font = new Font("Segoe UI", 12F);
            lblDireccion.Location = new Point(222, 83);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(75, 21);
            lblDireccion.TabIndex = 9;
            lblDireccion.Text = "Direccion";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Font = new Font("Segoe UI", 12F);
            lblApellido.Location = new Point(223, 25);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(67, 21);
            lblApellido.TabIndex = 10;
            lblApellido.Text = "Apellido";
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnGuardar.Location = new Point(168, 161);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(93, 40);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click_1;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCancelar.Location = new Point(320, 161);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(93, 40);
            btnCancelar.TabIndex = 12;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmClienteEditar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(588, 234);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(lblApellido);
            Controls.Add(lblDireccion);
            Controls.Add(lblCorreo);
            Controls.Add(lblTelefono);
            Controls.Add(label2);
            Controls.Add(lblNombre);
            Controls.Add(txtDireccion);
            Controls.Add(txtCorreo);
            Controls.Add(txtTelefono);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Name = "FrmClienteEditar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmClienteEditar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtTelefono;
        private TextBox txtCorreo;
        private TextBox txtDireccion;
        private Label lblNombre;
        private Label label2;
        private Label lblTelefono;
        private Label lblCorreo;
        private Label lblDireccion;
        private Label lblApellido;
        private Button btnGuardar;
        private Button btnCancelar;
    }
}