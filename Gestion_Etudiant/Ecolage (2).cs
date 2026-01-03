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

namespace Gestion_Etudiant
{
    public partial class Ecolage : Form
    {
        string connectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\Lorraine\documents\visual studio 2012\Projects\Gestion_Etudiant\Gestion_Etudiant\GestionEtudiant.mdf;Integrated Security=True";

        public Ecolage()
        {
            InitializeComponent();
            afficherPaiement();
        }

        public Ecolage(DataRow row)
        {
            InitializeComponent();

            if (row != null)
            {
                Matricule.Text = row["NumInsc"].ToString();
                Montant.Text = row["Montant"].ToString();
                Mois.Text = row["Mois"].ToString();
            }
        }

        private void MenMenu_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1();
            menu.Show();
            this.Hide();
        }

        private void MenEcolage_Click(object sender, EventArgs e)
        {
            Inscription conn = new Inscription();
            conn.Show();
            this.Hide();
        }

        private void MenExam_Click(object sender, EventArgs e)
        {
            Examen conn = new Examen();
            conn.Show();
            this.Hide();
        }

        private void MenMat_Click(object sender, EventArgs e)
        {
            Matiere conn = new Matiere();
            conn.Show();
            this.Hide();
        }

        private void MenPoint_Click(object sender, EventArgs e)
        {
            Pointage conn = new Pointage();
            conn.Show();
            this.Hide();
        }

        private void MenEtu_Click(object sender, EventArgs e)
        {
            Etudiant conn = new Etudiant();
            conn.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void Montant_TextChanged(object sender, EventArgs e)
        {

        }

        private void CliAjouter_Click(object sender, EventArgs e)
        {
            string mat = Matricule.Text.Trim();
            string montant = Montant.Text.Trim();
            string mois = Mois.Text.Trim();

            // Vérification des champs obligatoires
            if (string.IsNullOrWhiteSpace(mat) ||
                string.IsNullOrWhiteSpace(montant) ||
                string.IsNullOrWhiteSpace(mois))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Vérification matricule
            int numInsc;
            if (!int.TryParse(mat, out numInsc))
            {
                MessageBox.Show("Numéro matricule invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Vérification montant
            decimal montantDroit;
            if (!decimal.TryParse(montant, out montantDroit))
            {
                MessageBox.Show("Montant invalide !", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // 1️⃣ Vérifier si le mois a déjà été payé
                    string query = "SELECT COUNT(*) FROM ECOLAGE WHERE NumInsc=@NumInsc AND Mois_concerne=@Mois";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@NumInsc", numInsc);
                        cmd.Parameters.AddWithValue("@Mois", mois);

                        int existe = (int)cmd.ExecuteScalar();
                        if (existe > 0)
                        {
                            MessageBox.Show(string.Format("Le mois de {0} a déjà été payé.", mois),
                                            "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // 2️⃣ Vérifier que le mois précédent est payé
                    string[] moisOrdre = { "Janvier", "Février", "Mars", "Avril", "Mai", "Juin",
                                   "Juillet", "Août", "Septembre", "Octobre", "Novembre", "Décembre" };

                    int indexMois = Array.IndexOf(moisOrdre, mois);
                    if (indexMois > 0)
                    {
                        string moisPrecedent = moisOrdre[indexMois - 1];
                        query = "SELECT COUNT(*) FROM ECOLAGE WHERE NumInsc=@NumInsc AND Mois_concerne=@MoisPrec";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@NumInsc", numInsc);
                            cmd.Parameters.AddWithValue("@MoisPrec", moisPrecedent);

                            int prec = (int)cmd.ExecuteScalar();
                            if (prec == 0)
                            {
                                MessageBox.Show(string.Format("Vous devez d'abord payer le mois de {0}.", moisPrecedent),
                                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }
                    }

                    // 3️⃣ Si tout est bon → insertion
                    query = @"INSERT INTO ECOLAGE (Montant, Mois_concerne, NumInsc) 
                      VALUES (@Montant, @Mois_concerne, @NumInsc)";
                    using (SqlCommand com = new SqlCommand(query, con))
                    {
                        com.Parameters.AddWithValue("@Montant", montantDroit);
                        com.Parameters.AddWithValue("@Mois_concerne", mois);
                        com.Parameters.AddWithValue("@NumInsc", numInsc);

                        int rowsAffected = com.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Paiement effectué !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            // Réinitialiser les champs
                            Montant.Clear();
                            Matricule.Clear();
                            Mois.SelectedIndex = -1;
                        }
                        else
                        {
                            MessageBox.Show("Le paiement a échoué. Veuillez réessayer.", "Échec", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Mois_SelectedIndexChanged(object sender, EventArgs e)
        { }

        private void afficherPaiement()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"
                SELECT E.Id, E.Montant, E.Date, E.Mois_concerne, E.NumInsc,
                       I.Nom, I.Prenom
                FROM ECOLAGE E
                INNER JOIN INSCRIPTION I ON E.NumInsc = I.NumInsc";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    paiement.DataSource = dt;  // 'paiement' est ton DataGridView
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur du chargement : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}