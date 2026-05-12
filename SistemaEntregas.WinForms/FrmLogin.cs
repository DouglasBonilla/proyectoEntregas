using System;
using System.Windows.Forms;
using SistemaEntregas.Negocio.InterfacesBL;
using SistemaEntregas.Negocio.Validaciones;
using SistemaEntregas.Datos.MetodosDAL;
using SistemaEntregas.Entidades;

namespace SistemaEntregas.WinForms
{
    public partial class FrmLogin : Form
    {
        private readonly IUsuarioBL _usuarioBL;

        public FrmLogin()
        {
            InitializeComponent();
            
            _usuarioBL = new UsuarioBL(new UsuarioDAL());
        }



        private void btnEntrar_Click(object sender, EventArgs e)
        {
            try
            {
                string user = txtUsuario.Text.Trim();
                string pass = txtClave.Text.Trim();

               
                if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
                {
                    MessageBox.Show("Debe ingresar usuario y contraseña.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

               
                Usuario? usuarioLogueado = _usuarioBL.Login(user, pass);

                if (usuarioLogueado != null)
                {
                   
                    MessageBox.Show($"Bienvenido al sistema, {usuarioLogueado.NombreCompleto}", "Acceso Concedido", MessageBoxButtons.OK, MessageBoxIcon.Information);

                   
                    this.Hide();
                    FrmMenuPrincipal menu = new FrmMenuPrincipal(usuarioLogueado);
                    menu.ShowDialog();

                    this.Close(); 
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.", "Error de Acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtClave.Clear();
                    txtClave.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al iniciar sesión: " + ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}