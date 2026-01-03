using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Gestion_Etudiant
{
    public partial class Inscription : Form
    {
        string connectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename=D:\Projet-Perso\Gestion_Etudiant\Gestion_Etudiant\GestionEtudiant.mdf;Integrated Security=True";
        
        public Inscription()
        {
            InitializeComponent();
        }

        public Inscription(DataRow row)
        {
            InitializeComponent();

            try
            {
                NumInsc.Text = row["NumInsc"].ToString();
                Nom.Text = row["Nom"].ToString();
                Prenom.Text = row["Prenom"].ToString();
                DateNaiss.Text = Convert.ToDateTime(row["Datenaiss"]).ToString("yyyy-MM-dd");
                Adrs.Text = row["Adresse"].ToString();
                Classe.Text = row["Classe"].ToString();
                pere.Text = row["NomPere"].ToString();
                mere.Text = row["NomMere"].ToString();
                AdrsParents.Text = row["AdresseParent"].ToString();
                phone.Text = row["PhoneParent"].ToString();
                droit.Text = row["Droit"].ToString();

                NumInsc.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des données : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CliAjouter_Click(object sender, EventArgs e)
        {
            string numInscText = NumInsc.Text.Trim();
            string nom = Nom.Text.Trim();
            string prenom = Prenom.Text.Trim();
            string datenaiss = DateNaiss.Text.Trim();
            string adrs = Adrs.Text.Trim();
            string classe = Classe.Text.Trim();
            string nompere = pere.Text.Trim();
            string nomMere = mere.Text.Trim();
            string adrsParent = AdrsParents.Text.Trim();
            string telephone = phone.Text.Trim();
            string droitInsc = droit.Text.Trim();

            if (string.IsNullOrWhiteSpace(numInscText) || string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(classe) || string.IsNullOrWhiteSpace(droitInsc) || string.IsNullOrWhiteSpace(adrs))
            {
                MessageBox.Show("Veuillez remplir tous les champs obligatoires (Numéro d'inscription, Nom, Adresse, Classe, Droit).", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int numInsc;
            if (!int.TryParse(numInscText, out numInsc))
            {
                MessageBox.Show("Numéro d'inscription invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime dateNaissance;
            if (!DateTime.TryParse(datenaiss, out dateNaissance))
            {
                MessageBox.Show("Date de naissance invalide. Format attendu : AAAA-MM-JJ.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal montantDroit;
            if (!decimal.TryParse(droitInsc, out montantDroit))
            {
                MessageBox.Show("Le montant du droit doit être un nombre valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    if (EtudiantExisteParNumInsc(con, numInsc))
                    {
                        MessageBox.Show(string.Format("Un étudiant avec le numéro d'inscription {0} existe déjà.", numInsc), "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (EtudiantExisteParNom(con, nom, prenom))
                    {
                        MessageBox.Show(string.Format("Un étudiant nommé {0} {1} existe déjà. Veuillez vérifier si c'est la même personne.", nom, prenom), "Doublon potentiel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    SqlTransaction transaction = con.BeginTransaction();
                    try
                    {
                        string queryInscription = @"INSERT INTO INSCRIPTION (NumInsc, Nom, Prenom, Datenaiss, Classe, Adresse, NomPere, NomMere, AdresseParent, PhoneParent, Droit)
                                            VALUES (@NumInsc, @Nom, @Prenom, @Datenaiss, @Classe, @Adresse, @NomPere, @NomMere, @AdresseParent, @PhoneParent, @Droit)";

                        using (SqlCommand com1 = new SqlCommand(queryInscription, con, transaction))
                        {
                            com1.Parameters.AddWithValue("@NumInsc", numInsc);
                            com1.Parameters.AddWithValue("@Nom", nom);
                            com1.Parameters.AddWithValue("@Prenom", prenom);
                            com1.Parameters.AddWithValue("@Datenaiss", dateNaissance);
                            com1.Parameters.AddWithValue("@Classe", classe);
                            com1.Parameters.AddWithValue("@Adresse", adrs);
                            com1.Parameters.AddWithValue("@NomPere", nompere);
                            com1.Parameters.AddWithValue("@NomMere", nomMere);
                            com1.Parameters.AddWithValue("@AdresseParent", adrsParent);
                            com1.Parameters.AddWithValue("@PhoneParent", telephone);
                            com1.Parameters.AddWithValue("@Droit", montantDroit);
                            com1.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        MessageBox.Show("Étudiant ajouté avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ClearFormFields();

                        Etudiant_gestion conn = new Etudiant_gestion();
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

        private bool EtudiantExisteParNumInsc(SqlConnection con, int numInsc)
        {
            string query = "SELECT COUNT(*) FROM INSCRIPTION WHERE NumInsc = @NumInsc";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@NumInsc", numInsc);
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        private bool EtudiantExisteParNom(SqlConnection con, string nom, string prenom)
        {
            string query = "SELECT COUNT(*) FROM INSCRIPTION WHERE Nom = @Nom AND Prenom = @Prenom";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Nom", nom);
                cmd.Parameters.AddWithValue("@Prenom", prenom);
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        private void ClearFormFields()
        {
            NumInsc.Clear();
            Nom.Clear();
            Prenom.Clear();
            DateNaiss.Clear();
            Classe.Clear();
            Adrs.Clear();
            pere.Clear();
            mere.Clear();
            AdrsParents.Clear();
            phone.Clear();
            droit.Clear();
            NumInsc.Enabled = true;
        }

        private void CliCharger_Click(object sender, System.EventArgs e)
        {
            Chargement charge = new Chargement();
            charge.Show();
            this.Hide();
        }

        private void CliModifier_Click(object sender, EventArgs e)
        {
            string numInscText = NumInsc.Text.Trim();
            string newNom = Nom.Text.Trim();
            string newPrenom = Prenom.Text.Trim();
            string newDatenaiss = DateNaiss.Text.Trim();
            string newClasse = Classe.Text.Trim();
            string newAdrs = Adrs.Text.Trim();
            string newNomPere = pere.Text.Trim();
            string newNomMere = mere.Text.Trim();
            string newAdrsParent = AdrsParents.Text.Trim();
            string newTelephone = phone.Text.Trim();
            string newDroitInsc = droit.Text.Trim();

            if (string.IsNullOrWhiteSpace(numInscText) ||
                string.IsNullOrWhiteSpace(newNom) ||
                string.IsNullOrWhiteSpace(newDatenaiss) ||
                string.IsNullOrWhiteSpace(newClasse) ||
                string.IsNullOrWhiteSpace(newAdrs) ||
                string.IsNullOrWhiteSpace(newDroitInsc))
            {
                MessageBox.Show("Veuillez remplir tous les champs obligatoires pour la modification.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int numInsc;
            if (!int.TryParse(numInscText, out numInsc))
            {
                MessageBox.Show("Le numéro matricule est invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime newDateNaissance;
            if (!DateTime.TryParse(newDatenaiss, out newDateNaissance))
            {
                MessageBox.Show("Date de naissance invalide. Format attendu : AAAA-MM-JJ.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal newMontantDroit;
            if (!decimal.TryParse(newDroitInsc, out newMontantDroit))
            {
                MessageBox.Show("Le montant du droit doit être un nombre décimal valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                        string updateInscriptionQuery = @"UPDATE INSCRIPTION SET
                                                  Nom = @Nom,
                                                  Prenom = @Prenom,
                                                  Datenaiss = @Datenaiss,
                                                  Classe = @Classe,
                                                  Adresse = @Adresse,
                                                  NomPere = @NomPere,
                                                  NomMere = @NomMere,
                                                  AdresseParent = @AdresseParent,
                                                  PhoneParent = @PhoneParent,
                                                  Droit = @Droit
                                                  WHERE NumInsc = @NumInsc";

                        using (SqlCommand cmdInscription = new SqlCommand(updateInscriptionQuery, con, transaction))
                        {
                            cmdInscription.Parameters.AddWithValue("@NumInsc", numInsc);
                            cmdInscription.Parameters.AddWithValue("@Nom", newNom);
                            cmdInscription.Parameters.AddWithValue("@Prenom", newPrenom);
                            cmdInscription.Parameters.AddWithValue("@Datenaiss", newDateNaissance);
                            cmdInscription.Parameters.AddWithValue("@Classe", newClasse);
                            cmdInscription.Parameters.AddWithValue("@Adresse", newAdrs);
                            cmdInscription.Parameters.AddWithValue("@NomPere", newNomPere);
                            cmdInscription.Parameters.AddWithValue("@NomMere", newNomMere);
                            cmdInscription.Parameters.AddWithValue("@AdresseParent", newAdrsParent);
                            cmdInscription.Parameters.AddWithValue("@PhoneParent", newTelephone);
                            cmdInscription.Parameters.AddWithValue("@Droit", newMontantDroit);
                            cmdInscription.ExecuteNonQuery();
                        }

                        string updateEtudiantSimpleQuery = @"UPDATE ETUDIANT SET
                                                    Nom_Etu = @NewNom,
                                                    Prenom_Etu = @NewPrenom,
                                                    Classe = @NewClasse
                                                    WHERE NumInsc = @NumInsc";

                        using (SqlCommand cmdEtudiantSimple = new SqlCommand(updateEtudiantSimpleQuery, con, transaction))
                        {
                            cmdEtudiantSimple.Parameters.AddWithValue("@NewNom", newNom);
                            cmdEtudiantSimple.Parameters.AddWithValue("@NewPrenom", newPrenom);
                            cmdEtudiantSimple.Parameters.AddWithValue("@NewClasse", newClasse);
                            cmdEtudiantSimple.Parameters.AddWithValue("@NumInsc", numInsc);
                            cmdEtudiantSimple.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        MessageBox.Show("Modification réussie !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearFormFields();
                    }
                    catch (Exception exTrans)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Erreur lors de la modification : " + exTrans.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur de connexion à la base de données : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            Etudiant conn = new Etudiant();
            conn.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void DateNaiss_Leave(object sender, EventArgs e)
        {
            DateTime dateNaissance;
            if (DateTime.TryParse(DateNaiss.Text, out dateNaissance))
            {
                int currentYear = DateTime.Now.Year;

                if (dateNaissance.Year >= currentYear)
                {
                    MessageBox.Show("L'étudiant ne peut pas être né cette année ou dans le futur.", "Date invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DateNaiss.Clear();
                    DateNaiss.Focus();
                }
            }
            else if (!string.IsNullOrWhiteSpace(DateNaiss.Text))
            {
                MessageBox.Show("Format de date invalide. Exemple : 2000-08-15", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DateNaiss.Clear();
                DateNaiss.Focus();
            }
        }

        private void phone_Leave(object sender, EventArgs e)
        {
            string input = phone.Text;

            if (!System.Text.RegularExpressions.Regex.IsMatch(input, @"^(034|032|033|037|038)\d{7}$"))
            {
                MessageBox.Show("Le numéro de téléphone est invalide.\nIl doit commencer par 034, 032, 033, 037 ou 038 et contenir 10 chiffres.",
                    "Téléphone invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                phone.Clear();
                phone.Focus();
            }
        }

        private void droit_TextChanged(object sender, EventArgs e)
        {

        }

        private void DateNaiss_TextChanged(object sender, EventArgs e)
        {

        }

        private void qUITTERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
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



    }
}
