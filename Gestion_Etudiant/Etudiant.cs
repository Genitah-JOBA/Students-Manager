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
    public partial class Etudiant : Form
    {
        string connectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename=D:\Projet-Perso\Gestion_Etudiant\Gestion_Etudiant\GestionEtudiant.mdf;Integrated Security=True";
        private DataTable originalDataTable;

        public Etudiant()
        {
            InitializeComponent();
            AfficherEtudiant(); 

            LoadEtudiantsGroupedByClasse();
        }

        private void LoadEtudiantsGroupedByClasse()
        {

            listeEtudiantParClasse.Clear();

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT Nom_Etu, Prenom_Etu, Classe FROM ETUDIANT ORDER BY Classe ASC, Nom_Etu ASC";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    var studentsByClass = dt.AsEnumerable()
                                            .GroupBy(row => row.Field<string>("Classe"))
                                            .OrderBy(group => group.Key);

                    foreach (var studentGroup in studentsByClass)
                    {
                        listeEtudiantParClasse.AppendText(string.Format("\n=== Classe : {0} ===\n", studentGroup.Key));

                        foreach (DataRow student in studentGroup)
                        {
                            string nom = student.Field<string>("Nom_Etu");
                            string prenom = student.Field<string>("Prenom_Etu");
                            listeEtudiantParClasse.AppendText(string.Format("- {0} {1}\n", nom, prenom));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des étudiants par classe : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            Inscription conn = new Inscription();
            conn.Show();
            this.Hide();
        }

        private void AfficherEtudiant()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT NumInsc, Nom_Etu, Prenom_Etu, Classe FROM ETUDIANT ORDER BY Nom_Etu ASC, Prenom_Etu ASC";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    DataTable orderedDt = new DataTable();
                    orderedDt.Columns.Add("Num", typeof(int));
                    orderedDt.Columns.Add("NumInsc", typeof(string));
                    orderedDt.Columns.Add("Nom_Etu", typeof(string));
                    orderedDt.Columns.Add("Prenom_Etu", typeof(string));
                    orderedDt.Columns.Add("Classe", typeof(string));

                    int rowNumber = 1;
                    foreach (DataRow row in dt.Rows)
                    {
                        orderedDt.Rows.Add(
                            rowNumber++,
                            row["NumInsc"],
                            row["Nom_Etu"],
                            row["Prenom_Etu"],
                            row["Classe"]
                        );
                    }

                    dgvClient.DataSource = orderedDt;
                    originalDataTable = orderedDt;

                    if (dgvClient.Columns.Contains("NumInsc"))
                    {
                        dgvClient.Columns["NumInsc"].HeaderText = "Numéro matricule";
                    }

                    if (dgvClient.Columns.Contains("Nom_Etu"))
                    {
                        dgvClient.Columns["Nom_Etu"].HeaderText = "Nom";
                    }

                    if (dgvClient.Columns.Contains("Prenom_Etu"))
                    {
                        dgvClient.Columns["Prenom_Etu"].HeaderText = "Prénom";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur du chargement : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e)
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
    }
}
