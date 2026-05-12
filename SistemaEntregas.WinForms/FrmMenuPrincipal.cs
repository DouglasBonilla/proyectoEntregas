using SistemaEntregas.Entidades;
using SistemaEntregas.WinForms.ClienteView;
using SistemaEntregas.WinForms.HistorialRutaView;
using SistemaEntregas.WinForms.PaqueteView;
using SistemaEntregas.WinForms.RepartidorView;
using SistemaEntregas.WinForms.Rol;
using SistemaEntregas.WinForms.Rol;
using SistemaEntregas.WinForms.RutaView;

// Importamos los Namespaces donde están tus carpetas de Vistas
using SistemaEntregas.WinForms.UsuarioView;
using System;
using System.Windows.Forms;

namespace SistemaEntregas.WinForms
{
    public partial class FrmMenuPrincipal : Form
    {
        private readonly Usuario _usuarioSesion;

        public FrmMenuPrincipal(Usuario usuario)
        {
            InitializeComponent();
            _usuarioSesion = usuario;

            // Mostramos info en la barra de estado si tienes un Label llamado lblEstado
            lblEstado.Text = $"Conectado como: {_usuarioSesion.NombreCompleto} ({_usuarioSesion.NombreRol})";
        }

        private void ConfigurarPermisos()
        {
            // Si no es Administrador, desactivamos botones sensibles
            if (_usuarioSesion.NombreRol != "Administrador")
            {
                btnUsuarios.Enabled = false;
                btnRoles.Enabled = false;
            }
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            try
            {
                using FrmUsuarioLista frm = new FrmUsuarioLista();
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir Usuarios: " + ex.Message);
            }
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            try
            {
                // Ajusta el nombre si tu formulario se llama diferente
                using FrmClienteLista frm = new FrmClienteLista();
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir Clientes: " + ex.Message);
            }
        }

        private void btnRoles_Click(object sender, EventArgs e)
        {
            try
            {
                using FrmRolLista frm = new FrmRolLista();
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir Roles: " + ex.Message);
            }
        }

        private void btnRepartidores_Click(object sender, EventArgs e)
        {
            try
            {
                using FrmRepartidorLista frm = new FrmRepartidorLista();
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir Repartidores: " + ex.Message);
            }
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRuta_Click(object sender, EventArgs e)
        {
            try
            {
                using FrmRutaListar frm = new FrmRutaListar();
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir Rutas: " + ex.Message);
            }
        }

        private void btnHistorialRuta_Click(object sender, EventArgs e)
        {
            try
            {
                using FrmHistorialLista frm = new FrmHistorialLista();
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir Repartidores: " + ex.Message);
            }
        }

        private void btnPaquete_Click(object sender, EventArgs e)
        {
            try
            {
                using FrmPaqueteLista frm = new FrmPaqueteLista();
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir Repartidores: " + ex.Message);
            }
        }
    }
}