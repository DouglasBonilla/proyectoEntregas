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
            // Inicializamos la lógica de negocio con su respectivo DAL
            _clienteBL = new ClienteBL(new ClienteDAL());
            CargarGrilla();
        }

        private void CargarGrilla()
        {
            try
            {
                // Obtenemos la lista desde la capa de negocio
                dgvClientes.DataSource = _clienteBL.Listar();

                // Ocultamos la columna Id para que no estorbe al usuario
                if (dgvClientes.Columns["Id"] != null)
                    dgvClientes.Columns["Id"].Visible = false;

                // Ajustamos las columnas para que llenen el espacio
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
                    CargarGrilla(); // Refrescamos la lista si se guardó con éxito
                }
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            // Verificamos que haya una fila seleccionada
            if (dgvClientes.CurrentRow == null)
            {
                MessageBox.Show("Por favor, seleccione un cliente de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtenemos el objeto completo de la fila seleccionada
            // Nota: El DataGridView mapea las propiedades de la entidad Cliente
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