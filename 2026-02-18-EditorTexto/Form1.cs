using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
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
                string dir = ofdFont.FileName;
                rtForm.Text = File.ReadAllText(dir);

                string cadenaXML = Path.ChangeExtension(dir, ".xml");

                if (File.Exists(cadenaXML))
                {
                    XDocument doc = XDocument.Load(cadenaXML);

                    string fString = doc.Root.Element("Fuente").Value;
                    string cString = doc.Root.Element("Color").Value;

                    FontConverter fc = new FontConverter();
                    rtForm.Font = (Font)fc.ConvertFromString(fString);

                    rtForm.ForeColor = ColorTranslator.FromHtml(cString);
                }
            }
        }



        private void guardarComoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Guardar();
        }

        public void Guardar()
        {
            sfdForm.Filter = "Archivos de texto|*.txt";
            if (sfdForm.ShowDialog() == DialogResult.OK)
            {
                ruta = sfdForm.FileName;
                string rutaXml = Path.ChangeExtension(ruta, ".xml");

                File.WriteAllText(ruta, rtForm.Text);

                FontConverter fc = new FontConverter();
                string fuenteTexto = fc.ConvertToString(rtForm.Font);

                string colorTexto = ColorTranslator.ToHtml(rtForm.ForeColor);

                XElement xml = new XElement("Config",
                    new XElement("Fuente", fuenteTexto),
                    new XElement("Color", colorTexto)
                );
                xml.Save(rutaXml);

                MessageBox.Show("Guardado con éxito");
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
    }
}