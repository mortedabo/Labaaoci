namespace Lab1
{
    partial class Form2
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
            this.tb00 = new System.Windows.Forms.TextBox();
            this.tb01 = new System.Windows.Forms.TextBox();
            this.tb02 = new System.Windows.Forms.TextBox();
            this.tb10 = new System.Windows.Forms.TextBox();
            this.tb11 = new System.Windows.Forms.TextBox();
            this.tb12 = new System.Windows.Forms.TextBox();
            this.tb20 = new System.Windows.Forms.TextBox();
            this.tb21 = new System.Windows.Forms.TextBox();
            this.tb22 = new System.Windows.Forms.TextBox();
            this.btnApply = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // tb00
            // 
            this.tb00.Location = new System.Drawing.Point(13, 13);
            this.tb00.Name = "tb00";
            this.tb00.Size = new System.Drawing.Size(100, 20);
            this.tb00.TabIndex = 0;
            // 
            // tb01
            // 
            this.tb01.Location = new System.Drawing.Point(131, 13);
            this.tb01.Name = "tb01";
            this.tb01.Size = new System.Drawing.Size(100, 20);
            this.tb01.TabIndex = 1;
            // 
            // tb02
            // 
            this.tb02.Location = new System.Drawing.Point(247, 13);
            this.tb02.Name = "tb02";
            this.tb02.Size = new System.Drawing.Size(100, 20);
            this.tb02.TabIndex = 2;
            // 
            // tb10
            // 
            this.tb10.Location = new System.Drawing.Point(13, 48);
            this.tb10.Name = "tb10";
            this.tb10.Size = new System.Drawing.Size(100, 20);
            this.tb10.TabIndex = 3;
            // 
            // tb11
            // 
            this.tb11.Location = new System.Drawing.Point(131, 48);
            this.tb11.Name = "tb11";
            this.tb11.Size = new System.Drawing.Size(100, 20);
            this.tb11.TabIndex = 4;
            // 
            // tb12
            // 
            this.tb12.Location = new System.Drawing.Point(247, 48);
            this.tb12.Name = "tb12";
            this.tb12.Size = new System.Drawing.Size(100, 20);
            this.tb12.TabIndex = 5;
            // 
            // tb20
            // 
            this.tb20.Location = new System.Drawing.Point(13, 87);
            this.tb20.Name = "tb20";
            this.tb20.Size = new System.Drawing.Size(100, 20);
            this.tb20.TabIndex = 6;
            // 
            // tb21
            // 
            this.tb21.Location = new System.Drawing.Point(131, 87);
            this.tb21.Name = "tb21";
            this.tb21.Size = new System.Drawing.Size(100, 20);
            this.tb21.TabIndex = 7;
            // 
            // tb22
            // 
            this.tb22.Location = new System.Drawing.Point(247, 87);
            this.tb22.Name = "tb22";
            this.tb22.Size = new System.Drawing.Size(100, 20);
            this.tb22.TabIndex = 8;
            // 
            // btnApply
            // 
            this.btnApply.Location = new System.Drawing.Point(121, 124);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(118, 30);
            this.btnApply.TabIndex = 9;
            this.btnApply.Text = "Применить";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // KernelForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(406, 155);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.tb22);
            this.Controls.Add(this.tb21);
            this.Controls.Add(this.tb20);
            this.Controls.Add(this.tb12);
            this.Controls.Add(this.tb11);
            this.Controls.Add(this.tb10);
            this.Controls.Add(this.tb02);
            this.Controls.Add(this.tb01);
            this.Controls.Add(this.tb00);
            this.Name = "Form2";
            this.Text = "Матрица";
            
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tb00;
        private System.Windows.Forms.TextBox tb01;
        private System.Windows.Forms.TextBox tb02;
        private System.Windows.Forms.TextBox tb10;
        private System.Windows.Forms.TextBox tb11;
        private System.Windows.Forms.TextBox tb12;
        private System.Windows.Forms.TextBox tb20;
        private System.Windows.Forms.TextBox tb21;
        private System.Windows.Forms.TextBox tb22;
        private System.Windows.Forms.Button btnApply;
    }
}