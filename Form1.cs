using System;
using System.Windows.Forms;
using InventarioApp.Controllers;
using InventarioApp.Models;

namespace InventarioApp
{
    public partial class Form1 : Form
    {
        private readonly InsumoController insumoController = new InsumoController();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarInsumos();
        }

        // ✅ Cargar los insumos al DataGridView
        private void CargarInsumos()
        {
            var lista = insumoController.ObtenerInsumos();
            dgvProductos.DataSource = lista;
        }

        // ✅ Botón GUARDAR / AGREGAR
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var insumo = new Insumo
                {
                    Nombre = txtNombre.Text,
                    CantidadActual = decimal.Parse(txtCantidad.Text),
                    CantidadMinima = decimal.Parse(txtPrecio.Text)
                };

                insumoController.InsertarInsumo(insumo);
                MessageBox.Show("✅ Insumo guardado correctamente.");
                CargarInsumos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error al guardar: " + ex.Message);
            }
        }

        // ✅ Botón ACTUALIZAR
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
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

        // ✅ Botón ELIMINAR
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtId.Text);
                insumoController.EliminarInsumo(id);
                MessageBox.Show("🗑️ Insumo eliminado correctamente.");
                CargarInsumos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error al eliminar: " + ex.Message);
            }
        }

        // ✅ Botón LIMPIAR
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        // ✅ Método para limpiar los campos
        private void LimpiarCampos()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();
        }

        // ✅ Cuando haces clic en una fila, llena los campos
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
    }
}
