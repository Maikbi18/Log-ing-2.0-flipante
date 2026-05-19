namespace Log_ing_2._0_flipante
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.textusuario = new System.Windows.Forms.TextBox();
            this.textcontraseña = new System.Windows.Forms.TextBox();
            this.textclave = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textusuario
            // 
            this.textusuario.Location = new System.Drawing.Point(96, 51);
            this.textusuario.Name = "textusuario";
            this.textusuario.Size = new System.Drawing.Size(51, 20);
            this.textusuario.TabIndex = 0;
            // 
            // textcontraseña
            // 
            this.textcontraseña.Location = new System.Drawing.Point(96, 77);
            this.textcontraseña.Name = "textcontraseña";
            this.textcontraseña.Size = new System.Drawing.Size(52, 20);
            this.textcontraseña.TabIndex = 1;
            // 
            // textclave
            // 
            this.textclave.Location = new System.Drawing.Point(96, 103);
            this.textclave.Name = "textclave";
            this.textclave.Size = new System.Drawing.Size(52, 20);
            this.textclave.TabIndex = 2;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(193, 77);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 3;
            this.button1.Text = "Ingresar\r\n";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textclave);
            this.Controls.Add(this.textcontraseña);
            this.Controls.Add(this.textusuario);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textusuario;
        private System.Windows.Forms.TextBox textcontraseña;
        private System.Windows.Forms.TextBox textclave;
        private System.Windows.Forms.Button button1;
    }
}

