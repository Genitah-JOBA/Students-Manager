using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestion_Etudiant
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        private void MenExam_Click(object sender, EventArgs e)
        {
            Examen exam = new Examen();
            exam.Show();
            this.Hide();
        }

        private void MenInsc_Click(object sender, EventArgs e)
        {
            Inscription etu = new Inscription();
            etu.Show();
            this.Hide();
        }

        private void MenPointage_Click(object sender, EventArgs e)
        {
            Pointage point = new Pointage();
            point.Show();
            this.Hide();
        }

        private void MenuEcolage_Click(object sender, EventArgs e)
        {
            Ecolage ecole = new Ecolage();
            ecole.Show();
            this.Hide();
        }

        private void MenMat_Click(object sender, EventArgs e)
        {
            Matiere mat = new Matiere();
            mat.Show();
            this.Hide();
        }

        private void Etudiant_Click(object sender, EventArgs e)
        {
            Etudiant mat = new Etudiant();
            mat.Show();
            this.Hide();
        }

        private void Ajout_Click(object sender, EventArgs e)
        {
            Etudiant_gestion mat = new Etudiant_gestion();
            mat.Show();
            this.Hide();
        }

        private void quitter_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void Stage_Click(object sender, EventArgs e)
        {
            Stage mat = new Stage();
            mat.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Resultat mat = new Resultat();
            mat.Show();
            this.Hide();
        }
    }
}
