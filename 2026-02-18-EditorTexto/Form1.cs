using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using System.Xml.Linq;

namespace _2026_02_18_EditorTexto
{
    public partial class Form1 : Form
    {
        
        string ruta;
        bool abierto = false;

        public Form1()
        {
            InitializeComponent();
            MessageBox.Show("Nombre: Juan Manuel Vielma Navarro","Alumno");
        }

        private void archivoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }

        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtForm.Clear();
            abierto = false;
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ofdFont.Filter = "Archivo de texto|*.txt";

            if (ofdFont.ShowDialog() == DialogResult.OK)
            {
                rtForm.Text = File.ReadAllText(ofdFont.FileName);

                string cadenaXML = Path.ChangeExtension(ofdFont.FileName, ".xml");

                if (File.Exists(cadenaXML))
                {
                    XDocument doc = XDocument.Load(cadenaXML);
                    string fuente = doc.Root.Element("Fuente").Value;
                    string color = doc.Root.Element("Color").Value;

                    FontConverter fc = new FontConverter();
                    rtForm.Font = (Font)fc.ConvertFromString(fuente);
                    rtForm.ForeColor = ColorTranslator.FromHtml(color);
                }
            }
        }
        private void guardarComoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Guardar();
        }

        public void Guardar()
        {
            sfdForm.Filter = "Archivo de texto|*.txt";

            if (sfdForm.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(sfdForm.FileName, rtForm.Text);

                string cadenaXML = Path.ChangeExtension(sfdForm.FileName, ".xml");

                FontConverter fc = new FontConverter();
                string fuente = fc.ConvertToString(rtForm.Font);
                string color = ColorTranslator.ToHtml(rtForm.ForeColor);

                XElement xe = new XElement("Config", new XElement("Fuente", fuente), new XElement("Color", color));
                xe.Save(cadenaXML);
            }
        }


        private void fuenteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fntForm.ShowDialog() == DialogResult.OK)
                rtForm.Font = fntForm.Font;
        }

        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (clrForm.ShowDialog() == DialogResult.OK)
                rtForm.ForeColor = clrForm.Color;
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            rtForm.Clear();
        }
    }
}