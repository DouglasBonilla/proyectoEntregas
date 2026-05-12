namespace SistemaEntregas.WinForms
{
    partial class FrmMenuPrincipal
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
            btnUsuarios = new Button();
            btnClientes = new Button();
            btnRoles = new Button();
            btnRepartidores = new Button();
            lblEstado = new Label();
            btnCerrarSesion = new Button();
            btnPaquete = new Button();
            btnRuta = new Button();
            btnHistorialRuta = new Button();
            SuspendLayout();
            // 
            // btnUsuarios
            // 
            btnUsuarios.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnUsuarios.Location = new Point(66, 85);
            btnUsuarios.Name = "btnUsuarios";
            btnUsuarios.Size = new Size(125, 38);
            btnUsuarios.TabIndex = 1;
            btnUsuarios.Text = "Usuarios";
            btnUsuarios.UseVisualStyleBackColor = true;
            btnUsuarios.Click += btnUsuarios_Click;
            // 
            // btnClientes
            // 
            btnClientes.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnClientes.Location = new Point(233, 85);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(125, 38);
            btnClientes.TabIndex = 2;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = true;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnRoles
            // 
            btnRoles.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnRoles.Location = new Point(129, 194);
            btnRoles.Name = "btnRoles";
            btnRoles.Size = new Size(125, 38);
            btnRoles.TabIndex = 3;
            btnRoles.Text = "Roles";
            btnRoles.UseVisualStyleBackColor = true;
            btnRoles.Click += btnRoles_Click;
            // 
            // btnRepartidores
            // 
            btnRepartidores.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnRepartidores.Location = new Point(304, 194);
            btnRepartidores.Name = "btnRepartidores";
            btnRepartidores.Size = new Size(150, 38);
            btnRepartidores.TabIndex = 4;
            btnRepartidores.Text = "Repartidores";
            btnRepartidores.UseVisualStyleBackColor = true;
            btnRepartidores.Click += btnRepartidores_Click;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(99, 9);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(0, 15);
            lblEstado.TabIndex = 5;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnCerrarSesion.Location = new Point(290, 303);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(190, 38);
            btnCerrarSesion.TabIndex = 6;
            btnCerrarSesion.Text = "Cerrar Sesion";
            btnCerrarSesion.UseVisualStyleBackColor = true;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // btnPaquete
            // 
            btnPaquete.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnPaquete.Location = new Point(574, 85);
            btnPaquete.Name = "btnPaquete";
            btnPaquete.Size = new Size(125, 38);
            btnPaquete.TabIndex = 7;
            btnPaquete.Text = "Paquetes";
            btnPaquete.UseVisualStyleBackColor = true;
            btnPaquete.Click += btnPaquete_Click;
            // 
            // btnRuta
            // 
            btnRuta.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnRuta.Location = new Point(404, 85);
            btnRuta.Name = "btnRuta";
            btnRuta.Size = new Size(125, 38);
            btnRuta.TabIndex = 8;
            btnRuta.Text = "Rutas";
            btnRuta.UseVisualStyleBackColor = true;
            btnRuta.Click += btnRuta_Click;
            // 
            // btnHistorialRuta
            // 
            btnHistorialRuta.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnHistorialRuta.Location = new Point(496, 194);
            btnHistorialRuta.Name = "btnHistorialRuta";
            btnHistorialRuta.Size = new Size(125, 38);
            btnHistorialRuta.TabIndex = 9;
            btnHistorialRuta.Text = "Historial Ruta";
            btnHistorialRuta.UseVisualStyleBackColor = true;
            btnHistorialRuta.Click += btnHistorialRuta_Click;
            // 
            // FrmMenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnHistorialRuta);
            Controls.Add(btnRuta);
            Controls.Add(btnPaquete);
            Controls.Add(btnCerrarSesion);
            Controls.Add(lblEstado);
            Controls.Add(btnRepartidores);
            Controls.Add(btnRoles);
            Controls.Add(btnClientes);
            Controls.Add(btnUsuarios);
            Name = "FrmMenuPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmMenuPrincipal";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnUsuarios;
        private Button btnClientes;
        private Button btnRoles;
        private Button btnRepartidores;
        private Label lblEstado;
        private Button btnCerrarSesion;
        private Button btnPaquete;
        private Button btnRuta;
        private Button btnHistorialRuta;
    }
}