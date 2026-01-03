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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.MenMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.MenEcolage = new System.Windows.Forms.ToolStripMenuItem();
            this.MenExam = new System.Windows.Forms.ToolStripMenuItem();
            this.MenMat = new System.Windows.Forms.ToolStripMenuItem();
            this.MenPoint = new System.Windows.Forms.ToolStripMenuItem();
            this.MenEtu = new System.Windows.Forms.ToolStripMenuItem();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.Date = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.Type = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Ecole = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgvExam = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.Note = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnNoteAjouter = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.Type_Exam = new System.Windows.Forms.ComboBox();
            this.Mat = new System.Windows.Forms.ComboBox();
            this.btnNoteAfficher = new System.Windows.Forms.Button();
            this.Annee = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.ExamMat = new System.Windows.Forms.ComboBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnSupp = new System.Windows.Forms.Button();
            this.Num = new System.Windows.Forms.ComboBox();
            this.menuStrip1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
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
            this.menuStrip1.Size = new System.Drawing.Size(819, 26);
            this.menuStrip1.TabIndex = 66;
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
            this.MenExam.Size = new System.Drawing.Size(97, 22);
            this.MenExam.Text = "ECOLAGE";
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
            // btnModifier
            // 
            this.btnModifier.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.btnModifier.Location = new System.Drawing.Point(169, 336);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(118, 23);
            this.btnModifier.TabIndex = 103;
            this.btnModifier.Text = "MODIFIER";
            this.btnModifier.UseVisualStyleBackColor = true;
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnAjouter
            // 
            this.btnAjouter.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.btnAjouter.Location = new System.Drawing.Point(12, 336);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(125, 23);
            this.btnAjouter.TabIndex = 102;
            this.btnAjouter.Text = "AJOUTER";
            this.btnAjouter.UseVisualStyleBackColor = true;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // Date
            // 
            this.Date.Font = new System.Drawing.Font("Baskerville Old Face", 11.25F);
            this.Date.Location = new System.Drawing.Point(216, 168);
            this.Date.Name = "Date";
            this.Date.Size = new System.Drawing.Size(175, 25);
            this.Date.TabIndex = 100;
            this.Date.TextChanged += new System.EventHandler(this.Date_TextChanged);
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label7.Location = new System.Drawing.Point(59, 117);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(112, 18);
            this.label7.TabIndex = 99;
            this.label7.Text = "Type d\'examen :";
            // 
            // Type
            // 
            this.Type.Font = new System.Drawing.Font("Baskerville Old Face", 11.25F);
            this.Type.Location = new System.Drawing.Point(216, 115);
            this.Type.Name = "Type";
            this.Type.Size = new System.Drawing.Size(175, 25);
            this.Type.TabIndex = 96;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label2.Location = new System.Drawing.Point(59, 170);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(109, 18);
            this.label2.TabIndex = 94;
            this.label2.Text = "Date d\'examen :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label1.Location = new System.Drawing.Point(57, 208);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 18);
            this.label1.TabIndex = 104;
            this.label1.Text = "Matière concérné :";
            // 
            // Ecole
            // 
            this.Ecole.Font = new System.Drawing.Font("Baskerville Old Face", 11.25F);
            this.Ecole.Location = new System.Drawing.Point(216, 285);
            this.Ecole.Name = "Ecole";
            this.Ecole.Size = new System.Drawing.Size(175, 25);
            this.Ecole.TabIndex = 107;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label3.Location = new System.Drawing.Point(57, 292);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 18);
            this.label3.TabIndex = 106;
            this.label3.Text = "Etablissement :";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Location = new System.Drawing.Point(475, 115);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(332, 221);
            this.tabControl1.TabIndex = 108;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dgvExam);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(324, 195);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Calendrier d\'examen";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvExam
            // 
            this.dgvExam.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvExam.Location = new System.Drawing.Point(6, 8);
            this.dgvExam.Name = "dgvExam";
            this.dgvExam.Size = new System.Drawing.Size(312, 181);
            this.dgvExam.TabIndex = 0;
            this.dgvExam.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvExam_CellClick);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Baskerville Old Face", 15.75F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(234, 50);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(435, 24);
            this.label4.TabIndex = 109;
            this.label4.Text = "--- INFORMATION SUR LES EXAMENS ---";
            // 
            // Note
            // 
            this.Note.Font = new System.Drawing.Font("Baskerville Old Face", 11.25F);
            this.Note.Location = new System.Drawing.Point(410, 601);
            this.Note.Name = "Note";
            this.Note.Size = new System.Drawing.Size(175, 25);
            this.Note.TabIndex = 119;
            this.Note.TextChanged += new System.EventHandler(this.Note_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label5.Location = new System.Drawing.Point(253, 601);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(47, 18);
            this.label5.TabIndex = 118;
            this.label5.Text = "Note :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label6.Location = new System.Drawing.Point(253, 552);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(112, 18);
            this.label6.TabIndex = 116;
            this.label6.Text = "Type d\'examen :";
            // 
            // btnNoteAjouter
            // 
            this.btnNoteAjouter.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.btnNoteAjouter.Location = new System.Drawing.Point(206, 667);
            this.btnNoteAjouter.Name = "btnNoteAjouter";
            this.btnNoteAjouter.Size = new System.Drawing.Size(149, 23);
            this.btnNoteAjouter.TabIndex = 114;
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
            this.label8.Location = new System.Drawing.Point(253, 448);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(149, 18);
            this.label8.TabIndex = 112;
            this.label8.Text = "Numéro de l\'étudiant :";
            // 
            // label9
            // 
            this.label9.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label9.Location = new System.Drawing.Point(253, 501);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(65, 18);
            this.label9.TabIndex = 110;
            this.label9.Text = "Matière :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Baskerville Old Face", 15.75F, System.Drawing.FontStyle.Bold);
            this.label10.Location = new System.Drawing.Point(202, 393);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(374, 24);
            this.label10.TabIndex = 120;
            this.label10.Text = "--- GESTIONNAIRES DES NOTES ---";
            // 
            // Type_Exam
            // 
            this.Type_Exam.FormattingEnabled = true;
            this.Type_Exam.Location = new System.Drawing.Point(410, 552);
            this.Type_Exam.Name = "Type_Exam";
            this.Type_Exam.Size = new System.Drawing.Size(175, 21);
            this.Type_Exam.TabIndex = 121;
            this.Type_Exam.Text = "Sélectionner";
            // 
            // Mat
            // 
            this.Mat.FormattingEnabled = true;
            this.Mat.Location = new System.Drawing.Point(410, 501);
            this.Mat.Name = "Mat";
            this.Mat.Size = new System.Drawing.Size(175, 21);
            this.Mat.TabIndex = 122;
            this.Mat.Text = "Choisir";
            // 
            // btnNoteAfficher
            // 
            this.btnNoteAfficher.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.btnNoteAfficher.Location = new System.Drawing.Point(436, 667);
            this.btnNoteAfficher.Name = "btnNoteAfficher";
            this.btnNoteAfficher.Size = new System.Drawing.Size(149, 23);
            this.btnNoteAfficher.TabIndex = 123;
            this.btnNoteAfficher.Text = "AFFICHER";
            this.btnNoteAfficher.UseVisualStyleBackColor = true;
            this.btnNoteAfficher.Click += new System.EventHandler(this.btnNoteAfficher_Click);
            // 
            // Annee
            // 
            this.Annee.Font = new System.Drawing.Font("Baskerville Old Face", 11.25F);
            this.Annee.Location = new System.Drawing.Point(216, 245);
            this.Annee.Name = "Annee";
            this.Annee.Size = new System.Drawing.Size(175, 25);
            this.Annee.TabIndex = 125;
            this.Annee.TextChanged += new System.EventHandler(this.Annee_TextChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label11.Location = new System.Drawing.Point(59, 252);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(102, 18);
            this.label11.TabIndex = 124;
            this.label11.Text = "Année scolaire";
            // 
            // ExamMat
            // 
            this.ExamMat.FormattingEnabled = true;
            this.ExamMat.Location = new System.Drawing.Point(216, 208);
            this.ExamMat.Name = "ExamMat";
            this.ExamMat.Size = new System.Drawing.Size(175, 21);
            this.ExamMat.TabIndex = 126;
            this.ExamMat.Text = "Matière";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // btnSupp
            // 
            this.btnSupp.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.btnSupp.Location = new System.Drawing.Point(320, 336);
            this.btnSupp.Name = "btnSupp";
            this.btnSupp.Size = new System.Drawing.Size(131, 23);
            this.btnSupp.TabIndex = 127;
            this.btnSupp.Text = "SUPPRIMER";
            this.btnSupp.UseVisualStyleBackColor = true;
            this.btnSupp.Click += new System.EventHandler(this.btnSupp_Click);
            // 
            // Num
            // 
            this.Num.FormattingEnabled = true;
            this.Num.Location = new System.Drawing.Point(410, 445);
            this.Num.Name = "Num";
            this.Num.Size = new System.Drawing.Size(175, 21);
            this.Num.TabIndex = 128;
            this.Num.Text = "Choisir";
            // 
            // Examen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(819, 749);
            this.Controls.Add(this.Num);
            this.Controls.Add(this.btnSupp);
            this.Controls.Add(this.ExamMat);
            this.Controls.Add(this.Annee);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.btnNoteAfficher);
            this.Controls.Add(this.Mat);
            this.Controls.Add(this.Type_Exam);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.Note);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnNoteAjouter);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.Ecole);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnModifier);
            this.Controls.Add(this.btnAjouter);
            this.Controls.Add(this.Date);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.Type);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.menuStrip1);
            this.Name = "Examen";
            this.Text = "Examen";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvExam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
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
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.TextBox Date;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox Type;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox Ecole;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.DataGridView dgvExam;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox Note;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnNoteAjouter;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox Type_Exam;
        private System.Windows.Forms.ComboBox Mat;
        private System.Windows.Forms.Button btnNoteAfficher;
        private System.Windows.Forms.TextBox Annee;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox ExamMat;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button btnSupp;
        private System.Windows.Forms.ComboBox Num;
    }
}