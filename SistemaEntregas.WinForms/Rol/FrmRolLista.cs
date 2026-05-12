using System;
using System.Windows.Forms;
using SistemaEntregas.Datos.MetodosDAL; 
using SistemaEntregas.Negocio.Validaciones; 
using SistemaEntregas.Negocio.InterfacesBL;
using SistemaEntregas.Entidades;

namespace SistemaEntregas.WinForms.Rol
{
    public partial class FrmRolLista : Form
    {
      
        private readonly IRolBL _rolBL;

        public FrmRolLista()
        {
            InitializeComponent();

            
            _rolBL = new RolBL(new RolDAL());

            CargarGrilla();
        }

        
        private void CargarGrilla()
        {
            try
            {
                dgvRoles.DataSource = _rolBL.Listar();

                
                if (dgvRoles.Columns["Id"] != null)
                    dgvRoles.Columns["Id"].Visible = false;

                
                dgvRoles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la lista: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevo_Click_1(object sender, EventArgs e)
        {
           
            using (var frm = new FrmRolEditar(_rolBL))
            {
                
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CargarGrilla();
                }
            }
        }

        private void btnEditar_Click_1(object sender, EventArgs e)
        {
            if (dgvRoles.CurrentRow == null)
            {
                MessageBox.Show("Por favor, seleccione un rol de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            int id = Convert.ToInt32(dgvRoles.CurrentRow.Cells["Id"].Value);

            
            var rolSeleccionado = _rolBL.ObtenerPorId(id);

            if (rolSeleccionado != null)
            {
                using (var frm = new FrmRolEditar(_rolBL, rolSeleccionado))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        CargarGrilla();
                    }
                }
            }
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (dgvRoles.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvRoles.CurrentRow.Cells["Id"].Value);
            string nombre = dgvRoles.CurrentRow.Cells["NombreRol"].Value.ToString();

            var confirm = MessageBox.Show($"¿Desea eliminar el rol '{nombre}'?", "Confirmar",
                                          MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _rolBL.Eliminar(id);
                    CargarGrilla();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e) => this.Close();
    }
}