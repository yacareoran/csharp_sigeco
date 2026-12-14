namespace CapaPresentacion
{
    partial class FrmUnidadMedida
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
            this.txtAgregarUnidadMedida = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAgregarUnidadMedida = new System.Windows.Forms.Button();
            this.barraTituloRibbon1 = new CapaPresentacion.BarraTituloRibbon();
            this.SuspendLayout();
            // 
            // txtAgregarUnidadMedida
            // 
            this.txtAgregarUnidadMedida.Location = new System.Drawing.Point(168, 79);
            this.txtAgregarUnidadMedida.Multiline = true;
            this.txtAgregarUnidadMedida.Name = "txtAgregarUnidadMedida";
            this.txtAgregarUnidadMedida.Size = new System.Drawing.Size(409, 93);
            this.txtAgregarUnidadMedida.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 82);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Agregar Unidad de Medida:";
            // 
            // btnAgregarUnidadMedida
            // 
            this.btnAgregarUnidadMedida.BackColor = System.Drawing.Color.White;
            this.btnAgregarUnidadMedida.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAgregarUnidadMedida.Location = new System.Drawing.Point(211, 204);
            this.btnAgregarUnidadMedida.Name = "btnAgregarUnidadMedida";
            this.btnAgregarUnidadMedida.Size = new System.Drawing.Size(155, 23);
            this.btnAgregarUnidadMedida.TabIndex = 3;
            this.btnAgregarUnidadMedida.Text = "Agregar Unidad de Medida";
            this.btnAgregarUnidadMedida.UseVisualStyleBackColor = false;
            this.btnAgregarUnidadMedida.Click += new System.EventHandler(this.btnAgregarUnidadMedida_Click);
            // 
            // barraTituloRibbon1
            // 
            this.barraTituloRibbon1.Dock = System.Windows.Forms.DockStyle.Top;
            this.barraTituloRibbon1.Location = new System.Drawing.Point(0, 0);
            this.barraTituloRibbon1.Name = "barraTituloRibbon1";
            this.barraTituloRibbon1.Size = new System.Drawing.Size(592, 58);
            this.barraTituloRibbon1.TabIndex = 0;
            // 
            // FrmUnidadMedida
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(592, 260);
            this.Controls.Add(this.btnAgregarUnidadMedida);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtAgregarUnidadMedida);
            this.Controls.Add(this.barraTituloRibbon1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmUnidadMedida";
            this.Text = "FrmUnidadMedida";
            this.Load += new System.EventHandler(this.FrmUnidadMedida_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private BarraTituloRibbon barraTituloRibbon1;
        private System.Windows.Forms.TextBox txtAgregarUnidadMedida;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAgregarUnidadMedida;
    }
}