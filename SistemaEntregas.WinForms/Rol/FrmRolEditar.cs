using System;
using System.Windows.Forms;
using SistemaEntregas.Negocio.InterfacesBL;

namespace SistemaEntregas.WinForms.Rol
{
    public partial class FrmRolEditar : Form
    {
        private readonly IRolBL _rolBL;
        // Especificamos el nombre completo de la clase para evitar el error CS0118
        private SistemaEntregas.Entidades.Rol _rol;

        // Constructor para NUEVO
        public FrmRolEditar(IRolBL rolBL)
        {
            InitializeComponent();
            _rolBL = rolBL;
            _rol = new SistemaEntregas.Entidades.Rol();
            this.Text = "Nuevo Rol";
        }

        // Constructor para EDITAR
        public FrmRolEditar(IRolBL rolBL, SistemaEntregas.Entidades.Rol rolExistente)
        {
            InitializeComponent();
            _rolBL = rolBL;
            _rol = rolExistente;
            this.Text = "Editar Rol";

            // Cargar el nombre en el TextBox
            txtNombreRol.Text = _rol.NombreRol;
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            try
            {
                _rol.NombreRol = txtNombreRol.Text.Trim();

                if (_rol.Id == 0)
                    _rolBL.Guardar(_rol);
                else
                    _rolBL.Editar(_rol);

                MessageBox.Show("Operación exitosa", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancelar_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}