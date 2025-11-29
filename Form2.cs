using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EjercicioOpcional1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void radiobutton_checkedCanged(object sender, EventArgs e)
        {
            String idioma = this.englishButton.Checked ? "en" : "es";
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(idioma);
            Thread.CurrentThread.CurrentCulture = new CultureInfo(idioma);
            foreach (Form frm in Application.OpenForms)
            {
                AplicarRecursos(frm);
            }
        }

        private void AplicarRecursos(Form frm)
        {
            var resources = new ComponentResourceManager(frm.GetType());
            foreach (Control ctrl in frm.Controls)
            {
                resources.ApplyResources(ctrl, ctrl.Name);
            }
            resources.ApplyResources(frm, "$this");
        }

    }
}
