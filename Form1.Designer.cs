namespace PWLab6
{
    partial class Form1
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
            this.btnStart = new System.Windows.Forms.Button();
            this.btnUstawienia = new System.Windows.Forms.Button();
            this.btnKoniec = new System.Windows.Forms.Button();
            this.btnWyniki = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(21, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(308, 48);
            this.label1.TabIndex = 0;
            this.label1.Text = "ZŁAP HYRAXY";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(107, 116);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(156, 60);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "START";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click_1);
            // 
            // btnUstawienia
            // 
            this.btnUstawienia.Location = new System.Drawing.Point(107, 182);
            this.btnUstawienia.Name = "btnUstawienia";
            this.btnUstawienia.Size = new System.Drawing.Size(156, 59);
            this.btnUstawienia.TabIndex = 2;
            this.btnUstawienia.Text = "USTAWIENIA";
            this.btnUstawienia.UseVisualStyleBackColor = true;
            this.btnUstawienia.Click += new System.EventHandler(this.btnUstawienia_Click);
            // 
            // btnKoniec
            // 
            this.btnKoniec.Location = new System.Drawing.Point(107, 249);
            this.btnKoniec.Name = "btnKoniec";
            this.btnKoniec.Size = new System.Drawing.Size(156, 61);
            this.btnKoniec.TabIndex = 3;
            this.btnKoniec.Text = "KONIEC";
            this.btnKoniec.UseVisualStyleBackColor = true;
            this.btnKoniec.Click += new System.EventHandler(this.btnKoniec_Click);
            // 
            // btnWyniki
            // 
            this.btnWyniki.Location = new System.Drawing.Point(13, 249);
            this.btnWyniki.Name = "btnWyniki";
            this.btnWyniki.Size = new System.Drawing.Size(88, 61);
            this.btnWyniki.TabIndex = 4;
            this.btnWyniki.Text = "WYNIKI";
            this.btnWyniki.UseVisualStyleBackColor = true;
            this.btnWyniki.Click += new System.EventHandler(this.btnWyniki_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(341, 322);
            this.Controls.Add(this.btnWyniki);
            this.Controls.Add(this.btnKoniec);
            this.Controls.Add(this.btnUstawienia);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Złap Hyraxy";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnUstawienia;
        private System.Windows.Forms.Button btnKoniec;
        private System.Windows.Forms.Button btnWyniki;
    }
}

