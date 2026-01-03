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
    public partial class Ecolage : Form
    {
        string connectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename=D:\Projet-Perso\Gestion_Etudiant\Gestion_Etudiant\GestionEtudiant.mdf;Integrated Security=True";
        private DataTable originalDataTable;
        public Ecolage()
        {
            InitializeComponent();
            afficherPaiement();
        }

        public Ecolage(DataRow row)
        {
            InitializeComponent();

            if (row != null)
            {
                Matricule.Text = row["NumInsc"].ToString();
                Montant.Text = row["Montant"].ToString();
                Mois.Text = row["Mois"].ToString();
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
            Inscription conn = new Inscription();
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

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void Montant_TextChanged(object sender, EventArgs e)
        {

        }

        private void CliAjouter_Click(object sender, EventArgs e)
        {

            string mat = Matricule.Text.Trim();
            string montant = Montant.Text.Trim();
            string mois = Mois.Text.Trim();

            // Vérification des champs obligatoires
            if (string.IsNullOrWhiteSpace(mat) ||
                string.IsNullOrWhiteSpace(montant) ||
                string.IsNullOrWhiteSpace(mois))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int numInsc;
            if (!int.TryParse(mat, out numInsc))
            {
                MessageBox.Show("Numéro matricule invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal montantDroit;
            if (!decimal.TryParse(montant, out montantDroit))
            {
                MessageBox.Show("Montant invalide !", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string checkMatriculeQuery = "SELECT COUNT(*) FROM ETUDIANT WHERE NumInsc = @NumInsc";
                    using (SqlCommand checkCmd = new SqlCommand(checkMatriculeQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@NumInsc", numInsc);
                        int count = (int)checkCmd.ExecuteScalar();
                        if (count == 0)
                        {
                            MessageBox.Show("Le numéro matricule n'existe pas.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                    
                    string query = "SELECT COUNT(*) FROM ECOLAGE WHERE NumInsc=@NumInsc AND Mois_concerne=@Mois";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@NumInsc", numInsc);
                        cmd.Parameters.AddWithValue("@Mois", mois);

                        int existe = (int)cmd.ExecuteScalar();
                        if (existe > 0)
                        {
                            MessageBox.Show(string.Format("Le mois de {0} a déjà été payé.", mois),
                                            "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string[] moisOrdre = { "Janvier", "Février", "Mars", "Avril", "Mai", "Juin",
                                       "Juillet", "Août", "Septembre", "Octobre", "Novembre", "Décembre" };

                    int indexMois = Array.IndexOf(moisOrdre, mois);
                    if (indexMois > 0)
                    {
                        string moisPrecedent = moisOrdre[indexMois - 1];
                        query = "SELECT COUNT(*) FROM ECOLAGE WHERE NumInsc=@NumInsc AND Mois_concerne=@MoisPrec";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@NumInsc", numInsc);
                            cmd.Parameters.AddWithValue("@MoisPrec", moisPrecedent);

                            int prec = (int)cmd.ExecuteScalar();
                            if (prec == 0)
                            {
                                MessageBox.Show(string.Format("Vous devez d'abord payer le mois de {0}.", moisPrecedent),
                                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }
                    }

                    query = @"INSERT INTO ECOLAGE (Montant, Mois_concerne, NumInsc) 
                              VALUES (@Montant, @Mois_concerne, @NumInsc)";
                    using (SqlCommand com = new SqlCommand(query, con))
                    {
                        com.Parameters.AddWithValue("@Montant", montantDroit);
                        com.Parameters.AddWithValue("@Mois_concerne", mois);
                        com.Parameters.AddWithValue("@NumInsc", numInsc);

                        int rowsAffected = com.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Paiement effectué !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Montant.Clear();
                            Matricule.Clear();
                            Mois.SelectedIndex = -1;
                            afficherPaiement();
                        }
                        else
                        {
                            MessageBox.Show("Le paiement a échoué. Veuillez réessayer.", "Échec", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Mois_SelectedIndexChanged(object sender, EventArgs e)
        { }

        private void afficherPaiement()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"
                SELECT E.NumInsc, I.Nom, I.Prenom, E.Mois_concerne, E.Date, I.Classe, E.Montant
                FROM ECOLAGE E
                INNER JOIN INSCRIPTION I ON E.NumInsc = I.NumInsc
                ORDER BY I.Nom ASC, I.Prenom ASC, E.Date ASC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    DataTable orderedDt = new DataTable();
                    orderedDt.Columns.Add("Num", typeof(int));
                    orderedDt.Columns.Add("NumInsc", typeof(string));
                    orderedDt.Columns.Add("Nom", typeof(string));
                    orderedDt.Columns.Add("Prenom", typeof(string));
                    orderedDt.Columns.Add("Mois_concerne", typeof(string));
                    orderedDt.Columns.Add("Date", typeof(DateTime));
                    orderedDt.Columns.Add("Classe", typeof(string));
                    orderedDt.Columns.Add("Montant", typeof(decimal));

                    int rowNumber = 1;
                    foreach (DataRow row in dt.Rows)
                    {
                        orderedDt.Rows.Add(
                            rowNumber++,
                            row["NumInsc"],
                            row["Nom"],
                            row["Prenom"],
                            row["Mois_concerne"],
                            row["Date"],
                            row["Classe"],
                            row["Montant"]
                        );
                    }

                    paiement.DataSource = orderedDt;
                    originalDataTable = orderedDt;

                    if (paiement.Columns.Contains("Num"))
                    {
                        paiement.Columns["Num"].Visible = false;
                    }

                    if (paiement.Columns.Contains("NumInsc"))
                    {
                        paiement.Columns["NumInsc"].HeaderText = "Matricule";
                    }
                    if (paiement.Columns.Contains("Nom"))
                    {
                        paiement.Columns["Nom"].HeaderText = "Nom";
                    }
                    if (paiement.Columns.Contains("Prenom"))
                    {
                        paiement.Columns["Prenom"].HeaderText = "Prénom";
                    }
                    if (paiement.Columns.Contains("Mois_concerne"))
                    {
                        paiement.Columns["Mois_concerne"].HeaderText = "Mois concerné";
                    }
                    if (paiement.Columns.Contains("Date"))
                    {
                        paiement.Columns["Date"].HeaderText = "Date du paiement";
                    }
                    if (paiement.Columns.Contains("Classe"))
                    {
                        paiement.Columns["Classe"].HeaderText = "Classe";
                    }
                    if (paiement.Columns.Contains("Montant"))
                    {
                        paiement.Columns["Montant"].HeaderText = "Montant";
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur du chargement : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                DataView dv = originalDataTable.DefaultView;
                dv.RowFilter = string.Empty;

                DataTable tempDt = dv.ToTable();
                DataTable filteredDt = new DataTable();
                foreach (DataColumn column in tempDt.Columns)
                {
                    filteredDt.Columns.Add(column.ColumnName, column.DataType);
                }

                int rowNumber = 1;
                foreach (DataRow row in tempDt.Rows)
                {
                    row["Num"] = rowNumber++;
                    filteredDt.ImportRow(row);
                }

                paiement.DataSource = filteredDt;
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
                    filterBuilder.AppendFormat("CONVERT([{0}], 'System.String') LIKE '%{1}%'", column.ColumnName, filterText);
                    isFirstColumn = false;
                }

                originalDataTable.DefaultView.RowFilter = filterBuilder.ToString();

                DataView dv = originalDataTable.DefaultView;
                DataTable tempDt = dv.ToTable();

                DataTable filteredDt = new DataTable();
                foreach (DataColumn column in tempDt.Columns)
                {
                    filteredDt.Columns.Add(column.ColumnName, column.DataType);
                }

                int rowNumber = 1;
                foreach (DataRow row in tempDt.Rows)
                {
                    row["Num"] = rowNumber++;
                    filteredDt.ImportRow(row);
                }

                paiement.DataSource = filteredDt;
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

        private void Ecolage_Load(object sender, EventArgs e)
        {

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