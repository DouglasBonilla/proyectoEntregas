using System;
using System.Windows.Forms;
using SistemaEntregas.Datos.MetodosDAL;
using SistemaEntregas.Negocio.Validaciones;
using SistemaEntregas.Negocio.InterfacesBL;

namespace SistemaEntregas.WinForms.ClienteView
{
    public partial class FrmClienteLista : Form
    {
        private readonly IClienteBL _clienteBL;

        public FrmClienteLista()
        {
            InitializeComponent();
            
            _clienteBL = new ClienteBL(new ClienteDAL());
            CargarGrilla();
        }

        private void CargarGrilla()
        {
            try
            {
               
                dgvClientes.DataSource = _clienteBL.Listar();

              
                if (dgvClientes.Columns["Id"] != null)
                    dgvClientes.Columns["Id"].Visible = false;

           
                dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmClienteEditar(_clienteBL))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CargarGrilla(); 
                }
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            
            if (dgvClientes.CurrentRow == null)
            {
                MessageBox.Show("Por favor, seleccione un cliente de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            int id = Convert.ToInt32(dgvClientes.CurrentRow.Cells["Id"].Value);
            var clienteSeleccionado = _clienteBL.ObtenerPorId(id);

            if (clienteSeleccionado != null)
            {
                using (var frm = new FrmClienteEditar(_clienteBL, clienteSeleccionado))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        CargarGrilla();
                    }
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvClientes.CurrentRow.Cells["Id"].Value);
            string nombre = dgvClientes.CurrentRow.Cells["Nombre"].Value.ToString();
            string apellido = dgvClientes.CurrentRow.Cells["Apellido"].Value.ToString();

            var confirmacion = MessageBox.Show($"¿Está seguro de eliminar al cliente {nombre} {apellido}?",
                                              "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    _clienteBL.Eliminar(id);
                    CargarGrilla();
                    MessageBox.Show("Cliente eliminado con éxito.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRegresar_Click(object sender, EventArgs e) => this.Close();
    }
}