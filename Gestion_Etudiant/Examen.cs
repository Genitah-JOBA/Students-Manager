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
    public partial class Examen : Form
    {
        string connectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename=D:\Projet-Perso\Gestion_Etudiant\Gestion_Etudiant\GestionEtudiant.mdf;Integrated Security=True";

        public Examen()
        {
            InitializeComponent();
            ChargerMatieresNote();
            ChargerMatieres();
            ChargerTypesExamen();
            AfficherExam();
            ChargerNumInscriptions();
        }

        private string GetCodeMatiere(string nomMatiere)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "SELECT Code_Mat FROM MATIERE WHERE Nom_Mat = @Nom";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Nom", nomMatiere);
                object result = cmd.ExecuteScalar();
                if (result != null)
                    return result.ToString();
                else
                    return null;
            }
        }

        private void btnNoteAjouter_Click(object sender, EventArgs e)
        {
            if (Num.SelectedItem == null || Mat.SelectedItem == null || string.IsNullOrWhiteSpace(Note.Text) || Type_Exam.SelectedItem == null)
            {
                MessageBox.Show("Veuillez remplir tous les champs.");
                return;
            }

            int numInsc;
            if (!int.TryParse(Num.SelectedItem.ToString(), out numInsc))
            {
                MessageBox.Show("Numéro d'inscription invalide.");
                return;
            }

            decimal note;
            if (!decimal.TryParse(Note.Text, out note) || note < 0 || note > 120)
            {
                MessageBox.Show("La note doit être un nombre entre 0 et 120.");
                return;
            }

            string typeExamen = Type_Exam.SelectedItem.ToString();
            string nomMatiere = Mat.SelectedItem.ToString().Split('-')[1].Trim();
            string codeMatiere = GetCodeMatiere(nomMatiere);

            if (string.IsNullOrEmpty(codeMatiere))
            {
                MessageBox.Show("Code de matière introuvable.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    string selectQuery = @"SELECT TOP 1 Id FROM EXAMEN WHERE Code = @Code AND Type = @Type ORDER BY Date_exam DESC";
                    SqlCommand selectCmd = new SqlCommand(selectQuery, con);
                    selectCmd.Parameters.AddWithValue("@Code", codeMatiere);
                    selectCmd.Parameters.AddWithValue("@Type", typeExamen);

                    object result = selectCmd.ExecuteScalar();

                    if (result == null)
                    {
                        MessageBox.Show("Aucun examen trouvé pour cette matière et ce type.");
                        return;
                    }

                    int examId = Convert.ToInt32(result);

                    // Correction: La requête de vérification utilise désormais la colonne 'NumInsc'
                    string checkQuery = @"SELECT COUNT(*) FROM NOTES WHERE NumInsc = @NumInsc AND Code_Mat = @Code_Mat AND Id = @Id";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                    checkCmd.Parameters.AddWithValue("@NumInsc", numInsc);
                    checkCmd.Parameters.AddWithValue("@Code_Mat", codeMatiere);
                    checkCmd.Parameters.AddWithValue("@Id", examId);

                    int count = (int)checkCmd.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("Cette note existe déjà.");
                        return;
                    }

                    string insertQuery = @"INSERT INTO NOTES (NumInsc, Code_Mat, Id, Note, Type) VALUES (@NumInsc, @Code_Mat, @Id, @Note, @Type)";
                    SqlCommand insertCmd = new SqlCommand(insertQuery, con);
                    insertCmd.Parameters.AddWithValue("@NumInsc", numInsc);
                    insertCmd.Parameters.AddWithValue("@Code_Mat", codeMatiere);
                    insertCmd.Parameters.AddWithValue("@Id", examId);
                    insertCmd.Parameters.AddWithValue("@Note", note);
                    insertCmd.Parameters.AddWithValue("@Type", typeExamen);

                    insertCmd.ExecuteNonQuery();

                    MessageBox.Show("Note ajoutée avec succès.");

                    Note.Clear();
                    ChargerMatieresNote();
                    ChargerTypesExamen();
                    ChargerNumInscriptions();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de l'ajout de la note : " + ex.Message);
                }
            }
        }

        private void ChargerNumInscriptions()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT NumInsc FROM INSCRIPTION ORDER BY NumInsc";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader reader = cmd.ExecuteReader();

                    Num.Items.Clear();

                    while (reader.Read())
                    {
                        Num.Items.Add(reader["NumInsc"].ToString());
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Erreur chargement numéros d'inscription");
                }
            }
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Type.Text) ||
            string.IsNullOrWhiteSpace(Date.Text) ||
            string.IsNullOrWhiteSpace(ExamMat.Text) ||
            string.IsNullOrWhiteSpace(Ecole.Text) ||
            string.IsNullOrWhiteSpace(Annee.Text))
                {
                    MessageBox.Show("Veuillez remplir tous les champs requis.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

            try
            {
                string type = Type.Text;
                string codeMatiere = ExamMat.Text.Split('-')[0].Trim();
                string etab = Ecole.Text;
                string annee = Annee.Text;

                DateTime dateExam;
                if (!DateTime.TryParse(Date.Text, out dateExam))
                {
                    MessageBox.Show("Le format de la date est invalide. Veuillez utiliser le format AAAA-MM-JJ.", "Erreur de format de date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO EXAMEN (Type, Date_exam, Code, Etablissement, Annee) " +
                                   "VALUES (@Type, @Date, @Code, @Etab, @Annee)";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Type", type);
                    cmd.Parameters.AddWithValue("@Date", dateExam);
                    cmd.Parameters.AddWithValue("@Code", codeMatiere);
                    cmd.Parameters.AddWithValue("@Etab", etab);
                    cmd.Parameters.AddWithValue("@Annee", annee);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Examen ajouté avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    AfficherExam();

                    Type.Text = "";
                    Date.Text = "";
                    Ecole.Text = "";
                    Annee.Text = "";

                    ExamMat.SelectedIndex = -1;
                    ExamMat.Text = "Choisir";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ajout de l'examen : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int examIdSelectionne = -1;

        private void btnModifier_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = @"UPDATE EXAMEN
                        SET Type = @Type, Date_exam = @Date_exam, Code = @Code, Etablissement = @Etablissement, Annee = @Annee
                        WHERE Id = @Id";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Type", Type.Text);

                    DateTime dateExam;
                    if (!DateTime.TryParse(Date.Text, out dateExam))
                    {
                        MessageBox.Show("Date invalide !");
                        return;
                    }

                    cmd.Parameters.AddWithValue("@Date_exam", dateExam);
                    string codeMatiere = ExamMat.Text.Split('-')[0].Trim();
                    cmd.Parameters.AddWithValue("@Code", codeMatiere);
                    cmd.Parameters.AddWithValue("@Etablissement", Ecole.Text);
                    cmd.Parameters.AddWithValue("@Annee", Annee.Text);
                    cmd.Parameters.AddWithValue("@Id", examIdSelectionne);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Examen modifié avec succès !");
                    AfficherExam();

                    Type.Clear();
                    Date.Clear();
                    Annee.Clear();
                    Ecole.Clear();
                    ExamMat.Items.Clear();
                    ExamMat.SelectedIndex = -1;
                    ExamMat.Text = "Choisir";
                }
                catch (Exception)
                {
                    MessageBox.Show("Erreur lors de la modification");
                }
            }
        }

        private void btnNoteAfficher_Click(object sender, EventArgs e)
        {
            Affichage_Note charge = new Affichage_Note();
            charge.Show();
            this.Hide();
        }

        private void AfficherExam()
        {

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = @"SELECT E.Id, E.Type, E.Date_exam, M.Nom_Mat AS Matiere, E.Etablissement, E.Annee
                             FROM EXAMEN E
                             JOIN MATIERE M ON E.Code = M.Code_Mat
                             ORDER BY E.Date_exam DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvExam.DataSource = dt;
                    dgvExam.Columns["Id"].Visible = false;
                }
                catch (Exception)
                {
                    MessageBox.Show("Erreur lors de l'affichage des examens");
                }
            }
        }

        private void ChargerMatieres()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT Code_Mat, Nom_Mat FROM MATIERE", con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    ExamMat.Items.Clear();

                    Dictionary<string, string> matieres = new Dictionary<string, string>();

                    while (reader.Read())
                    {
                        string code = reader["Code_Mat"].ToString();
                        string nom = reader["Nom_Mat"].ToString();
                        ExamMat.Items.Add(code + " - " + nom);
                        matieres[code] = nom;
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Erreur chargement matières");
                }
            }
        }

        private void ChargerMatieresNote()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT Code_Mat, Nom_Mat FROM MATIERE", con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    Mat.Items.Clear();

                    Dictionary<string, string> matieres = new Dictionary<string, string>();

                    while (reader.Read())
                    {
                        string code = reader["Code_Mat"].ToString();
                        string nom = reader["Nom_Mat"].ToString();
                        Mat.Items.Add(code + " - " + nom);
                        matieres[code] = nom;
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Erreur chargement matière");
                }
            }
        }

        private void ChargerTypesExamen()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT DISTINCT Type FROM EXAMEN", con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    Type_Exam.Items.Clear();

                    while (reader.Read())
                    {
                        Type_Exam.Items.Add(reader["Type"].ToString());
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Erreur chargement types examen");
                }
            }
        }

        private void Date_TextChanged(object sender, EventArgs e)
        {
            DateTime dateChoisie;

            if (DateTime.TryParse(Date.Text, out dateChoisie))
            {
                if (dateChoisie < DateTime.Today)
                {
                    errorProvider1.SetError(Date, "La date doit être aujourd'hui ou dans le futur.");
                }
                else
                {
                    errorProvider1.SetError(Date, "");
                }
            }
            else
            {
                errorProvider1.SetError(Date, "Format de date invalide.");
            }
        }

        private void Annee_TextChanged(object sender, EventArgs e)
        {
            string valeur = Annee.Text.Trim();

            if (!System.Text.RegularExpressions.Regex.IsMatch(valeur, @"^\d{4}-\d{4}$"))
            {
                errorProvider1.SetError(Annee, "Format invalide (ex: 2023-2024)");
            }
            else
            {
                string[] parties = valeur.Split('-');
                int debut = int.Parse(parties[0]);
                int fin = int.Parse(parties[1]);

                if (fin != debut + 1)
                {
                    errorProvider1.SetError(Annee, "L'année de fin doit être l'année de début + 1.");
                }
                else
                {
                    errorProvider1.SetError(Annee, "");
                }
            }
        }

        private void Num_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Num_TextChanged(object sender, EventArgs e)
        {

            int numero;

            if (!int.TryParse(Num.Text, out numero) || numero <= 0)
            {
                errorProvider1.SetError(Num, "Numéro invalide (doit être un entier positif).");
            }
            else
            {
                errorProvider1.SetError(Num, "");
            }
        }

        private void Note_TextChanged(object sender, EventArgs e)
        {
            decimal valeur;

            if (!decimal.TryParse(Note.Text, out valeur) || valeur < 0 || valeur > 120)
            {
                errorProvider1.SetError(Note, "La note doit être entre 0 et 120.");
            }
            else
            {
                errorProvider1.SetError(Note, "");
            }
        }

        private void dgvExam_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvExam.Rows[e.RowIndex];

                Type.Text = row.Cells["Type"].Value.ToString();
                Date.Text = row.Cells["Date_Exam"].Value.ToString();
                Annee.Text = row.Cells["Annee"].Value.ToString();
                Ecole.Text = row.Cells["Etablissement"].Value.ToString();

                Type.Enabled = true;

                examIdSelectionne = Convert.ToInt32(row.Cells["Id"].Value);
            }
        }

        private void btnSupp_Click(object sender, EventArgs e)
        {
            if (examIdSelectionne == -1)
            {
                MessageBox.Show("Veuillez sélectionner un examen à supprimer.");
                return;
            }

            DialogResult result = MessageBox.Show("Êtes-vous sûr de vouloir supprimer cet examen ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    try
                    {
                        con.Open();
                        string query = "DELETE FROM EXAMEN WHERE Id = @Id";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@Id", examIdSelectionne);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Examen supprimé avec succès.");
                            examIdSelectionne = -1;
                            AfficherExam();

                            Type.Clear();
                            Date.Clear();
                            Annee.Clear();
                            Ecole.Clear();
                        }
                        else
                        {
                            MessageBox.Show("Aucun examen trouvé avec cet ID.");
                        }
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Erreur lors de la suppression");
                    }
                }
            }
        }

        private int GetNumEtudiantFromNumInsc(int numInsc)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "SELECT Num FROM INSCRIPTION WHERE NumInsc = @NumInsc";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@NumInsc", numInsc);
                object result = cmd.ExecuteScalar();
                if (result != null)
                    return Convert.ToInt32(result);
                else
                    return -1;
            }
        }

        private void MenEtu_Click(object sender, EventArgs e)
        {
            Etudiant menu = new Etudiant();
            menu.Show();
            this.Hide();
        }

        private void MenMenu_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1();
            menu.Show();
            this.Hide();
        }

        private void MenEcolage_Click(object sender, EventArgs e)
        {
            Ecolage menu = new Ecolage();
            menu.Show();
            this.Hide();
        }

        private void MenExam_Click(object sender, EventArgs e)
        {
            Examen menu = new Examen();
            menu.Show();
            this.Hide();
        }

        private void MenMat_Click(object sender, EventArgs e)
        {
            Matiere menu = new Matiere();
            menu.Show();
            this.Hide();
        }

        private void MenPoint_Click(object sender, EventArgs e)
        {
            Pointage menu = new Pointage();
            menu.Show();
            this.Hide();
        }

        private void qUITTERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void txtFiltre_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string filtre = txtFiltre.Text.Trim();
                    string query;

                    if (string.IsNullOrEmpty(filtre))
                    {
                        query = @"SELECT E.Id, E.Type, E.Date_exam, M.Nom_Mat AS Matiere, E.Etablissement, E.Annee
                          FROM EXAMEN E
                          JOIN MATIERE M ON E.Code = M.Code_Mat
                          ORDER BY E.Date_exam DESC";
                    }
                    else
                    {
                        query = @"SELECT E.Id, E.Type, E.Date_exam, M.Nom_Mat AS Matiere, E.Etablissement, E.Annee
                          FROM EXAMEN E
                          JOIN MATIERE M ON E.Code = M.Code_Mat
                          WHERE E.Type LIKE @filtre OR M.Nom_Mat LIKE @filtre OR E.Etablissement LIKE @filtre OR E.Annee LIKE @filtre
                          ORDER BY E.Date_exam DESC";
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                    if (!string.IsNullOrEmpty(filtre))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@filtre", "%" + filtre + "%");
                    }

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvExam.DataSource = dt;
                    dgvExam.Columns["Id"].Visible = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors du filtrage des examens : " + ex.Message);
                }
            }
        }

        private void sTAGEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Stage menu = new Stage();
            menu.Show();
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
                txtFiltre.ForeColor = System.Drawing.SystemColors.WindowText; // Couleur du texte par défaut
            }
        }
    }
}
