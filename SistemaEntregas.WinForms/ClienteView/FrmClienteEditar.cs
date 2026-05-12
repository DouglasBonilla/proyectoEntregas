using System;
using System.Windows.Forms;
using SistemaEntregas.Negocio.InterfacesBL;
using SistemaEntregas.Entidades;

namespace SistemaEntregas.WinForms.ClienteView // <--- USA ESTE EXACTAMENTE
{
    public partial class FrmClienteEditar : Form
    {
        private readonly IClienteBL _clienteBL;
        // Usamos el nombre completo para evitar el error CS0118 (Confusión con la carpeta)
        private SistemaEntregas.Entidades.Cliente _cliente;

        public FrmClienteEditar(IClienteBL clienteBL)
        {
            InitializeComponent();
            _clienteBL = clienteBL;
            _cliente = new SistemaEntregas.Entidades.Cliente();
            this.Text = "Nuevo Cliente";
        }

        public FrmClienteEditar(IClienteBL clienteBL, SistemaEntregas.Entidades.Cliente clienteExistente)
        {
            InitializeComponent();
            _clienteBL = clienteBL;
            _cliente = clienteExistente;
            this.Text = "Editar Cliente";
            CargarDatosEnPantalla();
        }

        private void CargarDatosEnPantalla()
        {
            txtNombre.Text = _cliente.Nombre;
            txtApellido.Text = _cliente.Apellido;
            txtTelefono.Text = _cliente.Telefono;
            txtCorreo.Text = _cliente.Correo;
            txtDireccion.Text = _cliente.Direccion;
        }


        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            try
            {
                _cliente.Nombre = txtNombre.Text.Trim();
                _cliente.Apellido = txtApellido.Text.Trim();
                _cliente.Telefono = txtTelefono.Text.Trim();
                _cliente.Correo = txtCorreo.Text.Trim();
                _cliente.Direccion = txtDireccion.Text.Trim();

                if (_cliente.Id == 0)
                    _clienteBL.Guardar(_cliente);
                else
                    _clienteBL.Editar(_cliente);

                MessageBox.Show("Guardado con éxito");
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
            this.Close();
        }
    }
}