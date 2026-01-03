namespace Gestion_Etudiant
{
    partial class Examen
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
            this.components = new System.ComponentModel.Container();
            this.dgvExam = new System.Windows.Forms.DataGridView();
            this.Num = new System.Windows.Forms.ComboBox();
            this.ExamMat = new System.Windows.Forms.ComboBox();
            this.Annee = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.btnNoteAfficher = new System.Windows.Forms.Button();
            this.Mat = new System.Windows.Forms.ComboBox();
            this.Type_Exam = new System.Windows.Forms.ComboBox();
            this.Note = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnNoteAjouter = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.label10 = new System.Windows.Forms.Label();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.Ecole = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.MenEcolage = new System.Windows.Forms.ToolStripMenuItem();
            this.MenExam = new System.Windows.Forms.ToolStripMenuItem();
            this.MenMat = new System.Windows.Forms.ToolStripMenuItem();
            this.btnSupp = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.MenPoint = new System.Windows.Forms.ToolStripMenuItem();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.Date = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.Type = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.MenEtu = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.rESULTATToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sTAGEToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.qUITTERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.txtFiltre = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.tabPage1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvExam
            // 
            this.dgvExam.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvExam.Location = new System.Drawing.Point(6, 8);
            this.dgvExam.Name = "dgvExam";
            this.dgvExam.Size = new System.Drawing.Size(336, 159);
            this.dgvExam.TabIndex = 0;
            this.dgvExam.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvExam_CellClick);
            // 
            // Num
            // 
            this.Num.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.Num.FormattingEnabled = true;
            this.Num.Location = new System.Drawing.Point(415, 443);
            this.Num.Name = "Num";
            this.Num.Size = new System.Drawing.Size(175, 26);
            this.Num.TabIndex = 155;
            this.Num.Text = "Choisir";
            this.Num.SelectedIndexChanged += new System.EventHandler(this.Num_SelectedIndexChanged);
            // 
            // ExamMat
            // 
            this.ExamMat.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.ExamMat.FormattingEnabled = true;
            this.ExamMat.Location = new System.Drawing.Point(221, 206);
            this.ExamMat.Name = "ExamMat";
            this.ExamMat.Size = new System.Drawing.Size(175, 26);
            this.ExamMat.TabIndex = 153;
            this.ExamMat.Text = "Matière";
            // 
            // Annee
            // 
            this.Annee.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.Annee.Location = new System.Drawing.Point(221, 243);
            this.Annee.Name = "Annee";
            this.Annee.Size = new System.Drawing.Size(175, 26);
            this.Annee.TabIndex = 152;
            this.Annee.TextChanged += new System.EventHandler(this.Annee_TextChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label11.Location = new System.Drawing.Point(64, 250);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(102, 18);
            this.label11.TabIndex = 151;
            this.label11.Text = "Année scolaire";
            // 
            // btnNoteAfficher
            // 
            this.btnNoteAfficher.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold);
            this.btnNoteAfficher.Location = new System.Drawing.Point(441, 665);
            this.btnNoteAfficher.Name = "btnNoteAfficher";
            this.btnNoteAfficher.Size = new System.Drawing.Size(149, 23);
            this.btnNoteAfficher.TabIndex = 150;
            this.btnNoteAfficher.Text = "AFFICHER";
            this.btnNoteAfficher.UseVisualStyleBackColor = true;
            this.btnNoteAfficher.Click += new System.EventHandler(this.btnNoteAfficher_Click);
            // 
            // Mat
            // 
            this.Mat.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.Mat.FormattingEnabled = true;
            this.Mat.Location = new System.Drawing.Point(415, 499);
            this.Mat.Name = "Mat";
            this.Mat.Size = new System.Drawing.Size(175, 26);
            this.Mat.TabIndex = 149;
            this.Mat.Text = "Choisir";
            // 
            // Type_Exam
            // 
            this.Type_Exam.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.Type_Exam.FormattingEnabled = true;
            this.Type_Exam.Location = new System.Drawing.Point(415, 550);
            this.Type_Exam.Name = "Type_Exam";
            this.Type_Exam.Size = new System.Drawing.Size(175, 26);
            this.Type_Exam.TabIndex = 148;
            this.Type_Exam.Text = "Sélectionner";
            // 
            // Note
            // 
            this.Note.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.Note.Location = new System.Drawing.Point(415, 599);
            this.Note.Name = "Note";
            this.Note.Size = new System.Drawing.Size(175, 26);
            this.Note.TabIndex = 146;
            this.Note.TextChanged += new System.EventHandler(this.Note_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label5.Location = new System.Drawing.Point(258, 599);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(47, 18);
            this.label5.TabIndex = 145;
            this.label5.Text = "Note :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label6.Location = new System.Drawing.Point(258, 550);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(112, 18);
            this.label6.TabIndex = 144;
            this.label6.Text = "Type d\'examen :";
            // 
            // btnNoteAjouter
            // 
            this.btnNoteAjouter.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold);
            this.btnNoteAjouter.Location = new System.Drawing.Point(211, 665);
            this.btnNoteAjouter.Name = "btnNoteAjouter";
            this.btnNoteAjouter.Size = new System.Drawing.Size(149, 23);
            this.btnNoteAjouter.TabIndex = 143;
            this.btnNoteAjouter.Text = "AJOUTER";
            this.btnNoteAjouter.UseVisualStyleBackColor = true;
            this.btnNoteAjouter.Click += new System.EventHandler(this.btnNoteAjouter_Click);
            // 
            // label8
            // 
            this.label8.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label8.Location = new System.Drawing.Point(258, 446);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(134, 18);
            this.label8.TabIndex = 142;
            this.label8.Text = "Numéro matricule :";
            // 
            // label9
            // 
            this.label9.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label9.Location = new System.Drawing.Point(258, 499);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(65, 18);
            this.label9.TabIndex = 141;
            this.label9.Text = "Matière :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Baskerville Old Face", 15.75F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(239, 48);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(435, 24);
            this.label4.TabIndex = 140;
            this.label4.Text = "--- INFORMATION SUR LES EXAMENS ---";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Baskerville Old Face", 15.75F, System.Drawing.FontStyle.Bold);
            this.label10.Location = new System.Drawing.Point(239, 390);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(374, 24);
            this.label10.TabIndex = 147;
            this.label10.Text = "--- GESTIONNAIRES DES NOTES ---";
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dgvExam);
            this.tabPage1.Location = new System.Drawing.Point(4, 27);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(348, 174);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Calendrier d\'examen";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.tabControl1.Location = new System.Drawing.Point(441, 115);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(356, 205);
            this.tabControl1.TabIndex = 139;
            // 
            // Ecole
            // 
            this.Ecole.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.Ecole.Location = new System.Drawing.Point(221, 283);
            this.Ecole.Name = "Ecole";
            this.Ecole.Size = new System.Drawing.Size(175, 26);
            this.Ecole.TabIndex = 138;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label3.Location = new System.Drawing.Point(62, 290);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 18);
            this.label3.TabIndex = 137;
            this.label3.Text = "Etablissement :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label1.Location = new System.Drawing.Point(62, 206);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 18);
            this.label1.TabIndex = 136;
            this.label1.Text = "Matière concérné :";
            // 
            // MenEcolage
            // 
            this.MenEcolage.Name = "MenEcolage";
            this.MenEcolage.Size = new System.Drawing.Size(117, 24);
            this.MenEcolage.Text = "INSCRIPTION";
            this.MenEcolage.Click += new System.EventHandler(this.MenEcolage_Click);
            // 
            // MenExam
            // 
            this.MenExam.Name = "MenExam";
            this.MenExam.Size = new System.Drawing.Size(91, 24);
            this.MenExam.Text = "ECOLAGE";
            this.MenExam.Click += new System.EventHandler(this.MenExam_Click);
            // 
            // MenMat
            // 
            this.MenMat.Name = "MenMat";
            this.MenMat.Size = new System.Drawing.Size(92, 24);
            this.MenMat.Text = "MATIERE";
            this.MenMat.Click += new System.EventHandler(this.MenMat_Click);
            // 
            // btnSupp
            // 
            this.btnSupp.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold);
            this.btnSupp.Location = new System.Drawing.Point(325, 334);
            this.btnSupp.Name = "btnSupp";
            this.btnSupp.Size = new System.Drawing.Size(131, 23);
            this.btnSupp.TabIndex = 154;
            this.btnSupp.Text = "SUPPRIMER";
            this.btnSupp.UseVisualStyleBackColor = true;
            this.btnSupp.Click += new System.EventHandler(this.btnSupp_Click);
            // 
            // btnModifier
            // 
            this.btnModifier.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold);
            this.btnModifier.Location = new System.Drawing.Point(174, 334);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(118, 23);
            this.btnModifier.TabIndex = 135;
            this.btnModifier.Text = "MODIFIER";
            this.btnModifier.UseVisualStyleBackColor = true;
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // MenPoint
            // 
            this.MenPoint.Name = "MenPoint";
            this.MenPoint.Size = new System.Drawing.Size(98, 24);
            this.MenPoint.Text = "POINTAGE";
            this.MenPoint.Click += new System.EventHandler(this.MenPoint_Click);
            // 
            // btnAjouter
            // 
            this.btnAjouter.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold);
            this.btnAjouter.Location = new System.Drawing.Point(17, 334);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(125, 23);
            this.btnAjouter.TabIndex = 134;
            this.btnAjouter.Text = "AJOUTER";
            this.btnAjouter.UseVisualStyleBackColor = true;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // Date
            // 
            this.Date.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.Date.Location = new System.Drawing.Point(221, 166);
            this.Date.Name = "Date";
            this.Date.Size = new System.Drawing.Size(175, 26);
            this.Date.TabIndex = 133;
            this.Date.TextChanged += new System.EventHandler(this.Date_TextChanged);
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label7.Location = new System.Drawing.Point(64, 115);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(112, 18);
            this.label7.TabIndex = 132;
            this.label7.Text = "Type d\'examen :";
            // 
            // Type
            // 
            this.Type.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.Type.Location = new System.Drawing.Point(221, 113);
            this.Type.Name = "Type";
            this.Type.Size = new System.Drawing.Size(175, 26);
            this.Type.TabIndex = 131;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label2.Location = new System.Drawing.Point(64, 168);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(109, 18);
            this.label2.TabIndex = 130;
            this.label2.Text = "Date d\'examen :";
            // 
            // MenEtu
            // 
            this.MenEtu.Name = "MenEtu";
            this.MenEtu.Size = new System.Drawing.Size(100, 24);
            this.MenEtu.Text = "ETUDIANT";
            this.MenEtu.Click += new System.EventHandler(this.MenEtu_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenEcolage,
            this.rESULTATToolStripMenuItem,
            this.MenExam,
            this.MenMat,
            this.MenPoint,
            this.MenEtu,
            this.sTAGEToolStripMenuItem,
            this.qUITTERToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(911, 28);
            this.menuStrip1.TabIndex = 129;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // rESULTATToolStripMenuItem
            // 
            this.rESULTATToolStripMenuItem.Name = "rESULTATToolStripMenuItem";
            this.rESULTATToolStripMenuItem.Size = new System.Drawing.Size(102, 24);
            this.rESULTATToolStripMenuItem.Text = "RESULTAT";
            this.rESULTATToolStripMenuItem.Click += new System.EventHandler(this.rESULTATToolStripMenuItem_Click);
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
            // txtFiltre
            // 
            this.txtFiltre.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.txtFiltre.Location = new System.Drawing.Point(612, 112);
            this.txtFiltre.Name = "txtFiltre";
            this.txtFiltre.Size = new System.Drawing.Size(185, 26);
            this.txtFiltre.TabIndex = 156;
            this.txtFiltre.Text = "Recherche";
            this.txtFiltre.TextChanged += new System.EventHandler(this.txtFiltre_TextChanged);
            this.txtFiltre.Enter += new System.EventHandler(this.txtFiltre_Enter);
            // 
            // Examen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(911, 698);
            this.ControlBox = false;
            this.Controls.Add(this.txtFiltre);
            this.Controls.Add(this.Num);
            this.Controls.Add(this.ExamMat);
            this.Controls.Add(this.Annee);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.btnNoteAfficher);
            this.Controls.Add(this.Mat);
            this.Controls.Add(this.Type_Exam);
            this.Controls.Add(this.Note);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnNoteAjouter);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.Ecole);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSupp);
            this.Controls.Add(this.btnModifier);
            this.Controls.Add(this.btnAjouter);
            this.Controls.Add(this.Date);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.Type);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Examen";
            this.Text = "Examen";
            ((System.ComponentModel.ISupportInitialize)(this.dgvExam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.tabPage1.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvExam;
        private System.Windows.Forms.ComboBox Num;
        private System.Windows.Forms.ComboBox ExamMat;
        private System.Windows.Forms.TextBox Annee;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnNoteAfficher;
        private System.Windows.Forms.ComboBox Mat;
        private System.Windows.Forms.ComboBox Type_Exam;
        private System.Windows.Forms.TextBox Note;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnNoteAjouter;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TextBox Ecole;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSupp;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.TextBox Date;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox Type;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem MenEcolage;
        private System.Windows.Forms.ToolStripMenuItem MenExam;
        private System.Windows.Forms.ToolStripMenuItem MenMat;
        private System.Windows.Forms.ToolStripMenuItem MenPoint;
        private System.Windows.Forms.ToolStripMenuItem MenEtu;
        private System.Windows.Forms.ToolStripMenuItem qUITTERToolStripMenuItem;
        private System.Windows.Forms.TextBox txtFiltre;
        private System.Windows.Forms.ToolStripMenuItem sTAGEToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rESULTATToolStripMenuItem;
    }
}