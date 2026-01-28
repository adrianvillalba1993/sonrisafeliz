namespace SonrisaFelizWinFormNet.Forms
{
    partial class NewPrestacion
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NewPrestacion));
            this.label1 = new System.Windows.Forms.Label();
            this.TbTitulo = new System.Windows.Forms.TextBox();
            this.RtbDescripcion = new System.Windows.Forms.RichTextBox();
            this.TbPrecio = new System.Windows.Forms.TextBox();
            this.CbTipoPrestacion = new System.Windows.Forms.ComboBox();
            this.ChbEsUrgente = new System.Windows.Forms.CheckBox();
            this.BtnCrear = new System.Windows.Forms.Button();
            this.BtnCancelar = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.LbCamObligatorioNombre = new System.Windows.Forms.Label();
            this.LbCamObligatorioDesc = new System.Windows.Forms.Label();
            this.LbCampObligatorioTipo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(34)))), ((int)(((byte)(83)))));
            this.label1.Location = new System.Drawing.Point(83, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(158, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nuevo Servicio";
            // 
            // TbTitulo
            // 
            this.TbTitulo.Location = new System.Drawing.Point(12, 84);
            this.TbTitulo.Name = "TbTitulo";
            this.TbTitulo.Size = new System.Drawing.Size(304, 20);
            this.TbTitulo.TabIndex = 1;
            // 
            // RtbDescripcion
            // 
            this.RtbDescripcion.Location = new System.Drawing.Point(12, 147);
            this.RtbDescripcion.Name = "RtbDescripcion";
            this.RtbDescripcion.Size = new System.Drawing.Size(304, 96);
            this.RtbDescripcion.TabIndex = 2;
            this.RtbDescripcion.Text = "";
            // 
            // TbPrecio
            // 
            this.TbPrecio.Location = new System.Drawing.Point(12, 290);
            this.TbPrecio.Name = "TbPrecio";
            this.TbPrecio.Size = new System.Drawing.Size(111, 20);
            this.TbPrecio.TabIndex = 3;
            // 
            // CbTipoPrestacion
            // 
            this.CbTipoPrestacion.FormattingEnabled = true;
            this.CbTipoPrestacion.Location = new System.Drawing.Point(195, 290);
            this.CbTipoPrestacion.Name = "CbTipoPrestacion";
            this.CbTipoPrestacion.Size = new System.Drawing.Size(121, 21);
            this.CbTipoPrestacion.TabIndex = 4;
            // 
            // ChbEsUrgente
            // 
            this.ChbEsUrgente.AutoSize = true;
            this.ChbEsUrgente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(34)))), ((int)(((byte)(83)))));
            this.ChbEsUrgente.Location = new System.Drawing.Point(116, 350);
            this.ChbEsUrgente.Name = "ChbEsUrgente";
            this.ChbEsUrgente.Size = new System.Drawing.Size(79, 17);
            this.ChbEsUrgente.TabIndex = 5;
            this.ChbEsUrgente.Text = "Es Urgente";
            this.ChbEsUrgente.UseVisualStyleBackColor = true;
            // 
            // BtnCrear
            // 
            this.BtnCrear.BackColor = System.Drawing.Color.OrangeRed;
            this.BtnCrear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnCrear.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCrear.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.BtnCrear.Location = new System.Drawing.Point(152, 415);
            this.BtnCrear.Name = "BtnCrear";
            this.BtnCrear.Size = new System.Drawing.Size(75, 23);
            this.BtnCrear.TabIndex = 6;
            this.BtnCrear.Text = "Crear";
            this.BtnCrear.UseVisualStyleBackColor = false;
            this.BtnCrear.Click += new System.EventHandler(this.BtnCrear_Click);
            // 
            // BtnCancelar
            // 
            this.BtnCancelar.BackColor = System.Drawing.Color.Crimson;
            this.BtnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCancelar.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.BtnCancelar.Location = new System.Drawing.Point(247, 415);
            this.BtnCancelar.Name = "BtnCancelar";
            this.BtnCancelar.Size = new System.Drawing.Size(75, 23);
            this.BtnCancelar.TabIndex = 7;
            this.BtnCancelar.Text = "Cancelar";
            this.BtnCancelar.UseVisualStyleBackColor = false;
            this.BtnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(34)))), ((int)(((byte)(83)))));
            this.label2.Location = new System.Drawing.Point(12, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "Nombre";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(34)))), ((int)(((byte)(83)))));
            this.label3.Location = new System.Drawing.Point(12, 131);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 13);
            this.label3.TabIndex = 9;
            this.label3.Text = "Descripción";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(34)))), ((int)(((byte)(83)))));
            this.label4.Location = new System.Drawing.Point(12, 274);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(37, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "Precio";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(34)))), ((int)(((byte)(83)))));
            this.label5.Location = new System.Drawing.Point(192, 274);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(96, 13);
            this.label5.TabIndex = 11;
            this.label5.Text = "Tipo de Prestación";
            // 
            // LbCamObligatorioNombre
            // 
            this.LbCamObligatorioNombre.AutoSize = true;
            this.LbCamObligatorioNombre.ForeColor = System.Drawing.Color.DarkRed;
            this.LbCamObligatorioNombre.Location = new System.Drawing.Point(229, 68);
            this.LbCamObligatorioNombre.Name = "LbCamObligatorioNombre";
            this.LbCamObligatorioNombre.Size = new System.Drawing.Size(87, 13);
            this.LbCamObligatorioNombre.TabIndex = 12;
            this.LbCamObligatorioNombre.Text = "*Capo obligatorio";
            // 
            // LbCamObligatorioDesc
            // 
            this.LbCamObligatorioDesc.AutoSize = true;
            this.LbCamObligatorioDesc.ForeColor = System.Drawing.Color.DarkRed;
            this.LbCamObligatorioDesc.Location = new System.Drawing.Point(229, 131);
            this.LbCamObligatorioDesc.Name = "LbCamObligatorioDesc";
            this.LbCamObligatorioDesc.Size = new System.Drawing.Size(87, 13);
            this.LbCamObligatorioDesc.TabIndex = 13;
            this.LbCamObligatorioDesc.Text = "*Capo obligatorio";
            // 
            // LbCampObligatorioTipo
            // 
            this.LbCampObligatorioTipo.AutoSize = true;
            this.LbCampObligatorioTipo.ForeColor = System.Drawing.Color.DarkRed;
            this.LbCampObligatorioTipo.Location = new System.Drawing.Point(229, 314);
            this.LbCampObligatorioTipo.Name = "LbCampObligatorioTipo";
            this.LbCampObligatorioTipo.Size = new System.Drawing.Size(87, 13);
            this.LbCampObligatorioTipo.TabIndex = 14;
            this.LbCampObligatorioTipo.Text = "*Capo obligatorio";
            // 
            // NewPrestacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(328, 450);
            this.Controls.Add(this.LbCampObligatorioTipo);
            this.Controls.Add(this.LbCamObligatorioDesc);
            this.Controls.Add(this.LbCamObligatorioNombre);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.BtnCancelar);
            this.Controls.Add(this.BtnCrear);
            this.Controls.Add(this.ChbEsUrgente);
            this.Controls.Add(this.CbTipoPrestacion);
            this.Controls.Add(this.TbPrecio);
            this.Controls.Add(this.RtbDescripcion);
            this.Controls.Add(this.TbTitulo);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "NewPrestacion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nuevo Servicio";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TbTitulo;
        private System.Windows.Forms.RichTextBox RtbDescripcion;
        private System.Windows.Forms.TextBox TbPrecio;
        private System.Windows.Forms.ComboBox CbTipoPrestacion;
        private System.Windows.Forms.CheckBox ChbEsUrgente;
        private System.Windows.Forms.Button BtnCrear;
        private System.Windows.Forms.Button BtnCancelar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label LbCamObligatorioNombre;
        private System.Windows.Forms.Label LbCamObligatorioDesc;
        private System.Windows.Forms.Label LbCampObligatorioTipo;
    }
}