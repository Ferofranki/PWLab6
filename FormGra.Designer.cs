namespace PWLab6
{
    partial class FormGra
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
            this.components = new System.ComponentModel.Container();
            this.lblCzas = new System.Windows.Forms.Label();
            this.tableLayoutPanelPlansza = new System.Windows.Forms.TableLayoutPanel();
            this.timerCzas = new System.Windows.Forms.Timer(this.components);
            this.timerPojawianie = new System.Windows.Forms.Timer(this.components);
            this.timerZnikanie = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // lblCzas
            // 
            this.lblCzas.AutoSize = true;
            this.lblCzas.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCzas.Location = new System.Drawing.Point(12, 9);
            this.lblCzas.Name = "lblCzas";
            this.lblCzas.Size = new System.Drawing.Size(95, 39);
            this.lblCzas.TabIndex = 0;
            this.lblCzas.Text = "Czas";
            // 
            // tableLayoutPanelPlansza
            // 
            this.tableLayoutPanelPlansza.AutoSize = true;
            this.tableLayoutPanelPlansza.ColumnCount = 2;
            this.tableLayoutPanelPlansza.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelPlansza.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelPlansza.Location = new System.Drawing.Point(19, 51);
            this.tableLayoutPanelPlansza.Name = "tableLayoutPanelPlansza";
            this.tableLayoutPanelPlansza.RowCount = 2;
            this.tableLayoutPanelPlansza.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelPlansza.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelPlansza.Size = new System.Drawing.Size(303, 387);
            this.tableLayoutPanelPlansza.TabIndex = 1;
            // 
            // timerCzas
            // 
            this.timerCzas.Interval = 1000;
            // 
            // timerPojawianie
            // 
            this.timerPojawianie.Interval = 3000;
            // 
            // timerZnikanie
            // 
            this.timerZnikanie.Interval = 1000;
            // 
            // FormGra
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(350, 452);
            this.Controls.Add(this.tableLayoutPanelPlansza);
            this.Controls.Add(this.lblCzas);
            this.Name = "FormGra";
            this.Text = "FormGra";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCzas;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelPlansza;
        private System.Windows.Forms.Timer timerCzas;
        private System.Windows.Forms.Timer timerPojawianie;
        private System.Windows.Forms.Timer timerZnikanie;
    }
}