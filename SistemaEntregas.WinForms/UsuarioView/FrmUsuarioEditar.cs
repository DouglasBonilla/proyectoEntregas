using System;
using System.Windows.Forms;
using SistemaEntregas.Negocio.InterfacesBL;
using SistemaEntregas.Negocio.Validaciones;
using SistemaEntregas.Datos.MetodosDAL;

namespace SistemaEntregas.WinForms.UsuarioView
{
    public partial class FrmUsuarioEditar : Form
    {
        private readonly IUsuarioBL _usuarioBL;
        private readonly IRolBL _rolBL;
        private SistemaEntregas.Entidades.Usuario _usuario;

        public FrmUsuarioEditar(IUsuarioBL usuarioBL)
        {
            InitializeComponent();
            _usuarioBL = usuarioBL;
            _rolBL = new RolBL(new RolDAL());
            _usuario = new SistemaEntregas.Entidades.Usuario();

            CargarComboRoles();
            this.Text = "Nuevo Usuario";
        }

        public FrmUsuarioEditar(IUsuarioBL usuarioBL, SistemaEntregas.Entidades.Usuario usuarioExistente)
        {
            InitializeComponent();
            _usuarioBL = usuarioBL;
            _rolBL = new RolBL(new RolDAL());
            _usuario = usuarioExistente;

            CargarComboRoles();
            CargarDatosEnPantalla();
            this.Text = "Editar Usuario";
        }

        private void CargarComboRoles()
        {
            try
            {
                var roles = _rolBL.Listar();
                cmbRoles.DataSource = roles;
                cmbRoles.DisplayMember = "NombreRol";
                cmbRoles.ValueMember = "Id";
                cmbRoles.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar roles: " + ex.Message);
            }
        }

        private void CargarDatosEnPantalla()
        {
            txtNombreUsuario.Text = _usuario.NombreUsuario;
            txtClave.Text = _usuario.Clave;
            txtNombreCompleto.Text = _usuario.NombreCompleto; // Nuevo campo agregado
            cmbRoles.SelectedValue = _usuario.RolId;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Llenamos el objeto usuario con los datos de los controles
                bool esNuevo = (_usuario.Id == 0);
                bool actualizarPass = !string.IsNullOrWhiteSpace(txtClave.Text);

                _usuario.NombreUsuario = txtNombreUsuario.Text.Trim();
                _usuario.NombreCompleto = txtNombreCompleto.Text.Trim();
                _usuario.RolId = (int)cmbRoles.SelectedValue;

                if (actualizarPass)
                {
                    _usuario.Clave = txtClave.Text;
                }

                // 2. Llamamos a la lógica de negocio
                if (esNuevo)
                {
                    _usuarioBL.Guardar(_usuario);
                }
                else
                {
                    _usuarioBL.Editar(_usuario, actualizarPass);
                }

                // 3. LA ALERTA Y EL CIERRE (Esto es lo que te faltaba)
                MessageBox.Show("Usuario guardado correctamente", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 4. Indicamos que la operación fue exitosa y cerramos
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e) => this.Close();
    }
}