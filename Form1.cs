using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace EjercicioOpcional1
{
    public partial class Form1 : Form
    {
        Form2 form2 = null;
        String ruta = "..\\..\\archivos\\config.bin";
        public Form1()
        {
            InitializeComponent();
            Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en");
            try
            {
                using (FileStream fileStream = new FileStream(ruta, FileMode.Open))
                {
                    byte[] bytes = File.ReadAllBytes(ruta); 

                }
            }
            catch (IOException)
            {
                
            }
            
        }

        private void ajusteDeLíneaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.textBox1.WordWrap = ajusteDeLíneaToolStripMenuItem.Checked;
        }

        public Color cambiarColor(Color color)
        {
            ColorDialog dialogoColor = new ColorDialog();
            dialogoColor.AllowFullOpen = false;
            dialogoColor.Color = color;
            if (dialogoColor.ShowDialog() == DialogResult.OK)
            {
                return dialogoColor.Color;
            }
            else
            {
                return color;
            }
        }

        private void textoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Color respuesta = cambiarColor(textBox1.ForeColor);
            textBox1.ForeColor = respuesta;
        }

        private void fondoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Color respuesta = cambiarColor(textBox1.BackColor);
            textBox1.BackColor = respuesta;
        }

        private void cambioDeFuenteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDialog = new FontDialog();
            fontDialog.ShowColor = false;
            fontDialog.Font = textBox1.Font;
            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                textBox1.Font = fontDialog.Font;
            }
        }

        private void guardarTextoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Guardar Archivo";
            saveFileDialog.Filter = "texto (*.txt)|*.txt|archivo de configuración (*.ini)|*.ini|java (*.java)|*.java|C# (*.cs)|*.cs|pyhton (*.py)|*.py|HTML (*.html)|*.html|CSS (*.css)|*.css|xml (*.xml)|*.xml|Todos los archivos|*.*";
            saveFileDialog.ValidateNames = true;
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                StreamWriter s;
                s = new StreamWriter(saveFileDialog.FileName);
                s.Write(textBox1.Text);
                s.Close();
                textBox1.Modified = false;
            }
        }

        private void abrirArchivoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Abrir Archivo";
            openFileDialog.Filter = "texto (*.txt)|*.txt|archivo de configuración (*.ini)|*.ini|java (*.java)|*.java|C# (*.cs)|*.cs|pyhton (*.py)|*.py|HTML (*.html)|*.html|CSS (*.css)|*.css|xml (*.xml)|*.xml|Todos los archivos|*.*";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                StreamReader sr = new StreamReader(openFileDialog.FileName);
                String contenido = sr.ReadToEnd();
                textBox1.Text = contenido;
                sr.Close();
            }
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (textBox1.Modified == true)
            {
                if (MessageBox.Show("¿Seguro que quieres cerrar el editor? Los cambios no guardados se perderan", "Cerrar editor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
            
        }

        private void seleccionarTodoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.SelectAll();
        }

        private void nuevoDocumentoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (textBox1.Modified == true) {
                if (MessageBox.Show("Este documento tiene cambios no guardados, ¿Seguro que quieres crear uno nuevo? Los cambios no guardados se perderan", "Borrar documento actual", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    textBox1.Text = "";
                }
            }
            else
            {
                textBox1.Text = "";
            }
        }

        private void copiarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.Copy();
        }

        private void cortarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.Cut();
        }

        private void pegarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.Paste();
        }

        private void deshacerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (textBox1.Modified)
            {
                if (textBox1.CanUndo)
                {
                    textBox1.Undo();
                    textBox1.Modified = false;
                }
            }
            
        }

        private void informaciónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (form2 == null || form2.Visible == false)
            {
                form2 = new Form2();
                String[] frases = textBox1.Text.Trim().Split('.');
                String[] palabras = textBox1.Text.Trim().Split(' ');
                form2.label1.Text = String.Format("{0,30} {1}\n{2,30} {3}\n{4,30} {5}\n{6,30} {7}\n{8,30} {9}\n", "Punto de inicio de selección:",
                    textBox1.SelectionStart, "Longitud de la selección:", textBox1.SelectionLength, "Cantidad de frases:", frases.Length, 
                    "Cantidad de palabras:", palabras.Length, "Cantidad de caracteres:", textBox1.Text.Length);
            }

            form2.Show();
        }

        private void acercaDeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Esta aplicación simula un editor de texto, con algunas cuantas funciones de los mismos para probar.\nCreado por: Ulises Anibal Baamonde Baudo", "Acerca de...",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (form2 != null && form2.Visible != false)
            {
                String[] frases = textBox1.Text.Trim().Split('.');
                String[] palabras = textBox1.Text.Trim().Split(' ');
                form2.label1.Text = String.Format("{0,30} {1}\n{2,30} {3}\n{4,30} {5}\n{6,30} {7}\n{8,30} {9}\n", "Punto de inicio de selección:",
                    textBox1.SelectionStart, "Longitud de la selección:", textBox1.SelectionLength, "Cantidad de frases:", frases.Length, 
                    "Cantidad de palabras:", palabras.Length, "Cantidad de caracteres:", textBox1.Text.Length);
            }
            if (mAYUSCULASToolStripMenuItem.Checked)
            {
                textBox1.Text = textBox1.Text.ToUpper();
            }
            else if (minúsculasToolStripMenuItem.Checked)
            {
                textBox1.Text = textBox1.Text.ToLower();
            }
        }


        private void textBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (form2 != null && form2.Visible != false)
            {
                String[] frases = textBox1.Text.Trim().Split('.');
                String[] palabras = textBox1.Text.Trim().Split(' ');
                form2.label1.Text = String.Format("{0,30} {1}\n{2,30} {3}\n{4,30} {5}\n{6,30} {7}\n{8,30} {9}\n", "Punto de inicio de selección:",
                    textBox1.SelectionStart, "Longitud de la selección:", textBox1.SelectionLength, "Cantidad de frases:", frases.Length,
                    "Cantidad de palabras:", palabras.Length, "Cantidad de caracteres:", textBox1.Text.Length);
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            using (FileStream fs = new FileStream(ruta, FileMode.Create, FileAccess.Write))
            using (BinaryWriter writer = new BinaryWriter(fs))
            {
                writer.Write(ajusteDeLíneaToolStripMenuItem.Checked);
                if (mAYUSCULASToolStripMenuItem.Checked)
                {
                    writer.Write(0);
                }
                else if (minúsculasToolStripMenuItem.Checked)
                {
                    writer.Write(1);
                }
                else
                {
                    writer.Write(2);
                }
                writer.Write(textBox1.BackColor.ToString());
                writer.Write(textBox1.ForeColor.ToString());
                writer.Write(textBox1.Font.ToString());
                
            }
        }

        private void normalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            minúsculasToolStripMenuItem.Checked = false;
            mAYUSCULASToolStripMenuItem.Checked = false;
        }

        private void minúsculasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            normalToolStripMenuItem.Checked = false;
            mAYUSCULASToolStripMenuItem.Checked = false;
            textBox1.Text = textBox1.Text.ToLower();
        }

        private void mAYUSCULASToolStripMenuItem_Click(object sender, EventArgs e)
        {
            normalToolStripMenuItem.Checked = false;
            minúsculasToolStripMenuItem.Checked = false;
            textBox1.Text = textBox1.Text.ToUpper();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (minúsculasToolStripMenuItem.Checked)
            {
                e.KeyChar = char.ToLower(e.KeyChar);
            }
            else if (mAYUSCULASToolStripMenuItem.Checked)
            {
                e.KeyChar = char.ToUpper(e.KeyChar);
            }
        }
    }
}
