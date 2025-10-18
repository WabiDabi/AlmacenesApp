using LogicaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlmacenesApp
{
    public partial class FrmAgregarUsuario : Form
    {
        private UsuarioManejador _usuarioManejador;
        public FrmAgregarUsuario()
        {
            InitializeComponent();
            _usuarioManejador = new UsuarioManejador();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string clave = txtClave.Text.Trim();
            string email = txtEmail.Text.Trim();

            if(string.IsNullOrEmpty(nombre)  || string.IsNullOrEmpty(clave))
            {
                MessageBox.Show($"Debe ingresar el nombre de usuario y contraseña", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string resultado = _usuarioManejador.AgregarUsuario(nombre, clave, email);
            if(resultado.StartsWith("Correcto"))
            {
                MessageBox.Show("Usuario agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(resultado, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
