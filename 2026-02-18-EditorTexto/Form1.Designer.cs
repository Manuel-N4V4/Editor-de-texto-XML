namespace _2026_02_18_EditorTexto
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            rtForm = new RichTextBox();
            mnStrip = new MenuStrip();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            nuevoToolStripMenuItem = new ToolStripMenuItem();
            abrirToolStripMenuItem = new ToolStripMenuItem();
            guardarToolStripMenuItem = new ToolStripMenuItem();
            guardarComoToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            editorToolStripMenuItem = new ToolStripMenuItem();
            fuenteToolStripMenuItem = new ToolStripMenuItem();
            colorToolStripMenuItem = new ToolStripMenuItem();
            stsStrip = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            sfdForm = new SaveFileDialog();
            fntForm = new FontDialog();
            clrForm = new ColorDialog();
            ofdFont = new OpenFileDialog();
            btnLimpiar = new Button();
            mnStrip.SuspendLayout();
            stsStrip.SuspendLayout();
            SuspendLayout();
            // 
            // rtForm
            // 
            rtForm.Location = new Point(21, 36);
            rtForm.Name = "rtForm";
            rtForm.Size = new Size(525, 289);
            rtForm.TabIndex = 0;
            rtForm.Text = "";
            // 
            // mnStrip
            // 
            mnStrip.ImageScalingSize = new Size(20, 20);
            mnStrip.Items.AddRange(new ToolStripItem[] { archivoToolStripMenuItem, editorToolStripMenuItem });
            mnStrip.Location = new Point(0, 0);
            mnStrip.Name = "mnStrip";
            mnStrip.Size = new Size(565, 28);
            mnStrip.TabIndex = 1;
            mnStrip.Text = "menuStrip1";
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { nuevoToolStripMenuItem, abrirToolStripMenuItem, guardarToolStripMenuItem, guardarComoToolStripMenuItem, salirToolStripMenuItem });
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(73, 24);
            archivoToolStripMenuItem.Text = "Archivo";
            archivoToolStripMenuItem.Click += archivoToolStripMenuItem_Click;
            // 
            // nuevoToolStripMenuItem
            // 
            nuevoToolStripMenuItem.Name = "nuevoToolStripMenuItem";
            nuevoToolStripMenuItem.Size = new Size(187, 26);
            nuevoToolStripMenuItem.Text = "Nuevo";
            nuevoToolStripMenuItem.Click += nuevoToolStripMenuItem_Click;
            // 
            // abrirToolStripMenuItem
            // 
            abrirToolStripMenuItem.Name = "abrirToolStripMenuItem";
            abrirToolStripMenuItem.Size = new Size(187, 26);
            abrirToolStripMenuItem.Text = "Abrir";
            abrirToolStripMenuItem.Click += abrirToolStripMenuItem_Click;
            // 
            // guardarToolStripMenuItem
            // 
            guardarToolStripMenuItem.Name = "guardarToolStripMenuItem";
            guardarToolStripMenuItem.Size = new Size(187, 26);
            guardarToolStripMenuItem.Text = "Guardar";
            guardarToolStripMenuItem.Click += guardarToolStripMenuItem_Click;
            // 
            // guardarComoToolStripMenuItem
            // 
            guardarComoToolStripMenuItem.Name = "guardarComoToolStripMenuItem";
            guardarComoToolStripMenuItem.Size = new Size(187, 26);
            guardarComoToolStripMenuItem.Text = "Guardar como";
            guardarComoToolStripMenuItem.Click += guardarComoToolStripMenuItem_Click;
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(187, 26);
            salirToolStripMenuItem.Text = "Salir";
            salirToolStripMenuItem.Click += salirToolStripMenuItem_Click;
            // 
            // editorToolStripMenuItem
            // 
            editorToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { fuenteToolStripMenuItem, colorToolStripMenuItem });
            editorToolStripMenuItem.Name = "editorToolStripMenuItem";
            editorToolStripMenuItem.Size = new Size(63, 24);
            editorToolStripMenuItem.Text = "Editor";
            // 
            // fuenteToolStripMenuItem
            // 
            fuenteToolStripMenuItem.Name = "fuenteToolStripMenuItem";
            fuenteToolStripMenuItem.Size = new Size(136, 26);
            fuenteToolStripMenuItem.Text = "Fuente";
            fuenteToolStripMenuItem.Click += fuenteToolStripMenuItem_Click;
            // 
            // colorToolStripMenuItem
            // 
            colorToolStripMenuItem.Name = "colorToolStripMenuItem";
            colorToolStripMenuItem.Size = new Size(136, 26);
            colorToolStripMenuItem.Text = "Color";
            colorToolStripMenuItem.Click += colorToolStripMenuItem_Click;
            // 
            // stsStrip
            // 
            stsStrip.ImageScalingSize = new Size(20, 20);
            stsStrip.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1 });
            stsStrip.Location = new Point(0, 376);
            stsStrip.Name = "stsStrip";
            stsStrip.Size = new Size(565, 26);
            stsStrip.TabIndex = 2;
            stsStrip.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(64, 20);
            toolStripStatusLabel1.Text = "Palabras";
            toolStripStatusLabel1.Click += toolStripStatusLabel1_Click;
            // 
            // ofdFont
            // 
            ofdFont.FileName = "openFileDialog2";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(459, 331);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 3;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(565, 402);
            Controls.Add(btnLimpiar);
            Controls.Add(stsStrip);
            Controls.Add(rtForm);
            Controls.Add(mnStrip);
            MainMenuStrip = mnStrip;
            Name = "Form1";
            Text = "Form1";
            mnStrip.ResumeLayout(false);
            mnStrip.PerformLayout();
            stsStrip.ResumeLayout(false);
            stsStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox rtForm;
        private MenuStrip mnStrip;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem nuevoToolStripMenuItem;
        private ToolStripMenuItem abrirToolStripMenuItem;
        private ToolStripMenuItem guardarToolStripMenuItem;
        private ToolStripMenuItem guardarComoToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
        private ToolStripMenuItem editorToolStripMenuItem;
        private StatusStrip stsStrip;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog sfdForm;
        private FontDialog fntForm;
        private ColorDialog clrForm;
        private ToolStripMenuItem fuenteToolStripMenuItem;
        private ToolStripMenuItem colorToolStripMenuItem;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private OpenFileDialog ofdFont;
        private Button btnLimpiar;
    }
}
