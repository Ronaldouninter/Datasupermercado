namespace Datasupermercado
{
    partial class Borrar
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
            this.label1 = new System.Windows.Forms.Label();
            this.textbBorrar = new System.Windows.Forms.TextBox();
            this.Btnborrar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID ";
            // 
            // textbBorrar
            // 
            this.textbBorrar.Location = new System.Drawing.Point(12, 64);
            this.textbBorrar.Name = "textbBorrar";
            this.textbBorrar.Size = new System.Drawing.Size(342, 22);
            this.textbBorrar.TabIndex = 1;
            // 
            // Btnborrar
            // 
            this.Btnborrar.Location = new System.Drawing.Point(145, 114);
            this.Btnborrar.Name = "Btnborrar";
            this.Btnborrar.Size = new System.Drawing.Size(75, 47);
            this.Btnborrar.TabIndex = 2;
            this.Btnborrar.Text = "Borrar";
            this.Btnborrar.UseVisualStyleBackColor = true;
            this.Btnborrar.Click += new System.EventHandler(this.Btnborrar_Click);
            // 
            // Borrar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(385, 173);
            this.Controls.Add(this.Btnborrar);
            this.Controls.Add(this.textbBorrar);
            this.Controls.Add(this.label1);
            this.Name = "Borrar";
            this.Text = "Borrar";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textbBorrar;
        private System.Windows.Forms.Button Btnborrar;
    }
}