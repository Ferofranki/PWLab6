namespace PWLab6
{
    partial class FormWyniki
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
            this.listBoxWyniki = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // listBoxWyniki
            // 
            this.listBoxWyniki.FormattingEnabled = true;
            this.listBoxWyniki.ItemHeight = 16;
            this.listBoxWyniki.Location = new System.Drawing.Point(12, 12);
            this.listBoxWyniki.Name = "listBoxWyniki";
            this.listBoxWyniki.Size = new System.Drawing.Size(376, 420);
            this.listBoxWyniki.TabIndex = 0;
            // 
            // FormWyniki
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(408, 450);
            this.Controls.Add(this.listBoxWyniki);
            this.Name = "FormWyniki";
            this.Text = "FormWyniki";
            this.Load += new System.EventHandler(this.FormWyniki_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxWyniki;
    }
}