using System;
using System.Windows.Forms;
using SistemaEntregas.Datos.MetodosDAL;
using SistemaEntregas.Negocio.Validaciones;
using SistemaEntregas.Negocio.InterfacesBL;

namespace SistemaEntregas.WinForms.RepartidorView
{
    public partial class FrmRepartidorLista : Form
    {
        private readonly IRepartidorBL _repartidorBL;

        public FrmRepartidorLista()
        {
            InitializeComponent();
            // Inyección manual de dependencias
            _repartidorBL = new RepartidorBL(new RepartidorDAL());
            CargarGrilla();
        }

        private void CargarGrilla()
        {
            try
            {
                // Traemos la lista de la base de datos
                var lista = _repartidorBL.Listar();
                dgvRepartidores.DataSource = lista;

                // Configuración estética de la grilla
                if (dgvRepartidores.Columns["Id"] != null)
                    dgvRepartidores.Columns["Id"].Visible = false;

                // Ajustamos los encabezados para que se vean bien
                if (dgvRepartidores.Columns["PlacaVehiculo"] != null)
                    dgvRepartidores.Columns["PlacaVehiculo"].HeaderText = "Matrícula";

                dgvRepartidores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar repartidores: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmRepartidorEditar(_repartidorBL))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CargarGrilla();
                }
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvRepartidores.CurrentRow == null)
            {
                MessageBox.Show("Por favor, seleccione un repartidor.");
                return;
            }

            int id = Convert.ToInt32(dgvRepartidores.CurrentRow.Cells["Id"].Value);
            var repartidor = _repartidorBL.ObtenerPorId(id);

            if (repartidor != null)
            {
                using (var frm = new FrmRepartidorEditar(_repartidorBL, repartidor))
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
            if (dgvRepartidores.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvRepartidores.CurrentRow.Cells["Id"].Value);
            string nombre = dgvRepartidores.CurrentRow.Cells["Nombre"].Value.ToString();

            var resultado = MessageBox.Show($"¿Desea eliminar al repartidor {nombre}?", "Confirmar",
                                           MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    _repartidorBL.Eliminar(id);
                    CargarGrilla();
                    MessageBox.Show("Repartidor eliminado correctamente.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e) => this.Close();

    }
}