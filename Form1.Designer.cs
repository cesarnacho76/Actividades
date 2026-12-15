namespace PracticaMenuStrip
{
    partial class Form1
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.txtEditor = new System.Windows.Forms.TextBox();
            this.miArchivo = new System.Windows.Forms.ToolStripMenuItem();
            this.miNuevo = new System.Windows.Forms.ToolStripMenuItem();
            this.miSalir = new System.Windows.Forms.ToolStripMenuItem();
            this.miVer = new System.Windows.Forms.ToolStripMenuItem();
            this.miAjuste = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miArchivo,
            this.miVer});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // txtEditor
            // 
            this.txtEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEditor.Location = new System.Drawing.Point(0, 24);
            this.txtEditor.Multiline = true;
            this.txtEditor.Name = "txtEditor";
            this.txtEditor.Size = new System.Drawing.Size(800, 426);
            this.txtEditor.TabIndex = 1;
            // 
            // miArchivo
            // 
            this.miArchivo.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miNuevo,
            this.miSalir});
            this.miArchivo.Name = "miArchivo";
            this.miArchivo.Size = new System.Drawing.Size(60, 20);
            this.miArchivo.Text = "Archivo";
            // 
            // miNuevo
            // 
            this.miNuevo.Name = "miNuevo";
            this.miNuevo.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.miNuevo.Size = new System.Drawing.Size(180, 22);
            this.miNuevo.Text = "Nuevo";
            this.miNuevo.Click += new System.EventHandler(this.miNuevo_Click);
            // 
            // miSalir
            // 
            this.miSalir.Name = "miSalir";
            this.miSalir.Size = new System.Drawing.Size(180, 22);
            this.miSalir.Text = "Salir";
            this.miSalir.Click += new System.EventHandler(this.miSalir_Click);
            // 
            // miVer
            // 
            this.miVer.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miAjuste});
            this.miVer.Name = "miVer";
            this.miVer.Size = new System.Drawing.Size(35, 20);
            this.miVer.Text = "Ver";
            // 
            // miAjuste
            // 
            this.miAjuste.Checked = true;
            this.miAjuste.CheckOnClick = true;
            this.miAjuste.CheckState = System.Windows.Forms.CheckState.Checked;
            this.miAjuste.Name = "miAjuste";
            this.miAjuste.Size = new System.Drawing.Size(180, 22);
            this.miAjuste.Text = "Ajuste de linea";
            this.miAjuste.Click += new System.EventHandler(this.miAjuste_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtEditor);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem miArchivo;
        private System.Windows.Forms.ToolStripMenuItem miNuevo;
        private System.Windows.Forms.TextBox txtEditor;
        private System.Windows.Forms.ToolStripMenuItem miSalir;
        private System.Windows.Forms.ToolStripMenuItem miVer;
        private System.Windows.Forms.ToolStripMenuItem miAjuste;
    }
}

