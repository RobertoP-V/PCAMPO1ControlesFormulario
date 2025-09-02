namespace PCAMPO1ControlesFormulario
{
    partial class FormularioIntereses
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
            this.lblIntereses = new System.Windows.Forms.Label();
            this.chkMusica = new System.Windows.Forms.CheckBox();
            this.chkDeporte = new System.Windows.Forms.CheckBox();
            this.chkLectura = new System.Windows.Forms.CheckBox();
            this.chkCine = new System.Windows.Forms.CheckBox();
            this.btnMostrar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblIntereses
            // 
            this.lblIntereses.AutoSize = true;
            this.lblIntereses.Location = new System.Drawing.Point(55, 156);
            this.lblIntereses.Name = "lblIntereses";
            this.lblIntereses.Size = new System.Drawing.Size(0, 13);
            this.lblIntereses.TabIndex = 0;
            // 
            // chkMusica
            // 
            this.chkMusica.AutoSize = true;
            this.chkMusica.Location = new System.Drawing.Point(47, 79);
            this.chkMusica.Name = "chkMusica";
            this.chkMusica.Size = new System.Drawing.Size(67, 17);
            this.chkMusica.TabIndex = 1;
            this.chkMusica.Text = "MUSICA";
            this.chkMusica.UseVisualStyleBackColor = true;
            // 
            // chkDeporte
            // 
            this.chkDeporte.AutoSize = true;
            this.chkDeporte.Location = new System.Drawing.Point(47, 103);
            this.chkDeporte.Name = "chkDeporte";
            this.chkDeporte.Size = new System.Drawing.Size(78, 17);
            this.chkDeporte.TabIndex = 2;
            this.chkDeporte.Text = "DEPORTE";
            this.chkDeporte.UseVisualStyleBackColor = true;
            // 
            // chkLectura
            // 
            this.chkLectura.AutoSize = true;
            this.chkLectura.Location = new System.Drawing.Point(146, 79);
            this.chkLectura.Name = "chkLectura";
            this.chkLectura.Size = new System.Drawing.Size(76, 17);
            this.chkLectura.TabIndex = 3;
            this.chkLectura.Text = "LECTURA";
            this.chkLectura.UseVisualStyleBackColor = true;
            // 
            // chkCine
            // 
            this.chkCine.AutoSize = true;
            this.chkCine.Location = new System.Drawing.Point(146, 103);
            this.chkCine.Name = "chkCine";
            this.chkCine.Size = new System.Drawing.Size(51, 17);
            this.chkCine.TabIndex = 4;
            this.chkCine.Text = "CINE";
            this.chkCine.UseVisualStyleBackColor = true;
            // 
            // btnMostrar
            // 
            this.btnMostrar.Location = new System.Drawing.Point(239, 64);
            this.btnMostrar.Name = "btnMostrar";
            this.btnMostrar.Size = new System.Drawing.Size(75, 56);
            this.btnMostrar.TabIndex = 5;
            this.btnMostrar.Text = "MOSTRAR INTERES";
            this.btnMostrar.UseVisualStyleBackColor = true;
            this.btnMostrar.Click += new System.EventHandler(this.btnMostrar_Click);
            // 
            // FormularioIntereses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(487, 217);
            this.Controls.Add(this.btnMostrar);
            this.Controls.Add(this.chkCine);
            this.Controls.Add(this.chkLectura);
            this.Controls.Add(this.chkDeporte);
            this.Controls.Add(this.chkMusica);
            this.Controls.Add(this.lblIntereses);
            this.Name = "FormularioIntereses";
            this.Text = "FormularioIntereses";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblIntereses;
        private System.Windows.Forms.CheckBox chkMusica;
        private System.Windows.Forms.CheckBox chkDeporte;
        private System.Windows.Forms.CheckBox chkLectura;
        private System.Windows.Forms.CheckBox chkCine;
        private System.Windows.Forms.Button btnMostrar;
    }
}