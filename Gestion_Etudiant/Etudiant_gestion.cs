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
    public partial class Etudiant_gestion : Form
    {
        string connectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename=D:\Projet-Perso\Gestion_Etudiant\Gestion_Etudiant\GestionEtudiant.mdf;Integrated Security=True";

        public Etudiant_gestion()
        {
            InitializeComponent();
            LoadNumInscIntoComboBox();
        }

        private void LoadNumInscIntoComboBox()
        {
            string query = "SELECT NumInsc FROM INSCRIPTION";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        NumInsc.Items.Add(reader["NumInsc"].ToString());
                    }
                }
            }
        }

        private void Ajouter_Click(object sender, EventArgs e)
        {
            if (NumInsc.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un numéro matricule.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int numInsc = Convert.ToInt32(NumInsc.SelectedItem.ToString());
            string nom = Nom.Text.Trim();
            string prenom = Prenom.Text.Trim();
            string classe = Classe.Text.Trim();

            if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(classe))
            {
                MessageBox.Show("Les champs Nom et Classe ne peuvent pas être vides.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        string checkQuery = "SELECT COUNT(*) FROM ETUDIANT WHERE NumInsc = @NumInsc";
                        using (SqlCommand checkCmd = new SqlCommand(checkQuery, con, transaction))
                        {
                            checkCmd.Parameters.AddWithValue("@NumInsc", numInsc);
                            int count = (int)checkCmd.ExecuteScalar();
                            if (count > 0)
                            {
                                MessageBox.Show("L'étudiant avec ce numéro matricule a déjà été ajouté.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                transaction.Rollback();
                                return;
                            }
                        }

                        string sqlNum = @"SELECT ISNULL(MAX(Num), 0) + 1 FROM ETUDIANT";
                        int num;
                        using (SqlCommand cmdNum = new SqlCommand(sqlNum, con, transaction))
                        {
                            num = (int)cmdNum.ExecuteScalar();
                        }

                        string queryEtudiant = @"INSERT INTO ETUDIANT (Num, Nom_Etu, Prenom_Etu, NumInsc, Classe)
                                         VALUES (@Num, @Nom, @Prenom, @NumInsc, @Classe)";
                        using (SqlCommand com2 = new SqlCommand(queryEtudiant, con, transaction))
                        {
                            com2.Parameters.AddWithValue("@Num", num);
                            com2.Parameters.AddWithValue("@Nom", nom);
                            com2.Parameters.AddWithValue("@Prenom", prenom);
                            com2.Parameters.AddWithValue("@NumInsc", numInsc);
                            com2.Parameters.AddWithValue("@Classe", classe);
                            com2.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        MessageBox.Show("Étudiant ajouté avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        NumInsc.SelectedIndex = -1;
                        Nom.Clear();
                        Prenom.Clear();
                        Classe.Clear();

                        Inscription conn = new Inscription();
                        conn.Show();
                        this.Hide();
                    }
                    catch (Exception exTrans)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Erreur lors de l'ajout : " + exTrans.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur de connexion : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NumInsc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (NumInsc.SelectedItem != null)
            {
                string selectedNumInsc = NumInsc.SelectedItem.ToString();
                string query = "SELECT Nom, Prenom, Classe FROM INSCRIPTION WHERE NumInsc = @NumInsc";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@NumInsc", selectedNumInsc);
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            Nom.Text = reader["Nom"].ToString();
                            Prenom.Text = reader["Prenom"].ToString();
                            Classe.Text = reader["Classe"].ToString();
                        }
                        else
                        {
                            Nom.Clear();
                            Prenom.Clear();
                            Classe.Clear();
                        }
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Inscription menu = new Inscription();
            menu.Show();
            this.Hide();
        }
    }
}
