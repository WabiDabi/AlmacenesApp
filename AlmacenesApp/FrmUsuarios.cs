using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entidades;
using LogicaNegocio;

namespace AlmacenesApp
{
    public partial class FrmUsuarios : Form
    {
        private Usuario _usuario;
        private UsuarioManejador _usuarioManejador;
        private DataTable _tablaUsuarios;
        private int _usuarioSeleccionadoId = 0;
        public FrmUsuarios(Usuario usuario)
        {
            InitializeComponent();
            _usuarioManejador = new UsuarioManejador();
            _usuario = usuario;
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmUsuarios_Load(object sender, EventArgs e)
        {
            CargarUsuarios();
            BtnAgregar.Enabled = false;
            BtnBorrar.Enabled = false;

            foreach (var permiso in _usuario.Permisos)
            {             

                if (permiso.NombreModulo.Equals("usuarios", StringComparison.OrdinalIgnoreCase))
                {
                    BtnAgregar.Enabled = !permiso.PermisoEscritura;
                    BtnBorrar.Enabled = !permiso.PermisoEscritura;
                }
            }
        }
        private void CargarUsuarios()
        {
            _tablaUsuarios = _usuarioManejador.ObtenerUsuarios();
            DtgUsuarios.DataSource = _tablaUsuarios;

            DtgUsuarios.Columns["Id"].HeaderText = "ID";
            DtgUsuarios.Columns["NombreUsuario"].HeaderText = "Usuario";
            DtgUsuarios.Columns["Email"].HeaderText = "Correo";
        }

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (_tablaUsuarios == null) return;
            string filtro = TxtBuscar.Text.Trim().ToLower();
            if(string.IsNullOrEmpty(filtro))
            {
                DtgUsuarios.DataSource = _tablaUsuarios;
            }
            else
            {
                DataView dv = new DataView(_tablaUsuarios);
                dv.RowFilter = $"NombreUsuario LIKE '%{filtro}%' OR Email LIKE '%{filtro}%'";
                DtgUsuarios.DataSource = dv;
            }
        }

        private void DtgUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) 
            {
                DataGridViewRow fila = DtgUsuarios.Rows[e.RowIndex];
                _usuarioSeleccionadoId = Convert.ToInt32(fila.Cells["Id"].Value);
            }
        }

        private void BtnBorrar_Click(object sender, EventArgs e)
        {
            if(_usuarioSeleccionadoId == 0)
            {
                MessageBox.Show("Seleccione un suario de la lista para borrar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var confirmar = MessageBox.Show("Está seguro de eliminar este usuario?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if(confirmar == DialogResult.Yes)
            {
                string resultado = _usuarioManejador.EliminarUsuario(_usuarioSeleccionadoId);
                MessageBox.Show(resultado,"Resultado",MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarUsuarios();
                _usuarioSeleccionadoId = 0;
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            TxtBuscar.Clear();
            DtgUsuarios.ClearSelection();
            _usuarioSeleccionadoId = 0;
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            FrmAgregarUsuario fau = new FrmAgregarUsuario();
            if(fau.ShowDialog() == DialogResult.OK)
            {
                CargarUsuarios();
            }
        }
    }
}
