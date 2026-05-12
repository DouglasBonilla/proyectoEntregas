using System;
using System.Windows.Forms;
using SistemaEntregas.Negocio.InterfacesBL;
using SistemaEntregas.Negocio.Validaciones; // Para UsuarioBL
using SistemaEntregas.Datos.MetodosDAL;    // Para UsuarioDAL

namespace SistemaEntregas.WinForms.UsuarioView
{
    public partial class FrmUsuarioLista : Form
    {
        private readonly IUsuarioBL _usuarioBL;

        public FrmUsuarioLista()
        {
            InitializeComponent();
            // Inicializamos la capa de negocio
            _usuarioBL = new UsuarioBL(new UsuarioDAL());
            CargarGrilla();
        }

        private void CargarGrilla()
        {
            try
            {
                // Obtenemos la lista de usuarios
                var usuarios = _usuarioBL.Listar();
                dgvUsuarios.DataSource = usuarios;

                // --- CONFIGURACIÓN DE COLUMNAS ---

                // Ocultamos los IDs que el usuario no necesita ver
                if (dgvUsuarios.Columns["Id"] != null) dgvUsuarios.Columns["Id"].Visible = false;
                if (dgvUsuarios.Columns["RolId"] != null) dgvUsuarios.Columns["RolId"].Visible = false;

                // CRÍTICO: Ocultamos la clave por seguridad
                if (dgvUsuarios.Columns["Clave"] != null) dgvUsuarios.Columns["Clave"].Visible = false;

                // Renombramos los encabezados para que se vean bien
                if (dgvUsuarios.Columns["NombreUsuario"] != null)
                    dgvUsuarios.Columns["NombreUsuario"].HeaderText = "Cuenta de Usuario";

                if (dgvUsuarios.Columns["NombreCompleto"] != null)
                    dgvUsuarios.Columns["NombreCompleto"].HeaderText = "Nombre Real";

                if (dgvUsuarios.Columns["NombreRol"] != null)
                    dgvUsuarios.Columns["NombreRol"].HeaderText = "Rol / Permisos";

                // Hacemos que las columnas ocupen todo el ancho disponible
                dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvUsuarios.MultiSelect = false;
                dgvUsuarios.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la lista de usuarios: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmUsuarioEditar(_usuarioBL))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CargarGrilla(); // Refrescar tras guardar
                }
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un usuario de la lista.");
                return;
            }

            // Obtenemos el ID del usuario seleccionado
            int id = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["Id"].Value);
            var usuario = _usuarioBL.ObtenerPorId(id);

            if (usuario != null)
            {
                using (var frm = new FrmUsuarioEditar(_usuarioBL, usuario))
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
            if (dgvUsuarios.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["Id"].Value);
            string nombre = dgvUsuarios.CurrentRow.Cells["NombreUsuario"].Value.ToString();

            var confirmar = MessageBox.Show($"¿Está seguro de eliminar al usuario '{nombre}'?",
                "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirmar == DialogResult.Yes)
            {
                try
                {
                    _usuarioBL.Eliminar(id);
                    CargarGrilla();
                    MessageBox.Show("Usuario eliminado con éxito.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e) => this.Close();
    }
}