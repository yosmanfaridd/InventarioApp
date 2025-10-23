namespace InventarioApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblMinima;
        private System.Windows.Forms.TextBox txtPrecio; // Cantidad mínima
        private System.Windows.Forms.Label lblActual;
        private System.Windows.Forms.TextBox txtCantidad; // Cantidad actual
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.DataGridView dgvProductos;

        // 🔍 Controles del buscador
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblId = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblMinima = new System.Windows.Forms.Label();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.lblActual = new System.Windows.Forms.Label();
            this.txtCantidad = new System.Windows.Forms.TextBox();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.dgvProductos = new System.Windows.Forms.DataGridView();

            // 🔍 Búsqueda
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
            this.SuspendLayout();

            // lblId
            this.lblId.AutoSize = true;
            this.lblId.Location = new System.Drawing.Point(30, 20);
            this.lblId.Text = "ID:";

            // txtId
            this.txtId.Location = new System.Drawing.Point(150, 20);
            this.txtId.Size = new System.Drawing.Size(180, 23);

            // lblNombre
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(30, 60);
            this.lblNombre.Text = "Nombre:";

            // txtNombre
            this.txtNombre.Location = new System.Drawing.Point(150, 60);
            this.txtNombre.Size = new System.Drawing.Size(180, 23);

            // lblMinima
            this.lblMinima.AutoSize = true;
            this.lblMinima.Location = new System.Drawing.Point(30, 100);
            this.lblMinima.Text = "Cantidad mínima:";

            // txtPrecio
            this.txtPrecio.Location = new System.Drawing.Point(150, 100);
            this.txtPrecio.Size = new System.Drawing.Size(180, 23);

            // lblActual
            this.lblActual.AutoSize = true;
            this.lblActual.Location = new System.Drawing.Point(30, 140);
            this.lblActual.Text = "Cantidad actual:";

            // txtCantidad
            this.txtCantidad.Location = new System.Drawing.Point(150, 140);
            this.txtCantidad.Size = new System.Drawing.Size(180, 23);

            // btnAgregar
            this.btnAgregar.Location = new System.Drawing.Point(30, 190);
            this.btnAgregar.Size = new System.Drawing.Size(90, 35);
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);

            // btnActualizar
            this.btnActualizar.Location = new System.Drawing.Point(130, 190);
            this.btnActualizar.Size = new System.Drawing.Size(90, 35);
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);

            // btnEliminar
            this.btnEliminar.Location = new System.Drawing.Point(230, 190);
            this.btnEliminar.Size = new System.Drawing.Size(90, 35);
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            // btnLimpiar
            this.btnLimpiar.Location = new System.Drawing.Point(330, 190);
            this.btnLimpiar.Size = new System.Drawing.Size(90, 35);
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);

            // 🔍 lblBuscar
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(30, 240);
            this.lblBuscar.Text = "Buscar:";

            // 🔍 txtBuscar
            this.txtBuscar.Location = new System.Drawing.Point(90, 237);
            this.txtBuscar.Size = new System.Drawing.Size(180, 23);

            // 🔍 btnBuscar
            this.btnBuscar.Location = new System.Drawing.Point(280, 235);
            this.btnBuscar.Size = new System.Drawing.Size(75, 27);
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);

            // dgvProductos
            this.dgvProductos.Location = new System.Drawing.Point(30, 270);
            this.dgvProductos.Size = new System.Drawing.Size(500, 200);
            this.dgvProductos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProductos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProductos.MultiSelect = false;
            this.dgvProductos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProductos_CellClick);

            // Form1
            this.ClientSize = new System.Drawing.Size(580, 520);
            this.Controls.Add(this.lblId);
            this.Controls.Add(this.txtId);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblMinima);
            this.Controls.Add(this.txtPrecio);
            this.Controls.Add(this.lblActual);
            this.Controls.Add(this.txtCantidad);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.lblBuscar);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.dgvProductos);
            this.Text = "Gestión de Insumos";
            this.Load += new System.EventHandler(this.Form1_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
