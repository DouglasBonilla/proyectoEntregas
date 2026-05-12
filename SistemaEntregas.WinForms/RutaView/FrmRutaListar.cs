using SistemaEntregas.Datos.MetodosDAL;
using SistemaEntregas.Entidades;
using SistemaEntregas.Negocio;
using SistemaEntregas.Negocio.Validaciones;
using System;
using System.Data;
using System.Windows.Forms;

namespace SistemaEntregas.WinForms.RutaView
{
    public partial class FrmRutaListar : Form
    {
      
        private readonly RutaBL _rutaBL = new RutaBL(new RutaDAL());
        public FrmRutaListar()
        {
            InitializeComponent();
            
            if (dgvRutas != null)
            {
                dgvRutas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvRutas.MultiSelect = false;
                dgvRutas.ReadOnly = true;
            }
            RefrescarGrilla();
        }

        private void FrmRutaLista_Load(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        private void RefrescarGrilla()
        {
            try
            {
                dgvRutas.DataSource = _rutaBL.Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
        }


        private void btnNuevo_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmRutaEditar())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    RefrescarGrilla();
                }
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvRutas.CurrentRow != null)
            {
               
                int id = Convert.ToInt32(dgvRutas.CurrentRow.Cells["Id"].Value);

               
                Ruta rutaSeleccionada = new Ruta
                {
                    Id = id,
                    FechaRuta = Convert.ToDateTime(dgvRutas.CurrentRow.Cells["FechaRuta"].Value),
                    Departamento = dgvRutas.CurrentRow.Cells["Departamento"].Value.ToString(),
                    RepartidorId = Convert.ToInt32(dgvRutas.CurrentRow.Cells["RepartidorId"].Value),
                    EnlaceGoogleMaps = dgvRutas.CurrentRow.Cells["EnlaceGoogleMaps"].Value.ToString()
                };

                using (var frm = new FrmRutaEditar(rutaSeleccionada))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        RefrescarGrilla();
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor, seleccione una ruta de la lista.");
            }
        }

        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            if (dgvRutas.CurrentRow == null) return;

            var fila = dgvRutas.CurrentRow;
            int rutaId = (int)fila.Cells["Id"].Value;

            var confirmacion = MessageBox.Show("¿Está seguro de cerrar esta ruta? Esto moverá los datos al historial.",
                                              "Confirmar Cierre", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                   
                    HistorialRutaBL historialBL = new HistorialRutaBL(new HistorialRutaDAL());
                    DetalleRutaBL detalleBL = new DetalleRutaBL(new DetalleRutaDAL());

                  
                    DataTable dtDetalles = detalleBL.ListarPorRuta(rutaId);

                    int total = dtDetalles.Rows.Count;
                    int entregados = 0;
                    int devueltos = 0;

                    foreach (DataRow dRow in dtDetalles.Rows)
                    {
                        string estado = dRow["Estado"].ToString();
                        if (estado == "Entregado") entregados++;
                        else if (estado == "Devuelto") devueltos++;
                    }

                   
                    HIstorialRutas historial = new HIstorialRutas
                    {
                        RutaId = rutaId,
                        RepartidorId = (int)fila.Cells["RepartidorId"].Value,
                        Departamento = fila.Cells["Departamento"].Value.ToString(),
                        FechaRuta = Convert.ToDateTime(fila.Cells["FechaRuta"].Value),
                        FechaCierre = DateTime.Now,
                        TotalPaquetes = total,
                        TotalEntregados = entregados,
                        TotalDevueltos = devueltos,
                        EstadoRuta = "Finalizada",
                        EnlaceGoogleMaps = fila.Cells["EnlaceGoogleMaps"].Value.ToString(),
                        Observaciones = "Cierre automático de sistema"
                    };

                    historialBL.Guardar(historial);

                    
                    detalleBL.EliminarPorRuta(rutaId);

                    
                    _rutaBL.Eliminar(rutaId);

                    MessageBox.Show("Ruta finalizada con éxito y movida al historial.", "Éxito",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                    RefrescarGrilla();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al procesar el cierre: " + ex.Message);
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvRutas.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvRutas.CurrentRow.Cells["Id"].Value);
                if (MessageBox.Show("¿Está seguro de eliminar esta ruta?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _rutaBL.Eliminar(id);
                    RefrescarGrilla();
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e) => this.Close();
    }
}