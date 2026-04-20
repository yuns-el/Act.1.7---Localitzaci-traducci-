using System;
using System.Globalization;
using System.Threading;
using System.ComponentModel;
using System.Windows.Forms;

namespace Localització_Traducció
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // --- MÉTODO PRINCIPAL PARA CAMBIAR EL IDIOMA ---
        private void CambiarIdioma(string cultura)
        {
            this.SuspendLayout();
            try
            {
                // Cambiamos la cultura del hilo
                Thread.CurrentThread.CurrentUICulture = new CultureInfo(cultura);

                // Cargamos el gestor de recursos del Form1
                ComponentResourceManager resources = new ComponentResourceManager(typeof(Form1));

                // Aplicamos los recursos a los controles principales
                foreach (Control c in this.Controls)
                {
                    ActualizarControles(c, resources);
                }

                // Aplicamos al título de la ventana
                resources.ApplyResources(this, "$this");

                // Aplicamos a los elementos del menú "IDIOMAS"
                foreach (ToolStripItem item in menuStrip1.Items)
                {
                    resources.ApplyResources(item, item.Name);
                    if (item is ToolStripDropDownItem dropDown)
                    {
                        foreach (ToolStripItem subItem in dropDown.DropDownItems)
                        {
                            resources.ApplyResources(subItem, subItem.Name);
                        }
                    }
                }
            }
            finally
            {
                this.ResumeLayout(false);
                this.PerformLayout();
            }
        }

        // Método para controles que están dentro de otros (como tu TableLayoutPanel)
        private void ActualizarControles(Control parent, ComponentResourceManager res)
        {
            res.ApplyResources(parent, parent.Name);
            foreach (Control child in parent.Controls)
            {
                ActualizarControles(child, res);
            }
        }

        // --- EVENTOS DE TUS BOTONES DE MENÚ ---

        private void eNToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CambiarIdioma("en");
        }

        // Para los demás idiomas, ve al diseño, haz doble clic en cada uno y pon esto:

        private void eSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CambiarIdioma("es");
        }

        private void cAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CambiarIdioma("ca");
        }

        private void fRToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CambiarIdioma("fr");
        }

        private void dEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CambiarIdioma("de");
        }

        // Estos puedes dejarlos vacíos o borrarlos si no los usas
        private void Form1_Load(object sender, EventArgs e) { }
        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            CambiarIdioma("es");
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            CambiarIdioma("en");
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            CambiarIdioma("ca");
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            CambiarIdioma("fr");
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            CambiarIdioma("de");
        }
    }
}