namespace SistemaEntregas.WinForms.RutaView
{
    partial class FrmRutaListar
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
            dgvRutas = new DataGridView();
            btnNuevo = new Button();
            btnEditar = new Button();
            btnFinalizar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRutas).BeginInit();
            SuspendLayout();
            // 
            // dgvRutas
            // 
            dgvRutas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRutas.Location = new Point(75, 122);
            dgvRutas.Name = "dgvRutas";
            dgvRutas.Size = new Size(576, 233);
            dgvRutas.TabIndex = 0;
            // 
            // btnNuevo
            // 
            btnNuevo.Font = new Font("Segoe UI", 15F);
            btnNuevo.Location = new Point(75, 70);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(114, 36);
            btnNuevo.TabIndex = 1;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnEditar
            // 
            btnEditar.Font = new Font("Segoe UI", 15F);
            btnEditar.Location = new Point(226, 70);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(114, 36);
            btnEditar.TabIndex = 2;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnFinalizar
            // 
            btnFinalizar.Font = new Font("Segoe UI", 15F);
            btnFinalizar.Location = new Point(379, 70);
            btnFinalizar.Name = "btnFinalizar";
            btnFinalizar.Size = new Size(114, 36);
            btnFinalizar.TabIndex = 3;
            btnFinalizar.Text = "Finalizar Ruta";
            btnFinalizar.UseVisualStyleBackColor = true;
            btnFinalizar.Click += btnFinalizar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI", 15F);
            btnCancelar.Location = new Point(537, 70);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(114, 36);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Regresar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmRutaListar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(720, 450);
            Controls.Add(btnCancelar);
            Controls.Add(btnFinalizar);
            Controls.Add(btnEditar);
            Controls.Add(btnNuevo);
            Controls.Add(dgvRutas);
            Name = "FrmRutaListar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmRutaListar";
            ((System.ComponentModel.ISupportInitialize)dgvRutas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvRutas;
        private Button btnNuevo;
        private Button btnEditar;
        private Button btnFinalizar;
        private Button btnCancelar;
    }
}