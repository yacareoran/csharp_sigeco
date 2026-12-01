namespace CapaPresentacion
{
    partial class FrmProcesamieto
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmProcesamieto));
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblNombreFormulario = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtIdSectoresInternos = new System.Windows.Forms.TextBox();
            this.txtLegajoUsuario = new System.Windows.Forms.TextBox();
            this.btnEditarPedido = new System.Windows.Forms.Button();
            this.txtIdUsuario = new System.Windows.Forms.TextBox();
            this.txtUsuarioProcesamiento = new System.Windows.Forms.TextBox();
            this.txtOrigenSector = new System.Windows.Forms.TextBox();
            this.btnExportarExcel = new System.Windows.Forms.Button();
            this.btnAgregarPedido = new System.Windows.Forms.Button();
            this.dgvBuscarPedidos = new System.Windows.Forms.DataGridView();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpHoraFinal = new System.Windows.Forms.DateTimePicker();
            this.dtpHoraInicial = new System.Windows.Forms.DateTimePicker();
            this.barraTituloRibbon1 = new CapaPresentacion.BarraTituloRibbon();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBuscarPedidos)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Controls.Add(this.lblNombreFormulario);
            this.panel1.Location = new System.Drawing.Point(0, 53);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1082, 42);
            this.panel1.TabIndex = 1;
            // 
            // groupBox2
            // 
            this.groupBox2.Location = new System.Drawing.Point(4, 60);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(858, 82);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "groupBox2";
            // 
            // lblNombreFormulario
            // 
            this.lblNombreFormulario.AutoSize = true;
            this.lblNombreFormulario.Font = new System.Drawing.Font("Cooper Black", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreFormulario.Location = new System.Drawing.Point(383, 9);
            this.lblNombreFormulario.Name = "lblNombreFormulario";
            this.lblNombreFormulario.Size = new System.Drawing.Size(402, 21);
            this.lblNombreFormulario.TabIndex = 1;
            this.lblNombreFormulario.Text = "Notas de Pedido Procesamiento de Datos ";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtIdSectoresInternos);
            this.groupBox1.Controls.Add(this.txtLegajoUsuario);
            this.groupBox1.Controls.Add(this.btnEditarPedido);
            this.groupBox1.Controls.Add(this.txtIdUsuario);
            this.groupBox1.Controls.Add(this.txtUsuarioProcesamiento);
            this.groupBox1.Controls.Add(this.txtOrigenSector);
            this.groupBox1.Controls.Add(this.btnExportarExcel);
            this.groupBox1.Controls.Add(this.btnAgregarPedido);
            this.groupBox1.Controls.Add(this.dgvBuscarPedidos);
            this.groupBox1.Location = new System.Drawing.Point(0, 196);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1090, 347);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Notas de Pedido";
            // 
            // txtIdSectoresInternos
            // 
            this.txtIdSectoresInternos.Location = new System.Drawing.Point(864, 305);
            this.txtIdSectoresInternos.Name = "txtIdSectoresInternos";
            this.txtIdSectoresInternos.Size = new System.Drawing.Size(32, 20);
            this.txtIdSectoresInternos.TabIndex = 8;
            // 
            // txtLegajoUsuario
            // 
            this.txtLegajoUsuario.Location = new System.Drawing.Point(826, 305);
            this.txtLegajoUsuario.Name = "txtLegajoUsuario";
            this.txtLegajoUsuario.Size = new System.Drawing.Size(32, 20);
            this.txtLegajoUsuario.TabIndex = 7;
            // 
            // btnEditarPedido
            // 
            this.btnEditarPedido.BackColor = System.Drawing.Color.White;
            this.btnEditarPedido.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnEditarPedido.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditarPedido.Image = ((System.Drawing.Image)(resources.GetObject("btnEditarPedido.Image")));
            this.btnEditarPedido.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEditarPedido.Location = new System.Drawing.Point(445, 295);
            this.btnEditarPedido.Name = "btnEditarPedido";
            this.btnEditarPedido.Size = new System.Drawing.Size(162, 38);
            this.btnEditarPedido.TabIndex = 6;
            this.btnEditarPedido.Text = "        Modificar Pedido";
            this.btnEditarPedido.UseVisualStyleBackColor = false;
            this.btnEditarPedido.Click += new System.EventHandler(this.btnEditarPedido_Click);
            // 
            // txtIdUsuario
            // 
            this.txtIdUsuario.Enabled = false;
            this.txtIdUsuario.Location = new System.Drawing.Point(789, 305);
            this.txtIdUsuario.Name = "txtIdUsuario";
            this.txtIdUsuario.Size = new System.Drawing.Size(31, 20);
            this.txtIdUsuario.TabIndex = 5;
            // 
            // txtUsuarioProcesamiento
            // 
            this.txtUsuarioProcesamiento.Enabled = false;
            this.txtUsuarioProcesamiento.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsuarioProcesamiento.ForeColor = System.Drawing.Color.Black;
            this.txtUsuarioProcesamiento.Location = new System.Drawing.Point(42, 283);
            this.txtUsuarioProcesamiento.Name = "txtUsuarioProcesamiento";
            this.txtUsuarioProcesamiento.Size = new System.Drawing.Size(206, 21);
            this.txtUsuarioProcesamiento.TabIndex = 4;
            // 
            // txtOrigenSector
            // 
            this.txtOrigenSector.Enabled = false;
            this.txtOrigenSector.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOrigenSector.ForeColor = System.Drawing.Color.Black;
            this.txtOrigenSector.Location = new System.Drawing.Point(42, 309);
            this.txtOrigenSector.Name = "txtOrigenSector";
            this.txtOrigenSector.Size = new System.Drawing.Size(206, 21);
            this.txtOrigenSector.TabIndex = 3;
            // 
            // btnExportarExcel
            // 
            this.btnExportarExcel.BackColor = System.Drawing.Color.White;
            this.btnExportarExcel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExportarExcel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportarExcel.Image = ((System.Drawing.Image)(resources.GetObject("btnExportarExcel.Image")));
            this.btnExportarExcel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExportarExcel.Location = new System.Drawing.Point(613, 295);
            this.btnExportarExcel.Name = "btnExportarExcel";
            this.btnExportarExcel.Size = new System.Drawing.Size(170, 38);
            this.btnExportarExcel.TabIndex = 2;
            this.btnExportarExcel.Text = "   Exportar a Excel";
            this.btnExportarExcel.UseVisualStyleBackColor = false;
            this.btnExportarExcel.Click += new System.EventHandler(this.btnExportarExcel_Click);
            // 
            // btnAgregarPedido
            // 
            this.btnAgregarPedido.BackColor = System.Drawing.Color.White;
            this.btnAgregarPedido.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAgregarPedido.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarPedido.Image = ((System.Drawing.Image)(resources.GetObject("btnAgregarPedido.Image")));
            this.btnAgregarPedido.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAgregarPedido.Location = new System.Drawing.Point(281, 295);
            this.btnAgregarPedido.Name = "btnAgregarPedido";
            this.btnAgregarPedido.Size = new System.Drawing.Size(155, 38);
            this.btnAgregarPedido.TabIndex = 1;
            this.btnAgregarPedido.Text = "    Agregar Pedido";
            this.btnAgregarPedido.UseVisualStyleBackColor = false;
            this.btnAgregarPedido.Click += new System.EventHandler(this.btnAgregarPedido_Click);
            // 
            // dgvBuscarPedidos
            // 
            this.dgvBuscarPedidos.BackgroundColor = System.Drawing.Color.White;
            this.dgvBuscarPedidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBuscarPedidos.Location = new System.Drawing.Point(6, 19);
            this.dgvBuscarPedidos.Name = "dgvBuscarPedidos";
            this.dgvBuscarPedidos.Size = new System.Drawing.Size(1072, 255);
            this.dgvBuscarPedidos.TabIndex = 0;
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox3.Controls.Add(this.btnBuscar);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.dtpHoraFinal);
            this.groupBox3.Controls.Add(this.dtpHoraInicial);
            this.groupBox3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox3.Location = new System.Drawing.Point(5, 99);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(1077, 92);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Filtrar busquedas de notas de pedidos";
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.White;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnBuscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscar.Image = ((System.Drawing.Image)(resources.GetObject("btnBuscar.Image")));
            this.btnBuscar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBuscar.Location = new System.Drawing.Point(717, 36);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(105, 33);
            this.btnBuscar.TabIndex = 4;
            this.btnBuscar.Text = "       Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(479, 45);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 15);
            this.label3.TabIndex = 3;
            this.label3.Text = "Fecha final:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(233, 44);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Fecha inicial:";
            // 
            // dtpHoraFinal
            // 
            this.dtpHoraFinal.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHoraFinal.Location = new System.Drawing.Point(554, 42);
            this.dtpHoraFinal.Name = "dtpHoraFinal";
            this.dtpHoraFinal.Size = new System.Drawing.Size(116, 20);
            this.dtpHoraFinal.TabIndex = 1;
            // 
            // dtpHoraInicial
            // 
            this.dtpHoraInicial.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHoraInicial.Location = new System.Drawing.Point(321, 42);
            this.dtpHoraInicial.Name = "dtpHoraInicial";
            this.dtpHoraInicial.Size = new System.Drawing.Size(116, 20);
            this.dtpHoraInicial.TabIndex = 0;
            // 
            // barraTituloRibbon1
            // 
            this.barraTituloRibbon1.Dock = System.Windows.Forms.DockStyle.Top;
            this.barraTituloRibbon1.Location = new System.Drawing.Point(0, 0);
            this.barraTituloRibbon1.Name = "barraTituloRibbon1";
            this.barraTituloRibbon1.Size = new System.Drawing.Size(1091, 58);
            this.barraTituloRibbon1.TabIndex = 4;
            // 
            // FrmProcesamieto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(1091, 550);
            this.Controls.Add(this.barraTituloRibbon1);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmProcesamieto";
            this.Text = "Formulario cargar pedidos Procesamiento de Datos";
            this.Load += new System.EventHandler(this.FrmProcesamieto_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBuscarPedidos)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgvBuscarPedidos;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpHoraFinal;
        private System.Windows.Forms.DateTimePicker dtpHoraInicial;
        private System.Windows.Forms.Button btnExportarExcel;
        private System.Windows.Forms.Button btnAgregarPedido;
        public System.Windows.Forms.TextBox txtUsuarioProcesamiento;
        public System.Windows.Forms.TextBox txtOrigenSector;
        public System.Windows.Forms.TextBox txtIdUsuario;
        private System.Windows.Forms.Button btnEditarPedido;
        public System.Windows.Forms.TextBox txtLegajoUsuario;
        public System.Windows.Forms.TextBox txtIdSectoresInternos;
        public System.Windows.Forms.Label lblNombreFormulario;
        private BarraTituloRibbon barraTituloRibbon1;
    }
}