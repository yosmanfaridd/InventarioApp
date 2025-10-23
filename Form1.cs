using System;
using System.Windows.Forms;
using InventarioApp.Controllers;
using InventarioApp.Models;
using System.Linq;

namespace InventarioApp
{
    public partial class Form1 : Form
    {
        private readonly InsumoController insumoController = new InsumoController();
        private readonly ErrorProvider errorProvider = new ErrorProvider();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarInsumos();
        }

        private void CargarInsumos()
        {
            try
            {
                var lista = insumoController.ObtenerInsumos();
                dgvProductos.DataSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show("⚠️ Error al cargar los insumos: " + ex.Message);
            }
        }

        private bool ValidarCampos()
        {
            bool valido = true;
            errorProvider.Clear();

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errorProvider.SetError(txtNombre, "El nombre no puede estar vacío");
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(txtCantidad.Text) || !decimal.TryParse(txtCantidad.Text, out _))
            {
                errorProvider.SetError(txtCantidad, "Ingrese una cantidad válida");
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(txtPrecio.Text) || !decimal.TryParse(txtPrecio.Text, out _))
            {
                errorProvider.SetError(txtPrecio, "Ingrese una cantidad mínima válida");
                valido = false;
            }

            return valido;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarCampos()) return;

                var insumo = new Insumo
                {
                    Nombre = txtNombre.Text,
                    CantidadActual = decimal.Parse(txtCantidad.Text),
                    CantidadMinima = decimal.Parse(txtPrecio.Text)
                };

                insumoController.InsertarInsumo(insumo);
                MessageBox.Show("✅ Insumo agregado correctamente.");
                CargarInsumos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error al guardar: " + ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtId.Text))
                {
                    MessageBox.Show("⚠️ Selecciona un insumo antes de actualizar.");
                    return;
                }

                if (!ValidarCampos()) return;

                var insumo = new Insumo
                {
                    IdInsumo = int.Parse(txtId.Text),
                    Nombre = txtNombre.Text,
                    CantidadActual = decimal.Parse(txtCantidad.Text),
                    CantidadMinima = decimal.Parse(txtPrecio.Text)
                };

                insumoController.ActualizarInsumo(insumo);
                MessageBox.Show("✏️ Insumo actualizado correctamente.");
                CargarInsumos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error al actualizar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtId.Text))
                {
                    MessageBox.Show("⚠️ Selecciona un insumo antes de eliminar.");
                    return;
                }

                int id = int.Parse(txtId.Text);
                var confirm = MessageBox.Show("¿Seguro que deseas eliminar este insumo?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    insumoController.EliminarInsumo(id);
                    MessageBox.Show("🗑️ Insumo eliminado correctamente.");
                    CargarInsumos();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error al eliminar: " + ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            errorProvider.Clear();
        }

        private void LimpiarCampos()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();
            txtBuscar.Clear();
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtId.Text = dgvProductos.Rows[e.RowIndex].Cells["IdInsumo"].Value.ToString();
                txtNombre.Text = dgvProductos.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                txtCantidad.Text = dgvProductos.Rows[e.RowIndex].Cells["CantidadActual"].Value.ToString();
                txtPrecio.Text = dgvProductos.Rows[e.RowIndex].Cells["CantidadMinima"].Value.ToString();
            }
        }

        // 🔍 Buscar insumo por nombre
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string texto = txtBuscar.Text.Trim();

            if (string.IsNullOrEmpty(texto))
            {
                CargarInsumos();
                return;
            }

            var lista = insumoController.ObtenerInsumos();
            var filtrada = lista.Where(i => i.Nombre.ToLower().Contains(texto.ToLower())).ToList();

            dgvProductos.DataSource = filtrada;

            if (filtrada.Count == 0)
                MessageBox.Show("No se encontraron resultados.");
        }
    }
}
