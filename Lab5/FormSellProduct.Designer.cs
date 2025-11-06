namespace Lab5
{
    partial class FormSellProduct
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
            this.labelProductName = new System.Windows.Forms.Label();
            this.labelAvailableQty = new System.Windows.Forms.Label();
            this.numericUpDownSell = new System.Windows.Forms.NumericUpDown();
            this.buttonSell = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownSell)).BeginInit();
            this.SuspendLayout();
            // 
            // labelProductName
            // 
            this.labelProductName.AutoSize = true;
            this.labelProductName.Location = new System.Drawing.Point(288, 81);
            this.labelProductName.Name = "labelProductName";
            this.labelProductName.Size = new System.Drawing.Size(14, 16);
            this.labelProductName.TabIndex = 0;
            this.labelProductName.Text = "1";
            // 
            // labelAvailableQty
            // 
            this.labelAvailableQty.AutoSize = true;
            this.labelAvailableQty.Location = new System.Drawing.Point(413, 81);
            this.labelAvailableQty.Name = "labelAvailableQty";
            this.labelAvailableQty.Size = new System.Drawing.Size(14, 16);
            this.labelAvailableQty.TabIndex = 1;
            this.labelAvailableQty.Text = "2";
            // 
            // numericUpDownSell
            // 
            this.numericUpDownSell.Location = new System.Drawing.Point(291, 121);
            this.numericUpDownSell.Name = "numericUpDownSell";
            this.numericUpDownSell.Size = new System.Drawing.Size(154, 22);
            this.numericUpDownSell.TabIndex = 2;
            // 
            // buttonSell
            // 
            this.buttonSell.Location = new System.Drawing.Point(328, 175);
            this.buttonSell.Name = "buttonSell";
            this.buttonSell.Size = new System.Drawing.Size(75, 23);
            this.buttonSell.TabIndex = 3;
            this.buttonSell.Text = "Sell";
            this.buttonSell.UseVisualStyleBackColor = true;
            this.buttonSell.Click += new System.EventHandler(this.buttonSell_Click);
            // 
            // FormSellProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonSell);
            this.Controls.Add(this.numericUpDownSell);
            this.Controls.Add(this.labelAvailableQty);
            this.Controls.Add(this.labelProductName);
            this.Name = "FormSellProduct";
            this.Text = "FormSellProduct";
            this.Load += new System.EventHandler(this.FormSellProduct_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownSell)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelProductName;
        private System.Windows.Forms.Label labelAvailableQty;
        private System.Windows.Forms.NumericUpDown numericUpDownSell;
        private System.Windows.Forms.Button buttonSell;
    }
}