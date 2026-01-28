namespace SonrisaFelizWinFormNet.Forms
{
    partial class PacienteDataViewForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PacienteDataViewForm));
            this.LbNombre = new System.Windows.Forms.Label();
            this.DgHistorial = new System.Windows.Forms.DataGridView();
            this.DgObraSocial = new System.Windows.Forms.DataGridView();
            this.BtnAddObraSocial = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.LbDni = new System.Windows.Forms.Label();
            this.LbTelefono = new System.Windows.Forms.Label();
            this.LbEmail = new System.Windows.Forms.Label();
            this.LbNacimiento = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.BtnAgregarPrestacion = new System.Windows.Forms.Button();
            this.BtnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DgHistorial)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DgObraSocial)).BeginInit();
            this.SuspendLayout();
            // 
            // LbNombre
            // 
            this.LbNombre.AutoSize = true;
            this.LbNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbNombre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(34)))), ((int)(((byte)(83)))));
            this.LbNombre.Location = new System.Drawing.Point(248, 9);
            this.LbNombre.Name = "LbNombre";
            this.LbNombre.Size = new System.Drawing.Size(86, 31);
            this.LbNombre.TabIndex = 0;
            this.LbNombre.Text = "label1";
            this.LbNombre.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // DgHistorial
            // 
            this.DgHistorial.BackgroundColor = System.Drawing.Color.SteelBlue;
            this.DgHistorial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgHistorial.Location = new System.Drawing.Point(12, 288);
            this.DgHistorial.Name = "DgHistorial";
            this.DgHistorial.Size = new System.Drawing.Size(633, 150);
            this.DgHistorial.TabIndex = 1;
            // 
            // DgObraSocial
            // 
            this.DgObraSocial.BackgroundColor = System.Drawing.Color.SteelBlue;
            this.DgObraSocial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgObraSocial.Location = new System.Drawing.Point(405, 85);
            this.DgObraSocial.Name = "DgObraSocial";
            this.DgObraSocial.Size = new System.Drawing.Size(240, 150);
            this.DgObraSocial.TabIndex = 2;
            // 
            // BtnAddObraSocial
            // 
            this.BtnAddObraSocial.BackColor = System.Drawing.Color.OrangeRed;
            this.BtnAddObraSocial.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnAddObraSocial.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.BtnAddObraSocial.Location = new System.Drawing.Point(492, 241);
            this.BtnAddObraSocial.Name = "BtnAddObraSocial";
            this.BtnAddObraSocial.Size = new System.Drawing.Size(75, 23);
            this.BtnAddObraSocial.TabIndex = 3;
            this.BtnAddObraSocial.Text = "Agregar";
            this.BtnAddObraSocial.UseVisualStyleBackColor = false;
            this.BtnAddObraSocial.Click += new System.EventHandler(this.BtnAddObraSocial_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(34)))), ((int)(((byte)(83)))));
            this.label1.Location = new System.Drawing.Point(9, 85);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 17);
            this.label1.TabIndex = 4;
            this.label1.Text = "D.N.I:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(34)))), ((int)(((byte)(83)))));
            this.label2.Location = new System.Drawing.Point(9, 124);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 17);
            this.label2.TabIndex = 5;
            this.label2.Text = "Telefono:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(34)))), ((int)(((byte)(83)))));
            this.label3.Location = new System.Drawing.Point(9, 163);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 17);
            this.label3.TabIndex = 6;
            this.label3.Text = "E-Mail:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(34)))), ((int)(((byte)(83)))));
            this.label4.Location = new System.Drawing.Point(9, 203);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(143, 17);
            this.label4.TabIndex = 7;
            this.label4.Text = "Fecha de nacimiento:";
            // 
            // LbDni
            // 
            this.LbDni.AutoSize = true;
            this.LbDni.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbDni.ForeColor = System.Drawing.Color.OrangeRed;
            this.LbDni.Location = new System.Drawing.Point(58, 85);
            this.LbDni.Name = "LbDni";
            this.LbDni.Size = new System.Drawing.Size(43, 17);
            this.LbDni.TabIndex = 8;
            this.LbDni.Text = "D.N.I:";
            // 
            // LbTelefono
            // 
            this.LbTelefono.AutoSize = true;
            this.LbTelefono.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbTelefono.ForeColor = System.Drawing.Color.OrangeRed;
            this.LbTelefono.Location = new System.Drawing.Point(83, 124);
            this.LbTelefono.Name = "LbTelefono";
            this.LbTelefono.Size = new System.Drawing.Size(43, 17);
            this.LbTelefono.TabIndex = 9;
            this.LbTelefono.Text = "D.N.I:";
            // 
            // LbEmail
            // 
            this.LbEmail.AutoSize = true;
            this.LbEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbEmail.ForeColor = System.Drawing.Color.OrangeRed;
            this.LbEmail.Location = new System.Drawing.Point(66, 163);
            this.LbEmail.Name = "LbEmail";
            this.LbEmail.Size = new System.Drawing.Size(43, 17);
            this.LbEmail.TabIndex = 10;
            this.LbEmail.Text = "D.N.I:";
            // 
            // LbNacimiento
            // 
            this.LbNacimiento.AutoSize = true;
            this.LbNacimiento.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbNacimiento.ForeColor = System.Drawing.Color.OrangeRed;
            this.LbNacimiento.Location = new System.Drawing.Point(158, 203);
            this.LbNacimiento.Name = "LbNacimiento";
            this.LbNacimiento.Size = new System.Drawing.Size(43, 17);
            this.LbNacimiento.TabIndex = 11;
            this.LbNacimiento.Text = "D.N.I:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 268);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(108, 17);
            this.label5.TabIndex = 12;
            this.label5.Text = "Historial Médico";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(402, 65);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(82, 17);
            this.label6.TabIndex = 13;
            this.label6.Text = "Obra Social";
            // 
            // BtnAgregarPrestacion
            // 
            this.BtnAgregarPrestacion.BackColor = System.Drawing.Color.OrangeRed;
            this.BtnAgregarPrestacion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnAgregarPrestacion.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.BtnAgregarPrestacion.Location = new System.Drawing.Point(12, 444);
            this.BtnAgregarPrestacion.Name = "BtnAgregarPrestacion";
            this.BtnAgregarPrestacion.Size = new System.Drawing.Size(75, 23);
            this.BtnAgregarPrestacion.TabIndex = 14;
            this.BtnAgregarPrestacion.Text = "Agregar";
            this.BtnAgregarPrestacion.UseVisualStyleBackColor = false;
            this.BtnAgregarPrestacion.Click += new System.EventHandler(this.BtnAgregarPrestacion_Click);
            // 
            // BtnClose
            // 
            this.BtnClose.BackColor = System.Drawing.Color.Crimson;
            this.BtnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnClose.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.BtnClose.Location = new System.Drawing.Point(570, 447);
            this.BtnClose.Name = "BtnClose";
            this.BtnClose.Size = new System.Drawing.Size(75, 23);
            this.BtnClose.TabIndex = 15;
            this.BtnClose.Text = "Cerrar";
            this.BtnClose.UseVisualStyleBackColor = false;
            this.BtnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // PacienteDataViewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(664, 482);
            this.Controls.Add(this.BtnClose);
            this.Controls.Add(this.BtnAgregarPrestacion);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.LbNacimiento);
            this.Controls.Add(this.LbEmail);
            this.Controls.Add(this.LbTelefono);
            this.Controls.Add(this.LbDni);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BtnAddObraSocial);
            this.Controls.Add(this.DgObraSocial);
            this.Controls.Add(this.DgHistorial);
            this.Controls.Add(this.LbNombre);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "PacienteDataViewForm";
            this.Text = "Paciente";
            this.Load += new System.EventHandler(this.PacienteDataViewForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DgHistorial)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DgObraSocial)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LbNombre;
        private System.Windows.Forms.DataGridView DgHistorial;
        private System.Windows.Forms.DataGridView DgObraSocial;
        private System.Windows.Forms.Button BtnAddObraSocial;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label LbDni;
        private System.Windows.Forms.Label LbTelefono;
        private System.Windows.Forms.Label LbEmail;
        private System.Windows.Forms.Label LbNacimiento;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button BtnAgregarPrestacion;
        private System.Windows.Forms.Button BtnClose;
    }
}