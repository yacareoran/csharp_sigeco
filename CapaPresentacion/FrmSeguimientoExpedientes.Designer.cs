namespace CapaPresentacion
{
    partial class FrmSeguimientoExpedientes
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
            this.txtBuscarExpedientes = new System.Windows.Forms.TextBox();
            this.btnBuscarExpediente = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtBuscarCaratula = new System.Windows.Forms.TextBox();
            this.dgvExpedientes = new System.Windows.Forms.DataGridView();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.txtIdUsuario = new System.Windows.Forms.TextBox();
            this.txtSector = new System.Windows.Forms.TextBox();
            this.dgvTrazabilidadExpedientes = new System.Windows.Forms.DataGridView();
            this.lblTrazabilidadExpediente = new System.Windows.Forms.Label();
            this.cmbSectoresInternos = new System.Windows.Forms.ComboBox();
            this.lblComboBox = new System.Windows.Forms.Label();
            this.txtComentarioExpediente = new System.Windows.Forms.TextBox();
            this.lblComentarios = new System.Windows.Forms.Label();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.cmbSeleccionarEstadoTramite = new System.Windows.Forms.Label();
            this.btnEnviarPase = new System.Windows.Forms.Button();
            this.btnRecibirExpediente = new System.Windows.Forms.Button();
            this.barraTituloRibbon1 = new CapaPresentacion.BarraTituloRibbon();
            this.btnImprimirTrazabilidad = new System.Windows.Forms.Button();
            this.txtIdSectoresInternos = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpedientes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrazabilidadExpedientes)).BeginInit();
            this.SuspendLayout();
            // 
            // txtBuscarExpedientes
            // 
            this.txtBuscarExpedientes.Location = new System.Drawing.Point(111, 66);
            this.txtBuscarExpedientes.Name = "txtBuscarExpedientes";
            this.txtBuscarExpedientes.Size = new System.Drawing.Size(178, 20);
            this.txtBuscarExpedientes.TabIndex = 1;
            // 
            // btnBuscarExpediente
            // 
            this.btnBuscarExpediente.Location = new System.Drawing.Point(295, 66);
            this.btnBuscarExpediente.Name = "btnBuscarExpediente";
            this.btnBuscarExpediente.Size = new System.Drawing.Size(124, 23);
            this.btnBuscarExpediente.TabIndex = 2;
            this.btnBuscarExpediente.Text = "Buscar";
            this.btnBuscarExpediente.UseVisualStyleBackColor = true;
            this.btnBuscarExpediente.Click += new System.EventHandler(this.btnBuscarExpediente_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(45, 69);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Expte. Nro.";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(484, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Caratula";
            // 
            // txtBuscarCaratula
            // 
            this.txtBuscarCaratula.Location = new System.Drawing.Point(536, 66);
            this.txtBuscarCaratula.Name = "txtBuscarCaratula";
            this.txtBuscarCaratula.Size = new System.Drawing.Size(897, 20);
            this.txtBuscarCaratula.TabIndex = 5;
            this.txtBuscarCaratula.TextChanged += new System.EventHandler(this.txtBuscarCaratula_TextChanged);
            // 
            // dgvExpedientes
            // 
            this.dgvExpedientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvExpedientes.Location = new System.Drawing.Point(48, 121);
            this.dgvExpedientes.Name = "dgvExpedientes";
            this.dgvExpedientes.Size = new System.Drawing.Size(1385, 150);
            this.dgvExpedientes.TabIndex = 6;
            this.dgvExpedientes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvExpedientes_CellClick);
            // 
            // txtUsuario
            // 
            this.txtUsuario.Location = new System.Drawing.Point(75, 614);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(196, 20);
            this.txtUsuario.TabIndex = 7;
            // 
            // txtIdUsuario
            // 
            this.txtIdUsuario.Location = new System.Drawing.Point(277, 614);
            this.txtIdUsuario.Name = "txtIdUsuario";
            this.txtIdUsuario.Size = new System.Drawing.Size(100, 20);
            this.txtIdUsuario.TabIndex = 8;
            // 
            // txtSector
            // 
            this.txtSector.Location = new System.Drawing.Point(383, 614);
            this.txtSector.Name = "txtSector";
            this.txtSector.Size = new System.Drawing.Size(100, 20);
            this.txtSector.TabIndex = 9;
            // 
            // dgvTrazabilidadExpedientes
            // 
            this.dgvTrazabilidadExpedientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTrazabilidadExpedientes.Location = new System.Drawing.Point(720, 327);
            this.dgvTrazabilidadExpedientes.Name = "dgvTrazabilidadExpedientes";
            this.dgvTrazabilidadExpedientes.Size = new System.Drawing.Size(713, 278);
            this.dgvTrazabilidadExpedientes.TabIndex = 10;
            // 
            // lblTrazabilidadExpediente
            // 
            this.lblTrazabilidadExpediente.AutoSize = true;
            this.lblTrazabilidadExpediente.Location = new System.Drawing.Point(717, 303);
            this.lblTrazabilidadExpediente.Name = "lblTrazabilidadExpediente";
            this.lblTrazabilidadExpediente.Size = new System.Drawing.Size(137, 13);
            this.lblTrazabilidadExpediente.TabIndex = 11;
            this.lblTrazabilidadExpediente.Text = "Trazabilidad del Expediente";
            // 
            // cmbSectoresInternos
            // 
            this.cmbSectoresInternos.FormattingEnabled = true;
            this.cmbSectoresInternos.Location = new System.Drawing.Point(48, 326);
            this.cmbSectoresInternos.Name = "cmbSectoresInternos";
            this.cmbSectoresInternos.Size = new System.Drawing.Size(259, 21);
            this.cmbSectoresInternos.TabIndex = 12;
            // 
            // lblComboBox
            // 
            this.lblComboBox.AutoSize = true;
            this.lblComboBox.Location = new System.Drawing.Point(45, 303);
            this.lblComboBox.Name = "lblComboBox";
            this.lblComboBox.Size = new System.Drawing.Size(97, 13);
            this.lblComboBox.TabIndex = 13;
            this.lblComboBox.Text = "Seleccionar Sector";
            // 
            // txtComentarioExpediente
            // 
            this.txtComentarioExpediente.Location = new System.Drawing.Point(48, 395);
            this.txtComentarioExpediente.Multiline = true;
            this.txtComentarioExpediente.Name = "txtComentarioExpediente";
            this.txtComentarioExpediente.Size = new System.Drawing.Size(544, 210);
            this.txtComentarioExpediente.TabIndex = 14;
            // 
            // lblComentarios
            // 
            this.lblComentarios.AutoSize = true;
            this.lblComentarios.Location = new System.Drawing.Point(48, 370);
            this.lblComentarios.Name = "lblComentarios";
            this.lblComentarios.Size = new System.Drawing.Size(116, 13);
            this.lblComentarios.TabIndex = 15;
            this.lblComentarios.Text = "Ingresar un Comentario";
            // 
            // cmbEstado
            // 
            this.cmbEstado.FormattingEnabled = true;
            this.cmbEstado.Location = new System.Drawing.Point(327, 327);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(265, 21);
            this.cmbEstado.TabIndex = 16;
            // 
            // cmbSeleccionarEstadoTramite
            // 
            this.cmbSeleccionarEstadoTramite.AutoSize = true;
            this.cmbSeleccionarEstadoTramite.Location = new System.Drawing.Point(324, 303);
            this.cmbSeleccionarEstadoTramite.Name = "cmbSeleccionarEstadoTramite";
            this.cmbSeleccionarEstadoTramite.Size = new System.Drawing.Size(154, 13);
            this.cmbSeleccionarEstadoTramite.TabIndex = 17;
            this.cmbSeleccionarEstadoTramite.Text = "Seleccionar Estado del Tramite";
            // 
            // btnEnviarPase
            // 
            this.btnEnviarPase.Location = new System.Drawing.Point(596, 327);
            this.btnEnviarPase.Name = "btnEnviarPase";
            this.btnEnviarPase.Size = new System.Drawing.Size(118, 21);
            this.btnEnviarPase.TabIndex = 18;
            this.btnEnviarPase.Text = "Registrar Pase";
            this.btnEnviarPase.UseVisualStyleBackColor = true;
            this.btnEnviarPase.Click += new System.EventHandler(this.btnEnviarPase_Click);
            // 
            // btnRecibirExpediente
            // 
            this.btnRecibirExpediente.Location = new System.Drawing.Point(596, 584);
            this.btnRecibirExpediente.Name = "btnRecibirExpediente";
            this.btnRecibirExpediente.Size = new System.Drawing.Size(118, 21);
            this.btnRecibirExpediente.TabIndex = 19;
            this.btnRecibirExpediente.Text = "Recibir Expediente";
            this.btnRecibirExpediente.UseVisualStyleBackColor = true;
            this.btnRecibirExpediente.Click += new System.EventHandler(this.button1_Click);
            // 
            // barraTituloRibbon1
            // 
            this.barraTituloRibbon1.Dock = System.Windows.Forms.DockStyle.Top;
            this.barraTituloRibbon1.Location = new System.Drawing.Point(0, 0);
            this.barraTituloRibbon1.Name = "barraTituloRibbon1";
            this.barraTituloRibbon1.Size = new System.Drawing.Size(1445, 58);
            this.barraTituloRibbon1.TabIndex = 0;
            // 
            // btnImprimirTrazabilidad
            // 
            this.btnImprimirTrazabilidad.Location = new System.Drawing.Point(602, 469);
            this.btnImprimirTrazabilidad.Name = "btnImprimirTrazabilidad";
            this.btnImprimirTrazabilidad.Size = new System.Drawing.Size(111, 22);
            this.btnImprimirTrazabilidad.TabIndex = 20;
            this.btnImprimirTrazabilidad.Text = "Trazabilidad";
            this.btnImprimirTrazabilidad.UseVisualStyleBackColor = true;
            this.btnImprimirTrazabilidad.Click += new System.EventHandler(this.btnImprimirTrazabilidad_Click);
            // 
            // txtIdSectoresInternos
            // 
            this.txtIdSectoresInternos.Location = new System.Drawing.Point(492, 614);
            this.txtIdSectoresInternos.Name = "txtIdSectoresInternos";
            this.txtIdSectoresInternos.Size = new System.Drawing.Size(100, 20);
            this.txtIdSectoresInternos.TabIndex = 21;
            // 
            // FrmSeguimientoExpedientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1445, 645);
            this.Controls.Add(this.txtIdSectoresInternos);
            this.Controls.Add(this.btnImprimirTrazabilidad);
            this.Controls.Add(this.btnRecibirExpediente);
            this.Controls.Add(this.btnEnviarPase);
            this.Controls.Add(this.cmbSeleccionarEstadoTramite);
            this.Controls.Add(this.cmbEstado);
            this.Controls.Add(this.lblComentarios);
            this.Controls.Add(this.txtComentarioExpediente);
            this.Controls.Add(this.lblComboBox);
            this.Controls.Add(this.cmbSectoresInternos);
            this.Controls.Add(this.lblTrazabilidadExpediente);
            this.Controls.Add(this.dgvTrazabilidadExpedientes);
            this.Controls.Add(this.txtSector);
            this.Controls.Add(this.txtIdUsuario);
            this.Controls.Add(this.txtUsuario);
            this.Controls.Add(this.dgvExpedientes);
            this.Controls.Add(this.txtBuscarCaratula);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnBuscarExpediente);
            this.Controls.Add(this.txtBuscarExpedientes);
            this.Controls.Add(this.barraTituloRibbon1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmSeguimientoExpedientes";
            this.Text = "FrmSeguimientoExpedientes";
            this.Load += new System.EventHandler(this.FrmSeguimientoExpedientes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpedientes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrazabilidadExpedientes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private BarraTituloRibbon barraTituloRibbon1;
        private System.Windows.Forms.TextBox txtBuscarExpedientes;
        private System.Windows.Forms.Button btnBuscarExpediente;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtBuscarCaratula;
        private System.Windows.Forms.DataGridView dgvExpedientes;
        public System.Windows.Forms.TextBox txtUsuario;
        public System.Windows.Forms.TextBox txtIdUsuario;
        public System.Windows.Forms.TextBox txtSector;
        private System.Windows.Forms.DataGridView dgvTrazabilidadExpedientes;
        private System.Windows.Forms.Label lblTrazabilidadExpediente;
        private System.Windows.Forms.ComboBox cmbSectoresInternos;
        private System.Windows.Forms.Label lblComboBox;
        private System.Windows.Forms.TextBox txtComentarioExpediente;
        private System.Windows.Forms.Label lblComentarios;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Label cmbSeleccionarEstadoTramite;
        private System.Windows.Forms.Button btnEnviarPase;
        private System.Windows.Forms.Button btnRecibirExpediente;
        private System.Windows.Forms.Button btnImprimirTrazabilidad;
        public System.Windows.Forms.TextBox txtIdSectoresInternos;
    }
}