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
    public partial class Stage : Form
    {
        string connectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename=D:\Projet-Perso\Gestion_Etudiant\Gestion_Etudiant\GestionEtudiant.mdf;Integrated Security=True";
        private DataTable dtStage;
        private DataTable originalDataTable;

        public Stage()
        {
            InitializeComponent();
            AfficherStage();
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        private void Stage_Load(object sender, EventArgs e)
        {

        }

        private void AfficherStage()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    string query = "SELECT Id, Lieu, DateDebut, DateFin, NumInsc, Encadreur FROM STAGE";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                    dtStage = new DataTable();
                    adapter.Fill(dtStage);

                    dtStage.Columns.Add("Duree", typeof(string));

                    foreach (DataRow row in dtStage.Rows)
                    {
                        if (row["DateDebut"] != DBNull.Value && row["DateFin"] != DBNull.Value)
                        {
                            DateTime dateDebut = Convert.ToDateTime(row["DateDebut"]);
                            DateTime dateFin = Convert.ToDateTime(row["DateFin"]);
                            TimeSpan duree = dateFin - dateDebut;
                            int jours = (int)duree.TotalDays;

                            row["Duree"] = jours + " jours";
                        }
                    }

                    originalDataTable = dtStage.Copy();
                    dgvStage.DataSource = originalDataTable;

                    if (dgvStage.Columns.Contains("Id"))
                    {
                        dgvStage.Columns["Id"].Visible = false;
                    }

                    if (dgvStage.Columns.Contains("Lieu"))
                    {
                        dgvStage.Columns["Lieu"].HeaderText = "Lieu du stage";
                    }
                    if (dgvStage.Columns.Contains("DateDebut"))
                    {
                        dgvStage.Columns["DateDebut"].HeaderText = "Date de début";
                    }
                    if (dgvStage.Columns.Contains("DateFin"))
                    {
                        dgvStage.Columns["DateFin"].HeaderText = "Date de fin";
                    }
                    if (dgvStage.Columns.Contains("NumInsc"))
                    {
                        dgvStage.Columns["NumInsc"].HeaderText = "N° inscription";
                    }
                    if (dgvStage.Columns.Contains("Encadreur"))
                    {
                        dgvStage.Columns["Encadreur"].HeaderText = "Encadreur";
                    }

                    if (dgvStage.Columns.Contains("Duree"))
                    {
                        dgvStage.Columns["Duree"].HeaderText = "Durée du stage";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors du chargement des stages : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void MenMenu_Click(object sender, EventArgs e)
        {

        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Lieu.Text) || string.IsNullOrWhiteSpace(debut.Text) || string.IsNullOrWhiteSpace(fin.Text) || string.IsNullOrWhiteSpace(Num.Text) || string.IsNullOrWhiteSpace(Encadreur.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs obligatoires.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int numInsc;
            if (!int.TryParse(Num.Text, out numInsc))
            {
                MessageBox.Show("Le numéro d'inscription doit être un nombre valide.", "Erreur de format", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime dateDebut, dateFin;
            if (!DateTime.TryParse(debut.Text, out dateDebut) || !DateTime.TryParse(fin.Text, out dateFin))
            {
                MessageBox.Show("Le format des dates est invalide. Veuillez entrer des dates valides (ex: JJ/MM/AAAA).", "Erreur de date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dateFin <= dateDebut)
            {
                MessageBox.Show("La date de fin de stage doit être après la date de début.", "Erreur de date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    string checkInscQuery = "SELECT COUNT(*) FROM INSCRIPTION WHERE NumInsc = @NumInsc";
                    SqlCommand checkInscCmd = new SqlCommand(checkInscQuery, con);
                    checkInscCmd.Parameters.AddWithValue("@NumInsc", numInsc);
                    int inscCount = (int)checkInscCmd.ExecuteScalar();

                    if (inscCount == 0)
                    {
                        MessageBox.Show("Le numéro d'inscription spécifié n'existe pas.", "Erreur de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string checkDuplQuery = "SELECT COUNT(*) FROM STAGE WHERE NumInsc = @NumInsc AND ((@DateDebut BETWEEN DateDebut AND DateFin) OR (@DateFin BETWEEN DateDebut AND DateFin))";
                    SqlCommand checkDuplCmd = new SqlCommand(checkDuplQuery, con);
                    checkDuplCmd.Parameters.AddWithValue("@NumInsc", numInsc);
                    checkDuplCmd.Parameters.AddWithValue("@DateDebut", dateDebut);
                    checkDuplCmd.Parameters.AddWithValue("@DateFin", dateFin);
                    int duplCount = (int)checkDuplCmd.ExecuteScalar();

                    if (duplCount > 0)
                    {
                        MessageBox.Show("Un stage pour cet étudiant existe déjà pendant cette période.", "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    string insertQuery = "INSERT INTO STAGE (Lieu, DateDebut, DateFin, NumInsc, Encadreur) VALUES (@Lieu, @DateDebut, @DateFin, @NumInsc, @Encadreur)";
                    SqlCommand insertCmd = new SqlCommand(insertQuery, con);
                    insertCmd.Parameters.AddWithValue("@Lieu", Lieu.Text);
                    insertCmd.Parameters.AddWithValue("@DateDebut", dateDebut);
                    insertCmd.Parameters.AddWithValue("@DateFin", dateFin);
                    insertCmd.Parameters.AddWithValue("@NumInsc", numInsc);
                    insertCmd.Parameters.AddWithValue("@Encadreur", Encadreur.Text);
                    insertCmd.ExecuteNonQuery();

                    MessageBox.Show("Stage ajouté avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    AfficherStage();
                    ViderChamps();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de l'ajout : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgvStage.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un stage à modifier.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idStage = Convert.ToInt32(dgvStage.SelectedRows[0].Cells["Id"].Value);

            if (string.IsNullOrWhiteSpace(Lieu.Text) || string.IsNullOrWhiteSpace(debut.Text) || string.IsNullOrWhiteSpace(fin.Text) || string.IsNullOrWhiteSpace(Num.Text) || string.IsNullOrWhiteSpace(Encadreur.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int numInsc;
            if (!int.TryParse(Num.Text, out numInsc))
            {
                MessageBox.Show("Le numéro d'inscription doit être un nombre valide.", "Erreur de format", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime dateDebut, dateFin;
            if (!DateTime.TryParse(debut.Text, out dateDebut) || !DateTime.TryParse(fin.Text, out dateFin))
            {
                MessageBox.Show("Le format des dates est invalide. Veuillez entrer des dates valides (ex: JJ/MM/AAAA).", "Erreur de date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dateFin <= dateDebut)
            {
                MessageBox.Show("La date de fin de stage doit être postérieure à la date de début.", "Erreur de date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    string checkInscQuery = "SELECT COUNT(*) FROM INSCRIPTION WHERE NumInsc = @NumInsc";
                    SqlCommand checkInscCmd = new SqlCommand(checkInscQuery, con);
                    checkInscCmd.Parameters.AddWithValue("@NumInsc", numInsc);
                    int inscCount = (int)checkInscCmd.ExecuteScalar();

                    if (inscCount == 0)
                    {
                        MessageBox.Show("Le numéro d'inscription spécifié n'existe pas.", "Erreur de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string updateQuery = "UPDATE STAGE SET Lieu = @Lieu, DateDebut = @DateDebut, DateFin = @DateFin, NumInsc = @NumInsc, Encadreur = @Encadreur WHERE Id = @Id";
                    SqlCommand updateCmd = new SqlCommand(updateQuery, con);
                    updateCmd.Parameters.AddWithValue("@Lieu", Lieu.Text);
                    updateCmd.Parameters.AddWithValue("@DateDebut", dateDebut);
                    updateCmd.Parameters.AddWithValue("@DateFin", dateFin);
                    updateCmd.Parameters.AddWithValue("@NumInsc", numInsc);
                    updateCmd.Parameters.AddWithValue("@Encadreur", Encadreur.Text);
                    updateCmd.Parameters.AddWithValue("@Id", idStage);

                    int rowsAffected = updateCmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Stage modifié avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        AfficherStage();
                        ViderChamps();
                    }
                    else
                    {
                        MessageBox.Show("Aucun stage n'a été modifié.", "Échec", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de la modification : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSupp_Click(object sender, EventArgs e)
        {
            if (dgvStage.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un stage à supprimer.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Êtes-vous sûr de vouloir supprimer ce stage ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int idStage = Convert.ToInt32(dgvStage.SelectedRows[0].Cells["Id"].Value);

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    try
                    {
                        con.Open();
                        string deleteQuery = "DELETE FROM STAGE WHERE Id = @Id";
                        SqlCommand deleteCmd = new SqlCommand(deleteQuery, con);
                        deleteCmd.Parameters.AddWithValue("@Id", idStage);

                        int rowsAffected = deleteCmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Stage supprimé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            AfficherStage();
                            ViderChamps();
                        }
                        else
                        {
                            MessageBox.Show("Aucun stage n'a été supprimé.", "Échec", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur lors de la suppression : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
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
                    if (!isFirstColumn)
                    {
                        filterBuilder.Append(" OR ");
                    }

                    if (column.DataType == typeof(DateTime))
                    {
                        filterBuilder.AppendFormat("CONVERT([{0}], 'System.String') LIKE '%{1}%'", column.ColumnName, filterText);
                    }
                    else
                    {
                        filterBuilder.AppendFormat("CONVERT([{0}], 'System.String') LIKE '%{1}%'", column.ColumnName, filterText);
                    }

                    isFirstColumn = false;
                }

                try
                {
                    originalDataTable.DefaultView.RowFilter = filterBuilder.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors du filtrage : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void dgvStage_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStage.Rows[e.RowIndex];
                Lieu.Text = row.Cells["Lieu"].Value.ToString();
                debut.Text = Convert.ToDateTime(row.Cells["DateDebut"].Value).ToShortDateString();
                fin.Text = Convert.ToDateTime(row.Cells["DateFin"].Value).ToShortDateString();
                Num.Text = row.Cells["NumInsc"].Value.ToString();
                Encadreur.Text = row.Cells["Encadreur"].Value.ToString();
            }
        }

        private void ViderChamps()
        {
            Lieu.Clear();
            debut.Clear();
            fin.Clear();
            Num.Clear();
            Encadreur.Clear();
        }

        private void MenInsc_Click(object sender, EventArgs e)
        {
            Inscription menu = new Inscription();
            menu.Show();
            this.Hide();
        }

        private void MenEcolage_Click(object sender, EventArgs e)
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

        private void MenExam_Click(object sender, EventArgs e)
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

        private void sTAGEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Pointage menu = new Pointage();
            menu.Show();
            this.Hide();
        }

        private void qUITTERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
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
                txtFiltre.ForeColor = System.Drawing.SystemColors.WindowText;
            }
        }

        private void txtFiltre_Leave(object sender, EventArgs e)
        {
            
        }

    }
}
