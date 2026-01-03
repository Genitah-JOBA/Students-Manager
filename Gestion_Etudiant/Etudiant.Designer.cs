namespace Gestion_Etudiant
{
    partial class Etudiant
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
            this.MenEcolage = new System.Windows.Forms.ToolStripMenuItem();
            this.MenExam = new System.Windows.Forms.ToolStripMenuItem();
            this.rESULTATToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MenMat = new System.Windows.Forms.ToolStripMenuItem();
            this.MenPoint = new System.Windows.Forms.ToolStripMenuItem();
            this.MenEtu = new System.Windows.Forms.ToolStripMenuItem();
            this.sTAGEToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.qUITTERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.gestionEtudiantDataSet = new Gestion_Etudiant.GestionEtudiantDataSet();
            this.dgvClient = new System.Windows.Forms.DataGridView();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.listeEtudiantParClasse = new System.Windows.Forms.RichTextBox();
            this.txtFiltre = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gestionEtudiantDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClient)).BeginInit();
            this.tabControl2.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.SuspendLayout();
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
            this.menuStrip1.Size = new System.Drawing.Size(697, 28);
            this.menuStrip1.TabIndex = 64;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // MenEcolage
            // 
            this.MenEcolage.Name = "MenEcolage";
            this.MenEcolage.Size = new System.Drawing.Size(91, 24);
            this.MenEcolage.Text = "ECOLAGE";
            this.MenEcolage.Click += new System.EventHandler(this.MenEcolage_Click);
            // 
            // MenExam
            // 
            this.MenExam.Name = "MenExam";
            this.MenExam.Size = new System.Drawing.Size(86, 24);
            this.MenExam.Text = "EXAMEN";
            this.MenExam.Click += new System.EventHandler(this.MenExam_Click);
            // 
            // rESULTATToolStripMenuItem
            // 
            this.rESULTATToolStripMenuItem.Name = "rESULTATToolStripMenuItem";
            this.rESULTATToolStripMenuItem.Size = new System.Drawing.Size(102, 24);
            this.rESULTATToolStripMenuItem.Text = "RESULTAT";
            this.rESULTATToolStripMenuItem.Click += new System.EventHandler(this.rESULTATToolStripMenuItem_Click);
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
            this.MenEtu.Size = new System.Drawing.Size(117, 24);
            this.MenEtu.Text = "INSCRIPTION";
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
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Baskerville Old Face", 15.75F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(204, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(309, 24);
            this.label1.TabIndex = 66;
            this.label1.Text = "--- LISTE DES ETUDIANTS ---";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // gestionEtudiantDataSet
            // 
            this.gestionEtudiantDataSet.DataSetName = "GestionEtudiantDataSet";
            this.gestionEtudiantDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dgvClient
            // 
            this.dgvClient.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvClient.Location = new System.Drawing.Point(0, 6);
            this.dgvClient.Name = "dgvClient";
            this.dgvClient.Size = new System.Drawing.Size(656, 192);
            this.dgvClient.TabIndex = 0;
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.tabPage4);
            this.tabControl2.Controls.Add(this.tabPage5);
            this.tabControl2.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.tabControl2.Location = new System.Drawing.Point(84, 103);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(551, 232);
            this.tabControl2.TabIndex = 67;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.dgvClient);
            this.tabPage4.Font = new System.Drawing.Font("Baskerville Old Face", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage4.Location = new System.Drawing.Point(4, 27);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(543, 201);
            this.tabPage4.TabIndex = 0;
            this.tabPage4.Text = "Tous";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.listeEtudiantParClasse);
            this.tabPage5.Location = new System.Drawing.Point(4, 27);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage5.Size = new System.Drawing.Size(662, 201);
            this.tabPage5.TabIndex = 1;
            this.tabPage5.Text = "Classe";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // listeEtudiantParClasse
            // 
            this.listeEtudiantParClasse.Font = new System.Drawing.Font("Baskerville Old Face", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listeEtudiantParClasse.Location = new System.Drawing.Point(3, 6);
            this.listeEtudiantParClasse.Name = "listeEtudiantParClasse";
            this.listeEtudiantParClasse.Size = new System.Drawing.Size(653, 189);
            this.listeEtudiantParClasse.TabIndex = 0;
            this.listeEtudiantParClasse.Text = "";
            // 
            // txtFiltre
            // 
            this.txtFiltre.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.txtFiltre.Location = new System.Drawing.Point(378, 99);
            this.txtFiltre.Name = "txtFiltre";
            this.txtFiltre.Size = new System.Drawing.Size(253, 26);
            this.txtFiltre.TabIndex = 68;
            this.txtFiltre.Text = "Recherche";
            this.txtFiltre.TextChanged += new System.EventHandler(this.txtFiltre_TextChanged);
            this.txtFiltre.Enter += new System.EventHandler(this.txtFiltre_Enter);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label6.Location = new System.Drawing.Point(285, 103);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 18);
            this.label6.TabIndex = 165;
            this.label6.Text = "Recherche :";
            // 
            // Etudiant
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(697, 342);
            this.ControlBox = false;
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtFiltre);
            this.Controls.Add(this.tabControl2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Etudiant";
            this.Text = "Etudiant";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gestionEtudiantDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClient)).EndInit();
            this.tabControl2.ResumeLayout(false);
            this.tabPage4.ResumeLayout(false);
            this.tabPage5.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem MenEcolage;
        private System.Windows.Forms.ToolStripMenuItem MenExam;
        private System.Windows.Forms.ToolStripMenuItem MenMat;
        private System.Windows.Forms.ToolStripMenuItem MenPoint;
        private System.Windows.Forms.ToolStripMenuItem MenEtu;
        private System.Windows.Forms.Label label1;
        private GestionEtudiantDataSet gestionEtudiantDataSet;
        private System.Windows.Forms.DataGridView dgvClient;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.TextBox txtFiltre;
        private System.Windows.Forms.RichTextBox listeEtudiantParClasse;
        private System.Windows.Forms.ToolStripMenuItem sTAGEToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem qUITTERToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rESULTATToolStripMenuItem;
        private System.Windows.Forms.Label label6;
    }
}