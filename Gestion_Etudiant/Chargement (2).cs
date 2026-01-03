using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace Gestion_Etudiant
{
    public partial class Chargement : Form
    {
        string connectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\Lorraine\documents\visual studio 2012\Projects\Gestion_Etudiant\Gestion_Etudiant\GestionEtudiant.mdf;Integrated Security=True";

        public Chargement()
        {
            InitializeComponent();
            AfficherEtudiant();
        }

        private void AfficherEtudiant()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT * FROM INSCRIPTION";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvClient.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur du chargement : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CliModifier_Click(object sender, EventArgs e)
        {
            if (dgvClient.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un étudiant.");
                return;
            }

            DataGridViewRow selectedRow = dgvClient.SelectedRows[0];

            DataTable dt = ((DataTable)dgvClient.DataSource);
            int index = selectedRow.Index;
            DataRow row = dt.Rows[index];

            Inscription modifForm = new Inscription(row);
            modifForm.Show();
            this.Hide();
        }

        private void btnSup_Click(object sender, EventArgs e)
        {
            if (dgvClient.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un étudiant.");
                return;
            }

            DataGridViewRow selectedRow = dgvClient.SelectedRows[0];

            // Récupérer la valeur de NumInsc (ou Id si c’est ta clé primaire)
            string id = selectedRow.Cells["NumInsc"].Value.ToString();

            var confirmation = MessageBox.Show(
                string.Format("Voulez-vous vraiment supprimer l'étudiant avec l'identifiant {0} ?", id),
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmation == DialogResult.No)
            {
                return;
            }

            try
            {
                using (SqlConnection cnx = new SqlConnection(connectionString))
                {
                    cnx.Open();
                    string deleteQuery = "DELETE FROM INSCRIPTION WHERE NumInsc = @NumInsc";

                    using (SqlCommand deletecmd = new SqlCommand(deleteQuery, cnx))
                    {
                        deletecmd.Parameters.AddWithValue("@NumInsc", id);

                        int rowsAffected = deletecmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Étudiant supprimé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            AfficherEtudiant(); // Recharge le DataGridView
                        }
                        else
                        {
                            MessageBox.Show("La suppression a échoué.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1();
            menu.Show();
            this.Hide();
        }

        private void MenEcolage_Click(object sender, EventArgs e)
        {
            Ecolage conn = new Ecolage();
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

        private void dgvClient_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
