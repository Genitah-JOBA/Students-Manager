using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;
using System.Text;
namespace Gestion_Etudiant
{
    public partial class Chargement : Form
    {
        string connectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename=D:\Projet-Perso\Gestion_Etudiant\Gestion_Etudiant\GestionEtudiant.mdf;Integrated Security=True";
        private DataTable originalDataTable;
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
                    string query = "SELECT* FROM INSCRIPTION";


                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);

                    originalDataTable = new DataTable();
                    adapter.Fill(originalDataTable);

                    dgvClient.DataSource = originalDataTable;

                    dgvClient.Columns["NumInsc"].HeaderText = "Numéro Inscription";
                    dgvClient.Columns["Nom"].HeaderText = "Nom de l'étudiant";
                    dgvClient.Columns["Prenom"].HeaderText = "Prénom de l'étudiant";
                    dgvClient.Columns["Datenaiss"].HeaderText = "Date de naissance";
                    dgvClient.Columns["Classe"].HeaderText = "Classe de l'étudiant";
                    dgvClient.Columns["Adresse"].HeaderText = "Adresse de l'étudiant";
                    dgvClient.Columns["NomPere"].HeaderText = "Nom du père";
                    dgvClient.Columns["NomMere"].HeaderText = "Nom de la mère";
                    dgvClient.Columns["AdresseParent"].HeaderText = "Adresse du parent";
                    dgvClient.Columns["PhoneParent"].HeaderText = "Téléphone à joindre";
                    dgvClient.Columns["DateInsc"].HeaderText = "Date d'inscription";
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
                MessageBox.Show("Veuillez sélectionner un étudiant.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = dgvClient.SelectedRows[0];
            string numInsc = selectedRow.Cells["NumInsc"].Value.ToString();
            DataTable dt = (DataTable)dgvClient.DataSource;
            DataRow[] rows = dt.Select(string.Format("NumInsc = '{0}'", numInsc));

            if (rows.Length > 0)
            {
                Inscription modifForm = new Inscription(rows[0]);
                modifForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("L'étudiant sélectionné n'a pas été trouvé dans la base de données.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSup_Click(object sender, EventArgs e)
        {
            if (dgvClient.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un étudiant à supprimer.", "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Êtes-vous sûr de vouloir supprimer cet étudiant ?\n" +
                "Cette action supprimera également toutes les données associées : l'inscription, les paiements, les notes d'examen et les pointages.",
                "Confirmation de suppression",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    string numInsc = dgvClient.SelectedRows[0].Cells["NumInsc"].Value.ToString();

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        SqlTransaction transaction = con.BeginTransaction();

                        try
                        {
                            string deletePointageQuery = "DELETE FROM POINTAGE WHERE NumInsc = @NumInsc";
                            using (SqlCommand cmdPointage = new SqlCommand(deletePointageQuery, con, transaction))
                            {
                                cmdPointage.Parameters.AddWithValue("@NumInsc", numInsc);
                                cmdPointage.ExecuteNonQuery();
                            }

                            string deleteNotesQuery = "DELETE FROM NOTES WHERE NumInsc = @NumInsc";
                            using (SqlCommand cmdNotes = new SqlCommand(deleteNotesQuery, con, transaction))
                            {
                                cmdNotes.Parameters.AddWithValue("@NumInsc", numInsc);
                                cmdNotes.ExecuteNonQuery();
                            }

                            string deleteEcolageQuery = "DELETE FROM ECOLAGE WHERE NumInsc = @NumInsc";
                            using (SqlCommand cmdEcolage = new SqlCommand(deleteEcolageQuery, con, transaction))
                            {
                                cmdEcolage.Parameters.AddWithValue("@NumInsc", numInsc);
                                cmdEcolage.ExecuteNonQuery();
                            }

                            string deleteStageQuery = "DELETE FROM STAGE WHERE NumInsc = @NumInsc";
                            using (SqlCommand cmdStage = new SqlCommand(deleteStageQuery, con, transaction))
                            {
                                cmdStage.Parameters.AddWithValue("@NumInsc", numInsc);
                                cmdStage.ExecuteNonQuery();
                            }

                            string deleteEtudiantQuery = "DELETE FROM ETUDIANT WHERE NumInsc = @NumInsc";
                            using (SqlCommand cmdEtudiant = new SqlCommand(deleteEtudiantQuery, con, transaction))
                            {
                                cmdEtudiant.Parameters.AddWithValue("@NumInsc", numInsc);
                                cmdEtudiant.ExecuteNonQuery();
                            }

                            string deleteInscriptionQuery = "DELETE FROM INSCRIPTION WHERE NumInsc = @NumInsc";
                            using (SqlCommand cmdInscription = new SqlCommand(deleteInscriptionQuery, con, transaction))
                            {
                                cmdInscription.Parameters.AddWithValue("@NumInsc", numInsc);
                                cmdInscription.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            MessageBox.Show("L'étudiant et toutes ses données associées ont été supprimés avec succès.", "Suppression réussie", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            AfficherEtudiant();
                        }
                        catch (Exception exTrans)
                        {
                            transaction.Rollback();
                            MessageBox.Show("Erreur lors de la suppression de l'étudiant : " + exTrans.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur de connexion : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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

        private void txtFiltre_TextChanged(object sender, EventArgs e)
        {

            if (originalDataTable == null)
            {
                return;
            }

            string filterText = txtFiltre.Text.Trim();

            if (string.IsNullOrEmpty(filterText))
            {
                originalDataTable.DefaultView.RowFilter = string.Empty;
            }
            else
            {
                StringBuilder filterBuilder = new StringBuilder();

                DataColumnCollection columns = originalDataTable.Columns;
                bool isFirstColumn = true;

                foreach (DataColumn column in columns)
                {
                    if (column.DataType == typeof(string))
                    {
                        if (!isFirstColumn)
                        {
                            filterBuilder.Append(" OR ");
                        }
                        filterBuilder.AppendFormat("CONVERT([{0}], 'System.String') LIKE '%{1}%'", column.ColumnName, filterText);
                        isFirstColumn = false;
                    }
                    else
                    {
                        if (!isFirstColumn)
                        {
                            filterBuilder.Append(" OR ");
                        }
                        filterBuilder.AppendFormat("CONVERT([{0}], 'System.String') LIKE '%{1}%'", column.ColumnName, filterText);
                        isFirstColumn = false;
                    }
                }

                originalDataTable.DefaultView.RowFilter = filterBuilder.ToString();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void iNSCRIPTIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Inscription conn = new Inscription();
            conn.Show();
            this.Hide();
        }

        private void sTAGEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Stage menu = new Stage();
            menu.Show();
            this.Hide();
        }

        private void qUITTERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void dgvClient_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void rESULTATToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Resultat mat = new Resultat();
            mat.Show();
            this.Hide();
        }

        private void txtFiltre_Enter(object sender, EventArgs e)
        {
            if (txtFiltre.Text == "Recherche")
            {
                txtFiltre.Text = "";
                txtFiltre.ForeColor = System.Drawing.SystemColors.WindowText; // Couleur du texte par défaut
            }
        }
    }
}
