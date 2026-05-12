using SistemaEntregas.Datos.MetodosDAL;
using SistemaEntregas.Negocio; // Ajusta a tus namespaces
using SistemaEntregas.Negocio.Validaciones;
using System;
using System.Windows.Forms;

namespace SistemaEntregas.WinForms.PaqueteView
{
    public partial class FrmPaqueteLista : Form
    {
        private readonly PaqueteBL _paqueteBL;

        public FrmPaqueteLista()
        {
            InitializeComponent();
            _paqueteBL = new PaqueteBL(new PaqueteDAL());
            RefrescarGrilla();
        }

        private void FrmPaqueteLista_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        private void RefrescarGrilla()
        {
            dgvPaquetes.DataSource = _paqueteBL.Listar();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            FrmPaqueteEditar frm = new FrmPaqueteEditar();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                RefrescarGrilla();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvPaquetes.CurrentRow != null)
            {
                int id = (int)dgvPaquetes.CurrentRow.Cells["Id"].Value;
                var paquete = _paqueteBL.ObtenerPorId(id);

                if (paquete != null)
                {
                    FrmPaqueteEditar frm = new FrmPaqueteEditar(paquete);
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        RefrescarGrilla();
                    }
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvPaquetes.CurrentRow != null)
            {
                int id = (int)dgvPaquetes.CurrentRow.Cells["Id"].Value;

                if (MessageBox.Show("¿Seguro que desea eliminar este paquete?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _paqueteBL.Eliminar(id);
                    RefrescarGrilla(); // Tu método que vuelve a cargar la lista
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e) => this.Close();
    }
}