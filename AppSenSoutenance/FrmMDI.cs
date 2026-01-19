using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AppSenSoutenance.Views;
using AppSenSoutenance.Views.Parametre;
using Microsoft.VisualBasic.Devices;

namespace AppSenSoutenance
{
    public partial class FrmMDI : Form
    {
        public FrmMDI()
        {
            InitializeComponent();
        }
        /// <summary>
        /// la methode permettant de fermer tout les form dans le parentMDI
        /// </summary>
        private void fermer()
        {
            Form[] charr = this.MdiChildren;
            //For each child form ser the window state to maximized
            foreach (Form chform in charr)
            {
                //chform.windowState=FormWindowsState.Maximized;
                chform.Close();
            }
        }


        private void seDeconnecterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmConnexion f=new FrmConnexion();
            f.Show();
            this.Close();
        }

        private void quitterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void anneeAcademiqueToolStripMenuItem_Click(object sender, EventArgs e)

        { 
            fermer();
            FrmAnneeAcademique f=new FrmAnneeAcademique();
            f.MdiParent = this;
            f.Show();
            f.WindowState = FormWindowState.Maximized;
        }

        private void sessionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fermer();
            FrmSession f=new FrmSession();
            f.MdiParent = this;
            f.Show();
            f.WindowState = FormWindowState.Maximized;
        }

        private void professeurToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fermer();
            FrmProfesseur f=new FrmProfesseur();
            f.MdiParent = this; 
            f.Show();
            f.WindowState = FormWindowState.Maximized;
        }

        private void FrmMDI_Load(object sender, EventArgs e)
        {
            Computer myComputer = new Computer();
            this.Width = myComputer.Screen.Bounds.Width;
            this.Height = myComputer.Screen.Bounds.Height;
            this.Location = new Point(0, 0);


        }
    }
}
