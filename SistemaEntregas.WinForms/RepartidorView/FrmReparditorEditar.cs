using System;
using System.Windows.Forms;
using SistemaEntregas.Negocio.InterfacesBL;
using SistemaEntregas.Entidades;

namespace SistemaEntregas.WinForms.RepartidorView
{
    public partial class FrmRepartidorEditar : Form
    {
        private readonly IRepartidorBL _repartidorBL;
        private SistemaEntregas.Entidades.Repartidor _repartidor;

        public FrmRepartidorEditar(IRepartidorBL repartidorBL)
        {
            InitializeComponent();
            _repartidorBL = repartidorBL;
            _repartidor = new SistemaEntregas.Entidades.Repartidor();
            this.Text = "Nuevo Repartidor";
        }

        public FrmRepartidorEditar(IRepartidorBL repartidorBL, SistemaEntregas.Entidades.Repartidor repartidorExistente)
        {
            InitializeComponent();
            _repartidorBL = repartidorBL;
            _repartidor = repartidorExistente;
            this.Text = "Editar Repartidor";
            CargarDatosEnPantalla();
        }

        private void CargarDatosEnPantalla()
        {
            txtNombre.Text = _repartidor.Nombre;
            txtApellido.Text = _repartidor.Apellido;
            txtTelefono.Text = _repartidor.Telefono;
            txtVehiculo.Text = _repartidor.Vehiculo;
            txtMatricula.Text = _repartidor.Matricula;
            chkActivo.Checked = _repartidor.Activo;
        }


        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Mapeo de campos
                _repartidor.Nombre = txtNombre.Text.Trim();
                _repartidor.Apellido = txtApellido.Text.Trim();
                _repartidor.Telefono = txtTelefono.Text.Trim();
                _repartidor.Vehiculo = txtVehiculo.Text.Trim();
                _repartidor.Matricula = txtMatricula.Text.Trim();
                _repartidor.Activo = chkActivo.Checked;

                if (_repartidor.Id == 0)
                    _repartidorBL.Guardar(_repartidor);
                else
                    _repartidorBL.Editar(_repartidor);

                MessageBox.Show("Repartidor guardado con éxito.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}