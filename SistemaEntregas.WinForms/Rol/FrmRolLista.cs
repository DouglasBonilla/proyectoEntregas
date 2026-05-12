using System;
using System.Windows.Forms;
using SistemaEntregas.Datos.MetodosDAL; // Para el RolDAL
using SistemaEntregas.Negocio.Validaciones; // Para el RolBL
using SistemaEntregas.Negocio.InterfacesBL;
using SistemaEntregas.Entidades;

namespace SistemaEntregas.WinForms.Rol
{
    public partial class FrmRolLista : Form
    {
        // 1. Declaramos la interfaz de la lógica de negocio
        private readonly IRolBL _rolBL;

        public FrmRolLista()
        {
            InitializeComponent();

            // 2. Inicializamos las capas (Inyección de dependencias manual)
            // Esto conecta UI -> BL -> DAL
            _rolBL = new RolBL(new RolDAL());

            CargarGrilla();
        }

        // 3. Método para llenar el DataGridView
        private void CargarGrilla()
        {
            try
            {
                dgvRoles.DataSource = _rolBL.Listar();

                // Ocultamos la columna ID para que se vea más limpio
                if (dgvRoles.Columns["Id"] != null)
                    dgvRoles.Columns["Id"].Visible = false;

                // Opcional: Ajustar el ancho de las columnas
                dgvRoles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la lista: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevo_Click_1(object sender, EventArgs e)
        {
            // Pasamos el _rolBL para que el otro form pueda guardar
            using (var frm = new FrmRolEditar(_rolBL))
            {
                // Si el usuario guardó con éxito (DialogResult.OK)
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CargarGrilla(); // Refrescamos la tabla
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

            // Obtenemos el ID de la fila seleccionada
            int id = Convert.ToInt32(dgvRoles.CurrentRow.Cells["Id"].Value);

            // Buscamos el objeto completo en la base de datos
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