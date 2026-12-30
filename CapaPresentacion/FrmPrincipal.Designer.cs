namespace CapaPresentacion
{
    partial class FrmPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPrincipal));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnUsuarios = new System.Windows.Forms.Button();
            this.btnCompras = new System.Windows.Forms.Button();
            this.btnProcesamiento = new System.Windows.Forms.Button();
            this.btnIndustriales = new System.Windows.Forms.Button();
            this.btnIntendencia = new System.Windows.Forms.Button();
            this.btnContable = new System.Windows.Forms.Button();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.txtSector = new System.Windows.Forms.TextBox();
            this.txtIdUsuario = new System.Windows.Forms.TextBox();
            this.txtLegajoUsuario = new System.Windows.Forms.TextBox();
            this.btnTransporte = new System.Windows.Forms.Button();
            this.btnComunicaciones = new System.Windows.Forms.Button();
            this.txtIdSectoresInternos = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.barraTituloRibbon1 = new CapaPresentacion.BarraTituloRibbon();
            this.btnProcesamientoDatos = new System.Windows.Forms.Button();
            this.btnTesoreria = new System.Windows.Forms.Button();
            this.btnDireccion = new System.Windows.Forms.Button();
            this.btnTeneduriaLibros = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(2, 44);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(765, 63);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Cooper Black", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(145, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(408, 21);
            this.label1.TabIndex = 1;
            this.label1.Text = "Sistema Sigeco Dirección de Cuerpo SPPS";
            // 
            // btnUsuarios
            // 
            this.btnUsuarios.BackColor = System.Drawing.Color.White;
            this.btnUsuarios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsuarios.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUsuarios.Image = ((System.Drawing.Image)(resources.GetObject("btnUsuarios.Image")));
            this.btnUsuarios.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUsuarios.Location = new System.Drawing.Point(148, 118);
            this.btnUsuarios.Name = "btnUsuarios";
            this.btnUsuarios.Size = new System.Drawing.Size(150, 64);
            this.btnUsuarios.TabIndex = 1;
            this.btnUsuarios.Text = "              Usuarios";
            this.btnUsuarios.UseVisualStyleBackColor = false;
            this.btnUsuarios.Click += new System.EventHandler(this.btnUsuarios_Click);
            // 
            // btnCompras
            // 
            this.btnCompras.BackColor = System.Drawing.Color.White;
            this.btnCompras.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCompras.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCompras.Image = ((System.Drawing.Image)(resources.GetObject("btnCompras.Image")));
            this.btnCompras.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCompras.Location = new System.Drawing.Point(302, 118);
            this.btnCompras.Name = "btnCompras";
            this.btnCompras.Size = new System.Drawing.Size(150, 64);
            this.btnCompras.TabIndex = 2;
            this.btnCompras.Text = "Compras";
            this.btnCompras.UseVisualStyleBackColor = false;
            this.btnCompras.Click += new System.EventHandler(this.btnCompras_Click);
            // 
            // btnProcesamiento
            // 
            this.btnProcesamiento.BackColor = System.Drawing.Color.White;
            this.btnProcesamiento.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnProcesamiento.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProcesamiento.Image = ((System.Drawing.Image)(resources.GetObject("btnProcesamiento.Image")));
            this.btnProcesamiento.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProcesamiento.Location = new System.Drawing.Point(457, 118);
            this.btnProcesamiento.Name = "btnProcesamiento";
            this.btnProcesamiento.Size = new System.Drawing.Size(147, 64);
            this.btnProcesamiento.TabIndex = 3;
            this.btnProcesamiento.Text = "          Rendiciones Generales";
            this.btnProcesamiento.UseVisualStyleBackColor = false;
            this.btnProcesamiento.Click += new System.EventHandler(this.btnProcesamiento_Click);
            // 
            // btnIndustriales
            // 
            this.btnIndustriales.BackColor = System.Drawing.Color.White;
            this.btnIndustriales.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnIndustriales.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIndustriales.Image = ((System.Drawing.Image)(resources.GetObject("btnIndustriales.Image")));
            this.btnIndustriales.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIndustriales.Location = new System.Drawing.Point(148, 188);
            this.btnIndustriales.Name = "btnIndustriales";
            this.btnIndustriales.Size = new System.Drawing.Size(150, 64);
            this.btnIndustriales.TabIndex = 4;
            this.btnIndustriales.Text = "       Industriales";
            this.btnIndustriales.UseVisualStyleBackColor = false;
            this.btnIndustriales.Click += new System.EventHandler(this.btnIndustriales_Click);
            // 
            // btnIntendencia
            // 
            this.btnIntendencia.BackColor = System.Drawing.Color.White;
            this.btnIntendencia.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnIntendencia.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIntendencia.Image = ((System.Drawing.Image)(resources.GetObject("btnIntendencia.Image")));
            this.btnIntendencia.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIntendencia.Location = new System.Drawing.Point(302, 188);
            this.btnIntendencia.Name = "btnIntendencia";
            this.btnIntendencia.Size = new System.Drawing.Size(150, 64);
            this.btnIntendencia.TabIndex = 5;
            this.btnIntendencia.Text = "         Intendencia";
            this.btnIntendencia.UseVisualStyleBackColor = false;
            this.btnIntendencia.Click += new System.EventHandler(this.btnIntendencia_Click);
            // 
            // btnContable
            // 
            this.btnContable.BackColor = System.Drawing.Color.White;
            this.btnContable.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnContable.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnContable.Image = ((System.Drawing.Image)(resources.GetObject("btnContable.Image")));
            this.btnContable.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnContable.Location = new System.Drawing.Point(457, 188);
            this.btnContable.Name = "btnContable";
            this.btnContable.Size = new System.Drawing.Size(146, 63);
            this.btnContable.TabIndex = 6;
            this.btnContable.Text = "      Contable";
            this.btnContable.UseVisualStyleBackColor = false;
            // 
            // txtUsuario
            // 
            this.txtUsuario.Enabled = false;
            this.txtUsuario.Location = new System.Drawing.Point(2, 421);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(20, 20);
            this.txtUsuario.TabIndex = 7;
            this.txtUsuario.Visible = false;
            // 
            // txtSector
            // 
            this.txtSector.Enabled = false;
            this.txtSector.Location = new System.Drawing.Point(28, 421);
            this.txtSector.Name = "txtSector";
            this.txtSector.Size = new System.Drawing.Size(18, 20);
            this.txtSector.TabIndex = 8;
            this.txtSector.Visible = false;
            // 
            // txtIdUsuario
            // 
            this.txtIdUsuario.Location = new System.Drawing.Point(52, 421);
            this.txtIdUsuario.Name = "txtIdUsuario";
            this.txtIdUsuario.Size = new System.Drawing.Size(100, 20);
            this.txtIdUsuario.TabIndex = 9;
            // 
            // txtLegajoUsuario
            // 
            this.txtLegajoUsuario.Location = new System.Drawing.Point(158, 421);
            this.txtLegajoUsuario.Name = "txtLegajoUsuario";
            this.txtLegajoUsuario.Size = new System.Drawing.Size(130, 20);
            this.txtLegajoUsuario.TabIndex = 10;
            // 
            // btnTransporte
            // 
            this.btnTransporte.BackColor = System.Drawing.Color.White;
            this.btnTransporte.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnTransporte.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTransporte.Image = ((System.Drawing.Image)(resources.GetObject("btnTransporte.Image")));
            this.btnTransporte.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTransporte.Location = new System.Drawing.Point(148, 258);
            this.btnTransporte.Name = "btnTransporte";
            this.btnTransporte.Size = new System.Drawing.Size(150, 63);
            this.btnTransporte.TabIndex = 11;
            this.btnTransporte.Text = "            Transporte";
            this.btnTransporte.UseVisualStyleBackColor = false;
            // 
            // btnComunicaciones
            // 
            this.btnComunicaciones.BackColor = System.Drawing.Color.White;
            this.btnComunicaciones.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnComunicaciones.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnComunicaciones.Image = ((System.Drawing.Image)(resources.GetObject("btnComunicaciones.Image")));
            this.btnComunicaciones.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnComunicaciones.Location = new System.Drawing.Point(302, 258);
            this.btnComunicaciones.Name = "btnComunicaciones";
            this.btnComunicaciones.Size = new System.Drawing.Size(150, 63);
            this.btnComunicaciones.TabIndex = 12;
            this.btnComunicaciones.Text = "    Comunicaciones";
            this.btnComunicaciones.UseVisualStyleBackColor = false;
            // 
            // txtIdSectoresInternos
            // 
            this.txtIdSectoresInternos.Location = new System.Drawing.Point(294, 421);
            this.txtIdSectoresInternos.Name = "txtIdSectoresInternos";
            this.txtIdSectoresInternos.Size = new System.Drawing.Size(108, 20);
            this.txtIdSectoresInternos.TabIndex = 13;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(617, 428);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(150, 13);
            this.label2.TabIndex = 14;
            this.label2.Text = "CIGECO 24AGOSTO2026";
            // 
            // barraTituloRibbon1
            // 
            this.barraTituloRibbon1.Dock = System.Windows.Forms.DockStyle.Top;
            this.barraTituloRibbon1.Location = new System.Drawing.Point(0, 0);
            this.barraTituloRibbon1.Name = "barraTituloRibbon1";
            this.barraTituloRibbon1.Size = new System.Drawing.Size(767, 58);
            this.barraTituloRibbon1.TabIndex = 15;
            // 
            // btnProcesamientoDatos
            // 
            this.btnProcesamientoDatos.BackColor = System.Drawing.Color.White;
            this.btnProcesamientoDatos.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnProcesamientoDatos.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProcesamientoDatos.Image = ((System.Drawing.Image)(resources.GetObject("btnProcesamientoDatos.Image")));
            this.btnProcesamientoDatos.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProcesamientoDatos.Location = new System.Drawing.Point(458, 258);
            this.btnProcesamientoDatos.Name = "btnProcesamientoDatos";
            this.btnProcesamientoDatos.Size = new System.Drawing.Size(146, 63);
            this.btnProcesamientoDatos.TabIndex = 16;
            this.btnProcesamientoDatos.Text = "      Procesamiento de Datos";
            this.btnProcesamientoDatos.UseVisualStyleBackColor = false;
            // 
            // btnTesoreria
            // 
            this.btnTesoreria.BackColor = System.Drawing.Color.White;
            this.btnTesoreria.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnTesoreria.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTesoreria.Image = ((System.Drawing.Image)(resources.GetObject("btnTesoreria.Image")));
            this.btnTesoreria.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTesoreria.Location = new System.Drawing.Point(148, 327);
            this.btnTesoreria.Name = "btnTesoreria";
            this.btnTesoreria.Size = new System.Drawing.Size(150, 63);
            this.btnTesoreria.TabIndex = 17;
            this.btnTesoreria.Text = "            Tesorería";
            this.btnTesoreria.UseVisualStyleBackColor = false;
            // 
            // btnDireccion
            // 
            this.btnDireccion.BackColor = System.Drawing.Color.White;
            this.btnDireccion.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDireccion.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDireccion.Image = ((System.Drawing.Image)(resources.GetObject("btnDireccion.Image")));
            this.btnDireccion.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDireccion.Location = new System.Drawing.Point(302, 327);
            this.btnDireccion.Name = "btnDireccion";
            this.btnDireccion.Size = new System.Drawing.Size(150, 63);
            this.btnDireccion.TabIndex = 18;
            this.btnDireccion.Text = "            Dirección";
            this.btnDireccion.UseVisualStyleBackColor = false;
            // 
            // btnTeneduriaLibros
            // 
            this.btnTeneduriaLibros.BackColor = System.Drawing.Color.White;
            this.btnTeneduriaLibros.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnTeneduriaLibros.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTeneduriaLibros.Image = ((System.Drawing.Image)(resources.GetObject("btnTeneduriaLibros.Image")));
            this.btnTeneduriaLibros.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTeneduriaLibros.Location = new System.Drawing.Point(458, 325);
            this.btnTeneduriaLibros.Name = "btnTeneduriaLibros";
            this.btnTeneduriaLibros.Size = new System.Drawing.Size(146, 63);
            this.btnTeneduriaLibros.TabIndex = 19;
            this.btnTeneduriaLibros.Text = "            Teneduría de Libros";
            this.btnTeneduriaLibros.UseVisualStyleBackColor = false;
            // 
            // FrmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(767, 444);
            this.Controls.Add(this.btnTeneduriaLibros);
            this.Controls.Add(this.btnDireccion);
            this.Controls.Add(this.btnTesoreria);
            this.Controls.Add(this.btnProcesamientoDatos);
            this.Controls.Add(this.barraTituloRibbon1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtIdSectoresInternos);
            this.Controls.Add(this.btnComunicaciones);
            this.Controls.Add(this.btnTransporte);
            this.Controls.Add(this.txtLegajoUsuario);
            this.Controls.Add(this.txtIdUsuario);
            this.Controls.Add(this.txtSector);
            this.Controls.Add(this.txtUsuario);
            this.Controls.Add(this.btnContable);
            this.Controls.Add(this.btnIntendencia);
            this.Controls.Add(this.btnIndustriales);
            this.Controls.Add(this.btnProcesamiento);
            this.Controls.Add(this.btnCompras);
            this.Controls.Add(this.btnUsuarios);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmPrincipal";
            this.Text = "Formulario Principal";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.TextBox txtUsuario;
        public System.Windows.Forms.TextBox txtSector;
        public System.Windows.Forms.TextBox txtIdUsuario;
        public System.Windows.Forms.TextBox txtLegajoUsuario;
        public System.Windows.Forms.TextBox txtIdSectoresInternos;
        public System.Windows.Forms.Button btnCompras;
        public System.Windows.Forms.Button btnIndustriales;
        public System.Windows.Forms.Button btnIntendencia;
        public System.Windows.Forms.Button btnContable;
        public System.Windows.Forms.Button btnTransporte;
        public System.Windows.Forms.Button btnComunicaciones;
        public System.Windows.Forms.Button btnProcesamiento;
        private System.Windows.Forms.Label label2;
        private BarraTituloRibbon barraTituloRibbon1;
        public System.Windows.Forms.Button btnProcesamientoDatos;
        public System.Windows.Forms.Button btnUsuarios;
        public System.Windows.Forms.Button btnTesoreria;
        public System.Windows.Forms.Button btnDireccion;
        public System.Windows.Forms.Button btnTeneduriaLibros;
    }
}