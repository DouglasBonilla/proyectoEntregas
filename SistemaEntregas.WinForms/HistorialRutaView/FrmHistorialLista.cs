using System;
using System.Data;
using System.Windows.Forms;
using SistemaEntregas.Negocio;
using SistemaEntregas.Datos.MetodosDAL;

namespace SistemaEntregas.WinForms.HistorialRutaView
{
    public partial class FrmHistorialLista : Form
    {
        private readonly HistorialRutaBL _historialBL = new HistorialRutaBL(new HistorialRutaDAL());
        private DataTable _dtHistorialCompleto;

        public FrmHistorialLista()
        {
            InitializeComponent();
            CargarDatos();
        }

        private void FrmHistorialLista_Load(object sender, EventArgs e)
        {
            // Configuramos los pickers para que por defecto muestren el mes actual
            dtpDesde.Value = DateTime.Now.AddMonths(-1);
            dtpHasta.Value = DateTime.Now;

            CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                
                _dtHistorialCompleto = _historialBL.ListarTodo();
                dgvHistorial.DataSource = _dtHistorialCompleto;
                FormatearGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void FormatearGrid()
        {
            if (dgvHistorial.Columns.Count > 0)
            {
               
                string[] ocultar = { "Id", "RepartidorId", "EnlaceGoogleMaps", "Observaciones" };
                foreach (string col in ocultar)
                    if (dgvHistorial.Columns.Contains(col)) dgvHistorial.Columns[col].Visible = false;

                // Nombres legibles
                dgvHistorial.Columns["RutaId"].HeaderText = "N° Ruta";
                dgvHistorial.Columns["NombreCompleto"].HeaderText = "Repartidor";
                dgvHistorial.Columns["FechaCierre"].HeaderText = "Finalizada el";
                dgvHistorial.Columns["TotalEntregados"].HeaderText = "Entregas OK";
                dgvHistorial.Columns["TotalDevueltos"].HeaderText = "Devoluciones";

                dgvHistorial.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            if (_dtHistorialCompleto == null) return;

            try
            {
               
                string filtro = string.Format("FechaCierre >= #{0}# AND FechaCierre <= #{1}#",
                                dtpDesde.Value.ToString("MM/dd/yyyy 00:00:00"),
                                dtpHasta.Value.ToString("MM/dd/yyyy 23:59:59"));

                _dtHistorialCompleto.DefaultView.RowFilter = filtro;

                this.Text = "Historial de Rutas - Encontrados: " + dgvHistorial.Rows.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al filtrar: " + ex.Message);
            }
        }

        private void btnLimpiarFiltro_Click(object sender, EventArgs e)
        {
            _dtHistorialCompleto.DefaultView.RowFilter = string.Empty;
            dtpDesde.Value = DateTime.Now.AddMonths(-1);
            dtpHasta.Value = DateTime.Now;
        }

        private void btnCerrar_Click(object sender, EventArgs e) => this.Close();

        private void btnCancelar_Click(object sender, EventArgs e) => this.Close();
    }
}