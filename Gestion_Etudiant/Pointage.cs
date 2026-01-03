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
        string connectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename=D:\Projet-Perso\Gestion_Etudiant\Gestion_Etudiant\GestionEtudiant.mdf;Integrated Security=True";
        private DataTable dtPointage;
        private DataTable originalDataTable;
        public Pointage()
        {
            InitializeComponent();
            AfficherPointage();
        }

        private void AfficherPointage()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = @"
                        SELECT
                            P.NumInsc AS Numéro,
                            E.Nom_Etu AS Nom,
                            P.Date_pres AS [Date de l'absence],
                            P.Classe_Etu AS Classe,
                            P.Nom_Mat AS Matière,
                            P.Presence AS Présence,
                            P.Motif AS Motif
                        FROM POINTAGE P
                        JOIN INSCRIPTION I ON P.NumInsc = I.NumInsc
                        JOIN ETUDIANT E ON I.NumInsc = E.NumInsc
                        WHERE P.Presence = 'Absent'
                        ORDER BY P.Date_pres DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                    dtPointage = new DataTable();
                    adapter.Fill(dtPointage);

                    originalDataTable = dtPointage.Copy();
                    dgvPointage.DataSource = dtPointage;

                    if (dgvPointage.Columns.Contains("Matière"))
                    {
                        dgvPointage.Columns["Matière"].Visible = false;
                    }
                    if (dgvPointage.Columns.Contains("Présence"))
                    {
                        dgvPointage.Columns["Présence"].Visible = false;
                    }
                    if (dgvPointage.Columns.Contains("Motif"))
                    {
                        dgvPointage.Columns["Motif"].Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors du chargement du pointage : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Num.Text) || string.IsNullOrWhiteSpace(classe.Text) || string.IsNullOrWhiteSpace(Mat.Text) || Presence.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez remplir tous les champs obligatoires.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int numEtu;
            if (!int.TryParse(Num.Text, out numEtu))
            {
                MessageBox.Show("Le numéro de l'étudiant doit être un nombre valide.", "Erreur de format", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime datePres;
            if (!DateTime.TryParse(Date.Text.Trim(), out datePres))
            {
                MessageBox.Show("Le format de la date est invalide. Veuillez entrer une date valide (ex: JJ/MM/AAAA).", "Erreur de date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (datePres > DateTime.Today)
            {
                MessageBox.Show("La date de pointage ne peut pas être une date future. Veuillez choisir une date passée.", "Erreur de validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string classeEtu = classe.Text;
            string nomMat = Mat.Text;

            try
            {
                if (!EtudiantExiste(numEtu))
                {
                    MessageBox.Show("L'étudiant avec le numéro " + numEtu + " n'existe pas.", "Erreur de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!ClasseExiste(classeEtu))
                {
                    MessageBox.Show("La classe '" + classeEtu + "' n'existe pas.", "Erreur de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!MatiereExiste(nomMat))
                {
                    MessageBox.Show("La matière '" + nomMat + "' n'existe pas.", "Erreur de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la vérification des données : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    string checkQuery = "SELECT COUNT(*) FROM POINTAGE WHERE NumInsc = @Num AND Date_pres = @Date";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                    checkCmd.Parameters.AddWithValue("@Num", numEtu);
                    checkCmd.Parameters.AddWithValue("@Date", datePres);
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Cet étudiant a déjà été pointé à cette date.", "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    string insertQuery = "INSERT INTO POINTAGE (NumInsc, Date_pres, Classe_Etu, Nom_Mat, Presence, Motif) VALUES (@Num, @Date, @Classe, @NomMat, @Presence, @Motif)";
                    SqlCommand insertCmd = new SqlCommand(insertQuery, con);
                    insertCmd.Parameters.AddWithValue("@Num", numEtu);
                    insertCmd.Parameters.AddWithValue("@Date", datePres);
                    insertCmd.Parameters.AddWithValue("@Classe", classeEtu);
                    insertCmd.Parameters.AddWithValue("@NomMat", nomMat);
                    insertCmd.Parameters.AddWithValue("@Presence", Presence.SelectedItem.ToString());
                    insertCmd.Parameters.AddWithValue("@Motif", string.IsNullOrEmpty(Motif.Text) ? (object)DBNull.Value : Motif.Text);

                    insertCmd.ExecuteNonQuery();

                    MessageBox.Show("Pointage ajouté avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    AfficherPointage();

                    Num.Clear();
                    Date.Clear();
                    Mat.Clear();
                    classe.Clear();
                    Motif.Clear();
                    Presence.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de l'ajout : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool EtudiantExiste(int numEtu)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM ETUDIANT WHERE NumInsc = @Num";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Num", numEtu);
                con.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        private bool ClasseExiste(string classeEtu)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM INSCRIPTION WHERE Classe = @Classe";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Classe", classeEtu);
                con.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        private bool MatiereExiste(string nomMat)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM MATIERE WHERE Nom_Mat = @NomMat";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@NomMat", nomMat);
                con.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        private void txtFiltre_TextChanged(object sender, EventArgs e)
        {
            if (originalDataTable == null)
            {
                return;
            }

            string filterText = txtFiltre.Text.Trim().Replace("'", "''");

            if (string.IsNullOrEmpty(filterText))
            {
                dgvPointage.DataSource = originalDataTable;
                originalDataTable.DefaultView.RowFilter = string.Empty;
            }
            else
            {
                StringBuilder filterBuilder = new StringBuilder();
                DataColumnCollection columns = originalDataTable.Columns;
                bool isFirstColumn = true;

                foreach (DataColumn column in columns)
                {
                    if (originalDataTable.Columns.Contains(column.ColumnName))
                    {
                        if (!isFirstColumn)
                        {
                            filterBuilder.Append(" OR ");
                        }

                        filterBuilder.AppendFormat("CONVERT([{0}], 'System.String') LIKE '%{1}%'", column.ColumnName, filterText);
                        isFirstColumn = false;
                    }
                }
                try
                {
                    originalDataTable.DefaultView.RowFilter = filterBuilder.ToString();
                    dgvPointage.DataSource = originalDataTable.DefaultView;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors du filtrage : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgvPointage.SelectedRows.Count == 0 || string.IsNullOrWhiteSpace(Num.Text) || string.IsNullOrWhiteSpace(classe.Text) || string.IsNullOrWhiteSpace(Mat.Text) || Presence.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner un pointage à modifier et remplir tous les champs.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int numEtu;
            if (!int.TryParse(Num.Text, out numEtu))
            {
                MessageBox.Show("Le numéro de l'étudiant doit être un nombre valide.", "Erreur de format", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime datePres;
            if (!DateTime.TryParse(Date.Text.Trim(), out datePres))
            {
                MessageBox.Show("Le format de la date est invalide. Veuillez entrer une date valide (ex: JJ/MM/AAAA).", "Erreur de date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string classeEtu = classe.Text;
            string nomMat = Mat.Text;
            string presence = Presence.SelectedItem.ToString();
            string motif = Motif.Text;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    string updateQuery = "UPDATE POINTAGE SET Presence = @Presence, Motif = @Motif, Classe_Etu = @Classe, Nom_Mat = @NomMat WHERE NumInsc = @Num AND Date_pres = @Date"; 
                    SqlCommand updateCmd = new SqlCommand(updateQuery, con);
                    updateCmd.Parameters.AddWithValue("@Presence", presence);
                    updateCmd.Parameters.AddWithValue("@Motif", string.IsNullOrEmpty(motif) ? (object)DBNull.Value : motif);
                    updateCmd.Parameters.AddWithValue("@Classe", classeEtu);
                    updateCmd.Parameters.AddWithValue("@NomMat", nomMat);
                    updateCmd.Parameters.AddWithValue("@Num", numEtu);
                    updateCmd.Parameters.AddWithValue("@Date", datePres); // Utilisation de la variable DateTime

                    int rowsAffected = updateCmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Pointage modifié avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        AfficherPointage();

                        Num.Clear();
                        Date.Clear();
                        Mat.Clear();
                        classe.Clear();
                        Motif.Clear();
                        Presence.SelectedIndex = -1;
                    }
                    else
                    {
                        MessageBox.Show("Aucun pointage n'a été modifié. Veuillez vérifier les informations.", "Échec", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de la modification : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void MenMenu_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1();
            menu.Show();
            this.Hide();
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

        private void qUITTERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void dgvPointage_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvPointage.Rows[e.RowIndex];

            int numEtu = Convert.ToInt32(row.Cells["Numéro"].Value);
            DateTime datePres = Convert.ToDateTime(row.Cells["Date de l'absence"].Value);
            string nomEtu = row.Cells["Nom"].Value.ToString();
            string classeEtu = row.Cells["Classe"].Value.ToString();
            string nomMat = row.Cells["Matière"].Value.ToString();
            string presence = row.Cells["Présence"].Value.ToString();
            string motif = row.Cells["Motif"].Value.ToString();

            if (presence == "Absent")
            {
                DialogResult result = MessageBox.Show(
                    "Étudiant : " + numEtu + " - " + nomEtu + "\n" +
                    "Date : " + datePres.ToShortDateString() + "\n" +
                    "Classe : " + classeEtu + "\n" +
                    "Matière : " + nomMat + "\n" +
                    "Motif : " + motif + "\n\n" +
                    "Souhaitez-vous **Modifier** son absence ?",
                    "Informations sur l'absence",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    Num.Text = numEtu.ToString();
                    Date.Text = datePres.ToShortDateString();
                    classe.Text = classeEtu;
                    Mat.Text = nomMat;

                    int index = Presence.Items.IndexOf(presence);
                    if (index >= 0)
                    {
                        Presence.SelectedIndex = index;
                    }

                    Motif.Text = motif;

                    MessageBox.Show("Les champs ont été remplis pour modification.", "Prêt à modifier", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void Date_TextChanged(object sender, EventArgs e)
        {

        }

        private void sTAGEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Stage menu = new Stage();
            menu.Show();
            this.Hide();
        }

        private void Pointage_Load(object sender, EventArgs e)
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
