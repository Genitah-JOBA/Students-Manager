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
    public partial class Matiere : Form
    {
        string connectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\Lorraine\documents\visual studio 2012\Projects\Gestion_Etudiant\Gestion_Etudiant\GestionEtudiant.mdf;Integrated Security=True";
        public Matiere()
        {
            InitializeComponent();
            AfficherMatieres();
        }

        public Matiere(DataRow row)
        {
            InitializeComponent();

            // Remplir les champs
            Code.Text = row["Code_Mat"].ToString();
            Mat.Text = row["Nom_Mat"].ToString();
            Coeff.Text = row["Coefficient"].ToString();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {

            // Contrôle des champs
            if (string.IsNullOrWhiteSpace(Code.Text) ||
                string.IsNullOrWhiteSpace(Mat.Text) ||
                string.IsNullOrWhiteSpace(Coeff.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int coefficient;
            if (!int.TryParse(Coeff.Text, out coefficient))
            {
                MessageBox.Show("Le coefficient doit être un nombre entier.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Création de la connexion SQL ici
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("INSERT INTO MATIERE (Code_Mat, Nom_Mat, Coefficient) VALUES (@Code, @Nom, @Coeff)", con);
                    cmd.Parameters.AddWithValue("@Code", Code.Text.Trim());
                    cmd.Parameters.AddWithValue("@Nom", Mat.Text.Trim());
                    cmd.Parameters.AddWithValue("@Coeff", coefficient);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Matière ajoutée avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    AfficherMatieres();

                    Code.Clear();
                    Mat.Clear();
                    Coeff.Clear();
                    Code.Enabled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message);
                }
            } // La connexion se ferme automatiquement ici
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {

            // Vérification des champs
            if (string.IsNullOrWhiteSpace(Code.Text) ||
                string.IsNullOrWhiteSpace(Mat.Text) ||
                string.IsNullOrWhiteSpace(Coeff.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int coefficient;
            if (!int.TryParse(Coeff.Text, out coefficient))
            {
                MessageBox.Show("Le coefficient doit être un nombre entier.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE MATIERE SET Nom_Mat = @Nom, Coefficient = @Coeff WHERE Code_Mat = @Code", con);
                    cmd.Parameters.AddWithValue("@Code", Code.Text.Trim());
                    cmd.Parameters.AddWithValue("@Nom", Mat.Text.Trim());
                    cmd.Parameters.AddWithValue("@Coeff", coefficient);

                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("Matière modifiée avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // 🔄 Rafraîchit le DataGridView
                        AfficherMatieres();

                        Code.Clear();
                        Mat.Clear();
                        Coeff.Clear();
                        Code.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show("Aucune matière trouvée avec ce code.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message);
                }
            }
            
        }

        private void AfficherMatieres()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM MATIERE", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvMatiere.DataSource = dt;

                    dgvMatiere.Columns["Code_Mat"].HeaderText = "Code";
                    dgvMatiere.Columns["Nom_Mat"].HeaderText = "Nom de la matière";
                    dgvMatiere.Columns["Coefficient"].HeaderText = "Coefficient";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors du chargement : " + ex.Message);
                }
            }
        }

        private void MenEtu_Click(object sender, EventArgs e)
        {
            Etudiant conn = new Etudiant();
            conn.Show();
            this.Hide();
        }

        private void MenPoint_Click(object sender, EventArgs e)
        {
            Pointage conn = new Pointage();
            conn.Show();
            this.Hide();
        }

        private void MenMat_Click(object sender, EventArgs e)
        {
            Matiere conn = new Matiere();
            conn.Show();
            this.Hide();
        }

        private void MenExam_Click(object sender, EventArgs e)
        {
            Examen conn = new Examen();
            conn.Show();
            this.Hide();
        }

        private void MenEcolage_Click(object sender, EventArgs e)
        {
            Ecolage conn = new Ecolage();
            conn.Show();
            this.Hide();
        }

        private void MenMenu_Click(object sender, EventArgs e)
        {
            Form1 conn = new Form1();
            conn.Show();
            this.Hide();
        }

        private void dgvMatiere_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMatiere.Rows[e.RowIndex];

                // Remplissage des champs avec les données de la ligne sélectionnée
                Code.Text = row.Cells["Code_Mat"].Value.ToString();
                Mat.Text = row.Cells["Nom_Mat"].Value.ToString();
                Coeff.Text = row.Cells["Coefficient"].Value.ToString();

                // Empêche de modifier le code
                Code.Enabled = true;
            }
        }

    }
}
