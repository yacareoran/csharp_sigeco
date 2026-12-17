namespace CapaPresentacion
{
    partial class FrmUsuarios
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmUsuarios));
            this.lblUsuarios = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.lblTotal = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dataUsuarios = new System.Windows.Forms.DataGridView();
            this.benImprimir = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnEliminarUsuarios = new System.Windows.Forms.Button();
            this.cmbIsActivo = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbSector = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbTipoUsuario = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtPaswordUsuarios = new System.Windows.Forms.TextBox();
            this.txtIdUsuarios = new System.Windows.Forms.TextBox();
            this.txtDniUsuarios = new System.Windows.Forms.TextBox();
            this.txtLegajoUsuarios = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnCancelarUsuarios = new System.Windows.Forms.Button();
            this.btnEditarUsuarios = new System.Windows.Forms.Button();
            this.btnGuardarUsuarios = new System.Windows.Forms.Button();
            this.btnNuevoUsuarios = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataUsuarios)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblUsuarios
            // 
            this.lblUsuarios.AutoSize = true;
            this.lblUsuarios.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsuarios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblUsuarios.Location = new System.Drawing.Point(12, 9);
            this.lblUsuarios.Name = "lblUsuarios";
            this.lblUsuarios.Size = new System.Drawing.Size(116, 29);
            this.lblUsuarios.TabIndex = 0;
            this.lblUsuarios.Text = "Usuarios";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(17, 53);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(771, 359);
            this.tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.lblTotal);
            this.tabPage1.Controls.Add(this.txtBuscar);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.dataUsuarios);
            this.tabPage1.Controls.Add(this.benImprimir);
            this.tabPage1.Controls.Add(this.btnEliminar);
            this.tabPage1.Controls.Add(this.btnBuscar);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(763, 333);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Listado";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.BackColor = System.Drawing.Color.Gray;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.Lime;
            this.lblTotal.Location = new System.Drawing.Point(593, 63);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(52, 18);
            this.lblTotal.TabIndex = 6;
            this.lblTotal.Text = "label2";
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(161, 63);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(264, 20);
            this.txtBuscar.TabIndex = 5;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(20, 61);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(146, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "Buscar Usuarios:";
            // 
            // dataUsuarios
            // 
            this.dataUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataUsuarios.Location = new System.Drawing.Point(25, 92);
            this.dataUsuarios.Name = "dataUsuarios";
            this.dataUsuarios.Size = new System.Drawing.Size(694, 224);
            this.dataUsuarios.TabIndex = 3;
            //this.dataUsuarios.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataUsuarios_CellDoubleClick_1);
            // 
            // benImprimir
            // 
            this.benImprimir.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.benImprimir.ForeColor = System.Drawing.Color.Black;
            this.benImprimir.Image = ((System.Drawing.Image)(resources.GetObject("benImprimir.Image")));
            this.benImprimir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.benImprimir.Location = new System.Drawing.Point(296, 20);
            this.benImprimir.Name = "benImprimir";
            this.benImprimir.Size = new System.Drawing.Size(129, 37);
            this.benImprimir.TabIndex = 2;
            this.benImprimir.Text = "Imprimir";
            this.benImprimir.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.White;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnEliminar.Image = ((System.Drawing.Image)(resources.GetObject("btnEliminar.Image")));
            this.btnEliminar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEliminar.Location = new System.Drawing.Point(161, 20);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(129, 37);
            this.btnEliminar.TabIndex = 1;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.White;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnBuscar.Image = ((System.Drawing.Image)(resources.GetObject("btnBuscar.Image")));
            this.btnBuscar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBuscar.Location = new System.Drawing.Point(25, 20);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(129, 37);
            this.btnBuscar.TabIndex = 0;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.btnEliminarUsuarios);
            this.tabPage2.Controls.Add(this.cmbIsActivo);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.cmbSector);
            this.tabPage2.Controls.Add(this.label2);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Controls.Add(this.cmbTipoUsuario);
            this.tabPage2.Controls.Add(this.label15);
            this.tabPage2.Controls.Add(this.txtPaswordUsuarios);
            this.tabPage2.Controls.Add(this.txtIdUsuarios);
            this.tabPage2.Controls.Add(this.txtDniUsuarios);
            this.tabPage2.Controls.Add(this.txtLegajoUsuarios);
            this.tabPage2.Controls.Add(this.label8);
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.btnCancelarUsuarios);
            this.tabPage2.Controls.Add(this.btnEditarUsuarios);
            this.tabPage2.Controls.Add(this.btnGuardarUsuarios);
            this.tabPage2.Controls.Add(this.btnNuevoUsuarios);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(763, 333);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Mantenimiento";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnEliminarUsuarios
            // 
            this.btnEliminarUsuarios.Location = new System.Drawing.Point(563, 38);
            this.btnEliminarUsuarios.Name = "btnEliminarUsuarios";
            this.btnEliminarUsuarios.Size = new System.Drawing.Size(122, 41);
            this.btnEliminarUsuarios.TabIndex = 120;
            this.btnEliminarUsuarios.Text = "button1";
            this.btnEliminarUsuarios.UseVisualStyleBackColor = true;
            this.btnEliminarUsuarios.Click += new System.EventHandler(this.btnEliminarUsuarios_Click);
            // 
            // cmbIsActivo
            // 
            this.cmbIsActivo.FormattingEnabled = true;
            this.cmbIsActivo.Location = new System.Drawing.Point(501, 183);
            this.cmbIsActivo.Name = "cmbIsActivo";
            this.cmbIsActivo.Size = new System.Drawing.Size(192, 21);
            this.cmbIsActivo.TabIndex = 119;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(385, 186);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 15);
            this.label5.TabIndex = 118;
            this.label5.Text = "Activo:";
            // 
            // cmbSector
            // 
            this.cmbSector.FormattingEnabled = true;
            this.cmbSector.Location = new System.Drawing.Point(502, 156);
            this.cmbSector.Name = "cmbSector";
            this.cmbSector.Size = new System.Drawing.Size(192, 21);
            this.cmbSector.TabIndex = 117;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(386, 159);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 15);
            this.label2.TabIndex = 116;
            this.label2.Text = "Sector:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(385, 130);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(111, 15);
            this.label3.TabIndex = 115;
            this.label3.Text = "Tipo de usuario:";
            // 
            // cmbTipoUsuario
            // 
            this.cmbTipoUsuario.FormattingEnabled = true;
            this.cmbTipoUsuario.Location = new System.Drawing.Point(502, 126);
            this.cmbTipoUsuario.Name = "cmbTipoUsuario";
            this.cmbTipoUsuario.Size = new System.Drawing.Size(192, 21);
            this.cmbTipoUsuario.TabIndex = 114;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.Black;
            this.label15.Location = new System.Drawing.Point(385, 100);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(66, 15);
            this.label15.TabIndex = 113;
            this.label15.Text = "Pasword:";
            // 
            // txtPaswordUsuarios
            // 
            this.txtPaswordUsuarios.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPaswordUsuarios.Location = new System.Drawing.Point(501, 99);
            this.txtPaswordUsuarios.Name = "txtPaswordUsuarios";
            this.txtPaswordUsuarios.Size = new System.Drawing.Size(193, 20);
            this.txtPaswordUsuarios.TabIndex = 112;
            // 
            // txtIdUsuarios
            // 
            this.txtIdUsuarios.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIdUsuarios.Location = new System.Drawing.Point(162, 157);
            this.txtIdUsuarios.Name = "txtIdUsuarios";
            this.txtIdUsuarios.Size = new System.Drawing.Size(193, 20);
            this.txtIdUsuarios.TabIndex = 111;
            // 
            // txtDniUsuarios
            // 
            this.txtDniUsuarios.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDniUsuarios.Location = new System.Drawing.Point(162, 131);
            this.txtDniUsuarios.Name = "txtDniUsuarios";
            this.txtDniUsuarios.Size = new System.Drawing.Size(193, 20);
            this.txtDniUsuarios.TabIndex = 110;
            // 
            // txtLegajoUsuarios
            // 
            this.txtLegajoUsuarios.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLegajoUsuarios.Location = new System.Drawing.Point(162, 100);
            this.txtLegajoUsuarios.Name = "txtLegajoUsuarios";
            this.txtLegajoUsuarios.Size = new System.Drawing.Size(193, 20);
            this.txtLegajoUsuarios.TabIndex = 107;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(68, 157);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(61, 15);
            this.label8.TabIndex = 106;
            this.label8.Text = "Usuario:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(69, 131);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(31, 15);
            this.label7.TabIndex = 105;
            this.label7.Text = "dni:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(69, 99);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 15);
            this.label4.TabIndex = 102;
            this.label4.Text = "Legajo:";
            // 
            // btnCancelarUsuarios
            // 
            this.btnCancelarUsuarios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelarUsuarios.Image = ((System.Drawing.Image)(resources.GetObject("btnCancelarUsuarios.Image")));
            this.btnCancelarUsuarios.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancelarUsuarios.Location = new System.Drawing.Point(435, 38);
            this.btnCancelarUsuarios.Name = "btnCancelarUsuarios";
            this.btnCancelarUsuarios.Size = new System.Drawing.Size(122, 41);
            this.btnCancelarUsuarios.TabIndex = 74;
            this.btnCancelarUsuarios.Text = "&Cancelar";
            this.btnCancelarUsuarios.UseVisualStyleBackColor = true;
            // 
            // btnEditarUsuarios
            // 
            this.btnEditarUsuarios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditarUsuarios.Image = ((System.Drawing.Image)(resources.GetObject("btnEditarUsuarios.Image")));
            this.btnEditarUsuarios.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEditarUsuarios.Location = new System.Drawing.Point(312, 38);
            this.btnEditarUsuarios.Name = "btnEditarUsuarios";
            this.btnEditarUsuarios.Size = new System.Drawing.Size(122, 41);
            this.btnEditarUsuarios.TabIndex = 73;
            this.btnEditarUsuarios.Text = "&Editar";
            this.btnEditarUsuarios.UseVisualStyleBackColor = true;
            this.btnEditarUsuarios.Click += new System.EventHandler(this.btnEditarUsuarios_Click);
            // 
            // btnGuardarUsuarios
            // 
            this.btnGuardarUsuarios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarUsuarios.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardarUsuarios.Image")));
            this.btnGuardarUsuarios.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGuardarUsuarios.Location = new System.Drawing.Point(189, 38);
            this.btnGuardarUsuarios.Name = "btnGuardarUsuarios";
            this.btnGuardarUsuarios.Size = new System.Drawing.Size(122, 41);
            this.btnGuardarUsuarios.TabIndex = 72;
            this.btnGuardarUsuarios.Text = "&Guardar";
            this.btnGuardarUsuarios.UseVisualStyleBackColor = true;
            this.btnGuardarUsuarios.Click += new System.EventHandler(this.btnGuardarUsuarios_Click);
            // 
            // btnNuevoUsuarios
            // 
            this.btnNuevoUsuarios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevoUsuarios.Image = ((System.Drawing.Image)(resources.GetObject("btnNuevoUsuarios.Image")));
            this.btnNuevoUsuarios.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNuevoUsuarios.Location = new System.Drawing.Point(66, 38);
            this.btnNuevoUsuarios.Name = "btnNuevoUsuarios";
            this.btnNuevoUsuarios.Size = new System.Drawing.Size(122, 41);
            this.btnNuevoUsuarios.TabIndex = 0;
            this.btnNuevoUsuarios.Text = "&Nuevo";
            this.btnNuevoUsuarios.UseVisualStyleBackColor = true;
            this.btnNuevoUsuarios.Click += new System.EventHandler(this.btnNuevoUsuarios_Click);
            // 
            // FrmUsuarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.lblUsuarios);
            this.Name = "FrmUsuarios";
            this.Text = "FrmUsuarios";
            this.Load += new System.EventHandler(this.FrmUsuario_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataUsuarios)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUsuarios;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button benImprimir;
        private System.Windows.Forms.DataGridView dataUsuarios;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnCancelarUsuarios;
        private System.Windows.Forms.Button btnEditarUsuarios;
        private System.Windows.Forms.Button btnGuardarUsuarios;
        private System.Windows.Forms.Button btnNuevoUsuarios;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbTipoUsuario;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtPaswordUsuarios;
        private System.Windows.Forms.TextBox txtIdUsuarios;
        private System.Windows.Forms.TextBox txtDniUsuarios;
        private System.Windows.Forms.TextBox txtLegajoUsuarios;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbSector;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbIsActivo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnEliminarUsuarios;
    }
}