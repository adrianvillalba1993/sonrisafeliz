namespace SonrisaFelizWinFormNet
{
    partial class ContainerForm
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ContainerForm));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.logToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.SmLogin = new System.Windows.Forms.ToolStripMenuItem();
            this.SmLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.SmExit = new System.Windows.Forms.ToolStripMenuItem();
            this.pacienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.SmVerPaciente = new System.Windows.Forms.ToolStripMenuItem();
            this.SmNuevoPaciente = new System.Windows.Forms.ToolStripMenuItem();
            this.obraSocialToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.SmVerPrestaciones = new System.Windows.Forms.ToolStripMenuItem();
            this.SmNuevaPrestacion = new System.Windows.Forms.ToolStripMenuItem();
            this.obraSocialToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.SmVerObraSocial = new System.Windows.Forms.ToolStripMenuItem();
            this.SmNuevaObraSocial = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.SteelBlue;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.logToolStripMenuItem,
            this.pacienteToolStripMenuItem,
            this.obraSocialToolStripMenuItem,
            this.obraSocialToolStripMenuItem1});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1011, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // logToolStripMenuItem
            // 
            this.logToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SmLogin,
            this.SmLogout,
            this.SmExit});
            this.logToolStripMenuItem.Name = "logToolStripMenuItem";
            this.logToolStripMenuItem.Size = new System.Drawing.Size(39, 20);
            this.logToolStripMenuItem.Text = "Log";
            // 
            // SmLogin
            // 
            this.SmLogin.Name = "SmLogin";
            this.SmLogin.Size = new System.Drawing.Size(180, 22);
            this.SmLogin.Text = "Login";
            this.SmLogin.Click += new System.EventHandler(this.SmLogin_Click);
            // 
            // SmLogout
            // 
            this.SmLogout.Name = "SmLogout";
            this.SmLogout.Size = new System.Drawing.Size(180, 22);
            this.SmLogout.Text = "Logout";
            // 
            // SmExit
            // 
            this.SmExit.Name = "SmExit";
            this.SmExit.Size = new System.Drawing.Size(180, 22);
            this.SmExit.Text = "Exit";
            this.SmExit.Click += new System.EventHandler(this.SmExit_Click);
            // 
            // pacienteToolStripMenuItem
            // 
            this.pacienteToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SmVerPaciente,
            this.SmNuevoPaciente});
            this.pacienteToolStripMenuItem.Name = "pacienteToolStripMenuItem";
            this.pacienteToolStripMenuItem.Size = new System.Drawing.Size(64, 20);
            this.pacienteToolStripMenuItem.Text = "Paciente";
            // 
            // SmVerPaciente
            // 
            this.SmVerPaciente.Name = "SmVerPaciente";
            this.SmVerPaciente.Size = new System.Drawing.Size(180, 22);
            this.SmVerPaciente.Text = "Ver";
            this.SmVerPaciente.Click += new System.EventHandler(this.nuevoToolStripMenuItem_Click);
            // 
            // SmNuevoPaciente
            // 
            this.SmNuevoPaciente.Name = "SmNuevoPaciente";
            this.SmNuevoPaciente.Size = new System.Drawing.Size(180, 22);
            this.SmNuevoPaciente.Text = "Nuevo";
            this.SmNuevoPaciente.Click += new System.EventHandler(this.SmNuevoPaciente_Click);
            // 
            // obraSocialToolStripMenuItem
            // 
            this.obraSocialToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SmVerPrestaciones,
            this.SmNuevaPrestacion});
            this.obraSocialToolStripMenuItem.Name = "obraSocialToolStripMenuItem";
            this.obraSocialToolStripMenuItem.Size = new System.Drawing.Size(85, 20);
            this.obraSocialToolStripMenuItem.Text = "Prestaciones";
            // 
            // SmVerPrestaciones
            // 
            this.SmVerPrestaciones.Name = "SmVerPrestaciones";
            this.SmVerPrestaciones.Size = new System.Drawing.Size(109, 22);
            this.SmVerPrestaciones.Text = "Ver";
            this.SmVerPrestaciones.Click += new System.EventHandler(this.SmVerPrestaciones_Click);
            // 
            // SmNuevaPrestacion
            // 
            this.SmNuevaPrestacion.Name = "SmNuevaPrestacion";
            this.SmNuevaPrestacion.Size = new System.Drawing.Size(109, 22);
            this.SmNuevaPrestacion.Text = "Nuevo";
            this.SmNuevaPrestacion.Click += new System.EventHandler(this.SmNuevaPrestacion_Click);
            // 
            // obraSocialToolStripMenuItem1
            // 
            this.obraSocialToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SmVerObraSocial,
            this.SmNuevaObraSocial});
            this.obraSocialToolStripMenuItem1.Name = "obraSocialToolStripMenuItem1";
            this.obraSocialToolStripMenuItem1.Size = new System.Drawing.Size(79, 20);
            this.obraSocialToolStripMenuItem1.Text = "Obra Social";
            this.obraSocialToolStripMenuItem1.Click += new System.EventHandler(this.obraSocialToolStripMenuItem1_Click);
            // 
            // SmVerObraSocial
            // 
            this.SmVerObraSocial.Name = "SmVerObraSocial";
            this.SmVerObraSocial.Size = new System.Drawing.Size(180, 22);
            this.SmVerObraSocial.Text = "Ver";
            this.SmVerObraSocial.Click += new System.EventHandler(this.SmVerObraSocial_Click);
            // 
            // SmNuevaObraSocial
            // 
            this.SmNuevaObraSocial.Name = "SmNuevaObraSocial";
            this.SmNuevaObraSocial.Size = new System.Drawing.Size(180, 22);
            this.SmNuevaObraSocial.Text = "Nuevo";
            this.SmNuevaObraSocial.Click += new System.EventHandler(this.SmNuevaObraSocial_Click);
            // 
            // ContainerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.BackgroundImage = global::SonrisaFelizWinFormNet.Properties.Resources.Logo_SonrisaFeliz_1738x545;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(1011, 526);
            this.Controls.Add(this.menuStrip1);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "ContainerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sonrisa Feliz";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.ContainerForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem logToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem SmLogin;
        private System.Windows.Forms.ToolStripMenuItem SmLogout;
        private System.Windows.Forms.ToolStripMenuItem SmExit;
        private System.Windows.Forms.ToolStripMenuItem pacienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem SmVerPaciente;
        private System.Windows.Forms.ToolStripMenuItem SmNuevoPaciente;
        private System.Windows.Forms.ToolStripMenuItem obraSocialToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem SmVerPrestaciones;
        private System.Windows.Forms.ToolStripMenuItem SmNuevaPrestacion;
        private System.Windows.Forms.ToolStripMenuItem obraSocialToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem SmVerObraSocial;
        private System.Windows.Forms.ToolStripMenuItem SmNuevaObraSocial;
    }
}

