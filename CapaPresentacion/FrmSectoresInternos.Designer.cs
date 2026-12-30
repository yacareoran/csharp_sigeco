namespace CapaPresentacion
{
    partial class FrmSectoresInternos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSectoresInternos));
            this.lblUsuarios = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dataSectoresInternos = new System.Windows.Forms.DataGridView();
            this.lblTotal = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.benImprimir = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnEliminarSectoresInternos = new System.Windows.Forms.Button();
            this.btnCancelarSectoresInternos = new System.Windows.Forms.Button();
            this.btnEditarSectoresInternos = new System.Windows.Forms.Button();
            this.btnGuardarSectoresInternos = new System.Windows.Forms.Button();
            this.btnNuevoSectoresInternos = new System.Windows.Forms.Button();
            this.txtSectoresInternos = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataSectoresInternos)).BeginInit();
            this.SuspendLayout();
            // 
            // lblUsuarios
            // 
            this.lblUsuarios.AutoSize = true;
            this.lblUsuarios.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsuarios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblUsuarios.Location = new System.Drawing.Point(12, 9);
            this.lblUsuarios.Name = "lblUsuarios";
            this.lblUsuarios.Size = new System.Drawing.Size(263, 29);
            this.lblUsuarios.TabIndex = 1;
            this.lblUsuarios.Text = "Administrar Sectores:";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(17, 55);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(771, 383);
            this.tabControl1.TabIndex = 2;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dataSectoresInternos);
            this.tabPage1.Controls.Add(this.lblTotal);
            this.tabPage1.Controls.Add(this.txtBuscar);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.benImprimir);
            this.tabPage1.Controls.Add(this.btnEliminar);
            this.tabPage1.Controls.Add(this.btnBuscar);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(763, 357);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.txtSectoresInternos);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.btnEliminarSectoresInternos);
            this.tabPage2.Controls.Add(this.btnCancelarSectoresInternos);
            this.tabPage2.Controls.Add(this.btnEditarSectoresInternos);
            this.tabPage2.Controls.Add(this.btnGuardarSectoresInternos);
            this.tabPage2.Controls.Add(this.btnNuevoSectoresInternos);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(763, 357);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dataSectoresInternos
            // 
            this.dataSectoresInternos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataSectoresInternos.Location = new System.Drawing.Point(13, 78);
            this.dataSectoresInternos.Name = "dataSectoresInternos";
            this.dataSectoresInternos.Size = new System.Drawing.Size(743, 270);
            this.dataSectoresInternos.TabIndex = 20;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.BackColor = System.Drawing.Color.Gray;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.Lime;
            this.lblTotal.Location = new System.Drawing.Point(580, 52);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(52, 18);
            this.lblTotal.TabIndex = 19;
            this.lblTotal.Text = "label2";
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(148, 52);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(264, 20);
            this.txtBuscar.TabIndex = 18;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(7, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(147, 20);
            this.label1.TabIndex = 17;
            this.label1.Text = "Buscar Sectores:";
            // 
            // benImprimir
            // 
            this.benImprimir.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.benImprimir.ForeColor = System.Drawing.Color.Black;
            this.benImprimir.Image = ((System.Drawing.Image)(resources.GetObject("benImprimir.Image")));
            this.benImprimir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.benImprimir.Location = new System.Drawing.Point(283, 9);
            this.benImprimir.Name = "benImprimir";
            this.benImprimir.Size = new System.Drawing.Size(129, 37);
            this.benImprimir.TabIndex = 16;
            this.benImprimir.Text = "Imprimir";
            this.benImprimir.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.White;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnEliminar.Image = ((System.Drawing.Image)(resources.GetObject("btnEliminar.Image")));
            this.btnEliminar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEliminar.Location = new System.Drawing.Point(148, 9);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(129, 37);
            this.btnEliminar.TabIndex = 15;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.White;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnBuscar.Image = ((System.Drawing.Image)(resources.GetObject("btnBuscar.Image")));
            this.btnBuscar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBuscar.Location = new System.Drawing.Point(12, 9);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(129, 37);
            this.btnBuscar.TabIndex = 14;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;
            // 
            // btnEliminarSectoresInternos
            // 
            this.btnEliminarSectoresInternos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminarSectoresInternos.Location = new System.Drawing.Point(572, 42);
            this.btnEliminarSectoresInternos.Name = "btnEliminarSectoresInternos";
            this.btnEliminarSectoresInternos.Size = new System.Drawing.Size(122, 41);
            this.btnEliminarSectoresInternos.TabIndex = 125;
            this.btnEliminarSectoresInternos.Text = "&Eliminar";
            this.btnEliminarSectoresInternos.UseVisualStyleBackColor = true;
            // 
            // btnCancelarSectoresInternos
            // 
            this.btnCancelarSectoresInternos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelarSectoresInternos.Image = ((System.Drawing.Image)(resources.GetObject("btnCancelarSectoresInternos.Image")));
            this.btnCancelarSectoresInternos.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancelarSectoresInternos.Location = new System.Drawing.Point(448, 42);
            this.btnCancelarSectoresInternos.Name = "btnCancelarSectoresInternos";
            this.btnCancelarSectoresInternos.Size = new System.Drawing.Size(122, 41);
            this.btnCancelarSectoresInternos.TabIndex = 124;
            this.btnCancelarSectoresInternos.Text = "&Cancelar";
            this.btnCancelarSectoresInternos.UseVisualStyleBackColor = true;
            // 
            // btnEditarSectoresInternos
            // 
            this.btnEditarSectoresInternos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditarSectoresInternos.Image = ((System.Drawing.Image)(resources.GetObject("btnEditarSectoresInternos.Image")));
            this.btnEditarSectoresInternos.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEditarSectoresInternos.Location = new System.Drawing.Point(325, 42);
            this.btnEditarSectoresInternos.Name = "btnEditarSectoresInternos";
            this.btnEditarSectoresInternos.Size = new System.Drawing.Size(122, 41);
            this.btnEditarSectoresInternos.TabIndex = 123;
            this.btnEditarSectoresInternos.Text = "&Editar";
            this.btnEditarSectoresInternos.UseVisualStyleBackColor = true;
            // 
            // btnGuardarSectoresInternos
            // 
            this.btnGuardarSectoresInternos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarSectoresInternos.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardarSectoresInternos.Image")));
            this.btnGuardarSectoresInternos.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGuardarSectoresInternos.Location = new System.Drawing.Point(202, 42);
            this.btnGuardarSectoresInternos.Name = "btnGuardarSectoresInternos";
            this.btnGuardarSectoresInternos.Size = new System.Drawing.Size(122, 41);
            this.btnGuardarSectoresInternos.TabIndex = 122;
            this.btnGuardarSectoresInternos.Text = "&Guardar";
            this.btnGuardarSectoresInternos.UseVisualStyleBackColor = true;
            // 
            // btnNuevoSectoresInternos
            // 
            this.btnNuevoSectoresInternos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevoSectoresInternos.Image = ((System.Drawing.Image)(resources.GetObject("btnNuevoSectoresInternos.Image")));
            this.btnNuevoSectoresInternos.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNuevoSectoresInternos.Location = new System.Drawing.Point(79, 42);
            this.btnNuevoSectoresInternos.Name = "btnNuevoSectoresInternos";
            this.btnNuevoSectoresInternos.Size = new System.Drawing.Size(122, 41);
            this.btnNuevoSectoresInternos.TabIndex = 121;
            this.btnNuevoSectoresInternos.Text = "&Nuevo";
            this.btnNuevoSectoresInternos.UseVisualStyleBackColor = true;
            // 
            // txtSectoresInternos
            // 
            this.txtSectoresInternos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSectoresInternos.Location = new System.Drawing.Point(211, 115);
            this.txtSectoresInternos.Name = "txtSectoresInternos";
            this.txtSectoresInternos.Size = new System.Drawing.Size(193, 20);
            this.txtSectoresInternos.TabIndex = 127;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(82, 115);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(123, 15);
            this.label4.TabIndex = 126;
            this.label4.Text = "Sectores Internos:";
            // 
            // FrmSectoresInternos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.lblUsuarios);
            this.Name = "FrmSectoresInternos";
            this.Text = "FrmSectoresInternos";
            this.Load += new System.EventHandler(this.FrmSectoresInternos_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataSectoresInternos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUsuarios;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dataSectoresInternos;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button benImprimir;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnEliminarSectoresInternos;
        private System.Windows.Forms.Button btnCancelarSectoresInternos;
        private System.Windows.Forms.Button btnEditarSectoresInternos;
        private System.Windows.Forms.Button btnGuardarSectoresInternos;
        private System.Windows.Forms.Button btnNuevoSectoresInternos;
        private System.Windows.Forms.TextBox txtSectoresInternos;
        private System.Windows.Forms.Label label4;
    }
}