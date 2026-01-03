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
        string connectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\Lorraine\documents\visual studio 2012\Projects\Gestion_Etudiant\Gestion_Etudiant\GestionEtudiant.mdf;Integrated Security=True";
        public Inscription()
        {
            InitializeComponent();
        }

        public Inscription(DataRow row)
        {
            InitializeComponent();

            // Remplir les champs
            NumInsc.Text = row["NumInsc"].ToString();
            Nom.Text = row["Nom"].ToString();
            Prenom.Text = row["Prenom"].ToString();
            DateNaiss.Text = Convert.ToDateTime(row["Datenaiss"]).ToString("yyyy-MM-dd");
            Adresse.Text = row["Classe"].ToString();
            pere.Text = row["NomPere"].ToString();
            mere.Text = row["NomMere"].ToString();
            AdrsParents.Text = row["AdresseParent"].ToString();
            phone.Text = row["PhoneParent"].ToString();
            droit.Text = row["Droit"].ToString();

            // Empêcher la modification de NumInsc
            NumInsc.Enabled = false;
        }

        private void CliAjouter_Click(object sender, EventArgs e)
        {

    // Validation du numéro d'inscription
    if (string.IsNullOrWhiteSpace(NumInsc.Text))
    {
        MessageBox.Show("Le numéro d'inscription est obligatoire", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        NumInsc.Focus();
        return;
    }

    // Validation du nom
    if (string.IsNullOrWhiteSpace(Nom.Text))
    {
        MessageBox.Show("Le nom est obligatoire", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        Nom.Focus();
        return;
    }

    if (Nom.Text.Length > 255) // Adaptation selon votre base de données
    {
        MessageBox.Show("Le nom ne doit pas dépasser 255 caractères", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        Nom.Focus();
        return;
    }

    // Validation du prénom (optionnel)
    if (Prenom.Text.Length > 255)
    {
        MessageBox.Show("Le prénom ne doit pas dépasser 255 caractères", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        Prenom.Focus();
        return;
    }

    // Validation de la date de naissance
    if (string.IsNullOrWhiteSpace(DateNaiss.Text))
    {
        MessageBox.Show("La date de naissance est obligatoire", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        DateNaiss.Focus();
        return;
    }

    // Validation de la classe
    if (string.IsNullOrWhiteSpace(Classe.Text))
    {
        MessageBox.Show("La classe est obligatoire", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        Classe.Focus();
        return;
    }

    if (!Classe.Text.Contains("ème") && !Classe.Text.Contains("ère"))
    {
        lblClasseError.Text = "Le format de classe doit être ex: 4ème, 3ème, 1ère...";
        Classe.Focus();
        return;
    }
    else
    {
        lblClasseError.Text = "";
    }

    // Validation de l'adresse
    if (string.IsNullOrWhiteSpace(Adresse.Text))
    {
        MessageBox.Show("L'adresse est obligatoire", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        Adresse.Focus();
        return;
    }

    // Validation du téléphone
    if (!string.IsNullOrWhiteSpace(phone.Text))
    {
        if (phone.Text.Length != 10 || !phone.Text.All(char.IsDigit))
        {
            MessageBox.Show("Le téléphone doit contenir exactement 10 chiffres", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            phone.Focus();
            return;
        }

        if (!phone.Text.StartsWith("032") && !phone.Text.StartsWith("033") &&
            !phone.Text.StartsWith("034") && !phone.Text.StartsWith("037") && 
            !phone.Text.StartsWith("038"))
        {
            MessageBox.Show("Le numéro doit être un numéro malgache valide (commençant par 032, 033, 034, 037 ou 038)", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            phone.Focus();
            return;
        }
    }

    // Validation du droit d'inscription
    if (string.IsNullOrWhiteSpace(droit.Text))
    {
        MessageBox.Show("Le droit d'inscription est obligatoire", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        droit.Focus();
        return;
    }

    try
    {
        using (SqlConnection con = new SqlConnection(connectionString))
        {
            con.Open();
            
            // Vérification si le numéro existe déjà
            SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM INSCRIPTION WHERE NumInsc = @NumInsc", con);
            checkCmd.Parameters.AddWithValue("@NumInsc", NumInsc);
            int count = (int)checkCmd.ExecuteScalar();
            
            if (count > 0)
            {
                MessageBox.Show("Ce numéro d'inscription existe déjà", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Insertion
            SqlCommand cmd = new SqlCommand(
                "INSERT INTO INSCRIPTION (NumInsc, Nom, Prenom, Datenaiss, Classe, Adresse, " +
                "NomPere, NomMere, AdresseParent, PhoneParent, Droit, DateInsc) " +
                "VALUES (@NumInsc, @Nom, @Prenom, @Datenaiss, @Classe, @Adresse, " +
                "@NomPere, @NomMere, @AdresseParent, @PhoneParent, @Droit, GETDATE())", con);

            cmd.Parameters.AddWithValue("@NumInsc", NumInsc);
            cmd.Parameters.AddWithValue("@Nom", Nom.Text.Trim());
            cmd.Parameters.AddWithValue("@Prenom", string.IsNullOrWhiteSpace(Prenom.Text) ? DBNull.Value : (object)Prenom.Text.Trim());
            cmd.Parameters.AddWithValue("@Datenaiss", DateNaiss);
            cmd.Parameters.AddWithValue("@Classe", Classe.Text.Trim());
            cmd.Parameters.AddWithValue("@Adresse", Adresse.Text.Trim());
            cmd.Parameters.AddWithValue("@NomPere", string.IsNullOrWhiteSpace(pere.Text) ? DBNull.Value : (object)pere.Text.Trim());
            cmd.Parameters.AddWithValue("@NomMere", string.IsNullOrWhiteSpace(mere.Text) ? DBNull.Value : (object)mere.Text.Trim());
            cmd.Parameters.AddWithValue("@AdresseParent", AdrsParents.Text.Trim());
            cmd.Parameters.AddWithValue("@PhoneParent", string.IsNullOrWhiteSpace(phone.Text) ? DBNull.Value : (object)phone.Text.Trim());
            cmd.Parameters.AddWithValue("@Droit", droit);

            cmd.ExecuteNonQuery();
            MessageBox.Show("Étudiant inscrit avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            // Réinitialisation du formulaire
            foreach (Control ctrl in Controls)
            {
                if (ctrl is TextBox)
                    ((TextBox)ctrl).Clear();
            }
            NumInsc.Focus();
        }
    }
    catch (SqlException ex)
    {
        if (ex.Number == 2627) 
        {
            MessageBox.Show("Ce numéro d'inscription existe déjà", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        else
        {
            MessageBox.Show("Erreur de base de données : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show("Erreur inattendue : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
        }
            
        private void CliCharger_Click(object sender, System.EventArgs e)
        {
            Chargement charge = new Chargement();
            charge.Show();
            this.Hide();
        }

        private void CliModifier_Click(object sender, EventArgs e)
        {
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
                MessageBox.Show("Numéro de téléphone invalide.\nFormat valide : 034XXXXXXX (10 chiffres)",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                phone.Clear();
                phone.Focus();
            }
        }

        private void droit_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
