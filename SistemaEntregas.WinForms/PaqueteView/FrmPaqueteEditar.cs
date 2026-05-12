using SistemaEntregas.Datos.MetodosDAL;
using SistemaEntregas.Entidades;
using SistemaEntregas.Negocio;
using SistemaEntregas.Negocio.Validaciones;
using System;
using System.Windows.Forms;

namespace SistemaEntregas.WinForms.PaqueteView
{
    public partial class FrmPaqueteEditar : Form
    {
        private readonly PaqueteBL _paqueteBL = new PaqueteBL(new PaqueteDAL());
        private readonly ClienteBL _clienteBL = new ClienteBL(new ClienteDAL());
        private Paquete _paquete;

        // Constructor para NUEVO
        public FrmPaqueteEditar()
        {
            InitializeComponent();
            _paquete = new Paquete();
            txtEstado.Text = "Pendiente"; // Valor inicial
            txtEstado.Enabled = false;   // No se edita manualmente
            CargarCatalogos();
            MapearObjetoAPantalla();
            CargarClientes();
        }

        // Constructor para EDITAR
        public FrmPaqueteEditar(Paquete paquete)
        {
            InitializeComponent();
            _paquete = paquete;
            CargarCatalogos();
            MapearObjetoAPantalla();
            CargarClientes();
        }

        private void FrmPaqueteEditar_Load(object sender, EventArgs e)
        {
            CargarCatalogos();
            if (_paquete.Id != 0) MapearObjetoAPantalla();
        }
        private void CargarClientes()
        {
            // 1. Obtener los datos
            var dt = _clienteBL.Listar();

            // 2. Configurar qué se muestra y qué se guarda
            cmbCliente.DisplayMember = "NombreCompleto"; // Debe existir en el SELECT de SQL
            cmbCliente.ValueMember = "Id";

            // 3. Al final asignar la fuente de datos
            cmbCliente.DataSource = dt;
        }

        private void CargarCatalogos()
        {
            //// Cargar Clientes
            //cmbCliente.DataSource = _clienteBL.Listar();
            //cmbCliente.DisplayMember = "NombreCompleto";
            //cmbCliente.ValueMember = "Id";

            // Cargar Departamentos de El Salvador
            string[] deptos = { "San Salvador", "La Libertad", "Santa Ana", "San Miguel", "Sonsonate",
                                "Ahuachapán", "La Paz", "Usulután", "Cuscatlán", "Chalatenango",
                                "Cabañas", "San Vicente", "Morazán", "La Unión" };
            cmbDepartamento.DataSource = deptos;
        }

        private void MapearObjetoAPantalla()
        {
            txtCodigo.Text = _paquete.Codigo;
            txtDescripcion.Text = _paquete.Descripcion;
            txtLatitud.Text = _paquete.Latitud.ToString();
            txtLongitud.Text = _paquete.Longitud.ToString();
            txtEstado.Text = _paquete.Estado;
            cmbCliente.SelectedValue = _paquete.ClienteId;
            cmbDepartamento.SelectedItem = _paquete.Departamento;
        }



        // Evento opcional para que los cuadros de Latitud/Longitud solo acepten números y punto
        private void txtSoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.') && (e.KeyChar != '-'))
            {
                e.Handled = true;
            }
            // Solo un punto decimal
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Validaciones básicas
                if (string.IsNullOrWhiteSpace(txtCodigo.Text)) throw new Exception("El código es obligatorio.");

                // 2. Llenar objeto
                _paquete.Codigo = txtCodigo.Text.Trim();
                _paquete.Descripcion = txtDescripcion.Text.Trim();
                _paquete.ClienteId = (int)cmbCliente.SelectedValue;
                _paquete.Departamento = cmbDepartamento.SelectedItem.ToString();
                _paquete.Estado = txtEstado.Text;

                // Conversión de coordenadas
                _paquete.Latitud = decimal.Parse(txtLatitud.Text);
                _paquete.Longitud = decimal.Parse(txtLongitud.Text);

                // 3. Guardar o Editar
                if (_paquete.Id == 0)
                    _paqueteBL.Guardar(_paquete);
                else
                    _paqueteBL.Editar(_paquete);

                MessageBox.Show("¡Paquete guardado con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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