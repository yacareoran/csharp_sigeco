namespace CapaPresentacion
{
    partial class FrmCompras
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnIngresarNotasPedido = new System.Windows.Forms.Button();
            this.btnModificarNotaPedido = new System.Windows.Forms.Button();
            this.btnSeguimientoPedidos = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnSeguimientoExpedientes = new System.Windows.Forms.Button();
            this.btnGenerarExpediente = new System.Windows.Forms.Button();
            this.btnModificarPedidoCompras = new System.Windows.Forms.Button();
            this.btnModificarEncabezadoNotaPedido = new System.Windows.Forms.Button();
            this.btnNotasIngresadasModulo = new System.Windows.Forms.Button();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.txtSector = new System.Windows.Forms.TextBox();
            this.txtSectoresInternos = new System.Windows.Forms.TextBox();
            this.txtIdUsuario = new System.Windows.Forms.TextBox();
            this.txtLegajoUsuario = new System.Windows.Forms.TextBox();
            this.barraTituloRibbon1 = new CapaPresentacion.BarraTituloRibbon();
            this.panelContenedor = new System.Windows.Forms.Panel();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnIngresarNotasPedido
            // 
            this.btnIngresarNotasPedido.Location = new System.Drawing.Point(-1, 0);
            this.btnIngresarNotasPedido.Name = "btnIngresarNotasPedido";
            this.btnIngresarNotasPedido.Size = new System.Drawing.Size(148, 23);
            this.btnIngresarNotasPedido.TabIndex = 2;
            this.btnIngresarNotasPedido.Text = "Ingresar Nota de Pedido";
            this.btnIngresarNotasPedido.UseVisualStyleBackColor = true;
            this.btnIngresarNotasPedido.Visible = false;
            this.btnIngresarNotasPedido.Click += new System.EventHandler(this.btnIngresarNotasPedido_Click);
            // 
            // btnModificarNotaPedido
            // 
            this.btnModificarNotaPedido.Location = new System.Drawing.Point(743, 0);
            this.btnModificarNotaPedido.Name = "btnModificarNotaPedido";
            this.btnModificarNotaPedido.Size = new System.Drawing.Size(197, 23);
            this.btnModificarNotaPedido.TabIndex = 3;
            this.btnModificarNotaPedido.Text = "Asignar Número de Nota a Pedidos";
            this.btnModificarNotaPedido.UseVisualStyleBackColor = true;
            this.btnModificarNotaPedido.Visible = false;
            this.btnModificarNotaPedido.Click += new System.EventHandler(this.btnModificarNotaPedido_Click);
            // 
            // btnSeguimientoPedidos
            // 
            this.btnSeguimientoPedidos.Location = new System.Drawing.Point(938, 0);
            this.btnSeguimientoPedidos.Name = "btnSeguimientoPedidos";
            this.btnSeguimientoPedidos.Size = new System.Drawing.Size(129, 23);
            this.btnSeguimientoPedidos.TabIndex = 4;
            this.btnSeguimientoPedidos.Text = "Seguimiento de Pedidos";
            this.btnSeguimientoPedidos.UseVisualStyleBackColor = true;
            this.btnSeguimientoPedidos.Visible = false;
            this.btnSeguimientoPedidos.Click += new System.EventHandler(this.btnSeguimientoPedidos_Click);
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.btnSeguimientoExpedientes);
            this.panel2.Controls.Add(this.btnGenerarExpediente);
            this.panel2.Controls.Add(this.btnModificarPedidoCompras);
            this.panel2.Controls.Add(this.btnModificarEncabezadoNotaPedido);
            this.panel2.Controls.Add(this.btnNotasIngresadasModulo);
            this.panel2.Controls.Add(this.btnIngresarNotasPedido);
            this.panel2.Controls.Add(this.btnModificarNotaPedido);
            this.panel2.Controls.Add(this.btnSeguimientoPedidos);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1627, 28);
            this.panel2.TabIndex = 5;
            this.panel2.Visible = false;
            // 
            // btnSeguimientoExpedientes
            // 
            this.btnSeguimientoExpedientes.Location = new System.Drawing.Point(1066, 0);
            this.btnSeguimientoExpedientes.Name = "btnSeguimientoExpedientes";
            this.btnSeguimientoExpedientes.Size = new System.Drawing.Size(168, 23);
            this.btnSeguimientoExpedientes.TabIndex = 18;
            this.btnSeguimientoExpedientes.Text = "Seguimiento de Expedientes";
            this.btnSeguimientoExpedientes.UseVisualStyleBackColor = true;
            this.btnSeguimientoExpedientes.Visible = false;
            this.btnSeguimientoExpedientes.Click += new System.EventHandler(this.btnSeguimientoExpedientes_Click);
            // 
            // btnGenerarExpediente
            // 
            this.btnGenerarExpediente.Location = new System.Drawing.Point(1244, 3);
            this.btnGenerarExpediente.Name = "btnGenerarExpediente";
            this.btnGenerarExpediente.Size = new System.Drawing.Size(119, 23);
            this.btnGenerarExpediente.TabIndex = 14;
            this.btnGenerarExpediente.Text = "Generar Expedientes";
            this.btnGenerarExpediente.UseVisualStyleBackColor = true;
            this.btnGenerarExpediente.Visible = false;
            this.btnGenerarExpediente.Click += new System.EventHandler(this.btnGenerarExpediente_Click);
            // 
            // btnModificarPedidoCompras
            // 
            this.btnModificarPedidoCompras.Location = new System.Drawing.Point(354, 1);
            this.btnModificarPedidoCompras.Name = "btnModificarPedidoCompras";
            this.btnModificarPedidoCompras.Size = new System.Drawing.Size(158, 23);
            this.btnModificarPedidoCompras.TabIndex = 13;
            this.btnModificarPedidoCompras.Text = "Modificar Notas de Pedido";
            this.btnModificarPedidoCompras.UseVisualStyleBackColor = true;
            this.btnModificarPedidoCompras.Click += new System.EventHandler(this.btnModificarPedidoCompras_Click);
            // 
            // btnModificarEncabezadoNotaPedido
            // 
            this.btnModificarEncabezadoNotaPedido.Location = new System.Drawing.Point(510, 0);
            this.btnModificarEncabezadoNotaPedido.Name = "btnModificarEncabezadoNotaPedido";
            this.btnModificarEncabezadoNotaPedido.Size = new System.Drawing.Size(231, 23);
            this.btnModificarEncabezadoNotaPedido.TabIndex = 12;
            this.btnModificarEncabezadoNotaPedido.Text = "Modificar Encabezado de Notas de Pedido";
            this.btnModificarEncabezadoNotaPedido.UseVisualStyleBackColor = true;
            this.btnModificarEncabezadoNotaPedido.Visible = false;
            this.btnModificarEncabezadoNotaPedido.Click += new System.EventHandler(this.btnModificarEncabezadoNotaPedido_Click);
            // 
            // btnNotasIngresadasModulo
            // 
            this.btnNotasIngresadasModulo.Location = new System.Drawing.Point(147, 0);
            this.btnNotasIngresadasModulo.Name = "btnNotasIngresadasModulo";
            this.btnNotasIngresadasModulo.Size = new System.Drawing.Size(207, 24);
            this.btnNotasIngresadasModulo.TabIndex = 12;
            this.btnNotasIngresadasModulo.Text = "Notas de Pedido ingresadas por modulo";
            this.btnNotasIngresadasModulo.UseVisualStyleBackColor = true;
            this.btnNotasIngresadasModulo.Visible = false;
            this.btnNotasIngresadasModulo.Click += new System.EventHandler(this.btnNotasIngresadasModulo_Click);
            // 
            // txtUsuario
            // 
            this.txtUsuario.Enabled = false;
            this.txtUsuario.Location = new System.Drawing.Point(3, 809);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(157, 20);
            this.txtUsuario.TabIndex = 12;
            // 
            // txtSector
            // 
            this.txtSector.Enabled = false;
            this.txtSector.Location = new System.Drawing.Point(166, 809);
            this.txtSector.Name = "txtSector";
            this.txtSector.Size = new System.Drawing.Size(174, 20);
            this.txtSector.TabIndex = 13;
            // 
            // txtSectoresInternos
            // 
            this.txtSectoresInternos.Location = new System.Drawing.Point(346, 809);
            this.txtSectoresInternos.Name = "txtSectoresInternos";
            this.txtSectoresInternos.Size = new System.Drawing.Size(166, 20);
            this.txtSectoresInternos.TabIndex = 14;
            // 
            // txtIdUsuario
            // 
            this.txtIdUsuario.Location = new System.Drawing.Point(518, 809);
            this.txtIdUsuario.Name = "txtIdUsuario";
            this.txtIdUsuario.Size = new System.Drawing.Size(24, 20);
            this.txtIdUsuario.TabIndex = 15;
            // 
            // txtLegajoUsuario
            // 
            this.txtLegajoUsuario.Location = new System.Drawing.Point(548, 809);
            this.txtLegajoUsuario.Name = "txtLegajoUsuario";
            this.txtLegajoUsuario.Size = new System.Drawing.Size(19, 20);
            this.txtLegajoUsuario.TabIndex = 16;
            // 
            // barraTituloRibbon1
            // 
            this.barraTituloRibbon1.Dock = System.Windows.Forms.DockStyle.Top;
            this.barraTituloRibbon1.Location = new System.Drawing.Point(0, 28);
            this.barraTituloRibbon1.Name = "barraTituloRibbon1";
            this.barraTituloRibbon1.Size = new System.Drawing.Size(1627, 58);
            this.barraTituloRibbon1.TabIndex = 17;
            // 
            // panelContenedor
            // 
            this.panelContenedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenedor.Location = new System.Drawing.Point(0, 86);
            this.panelContenedor.Name = "panelContenedor";
            this.panelContenedor.Size = new System.Drawing.Size(1627, 746);
            this.panelContenedor.TabIndex = 18;
            // 
            // FrmCompras
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1627, 832);
            this.Controls.Add(this.panelContenedor);
            this.Controls.Add(this.barraTituloRibbon1);
            this.Controls.Add(this.txtLegajoUsuario);
            this.Controls.Add(this.txtIdUsuario);
            this.Controls.Add(this.txtSectoresInternos);
            this.Controls.Add(this.txtSector);
            this.Controls.Add(this.txtUsuario);
            this.Controls.Add(this.panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmCompras";
            this.Text = "CIGECO";
            this.Load += new System.EventHandler(this.FrmCompras_Load);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnIngresarNotasPedido;
        private System.Windows.Forms.Button btnModificarNotaPedido;
        private System.Windows.Forms.Button btnSeguimientoPedidos;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnNotasIngresadasModulo;
        private System.Windows.Forms.Button btnModificarEncabezadoNotaPedido;
        private System.Windows.Forms.Button btnModificarPedidoCompras;
        public System.Windows.Forms.TextBox txtUsuario;
        public System.Windows.Forms.TextBox txtSector;
        public System.Windows.Forms.TextBox txtSectoresInternos;
        public System.Windows.Forms.TextBox txtIdUsuario;
        public System.Windows.Forms.TextBox txtLegajoUsuario;
        private System.Windows.Forms.Button btnGenerarExpediente;
        private BarraTituloRibbon barraTituloRibbon1;
        private System.Windows.Forms.Button btnSeguimientoExpedientes;
        private System.Windows.Forms.Panel panelContenedor;
    }
}