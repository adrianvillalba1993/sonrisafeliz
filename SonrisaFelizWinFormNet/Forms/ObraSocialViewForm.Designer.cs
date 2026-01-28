namespace SonrisaFelizWinFormNet.Forms
{
    partial class ObraSocialViewForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ObraSocialViewForm));
            this.DgObraSocial = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DgObraSocial)).BeginInit();
            this.SuspendLayout();
            // 
            // DgObraSocial
            // 
            this.DgObraSocial.BackgroundColor = System.Drawing.Color.SteelBlue;
            this.DgObraSocial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgObraSocial.Location = new System.Drawing.Point(12, 53);
            this.DgObraSocial.Name = "DgObraSocial";
            this.DgObraSocial.Size = new System.Drawing.Size(234, 362);
            this.DgObraSocial.TabIndex = 0;
            this.DgObraSocial.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgObraSocial_CellDoubleClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(34)))), ((int)(((byte)(83)))));
            this.label1.Location = new System.Drawing.Point(24, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(212, 31);
            this.label1.TabIndex = 1;
            this.label1.Text = "Obras Sociales";
            // 
            // ObraSocialViewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(259, 428);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.DgObraSocial);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ObraSocialViewForm";
            this.Text = "Obras Sociales";
            this.Load += new System.EventHandler(this.ObraSocialViewForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DgObraSocial)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView DgObraSocial;
        private System.Windows.Forms.Label label1;
    }
}