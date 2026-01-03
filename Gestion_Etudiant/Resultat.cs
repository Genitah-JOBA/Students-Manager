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
    public partial class Resultat : Form
    {
        string connectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename=D:\Projet-Perso\Gestion_Etudiant\Gestion_Etudiant\GestionEtudiant.mdf;Integrated Security=True";
        private DataTable dtEtudiants;

        public Resultat()
        {
            InitializeComponent();
            AffichageEtudiants();
        }

        private void AffichageEtudiants()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    string query = @"
                WITH ResultatsEtudiants AS (
                    SELECT
                        E.NumInsc,
                        E.Nom_Etu,
                        E.Prenom_Etu,
                        E.Classe,
                        N.Type AS TypeExamen,
                        SUM(N.Note) AS SommeNotes,
                        (SUM(N.Note) * 1.0) / SUM(M.Coefficient) AS Moyenne
                    FROM ETUDIANT AS E
                    JOIN NOTES AS N ON E.NumInsc = N.NumInsc
                    JOIN MATIERE AS M ON N.Code_Mat = M.Code_Mat
                    GROUP BY E.NumInsc, E.Nom_Etu, E.Prenom_Etu, E.Classe, N.Type
                ),
                Rangs AS (
                    SELECT
                        *,
                        DENSE_RANK() OVER (PARTITION BY Classe, TypeExamen ORDER BY Moyenne DESC) AS Rang
                    FROM ResultatsEtudiants
                )
                SELECT
                    NumInsc,
                    Nom_Etu,
                    Prenom_Etu,
                    Classe,
                    TypeExamen,
                    SommeNotes,
                    Moyenne,
                    Rang
                FROM Rangs
                ORDER BY Classe, TypeExamen, Rang";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                    dtEtudiants = new DataTable();
                    adapter.Fill(dtEtudiants);

                    // Créer une nouvelle colonne pour le classement formaté
                    dtEtudiants.Columns.Add("ClassementFormate", typeof(string));

                    // Pour chaque ligne de la table, formater les valeurs de la moyenne et du classement
                    foreach (DataRow row in dtEtudiants.Rows)
                    {
                        // Formater la moyenne à 2 chiffres après la virgule
                        if (row["Moyenne"] != DBNull.Value)
                        {
                            row["Moyenne"] = Convert.ToDecimal(row["Moyenne"]).ToString("N2");
                        }

                        // Compter le nombre total d'étudiants pour le classement "X/Y"
                        string classe = row["Classe"].ToString();
                        string typeExamen = row["TypeExamen"].ToString();

                        // Correction de l'erreur : Utiliser String.Format() pour la chaîne de filtre
                        DataRow[] rowsInSameGroup = dtEtudiants.Select(String.Format("Classe = '{0}' AND TypeExamen = '{1}'", classe, typeExamen));

                        int totalEtudiantsDansLeGroupe = rowsInSameGroup.Length;

                        // Formater la colonne de classement
                        row["ClassementFormate"] = row["Rang"].ToString() + "/" + totalEtudiantsDansLeGroupe.ToString();
                    }

                    // Retirer la colonne "Rang" originale
                    dtEtudiants.Columns.Remove("Rang");

                    // Remplacer la colonne Moyenne par une colonne string formatée pour l'affichage
                    // Note: Une autre approche serait de simplement formater la cellule lors de l'affichage

                    dgvResultat.DataSource = dtEtudiants;

                    // Définition des en-têtes de colonnes
                    dgvResultat.Columns["NumInsc"].HeaderText = "N° Inscription";
                    dgvResultat.Columns["Nom_Etu"].HeaderText = "Nom";
                    dgvResultat.Columns["Prenom_Etu"].HeaderText = "Prénom";
                    dgvResultat.Columns["Classe"].HeaderText = "Classe";
                    dgvResultat.Columns["TypeExamen"].HeaderText = "Type d'examen";
                    dgvResultat.Columns["SommeNotes"].HeaderText = "Somme des notes";
                    dgvResultat.Columns["Moyenne"].HeaderText = "Moyenne";
                    dgvResultat.Columns["ClassementFormate"].HeaderText = "Classement";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors du chargement des résultats : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        
        private void rESULTATToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Resultat menu = new Resultat();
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

        private void MenPoint_Click(object sender, EventArgs e)
        {
            Pointage menu = new Pointage();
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

        private void MenEcolage_Click(object sender, EventArgs e)
        {
            Ecolage menu = new Ecolage();
            menu.Show();
            this.Hide();
        }

        private void dgvResultat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvResultat.Rows[e.RowIndex];
                int numInscEtudiant = Convert.ToInt32(row.Cells["NumInsc"].Value);

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    try
                    {
                        con.Open();

                        string query = @"
                            WITH ResultatsEtudiants AS (
                                SELECT
                                    E.NumInsc,
                                    E.Nom_Etu,
                                    E.Prenom_Etu,
                                    E.Classe,
                                    N.Type AS TypeExamen,
                                    SUM(N.Note) AS TotalNotes,
                                    SUM(M.Coefficient) AS TotalCoefficients,
                                    -- Formule pour la moyenne arithmétique: (SUM(N.Note) * 1.0) / SUM(M.Coefficient)
                                    (SUM(N.Note) * 1.0) / SUM(M.Coefficient) AS Moyenne
                                FROM ETUDIANT AS E
                                JOIN NOTES AS N ON E.NumInsc = N.NumInsc
                                JOIN MATIERE AS M ON N.Code_Mat = M.Code_Mat
                                WHERE E.NumInsc = @NumInscEtudiant
                                GROUP BY E.NumInsc, E.Nom_Etu, E.Prenom_Etu, E.Classe, N.Type
                            ),
                            Rangs AS (
                                SELECT
                                    *,
                                    DENSE_RANK() OVER (PARTITION BY Classe, TypeExamen ORDER BY Moyenne DESC) AS Rang
                                FROM ResultatsEtudiants
                            )
                            SELECT
                                TypeExamen,
                                NumInsc,
                                Nom_Etu,
                                Prenom_Etu,
                                Classe,
                                Moyenne,
                                Rang
                            FROM Rangs";

                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@NumInscEtudiant", numInscEtudiant);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dtResultatsEtudiant = new DataTable();
                        adapter.Fill(dtResultatsEtudiant);

                        if (dtResultatsEtudiant.Rows.Count > 0)
                        {
                            string message = "";
                            foreach (DataRow resultatRow in dtResultatsEtudiant.Rows)
                            {
                                string nom = resultatRow["Nom_Etu"].ToString();
                                string prenom = resultatRow["Prenom_Etu"].ToString();
                                string classe = resultatRow["Classe"].ToString();
                                string typeExamen = resultatRow["TypeExamen"].ToString();
                                decimal moyenne = Convert.ToDecimal(resultatRow["Moyenne"]);
                                int rang = Convert.ToInt32(resultatRow["Rang"]);

                                message += string.Format(
                                    "--- {0} ---\n" +
                                    "N° Inscription: {1}\n" +
                                    "Nom: {2}\n" +
                                    "Prénom: {3}\n" +
                                    "Classe: {4}\n" +
                                    "Moyenne: {5:N2}\n" +
                                    "Rang: {6}\n\n",
                                    typeExamen, numInscEtudiant, nom, prenom, classe, moyenne, rang);
                            }
                            MessageBox.Show(message, "Résultat de l'étudiant", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Aucun résultat d'examen trouvé pour cet étudiant.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur lors de la récupération des résultats : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void txtFiltre_TextChanged(object sender, EventArgs e)
        {
            if (dtEtudiants == null)
            {
                return;
            }

            string filterText = ((TextBox)sender).Text.Trim();

            if (string.IsNullOrEmpty(filterText))
            {
                dtEtudiants.DefaultView.RowFilter = string.Empty;
            }
            else
            {
                StringBuilder filterBuilder = new StringBuilder();

                filterBuilder.AppendFormat("CONVERT(NumInsc, 'System.String') LIKE '%{0}%'", filterText);

                filterBuilder.AppendFormat(" OR Nom_Etu LIKE '%{0}%'", filterText);
                filterBuilder.AppendFormat(" OR Prenom_Etu LIKE '%{0}%'", filterText);
                filterBuilder.AppendFormat(" OR Classe LIKE '%{0}%'", filterText);

                dtEtudiants.DefaultView.RowFilter = filterBuilder.ToString();
            }
        }

        private void txtFiltre_Enter(object sender, EventArgs e)
        {
            if (txtFiltre.Text == "Recherche")
            {
                txtFiltre.Text = "";
                txtFiltre.ForeColor = System.Drawing.SystemColors.WindowText;
            }
        }

        private void Resultat_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void sTAGEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Stage menu = new Stage();
            menu.Show();
            this.Hide();
        }

        private void iNSCRIPTIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Inscription menu = new Inscription();
            menu.Show();
            this.Hide();
        }
    }
}
