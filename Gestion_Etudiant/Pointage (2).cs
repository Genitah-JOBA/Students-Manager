using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;

namespace Gestion_Etudiant
{
    public partial class Pointage : Form
    {
        string connectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\Lorraine\documents\visual studio 2012\Projects\Gestion_Etudiant\Gestion_Etudiant\GestionEtudiant.mdf;Integrated Security=True";

        public Pointage()
        {
            InitializeComponent();
        }

        private void MenMenu_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1();
            menu.Show();
            this.Hide();
        }

        private void MenEcolage_Click(object sender, EventArgs e)
        {
            Inscription menu = new Inscription();
            menu.Show();
            this.Hide();
        }

        private void MenExam_Click(object sender, EventArgs e)
        {
            Ecolage menu = new Ecolage();
            menu.Show();
            this.Hide();
        }

        private void MenMat_Click(object sender, EventArgs e)
        {
            Matiere menu = new Matiere();
            menu.Show();
            this.Hide();
        }

        private void MenExam_Click_1(object sender, EventArgs e)
        {
            Examen menu = new Examen();
            menu.Show();
            this.Hide();
        }

        private void MenEtu_Click(object sender, EventArgs e)
        {
            Etudiant menu = new Etudiant();
            menu.Show();
            this.Hide();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {

            string num = Num.Text;
            string date = Date.Text;
            string Classe = classe.Text;
            string matiere = Mat.Text;
            string presence = Presence.Text;
            string motif = Motif.Text;

            // Vérification des champs obligatoires
            if (string.IsNullOrWhiteSpace(num) ||
                string.IsNullOrWhiteSpace(date) ||
                string.IsNullOrWhiteSpace(Classe) ||
                string.IsNullOrWhiteSpace(matiere) ||
                string.IsNullOrWhiteSpace(presence) ||
                string.IsNullOrWhiteSpace(motif))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id;
            if (!int.TryParse(num, out id))
            {
                MessageBox.Show("Le numéro d'inscription doit être un nombre entier.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Conversion de la date de naissance
            DateTime datePoint;
            if (!DateTime.TryParse(date, out datePoint))
            {
                MessageBox.Show("Date invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = @"INSERT INTO POINTAGE 
                            (Num_Etu, Date_pres, Classe_Etu, Nom_Mat, Presence, Motif) 
                            VALUES 
                            (@Num_Etu, @Date_pres, @Classe_Etu, @Nom_Mat, @Presence, @Motif)";

                    using (SqlCommand com = new SqlCommand(query, con))
                    {
                        com.Parameters.AddWithValue("@Num_Etu", num);
                        com.Parameters.AddWithValue("@Nom_Mat", matiere);
                        com.Parameters.AddWithValue("@Date_pres", date);
                        com.Parameters.AddWithValue("@Presence", presence);
                        com.Parameters.AddWithValue("@Motif", motif);

                        int rowsAffected = com.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Pointage ajouté avec succès!");

                            // Réinitialisation des champs
                            Num.Clear();
                            Date.Clear();
                            Mat.Clear();
                            classe.Clear();
                            Motif.Clear();
                        }
                        else
                        {
                            MessageBox.Show("L'ajout a échoué. Réessayez.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
