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
            this.barraTituloRibbon1 = new CapaPresentacion.BarraTituloRibbon();
            this.txtBuscarExpedientes = new System.Windows.Forms.TextBox();
            this.btnBuscarExpediente = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtBuscarCaratula = new System.Windows.Forms.TextBox();
            this.dgvExpedientes = new System.Windows.Forms.DataGridView();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.txtIdUsuario = new System.Windows.Forms.TextBox();
            this.txtSector = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpedientes)).BeginInit();
            this.SuspendLayout();
            // 
            // barraTituloRibbon1
            // 
            this.barraTituloRibbon1.Dock = System.Windows.Forms.DockStyle.Top;
            this.barraTituloRibbon1.Location = new System.Drawing.Point(0, 0);
            this.barraTituloRibbon1.Name = "barraTituloRibbon1";
            this.barraTituloRibbon1.Size = new System.Drawing.Size(1177, 58);
            this.barraTituloRibbon1.TabIndex = 0;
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
            this.txtBuscarCaratula.Size = new System.Drawing.Size(594, 20);
            this.txtBuscarCaratula.TabIndex = 5;
            // 
            // dgvExpedientes
            // 
            this.dgvExpedientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvExpedientes.Location = new System.Drawing.Point(48, 121);
            this.dgvExpedientes.Name = "dgvExpedientes";
            this.dgvExpedientes.Size = new System.Drawing.Size(1082, 150);
            this.dgvExpedientes.TabIndex = 6;
            // 
            // txtUsuario
            // 
            this.txtUsuario.Location = new System.Drawing.Point(48, 559);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(196, 20);
            this.txtUsuario.TabIndex = 7;
            this.txtUsuario.Visible = false;
            // 
            // txtIdUsuario
            // 
            this.txtIdUsuario.Location = new System.Drawing.Point(250, 559);
            this.txtIdUsuario.Name = "txtIdUsuario";
            this.txtIdUsuario.Size = new System.Drawing.Size(100, 20);
            this.txtIdUsuario.TabIndex = 8;
            this.txtIdUsuario.Visible = false;
            // 
            // txtSector
            // 
            this.txtSector.Location = new System.Drawing.Point(356, 559);
            this.txtSector.Name = "txtSector";
            this.txtSector.Size = new System.Drawing.Size(100, 20);
            this.txtSector.TabIndex = 9;
            this.txtSector.Visible = false;
            // 
            // FrmSeguimientoExpedientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1177, 622);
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
    }
}