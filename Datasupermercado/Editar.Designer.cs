namespace Datasupermercado
{
    partial class Editar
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
            this.Btneditar = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Textbnuevonomre = new System.Windows.Forms.TextBox();
            this.Textbnuevoprecio = new System.Windows.Forms.TextBox();
            this.TextbID = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBnuevostock = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // Btneditar
            // 
            this.Btneditar.Location = new System.Drawing.Point(158, 322);
            this.Btneditar.Name = "Btneditar";
            this.Btneditar.Size = new System.Drawing.Size(75, 41);
            this.Btneditar.TabIndex = 13;
            this.Btneditar.Text = "Editar";
            this.Btneditar.UseVisualStyleBackColor = true;
            this.Btneditar.Click += new System.EventHandler(this.Btneditar_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 167);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 16);
            this.label3.TabIndex = 12;
            this.label3.Text = "Precio";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 93);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 16);
            this.label2.TabIndex = 11;
            this.label2.Text = "Nombre";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(20, 16);
            this.label1.TabIndex = 10;
            this.label1.Text = "ID";
            // 
            // Textbnuevonomre
            // 
            this.Textbnuevonomre.Location = new System.Drawing.Point(15, 112);
            this.Textbnuevonomre.Name = "Textbnuevonomre";
            this.Textbnuevonomre.Size = new System.Drawing.Size(354, 22);
            this.Textbnuevonomre.TabIndex = 9;
            // 
            // Textbnuevoprecio
            // 
            this.Textbnuevoprecio.Location = new System.Drawing.Point(12, 186);
            this.Textbnuevoprecio.Name = "Textbnuevoprecio";
            this.Textbnuevoprecio.Size = new System.Drawing.Size(357, 22);
            this.Textbnuevoprecio.TabIndex = 8;
            // 
            // TextbID
            // 
            this.TextbID.Location = new System.Drawing.Point(15, 48);
            this.TextbID.Name = "TextbID";
            this.TextbID.Size = new System.Drawing.Size(354, 22);
            this.TextbID.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 240);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 16);
            this.label4.TabIndex = 15;
            this.label4.Text = "Stock";
            // 
            // textBnuevostock
            // 
            this.textBnuevostock.Location = new System.Drawing.Point(12, 259);
            this.textBnuevostock.Name = "textBnuevostock";
            this.textBnuevostock.Size = new System.Drawing.Size(357, 22);
            this.textBnuevostock.TabIndex = 14;
            // 
            // Editar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(385, 450);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBnuevostock);
            this.Controls.Add(this.Btneditar);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Textbnuevonomre);
            this.Controls.Add(this.Textbnuevoprecio);
            this.Controls.Add(this.TextbID);
            this.Name = "Editar";
            this.Text = "Editar";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Btneditar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox Textbnuevonomre;
        private System.Windows.Forms.TextBox Textbnuevoprecio;
        private System.Windows.Forms.TextBox TextbID;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBnuevostock;
    }
}