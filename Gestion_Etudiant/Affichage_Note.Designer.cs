namespace Gestion_Etudiant
{
    partial class Affichage_Note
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
            this.MenInsc = new System.Windows.Forms.ToolStripMenuItem();
            this.MenPoint = new System.Windows.Forms.ToolStripMenuItem();
            this.mATIEREToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MenEtu = new System.Windows.Forms.ToolStripMenuItem();
            this.sTAGEToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.qUITTERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgvNotes = new System.Windows.Forms.DataGridView();
            this.btnNoteModifier = new System.Windows.Forms.Button();
            this.Num = new System.Windows.Forms.ComboBox();
            this.Mat = new System.Windows.Forms.ComboBox();
            this.Type_Exam = new System.Windows.Forms.ComboBox();
            this.Note = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtFiltre = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotes)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenEcolage,
            this.MenExam,
            this.rESULTATToolStripMenuItem,
            this.MenInsc,
            this.MenPoint,
            this.mATIEREToolStripMenuItem,
            this.MenEtu,
            this.sTAGEToolStripMenuItem,
            this.qUITTERToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(801, 28);
            this.menuStrip1.TabIndex = 91;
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
            // MenInsc
            // 
            this.MenInsc.Name = "MenInsc";
            this.MenInsc.Size = new System.Drawing.Size(117, 24);
            this.MenInsc.Text = "INSCRIPTION";
            this.MenInsc.Click += new System.EventHandler(this.MenInsc_Click);
            // 
            // MenPoint
            // 
            this.MenPoint.Name = "MenPoint";
            this.MenPoint.Size = new System.Drawing.Size(98, 24);
            this.MenPoint.Text = "POINTAGE";
            this.MenPoint.Click += new System.EventHandler(this.MenPoint_Click);
            // 
            // mATIEREToolStripMenuItem
            // 
            this.mATIEREToolStripMenuItem.Name = "mATIEREToolStripMenuItem";
            this.mATIEREToolStripMenuItem.Size = new System.Drawing.Size(92, 24);
            this.mATIEREToolStripMenuItem.Text = "MATIERE";
            this.mATIEREToolStripMenuItem.Click += new System.EventHandler(this.mATIEREToolStripMenuItem_Click);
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
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.tabControl1.Location = new System.Drawing.Point(12, 219);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(756, 268);
            this.tabControl1.TabIndex = 92;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dgvNotes);
            this.tabPage1.Location = new System.Drawing.Point(4, 27);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(748, 237);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "NOTES";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvNotes
            // 
            this.dgvNotes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNotes.Location = new System.Drawing.Point(6, 6);
            this.dgvNotes.Name = "dgvNotes";
            this.dgvNotes.Size = new System.Drawing.Size(736, 314);
            this.dgvNotes.TabIndex = 0;
            this.dgvNotes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNotes_CellClick);
            // 
            // btnNoteModifier
            // 
            this.btnNoteModifier.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold);
            this.btnNoteModifier.Location = new System.Drawing.Point(317, 190);
            this.btnNoteModifier.Name = "btnNoteModifier";
            this.btnNoteModifier.Size = new System.Drawing.Size(149, 23);
            this.btnNoteModifier.TabIndex = 116;
            this.btnNoteModifier.Text = "MODIFIER";
            this.btnNoteModifier.UseVisualStyleBackColor = true;
            this.btnNoteModifier.Click += new System.EventHandler(this.btnNoteModifier_Click);
            // 
            // Num
            // 
            this.Num.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.Num.FormattingEnabled = true;
            this.Num.Location = new System.Drawing.Point(192, 95);
            this.Num.Name = "Num";
            this.Num.Size = new System.Drawing.Size(175, 26);
            this.Num.TabIndex = 136;
            this.Num.Text = "Choisir";
            // 
            // Mat
            // 
            this.Mat.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.Mat.FormattingEnabled = true;
            this.Mat.Location = new System.Drawing.Point(477, 95);
            this.Mat.Name = "Mat";
            this.Mat.Size = new System.Drawing.Size(175, 26);
            this.Mat.TabIndex = 135;
            this.Mat.Text = "Choisir";
            // 
            // Type_Exam
            // 
            this.Type_Exam.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.Type_Exam.FormattingEnabled = true;
            this.Type_Exam.Location = new System.Drawing.Point(192, 135);
            this.Type_Exam.Name = "Type_Exam";
            this.Type_Exam.Size = new System.Drawing.Size(175, 26);
            this.Type_Exam.TabIndex = 134;
            this.Type_Exam.Text = "Sélectionner";
            // 
            // Note
            // 
            this.Note.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.Note.Location = new System.Drawing.Point(477, 131);
            this.Note.Name = "Note";
            this.Note.Size = new System.Drawing.Size(175, 26);
            this.Note.TabIndex = 133;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label5.Location = new System.Drawing.Point(392, 138);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(47, 18);
            this.label5.TabIndex = 132;
            this.label5.Text = "Note :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label6.Location = new System.Drawing.Point(35, 135);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(112, 18);
            this.label6.TabIndex = 131;
            this.label6.Text = "Type d\'examen :";
            // 
            // label8
            // 
            this.label8.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label8.Location = new System.Drawing.Point(35, 98);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(149, 18);
            this.label8.TabIndex = 130;
            this.label8.Text = "Numéro de l\'étudiant :";
            // 
            // label9
            // 
            this.label9.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label9.Location = new System.Drawing.Point(392, 98);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(65, 18);
            this.label9.TabIndex = 129;
            this.label9.Text = "Matière :";
            // 
            // txtFiltre
            // 
            this.txtFiltre.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.txtFiltre.Location = new System.Drawing.Point(554, 215);
            this.txtFiltre.Name = "txtFiltre";
            this.txtFiltre.Size = new System.Drawing.Size(185, 26);
            this.txtFiltre.TabIndex = 157;
            this.txtFiltre.Text = "Recherche";
            this.txtFiltre.TextChanged += new System.EventHandler(this.txtFiltre_TextChanged_1);
            this.txtFiltre.Enter += new System.EventHandler(this.txtFiltre_Enter);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label1.Location = new System.Drawing.Point(461, 220);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 18);
            this.label1.TabIndex = 165;
            this.label1.Text = "Recherche :";
            // 
            // Affichage_Note
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(801, 491);
            this.ControlBox = false;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtFiltre);
            this.Controls.Add(this.Num);
            this.Controls.Add(this.Mat);
            this.Controls.Add(this.Type_Exam);
            this.Controls.Add(this.Note);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.btnNoteModifier);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Affichage_Note";
            this.Text = "Affichag des Notes";
            this.Load += new System.EventHandler(this.Affichage_Note_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem MenEcolage;
        private System.Windows.Forms.ToolStripMenuItem MenExam;
        private System.Windows.Forms.ToolStripMenuItem MenInsc;
        private System.Windows.Forms.ToolStripMenuItem MenPoint;
        private System.Windows.Forms.ToolStripMenuItem MenEtu;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.DataGridView dgvNotes;
        private System.Windows.Forms.Button btnNoteModifier;
        private System.Windows.Forms.ComboBox Num;
        private System.Windows.Forms.ComboBox Mat;
        private System.Windows.Forms.ComboBox Type_Exam;
        private System.Windows.Forms.TextBox Note;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ToolStripMenuItem qUITTERToolStripMenuItem;
        private System.Windows.Forms.TextBox txtFiltre;
        private System.Windows.Forms.ToolStripMenuItem sTAGEToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mATIEREToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rESULTATToolStripMenuItem;
        private System.Windows.Forms.Label label1;
    }
}