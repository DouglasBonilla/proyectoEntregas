using SistemaEntregas.Datos.MetodosDAL;
using SistemaEntregas.Entidades;
using SistemaEntregas.Negocio;
using SistemaEntregas.Negocio.Validaciones;
using System;
using System.Windows.Forms;

namespace SistemaEntregas.WinForms.RutaView
{
    public partial class FrmRutaEditar : Form
    {
        
        private readonly RutaBL _rutaBL = new RutaBL(new RutaDAL());
        private readonly PaqueteBL _paqueteBL = new PaqueteBL(new PaqueteDAL());
        private readonly RepartidorBL _repartidorBL = new RepartidorBL(new RepartidorDAL());
        private readonly DetalleRutaBL _detalleBL = new DetalleRutaBL(new DetalleRutaDAL());

        private Ruta _ruta;

        // Constructor para NUEVO
        public FrmRutaEditar()
        {
            InitializeComponent();
            _ruta = new Ruta();
            this.Text = "Nueva Ruta de Entrega";
            CargarCatalogos();
            CargarRepartidores();
        }

        // Constructor para EDITAR
        public FrmRutaEditar(Ruta rutaExistente)
        {
            InitializeComponent();
            _ruta = rutaExistente;
            this.Text = "Modificar Ruta #" + _ruta.Id;
            CargarCatalogos();
            CargarRepartidores();
        }

        private void FrmRutaEditar_Load(object sender, EventArgs e)
        {
            CargarCatalogos();
            if (_ruta.Id != 0)
            {
                MapearDatosAPantalla();
            }
        }
        private void CargarRepartidores()
        {
            
            RepartidorBL repartidorBL = new RepartidorBL(new RepartidorDAL());

            var dt = repartidorBL.ListarDisponibles();

           
            cmbRepartidor.DisplayMember = "NombreCompleto"; 
            cmbRepartidor.ValueMember = "Id";              
            cmbRepartidor.DataSource = dt;
        }


        private void CargarCatalogos()
        {
            //// Cargar Repartidores
            //cmbRepartidor.DataSource = _repartidorBL.Listar();
            //cmbRepartidor.DisplayMember = "NombreCompleto";
            //cmbRepartidor.ValueMember = "Id";

            // Cargar Departamentos
            string[] deptos = { "San Salvador", "Santa Ana", "San Miguel", "La Libertad", "Sonsonate",
                                "Ahuachapán", "La Paz", "Usulután", "Cuscatlán", "Chalatenango",
                                "Cabañas", "San Vicente", "Morazán", "La Unión" };
            cmbDepartamento.DataSource = deptos;
            cmbDepartamento.SelectedIndex = -1; 
        }

        private void MapearDatosAPantalla()
        {
            dtpFecha.Value = _ruta.FechaRuta;
            cmbRepartidor.SelectedValue = _ruta.RepartidorId;
            cmbDepartamento.SelectedItem = _ruta.Departamento;
            txtGoogleMaps.Text = _ruta.EnlaceGoogleMaps;

            // Si es edición, cargamos los paquetes que ya pertenecen a esta ruta
            dgvPaquetesDisponibles.DataSource = _detalleBL.ListarPorRuta(_ruta.Id);
        }

        //Filtra paquetes disponibles al cambiar departamento
        private void cmbDepartamento_SelectedIndexChanged(object sender, EventArgs e)
        {
          
            if (_ruta.Id == 0 && cmbDepartamento.SelectedItem != null)
            {
                string depto = cmbDepartamento.SelectedItem.ToString();
             
                dgvPaquetesDisponibles.DataSource = _paqueteBL.ListarPendientesPorDepartamento(depto);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
              
                if (cmbRepartidor.SelectedValue == null) throw new Exception("Seleccione un repartidor.");
                if (cmbDepartamento.SelectedItem == null) throw new Exception("Seleccione un departamento.");
                if (dgvPaquetesDisponibles.Rows.Count == 0) throw new Exception("No hay paquetes en la lista para esta ruta.");

               
                _ruta.FechaRuta = dtpFecha.Value;
                _ruta.RepartidorId = (int)cmbRepartidor.SelectedValue;
                _ruta.Departamento = cmbDepartamento.SelectedItem.ToString();
                _ruta.EnlaceGoogleMaps = txtGoogleMaps.Text.Trim();

                int idRutaActual;

               
                if (_ruta.Id == 0)
                {
                    idRutaActual = _rutaBL.Guardar(_ruta); 
                }
                else
                {
                    _rutaBL.Editar(_ruta);
                    idRutaActual = _ruta.Id;
                   
                }

               
                if (_ruta.Id == 0)
                {
                    int orden = 1;
                    foreach (DataGridViewRow fila in dgvPaquetesDisponibles.Rows)
                    {
                        if (fila.Cells["Id"].Value != null)
                        {
                            int pId = Convert.ToInt32(fila.Cells["Id"].Value);

                           
                            DetalleRuta det = new DetalleRuta
                            {
                                RutaId = idRutaActual,
                                PaqueteId = pId,
                                OrdenEntrega = orden
                            };
                            _detalleBL.Guardar(det);

                            // Cambiar estado del paquete
                            _paqueteBL.ActualizarEstado(pId, "En Ruta");

                            orden++;
                        }
                    }
                }

                MessageBox.Show("Ruta procesada con éxito", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e) => this.Close();
    }
}