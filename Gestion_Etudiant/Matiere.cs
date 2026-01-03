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
        string connectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename=D:\Projet-Perso\Gestion_Etudiant\Gestion_Etudiant\GestionEtudiant.mdf;Integrated Security=True";
        private DataTable originalDataTable;
        public Matiere()
        {
            InitializeComponent();
            AfficherMatieres();
        }

        public Matiere(DataRow row)
        {
            InitializeComponent();

            Code.Text = row["Code_Mat"].ToString();
            Mat.Text = row["Nom_Mat"].ToString();
            Coeff.Text = row["Coefficient"].ToString();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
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
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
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
                        originalDataTable = new DataTable();
                        da.Fill(originalDataTable);
                        dgvMatiere.DataSource = originalDataTable;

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

            private void MenMenu_Click(object sender, EventArgs e)
            {
                Form1 mat = new Form1();
                mat.Show();
                this.Hide();
            }

            private void MenEcolage_Click(object sender, EventArgs e)
            {
                Ecolage mat = new Ecolage();
                mat.Show();
                this.Hide();
            }

            private void MenExam_Click(object sender, EventArgs e)
            {
                Examen mat = new Examen();
                mat.Show();
                this.Hide();
            }

            private void MenInsc_Click(object sender, EventArgs e)
            {
                Inscription mat = new Inscription();
                mat.Show();
                this.Hide();
            }

            private void MenPoint_Click(object sender, EventArgs e)
            {
                Pointage mat = new Pointage();
                mat.Show();
                this.Hide();
            }

            private void MenEtu_Click(object sender, EventArgs e)
            {
                Etudiant mat = new Etudiant();
                mat.Show();
                this.Hide();
            }

            private void quitterToolStripMenuItem_Click(object sender, EventArgs e)
            {
                this.Hide();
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
                string filterExpression = string.Format("Convert(Code_Mat, 'System.String') LIKE '%{0}%' OR Convert(Nom_Mat, 'System.String') LIKE '%{0}%' OR Convert(Coefficient, 'System.String') LIKE '%{0}%'", filterText);

                originalDataTable.DefaultView.RowFilter = filterExpression;
            }
        }

        private void sTAGEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Stage menu = new Stage();
            menu.Show();
            this.Hide();
        }

        private void Matiere_Load(object sender, EventArgs e)
        {

        }

        private void dgvMatiere_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dgvMatiere.Rows[e.RowIndex];

                Code.Text = row.Cells["Code_Mat"].Value.ToString();
                Mat.Text = row.Cells["Nom_Mat"].Value.ToString();
                Coeff.Text = row.Cells["Coefficient"].Value.ToString();

                Code.Enabled = false;
            }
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
