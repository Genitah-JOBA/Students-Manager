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
    public partial class Affichage_Note : Form
    {
        string connectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename=D:\Projet-Perso\Gestion_Etudiant\Gestion_Etudiant\GestionEtudiant.mdf;Integrated Security=True";

        public Affichage_Note()
        {
            InitializeComponent();
            AfficherNotes();
        }

        private DataTable dtNotes;

        private void AfficherNotes()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"
                        SELECT
                            N.NumInsc AS [Numéro d'étudiant],
                            E.Nom_Etu AS [Nom de l'étudiant],
                            N.Code_Mat AS [Code matière],
                            M.Nom_Mat AS [Nom matière],
                            N.Type AS [Type d'examen],
                            N.Note AS [Note],
                            EX.Date_exam AS [Date d'examen]
                        FROM NOTES N
                        INNER JOIN INSCRIPTION I ON N.NumInsc = I.NumInsc
                        INNER JOIN ETUDIANT E ON I.NumInsc = E.NumInsc  -- Correction assumée pour joindre ETUDIANT
                        INNER JOIN MATIERE M ON N.Code_Mat = M.Code_Mat
                        INNER JOIN EXAMEN EX ON N.Id = EX.Id
                        ORDER BY E.Nom_Etu, M.Nom_Mat, EX.Date_exam DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                    dtNotes = new DataTable();
                    adapter.Fill(dtNotes);

                    dgvNotes.DataSource = dtNotes;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur du chargement : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void btnNoteModifier_Click(object sender, EventArgs e)
        {

            try
            {
                int numInsc;
                decimal note;
                if (!int.TryParse(Num.Text, out numInsc) || !decimal.TryParse(Note.Text, out note))
                {
                    MessageBox.Show("Veuillez saisir des valeurs valides pour le numéro d'inscription et la note.", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                string nomMatiere = Mat.Text.Split('-')[1].Trim();
                string codeMat = GetCodeMatiere(nomMatiere);
                string type = Type_Exam.Text;

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string selectQuery = @"SELECT TOP 1 Id FROM EXAMEN
                                          WHERE Code = @CodeMat AND Type = @Type
                                          ORDER BY Date_exam DESC";

                    SqlCommand selectCmd = new SqlCommand(selectQuery, con);
                    selectCmd.Parameters.AddWithValue("@CodeMat", codeMat);
                    selectCmd.Parameters.AddWithValue("@Type", type);
                    object examIdObj = selectCmd.ExecuteScalar();

                    if (examIdObj == null)
                    {
                        MessageBox.Show("Aucun examen trouvé pour cette matière et ce type.");
                        return;
                    }

                    int examId = (int)examIdObj;

                    string query = "UPDATE NOTES SET Note = @Note WHERE NumInsc = @NumInsc AND Code_Mat = @Code_Mat AND Id = @Id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Note", note);
                    cmd.Parameters.AddWithValue("@NumInsc", numInsc);
                    cmd.Parameters.AddWithValue("@Code_Mat", codeMat);
                    cmd.Parameters.AddWithValue("@Id", examId);

                    int affected = cmd.ExecuteNonQuery();
                    if (affected > 0)
                    {
                        MessageBox.Show("Note modifiée avec succès !");
                        AfficherNotes();
                        
                        Note.Clear();
                        Type_Exam.Items.Clear();
                        Type_Exam.SelectedIndex = -1;
                        Type_Exam.Text = "Choisir";
                        Mat.Items.Clear();
                        Mat.SelectedIndex = -1;
                        Mat.Text = "Choisir";
                        Num.Items.Clear();
                        Num.SelectedIndex = -1;
                        Num.Text = "Choisir";
                    }
                    else
                        MessageBox.Show("Aucune note trouvée à modifier.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void dgvNotes_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNotes.Rows[e.RowIndex];

                Num.Text = row.Cells["Numéro d'étudiant"].Value.ToString();
                Type_Exam.Text = row.Cells["Type d'examen"].Value.ToString();
                Note.Text = row.Cells["Note"].Value.ToString();

                string codeMat = row.Cells["Code matière"].Value.ToString();
                string nomMat = row.Cells["Nom matière"].Value.ToString();

                Mat.Text = codeMat + " - " + nomMat;
            }
        }

        private void MenMenu_Click(object sender, EventArgs e)
        {
            Form1 conn = new Form1();
            conn.Show();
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

        private void MenInsc_Click(object sender, EventArgs e)
        {
            Inscription conn = new Inscription();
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

        private void txtFiltre_TextChanged(object sender, EventArgs e)
        {
            if (dtNotes == null || string.IsNullOrWhiteSpace(txtFiltre.Text))
            {
                dgvNotes.DataSource = dtNotes;
                return;
            }

            string filterText = txtFiltre.Text.Trim().Replace("'", "''");

            StringBuilder filterBuilder = new StringBuilder();

            filterBuilder.AppendFormat("CONVERT([Numéro d'étudiant], 'System.String') LIKE '%{0}%' OR ", filterText);
            filterBuilder.AppendFormat("[Nom de l'étudiant] LIKE '%{0}%' OR ", filterText);
            filterBuilder.AppendFormat("[Code matière] LIKE '%{0}%' OR ", filterText);
            filterBuilder.AppendFormat("[Nom matière] LIKE '%{0}%' OR ", filterText);
            filterBuilder.AppendFormat("[Type d'examen] LIKE '%{0}%' OR ", filterText);
            filterBuilder.AppendFormat("CONVERT([Note], 'System.String') LIKE '%{0}%' OR ", filterText);
            filterBuilder.AppendFormat("CONVERT([Date d'examen], 'System.String') LIKE '%{0}%'", filterText);

            try
            {
                DataView dv = dtNotes.DefaultView;
                dv.RowFilter = filterBuilder.ToString();
                dgvNotes.DataSource = dv;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du filtrage : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtNotes.DefaultView.RowFilter = "";
                dgvNotes.DataSource = dtNotes;
            }
        }

        private void qUITTERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void txtFiltre_TextChanged_1(object sender, EventArgs e)
        {
            if (dtNotes == null || string.IsNullOrWhiteSpace(txtFiltre.Text))
            {
                dgvNotes.DataSource = dtNotes;
                return;
            }

            string filterText = txtFiltre.Text.Trim().Replace("'", "''");

            StringBuilder filterBuilder = new StringBuilder();

            filterBuilder.AppendFormat("CONVERT([Numéro d'étudiant], 'System.String') LIKE '%{0}%' OR ", filterText);
            filterBuilder.AppendFormat("[Nom de l'étudiant] LIKE '%{0}%' OR ", filterText);
            filterBuilder.AppendFormat("[Code matière] LIKE '%{0}%' OR ", filterText);
            filterBuilder.AppendFormat("[Nom matière] LIKE '%{0}%' OR ", filterText);
            filterBuilder.AppendFormat("[Type d'examen] LIKE '%{0}%' OR ", filterText);
            filterBuilder.AppendFormat("CONVERT([Note], 'System.String') LIKE '%{0}%' OR ", filterText);
            filterBuilder.AppendFormat("CONVERT([Date d'examen], 'System.String') LIKE '%{0}%'", filterText);

            try
            {
                DataView dv = dtNotes.DefaultView;
                dv.RowFilter = filterBuilder.ToString();
                dgvNotes.DataSource = dv;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du filtrage : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtNotes.DefaultView.RowFilter = "";
                dgvNotes.DataSource = dtNotes;
            }
        }

        private void sTAGEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Stage menu = new Stage();
            menu.Show();
            this.Hide();
        }

        private void mATIEREToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Matiere menu = new Matiere();
            menu.Show();
            this.Hide();
        }

        private void Affichage_Note_Load(object sender, EventArgs e)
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