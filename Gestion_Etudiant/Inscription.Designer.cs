namespace Gestion_Etudiant
{
    partial class Inscription
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Classe = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.droit = new System.Windows.Forms.TextBox();
            this.phone = new System.Windows.Forms.TextBox();
            this.AdrsParents = new System.Windows.Forms.TextBox();
            this.mere = new System.Windows.Forms.TextBox();
            this.pere = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.fileSystemWatcher1 = new System.IO.FileSystemWatcher();
            this.MenExam = new System.Windows.Forms.ToolStripMenuItem();
            this.MenEcolage = new System.Windows.Forms.ToolStripMenuItem();
            this.label12 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.MenMat = new System.Windows.Forms.ToolStripMenuItem();
            this.MenPoint = new System.Windows.Forms.ToolStripMenuItem();
            this.MenEtu = new System.Windows.Forms.ToolStripMenuItem();
            this.sTAGEToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.qUITTERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Nom = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.CliCharger = new System.Windows.Forms.Button();
            this.CliModifier = new System.Windows.Forms.Button();
            this.CliAjouter = new System.Windows.Forms.Button();
            this.Adrs = new System.Windows.Forms.TextBox();
            this.DateNaiss = new System.Windows.Forms.TextBox();
            this.Prenom = new System.Windows.Forms.TextBox();
            this.NumInsc = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.rESULTATToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Classe
            // 
            this.Classe.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.Classe.Location = new System.Drawing.Point(191, 362);
            this.Classe.Name = "Classe";
            this.Classe.Size = new System.Drawing.Size(175, 26);
            this.Classe.TabIndex = 76;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label11.Location = new System.Drawing.Point(434, 319);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(131, 18);
            this.label11.TabIndex = 74;
            this.label11.Text = "Droit d\'inscription :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label10.Location = new System.Drawing.Point(434, 277);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(84, 18);
            this.label10.TabIndex = 73;
            this.label10.Text = "Téléphone :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label9.Location = new System.Drawing.Point(434, 226);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(138, 18);
            this.label9.TabIndex = 72;
            this.label9.Text = "Adresse des parents:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label8.Location = new System.Drawing.Point(434, 171);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(120, 18);
            this.label8.TabIndex = 71;
            this.label8.Text = "Nom de la mère :";
            // 
            // droit
            // 
            this.droit.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.droit.Location = new System.Drawing.Point(589, 317);
            this.droit.Name = "droit";
            this.droit.Size = new System.Drawing.Size(175, 26);
            this.droit.TabIndex = 70;
            this.droit.TextChanged += new System.EventHandler(this.droit_TextChanged);
            // 
            // phone
            // 
            this.phone.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.phone.Location = new System.Drawing.Point(589, 270);
            this.phone.Name = "phone";
            this.phone.Size = new System.Drawing.Size(175, 26);
            this.phone.TabIndex = 69;
            this.phone.Leave += new System.EventHandler(this.phone_Leave);
            // 
            // AdrsParents
            // 
            this.AdrsParents.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.AdrsParents.Location = new System.Drawing.Point(589, 219);
            this.AdrsParents.Name = "AdrsParents";
            this.AdrsParents.Size = new System.Drawing.Size(175, 26);
            this.AdrsParents.TabIndex = 68;
            // 
            // mere
            // 
            this.mere.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.mere.Location = new System.Drawing.Point(589, 169);
            this.mere.Name = "mere";
            this.mere.Size = new System.Drawing.Size(175, 26);
            this.mere.TabIndex = 67;
            // 
            // pere
            // 
            this.pere.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.pere.Location = new System.Drawing.Point(589, 114);
            this.pere.Name = "pere";
            this.pere.Size = new System.Drawing.Size(175, 26);
            this.pere.TabIndex = 66;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label3.Location = new System.Drawing.Point(434, 116);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 18);
            this.label3.TabIndex = 65;
            this.label3.Text = "Nom du père :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label4.Location = new System.Drawing.Point(34, 211);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 18);
            this.label4.TabIndex = 64;
            this.label4.Text = "Prénom(s) :";
            // 
            // fileSystemWatcher1
            // 
            this.fileSystemWatcher1.EnableRaisingEvents = true;
            this.fileSystemWatcher1.SynchronizingObject = this;
            // 
            // MenExam
            // 
            this.MenExam.Name = "MenExam";
            this.MenExam.Size = new System.Drawing.Size(86, 24);
            this.MenExam.Text = "EXAMEN";
            this.MenExam.Click += new System.EventHandler(this.MenExam_Click);
            // 
            // MenEcolage
            // 
            this.MenEcolage.Name = "MenEcolage";
            this.MenEcolage.Size = new System.Drawing.Size(91, 24);
            this.MenEcolage.Text = "ECOLAGE";
            this.MenEcolage.Click += new System.EventHandler(this.MenEcolage_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label12.Location = new System.Drawing.Point(34, 364);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(57, 18);
            this.label12.TabIndex = 75;
            this.label12.Text = "Classe :";
            this.label12.Click += new System.EventHandler(this.label12_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenEcolage,
            this.MenExam,
            this.rESULTATToolStripMenuItem,
            this.MenMat,
            this.MenPoint,
            this.MenEtu,
            this.sTAGEToolStripMenuItem,
            this.qUITTERToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(816, 28);
            this.menuStrip1.TabIndex = 63;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // MenMat
            // 
            this.MenMat.Name = "MenMat";
            this.MenMat.Size = new System.Drawing.Size(92, 24);
            this.MenMat.Text = "MATIERE";
            this.MenMat.Click += new System.EventHandler(this.MenMat_Click);
            // 
            // MenPoint
            // 
            this.MenPoint.Name = "MenPoint";
            this.MenPoint.Size = new System.Drawing.Size(98, 24);
            this.MenPoint.Text = "POINTAGE";
            this.MenPoint.Click += new System.EventHandler(this.MenPoint_Click);
            // 
            // MenEtu
            // 
            this.MenEtu.Name = "MenEtu";
            this.MenEtu.Size = new System.Drawing.Size(100, 24);
            this.MenEtu.Text = "ETUDIANT";
            this.MenEtu.Click += new System.EventHandler(this.MenEtu_Click);
            // 
            // sTAGEToolStripMenuItem
            // 
            this.sTAGEToolStripMenuItem.Name = "sTAGEToolStripMenuItem";
            this.sTAGEToolStripMenuItem.Size = new System.Drawing.Size(70, 24);
            this.sTAGEToolStripMenuItem.Text = "STAGE";
            this.sTAGEToolStripMenuItem.Click += new System.EventHandler(this.sTAGEToolStripMenuItem_Click);
            // 
            // qUITTERToolStripMenuItem
            // 
            this.qUITTERToolStripMenuItem.Image = global::Gestion_Etudiant.Properties.Resources.fermer__1_;
            this.qUITTERToolStripMenuItem.Name = "qUITTERToolStripMenuItem";
            this.qUITTERToolStripMenuItem.Size = new System.Drawing.Size(28, 24);
            this.qUITTERToolStripMenuItem.Click += new System.EventHandler(this.qUITTERToolStripMenuItem_Click);
            // 
            // Nom
            // 
            this.Nom.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.Nom.Location = new System.Drawing.Point(191, 162);
            this.Nom.Name = "Nom";
            this.Nom.Size = new System.Drawing.Size(175, 26);
            this.Nom.TabIndex = 62;
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label7.Location = new System.Drawing.Point(34, 109);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(151, 18);
            this.label7.TabIndex = 61;
            this.label7.Text = "Numéro d\'inscription :";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // CliCharger
            // 
            this.CliCharger.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold);
            this.CliCharger.Location = new System.Drawing.Point(589, 434);
            this.CliCharger.Name = "CliCharger";
            this.CliCharger.Size = new System.Drawing.Size(149, 23);
            this.CliCharger.TabIndex = 60;
            this.CliCharger.Text = "AFFICHER";
            this.CliCharger.UseVisualStyleBackColor = true;
            this.CliCharger.Click += new System.EventHandler(this.CliCharger_Click);
            // 
            // CliModifier
            // 
            this.CliModifier.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold);
            this.CliModifier.Location = new System.Drawing.Point(346, 434);
            this.CliModifier.Name = "CliModifier";
            this.CliModifier.Size = new System.Drawing.Size(149, 23);
            this.CliModifier.TabIndex = 58;
            this.CliModifier.Text = "MODIFIER";
            this.CliModifier.UseVisualStyleBackColor = true;
            this.CliModifier.Click += new System.EventHandler(this.CliModifier_Click);
            // 
            // CliAjouter
            // 
            this.CliAjouter.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold);
            this.CliAjouter.Location = new System.Drawing.Point(89, 434);
            this.CliAjouter.Name = "CliAjouter";
            this.CliAjouter.Size = new System.Drawing.Size(149, 23);
            this.CliAjouter.TabIndex = 57;
            this.CliAjouter.Text = "AJOUTER";
            this.CliAjouter.UseVisualStyleBackColor = true;
            this.CliAjouter.Click += new System.EventHandler(this.CliAjouter_Click);
            // 
            // Adrs
            // 
            this.Adrs.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.Adrs.Location = new System.Drawing.Point(191, 312);
            this.Adrs.Name = "Adrs";
            this.Adrs.Size = new System.Drawing.Size(175, 26);
            this.Adrs.TabIndex = 56;
            // 
            // DateNaiss
            // 
            this.DateNaiss.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.DateNaiss.Location = new System.Drawing.Point(191, 263);
            this.DateNaiss.Name = "DateNaiss";
            this.DateNaiss.Size = new System.Drawing.Size(175, 26);
            this.DateNaiss.TabIndex = 55;
            this.DateNaiss.TextChanged += new System.EventHandler(this.DateNaiss_TextChanged);
            this.DateNaiss.Leave += new System.EventHandler(this.DateNaiss_Leave);
            // 
            // Prenom
            // 
            this.Prenom.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.Prenom.Location = new System.Drawing.Point(191, 211);
            this.Prenom.Name = "Prenom";
            this.Prenom.Size = new System.Drawing.Size(175, 26);
            this.Prenom.TabIndex = 54;
            // 
            // NumInsc
            // 
            this.NumInsc.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.NumInsc.Location = new System.Drawing.Point(191, 109);
            this.NumInsc.Name = "NumInsc";
            this.NumInsc.Size = new System.Drawing.Size(175, 26);
            this.NumInsc.TabIndex = 53;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label6.Location = new System.Drawing.Point(34, 317);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(63, 18);
            this.label6.TabIndex = 52;
            this.label6.Text = "Adresse:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label5.Location = new System.Drawing.Point(34, 270);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(129, 18);
            this.label5.TabIndex = 51;
            this.label5.Text = "Date de naissance :";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label2.Location = new System.Drawing.Point(34, 164);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 18);
            this.label2.TabIndex = 50;
            this.label2.Text = "Nom:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Baskerville Old Face", 15.75F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(178, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(458, 24);
            this.label1.TabIndex = 49;
            this.label1.Text = "--- INFORMATION SUR LES ETUDIANTS ---";
            // 
            // rESULTATToolStripMenuItem
            // 
            this.rESULTATToolStripMenuItem.Name = "rESULTATToolStripMenuItem";
            this.rESULTATToolStripMenuItem.Size = new System.Drawing.Size(102, 24);
            this.rESULTATToolStripMenuItem.Text = "RESULTAT";
            this.rESULTATToolStripMenuItem.Click += new System.EventHandler(this.rESULTATToolStripMenuItem_Click);
            // 
            // Inscription
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(816, 484);
            this.ControlBox = false;
            this.Controls.Add(this.Classe);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.droit);
            this.Controls.Add(this.phone);
            this.Controls.Add(this.AdrsParents);
            this.Controls.Add(this.mere);
            this.Controls.Add(this.pere);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.Nom);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.CliCharger);
            this.Controls.Add(this.CliModifier);
            this.Controls.Add(this.CliAjouter);
            this.Controls.Add(this.Adrs);
            this.Controls.Add(this.DateNaiss);
            this.Controls.Add(this.Prenom);
            this.Controls.Add(this.NumInsc);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Inscription";
            this.Text = "Inscription";
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox Classe;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox droit;
        private System.Windows.Forms.TextBox phone;
        private System.Windows.Forms.TextBox AdrsParents;
        private System.Windows.Forms.TextBox mere;
        private System.Windows.Forms.TextBox pere;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.IO.FileSystemWatcher fileSystemWatcher1;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem MenEcolage;
        private System.Windows.Forms.ToolStripMenuItem MenExam;
        private System.Windows.Forms.TextBox Nom;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button CliCharger;
        private System.Windows.Forms.Button CliModifier;
        private System.Windows.Forms.Button CliAjouter;
        private System.Windows.Forms.TextBox Adrs;
        private System.Windows.Forms.TextBox DateNaiss;
        private System.Windows.Forms.TextBox Prenom;
        private System.Windows.Forms.TextBox NumInsc;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ToolStripMenuItem MenMat;
        private System.Windows.Forms.ToolStripMenuItem MenPoint;
        private System.Windows.Forms.ToolStripMenuItem MenEtu;
        private System.Windows.Forms.ToolStripMenuItem qUITTERToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sTAGEToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rESULTATToolStripMenuItem;
    }
}