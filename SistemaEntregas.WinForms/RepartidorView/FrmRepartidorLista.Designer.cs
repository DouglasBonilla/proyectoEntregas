namespace SistemaEntregas.WinForms.RepartidorView
{
    partial class FrmRepartidorLista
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
            dgvRepartidores = new DataGridView();
            btnNuevo = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRepartidores).BeginInit();
            SuspendLayout();
            // 
            // dgvRepartidores
            // 
            dgvRepartidores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRepartidores.Location = new Point(49, 133);
            dgvRepartidores.Name = "dgvRepartidores";
            dgvRepartidores.Size = new Size(489, 210);
            dgvRepartidores.TabIndex = 0;
            // 
            // btnNuevo
            // 
            btnNuevo.Font = new Font("Segoe UI", 15F);
            btnNuevo.Location = new Point(48, 63);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(103, 36);
            btnNuevo.TabIndex = 1;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnEditar
            // 
            btnEditar.Font = new Font("Segoe UI", 15F);
            btnEditar.Location = new Point(177, 63);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(103, 36);
            btnEditar.TabIndex = 2;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Font = new Font("Segoe UI", 15F);
            btnEliminar.Location = new Point(304, 63);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(103, 36);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 15F);
            button1.Location = new Point(435, 63);
            button1.Name = "button1";
            button1.Size = new Size(103, 36);
            button1.TabIndex = 4;
            button1.Text = "Regresar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // FrmRepartidorLista
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(592, 450);
            Controls.Add(button1);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnNuevo);
            Controls.Add(dgvRepartidores);
            Name = "FrmRepartidorLista";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmRepartidorLista";
            ((System.ComponentModel.ISupportInitialize)dgvRepartidores).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvRepartidores;
        private Button btnNuevo;
        private Button btnEditar;
        private Button btnEliminar;
        private Button button1;
    }
}