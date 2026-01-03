namespace Gestion_Etudiant
{
    partial class Ecolage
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.MenMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.MenEcolage = new System.Windows.Forms.ToolStripMenuItem();
            this.MenExam = new System.Windows.Forms.ToolStripMenuItem();
            this.MenMat = new System.Windows.Forms.ToolStripMenuItem();
            this.MenPoint = new System.Windows.Forms.ToolStripMenuItem();
            this.MenEtu = new System.Windows.Forms.ToolStripMenuItem();
            this.label4 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.Matricule = new System.Windows.Forms.TextBox();
            this.Montant = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.Mois = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.CliAjouter = new System.Windows.Forms.Button();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.paiement = new System.Windows.Forms.DataGridView();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.menuStrip1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.paiement)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenMenu,
            this.MenEcolage,
            this.MenExam,
            this.MenMat,
            this.MenPoint,
            this.MenEtu});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(821, 26);
            this.menuStrip1.TabIndex = 65;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // MenMenu
            // 
            this.MenMenu.Name = "MenMenu";
            this.MenMenu.Size = new System.Drawing.Size(68, 22);
            this.MenMenu.Text = "MENU";
            this.MenMenu.Click += new System.EventHandler(this.MenMenu_Click);
            // 
            // MenEcolage
            // 
            this.MenEcolage.Name = "MenEcolage";
            this.MenEcolage.Size = new System.Drawing.Size(124, 22);
            this.MenEcolage.Text = "INSCRIPTION";
            this.MenEcolage.Click += new System.EventHandler(this.MenEcolage_Click);
            // 
            // MenExam
            // 
            this.MenExam.Name = "MenExam";
            this.MenExam.Size = new System.Drawing.Size(89, 22);
            this.MenExam.Text = "EXAMEN";
            this.MenExam.Click += new System.EventHandler(this.MenExam_Click);
            // 
            // MenMat
            // 
            this.MenMat.Name = "MenMat";
            this.MenMat.Size = new System.Drawing.Size(92, 22);
            this.MenMat.Text = "MATIERE";
            this.MenMat.Click += new System.EventHandler(this.MenMat_Click);
            // 
            // MenPoint
            // 
            this.MenPoint.Name = "MenPoint";
            this.MenPoint.Size = new System.Drawing.Size(104, 22);
            this.MenPoint.Text = "POINTAGE";
            this.MenPoint.Click += new System.EventHandler(this.MenPoint_Click);
            // 
            // MenEtu
            // 
            this.MenEtu.Name = "MenEtu";
            this.MenEtu.Size = new System.Drawing.Size(105, 22);
            this.MenEtu.Text = "ETUDIANT";
            this.MenEtu.Click += new System.EventHandler(this.MenEtu_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label4.Location = new System.Drawing.Point(182, 108);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 18);
            this.label4.TabIndex = 75;
            this.label4.Text = "Matricule :";
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label7.Location = new System.Drawing.Point(182, 177);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(73, 18);
            this.label7.TabIndex = 73;
            this.label7.Text = "Montant : ";
            // 
            // Matricule
            // 
            this.Matricule.Font = new System.Drawing.Font("Baskerville Old Face", 11.25F);
            this.Matricule.Location = new System.Drawing.Point(343, 106);
            this.Matricule.Name = "Matricule";
            this.Matricule.Size = new System.Drawing.Size(175, 25);
            this.Matricule.TabIndex = 70;
            // 
            // Montant
            // 
            this.Montant.Font = new System.Drawing.Font("Baskerville Old Face", 11.25F);
            this.Montant.Location = new System.Drawing.Point(343, 170);
            this.Montant.Name = "Montant";
            this.Montant.Size = new System.Drawing.Size(175, 25);
            this.Montant.TabIndex = 69;
            this.Montant.TextChanged += new System.EventHandler(this.Montant_TextChanged);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label2.Location = new System.Drawing.Point(186, 239);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 18);
            this.label2.TabIndex = 66;
            this.label2.Text = "Mois : \r\n";
            // 
            // Mois
            // 
            this.Mois.FormattingEnabled = true;
            this.Mois.Items.AddRange(new object[] {
            "Janvier",
            "Février",
            "Mars",
            "Avril",
            "Mai",
            "Juin",
            "Juillet",
            "Août",
            "Septembre",
            "Octobre",
            "Novembre",
            "Décembre"});
            this.Mois.Location = new System.Drawing.Point(343, 236);
            this.Mois.Name = "Mois";
            this.Mois.Size = new System.Drawing.Size(175, 21);
            this.Mois.TabIndex = 77;
            this.Mois.Text = "Mois concerné";
            this.Mois.SelectedIndexChanged += new System.EventHandler(this.Mois_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Baskerville Old Face", 15.75F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(195, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(311, 24);
            this.label1.TabIndex = 78;
            this.label1.Text = "--- PAIEMENT D\'ECOLAGE ---";
            // 
            // CliAjouter
            // 
            this.CliAjouter.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.CliAjouter.Location = new System.Drawing.Point(317, 305);
            this.CliAjouter.Name = "CliAjouter";
            this.CliAjouter.Size = new System.Drawing.Size(149, 23);
            this.CliAjouter.TabIndex = 79;
            this.CliAjouter.Text = "AJOUTER";
            this.CliAjouter.UseVisualStyleBackColor = true;
            this.CliAjouter.Click += new System.EventHandler(this.CliAjouter_Click);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.paiement);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(742, 200);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "LISTE DES PAIEMENTS";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // paiement
            // 
            this.paiement.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.paiement.Location = new System.Drawing.Point(6, 28);
            this.paiement.Name = "paiement";
            this.paiement.Size = new System.Drawing.Size(730, 150);
            this.paiement.TabIndex = 0;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Location = new System.Drawing.Point(43, 364);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(750, 226);
            this.tabControl1.TabIndex = 80;
            // 
            // Ecolage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(821, 616);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.CliAjouter);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Mois);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.Matricule);
            this.Controls.Add(this.Montant);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.menuStrip1);
            this.Name = "Ecolage";
            this.Text = "Ecolage";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.paiement)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem MenMenu;
        private System.Windows.Forms.ToolStripMenuItem MenEcolage;
        private System.Windows.Forms.ToolStripMenuItem MenExam;
        private System.Windows.Forms.ToolStripMenuItem MenMat;
        private System.Windows.Forms.ToolStripMenuItem MenPoint;
        private System.Windows.Forms.ToolStripMenuItem MenEtu;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox Matricule;
        private System.Windows.Forms.TextBox Montant;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox Mois;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button CliAjouter;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.DataGridView paiement;
    }
}