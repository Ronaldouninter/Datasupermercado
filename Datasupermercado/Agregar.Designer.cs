namespace Datasupermercado
{
    partial class Agregar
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
            this.Textbnombre = new System.Windows.Forms.TextBox();
            this.TextbStock = new System.Windows.Forms.TextBox();
            this.Textbprecio = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Textbnombre
            // 
            this.Textbnombre.Location = new System.Drawing.Point(15, 52);
            this.Textbnombre.Name = "Textbnombre";
            this.Textbnombre.Size = new System.Drawing.Size(354, 22);
            this.Textbnombre.TabIndex = 0;
            // 
            // TextbStock
            // 
            this.TextbStock.Location = new System.Drawing.Point(12, 190);
            this.TextbStock.Name = "TextbStock";
            this.TextbStock.Size = new System.Drawing.Size(357, 22);
            this.TextbStock.TabIndex = 1;
            // 
            // Textbprecio
            // 
            this.Textbprecio.Location = new System.Drawing.Point(15, 116);
            this.Textbprecio.Name = "Textbprecio";
            this.Textbprecio.Size = new System.Drawing.Size(354, 22);
            this.Textbprecio.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Nombre del Producto";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 97);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Precio";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 171);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Stock";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(154, 291);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 41);
            this.button1.TabIndex = 6;
            this.button1.Text = "Agregar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Agregar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(381, 399);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Textbprecio);
            this.Controls.Add(this.TextbStock);
            this.Controls.Add(this.Textbnombre);
            this.Name = "Agregar";
            this.Text = " ";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox Textbnombre;
        private System.Windows.Forms.TextBox TextbStock;
        private System.Windows.Forms.TextBox Textbprecio;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button1;
    }
}