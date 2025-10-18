using Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LogicaNegocio;

namespace AlmacenesApp
{
    public partial class frmLogin : Form
    {
        private UsuarioManejador _usuarioManejador;


        public frmLogin()
        {
            InitializeComponent();
            _usuarioManejador = new UsuarioManejador();
        }
        private void BtnIngresar_Click_1(object sender, EventArgs e)
        {
            string usuario = TxtUsuario.Text;
            string clave = TxtPassword.Text;

            var resultado = _usuarioManejador.ValidarLogin(usuario, clave);

            if (resultado.EsValido)
            {
                MenuPrincipal menuPrincipal = new MenuPrincipal(resultado.UsuarioEncontrado);
                menuPrincipal.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show(resultado.Mensaje, "Error Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                TxtUsuario.Clear();
                TxtPassword.Clear();
                TxtUsuario.Focus();
            }
        }

        private void BtnSalir_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
