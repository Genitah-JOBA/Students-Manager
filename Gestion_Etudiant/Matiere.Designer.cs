namespace Gestion_Etudiant
{
    partial class Matiere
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
            this.dgvMatiere = new System.Windows.Forms.DataGridView();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabMatiere = new System.Windows.Forms.TabPage();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.MenEcolage = new System.Windows.Forms.ToolStripMenuItem();
            this.MenExam = new System.Windows.Forms.ToolStripMenuItem();
            this.rESULTATToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MenInsc = new System.Windows.Forms.ToolStripMenuItem();
            this.MenPoint = new System.Windows.Forms.ToolStripMenuItem();
            this.MenEtu = new System.Windows.Forms.ToolStripMenuItem();
            this.sTAGEToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quitterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fileSystemWatcher1 = new System.IO.FileSystemWatcher();
            this.Mat = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.Coeff = new System.Windows.Forms.TextBox();
            this.Code = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtFiltre = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatiere)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabMatiere.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvMatiere
            // 
            this.dgvMatiere.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMatiere.Location = new System.Drawing.Point(6, 15);
            this.dgvMatiere.Name = "dgvMatiere";
            this.dgvMatiere.Size = new System.Drawing.Size(345, 145);
            this.dgvMatiere.TabIndex = 0;
            this.dgvMatiere.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMatiere_CellClick);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabMatiere);
            this.tabControl1.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.tabControl1.Location = new System.Drawing.Point(175, 321);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(358, 197);
            this.tabControl1.TabIndex = 105;
            // 
            // tabMatiere
            // 
            this.tabMatiere.Controls.Add(this.dgvMatiere);
            this.tabMatiere.Location = new System.Drawing.Point(4, 27);
            this.tabMatiere.Name = "tabMatiere";
            this.tabMatiere.Padding = new System.Windows.Forms.Padding(3);
            this.tabMatiere.Size = new System.Drawing.Size(350, 166);
            this.tabMatiere.TabIndex = 0;
            this.tabMatiere.Text = "MATIÈRE";
            this.tabMatiere.UseVisualStyleBackColor = true;
            // 
            // btnModifier
            // 
            this.btnModifier.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold);
            this.btnModifier.Location = new System.Drawing.Point(384, 266);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(149, 23);
            this.btnModifier.TabIndex = 104;
            this.btnModifier.Text = "MODIFIER";
            this.btnModifier.UseVisualStyleBackColor = true;
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnAjouter
            // 
            this.btnAjouter.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold);
            this.btnAjouter.Location = new System.Drawing.Point(175, 266);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(149, 23);
            this.btnAjouter.TabIndex = 103;
            this.btnAjouter.Text = "AJOUTER";
            this.btnAjouter.UseVisualStyleBackColor = true;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label4.Location = new System.Drawing.Point(191, 207);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(84, 18);
            this.label4.TabIndex = 102;
            this.label4.Text = "Coefficient :";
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
            this.MenEtu,
            this.sTAGEToolStripMenuItem,
            this.quitterToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(699, 28);
            this.menuStrip1.TabIndex = 101;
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
            // quitterToolStripMenuItem
            // 
            this.quitterToolStripMenuItem.Image = global::Gestion_Etudiant.Properties.Resources.fermer__1_;
            this.quitterToolStripMenuItem.Name = "quitterToolStripMenuItem";
            this.quitterToolStripMenuItem.Size = new System.Drawing.Size(28, 24);
            this.quitterToolStripMenuItem.Click += new System.EventHandler(this.quitterToolStripMenuItem_Click);
            // 
            // fileSystemWatcher1
            // 
            this.fileSystemWatcher1.EnableRaisingEvents = true;
            this.fileSystemWatcher1.SynchronizingObject = this;
            // 
            // Mat
            // 
            this.Mat.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.Mat.Location = new System.Drawing.Point(348, 158);
            this.Mat.Name = "Mat";
            this.Mat.Size = new System.Drawing.Size(175, 26);
            this.Mat.TabIndex = 100;
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label7.Location = new System.Drawing.Point(191, 105);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(102, 18);
            this.label7.TabIndex = 99;
            this.label7.Text = "Code matière :";
            // 
            // Coeff
            // 
            this.Coeff.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.Coeff.Location = new System.Drawing.Point(348, 207);
            this.Coeff.Name = "Coeff";
            this.Coeff.Size = new System.Drawing.Size(175, 26);
            this.Coeff.TabIndex = 98;
            // 
            // Code
            // 
            this.Code.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.Code.Location = new System.Drawing.Point(348, 105);
            this.Code.Name = "Code";
            this.Code.Size = new System.Drawing.Size(175, 26);
            this.Code.TabIndex = 97;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label2.Location = new System.Drawing.Point(191, 160);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 18);
            this.label2.TabIndex = 96;
            this.label2.Text = "Matière :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Baskerville Old Face", 15.75F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(143, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(441, 24);
            this.label1.TabIndex = 95;
            this.label1.Text = "--- INFORMATION SUR LES MATIERES ---";
            // 
            // txtFiltre
            // 
            this.txtFiltre.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.txtFiltre.Location = new System.Drawing.Point(361, 318);
            this.txtFiltre.Name = "txtFiltre";
            this.txtFiltre.Size = new System.Drawing.Size(176, 26);
            this.txtFiltre.TabIndex = 106;
            this.txtFiltre.Text = "Recherche";
            this.txtFiltre.TextChanged += new System.EventHandler(this.txtFiltre_TextChanged);
            this.txtFiltre.Enter += new System.EventHandler(this.txtFiltre_Enter);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label6.Location = new System.Drawing.Point(265, 323);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 18);
            this.label6.TabIndex = 165;
            this.label6.Text = "Recherche :";
            // 
            // Matiere
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(699, 532);
            this.ControlBox = false;
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtFiltre);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btnModifier);
            this.Controls.Add(this.btnAjouter);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.Mat);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.Coeff);
            this.Controls.Add(this.Code);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Matiere";
            this.Text = "Matiere";
            this.Load += new System.EventHandler(this.Matiere_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatiere)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabMatiere.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMatiere;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabMatiere;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem MenEcolage;
        private System.Windows.Forms.ToolStripMenuItem MenExam;
        private System.Windows.Forms.ToolStripMenuItem MenInsc;
        private System.Windows.Forms.ToolStripMenuItem MenPoint;
        private System.Windows.Forms.ToolStripMenuItem MenEtu;
        private System.IO.FileSystemWatcher fileSystemWatcher1;
        private System.Windows.Forms.TextBox Mat;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox Coeff;
        private System.Windows.Forms.TextBox Code;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ToolStripMenuItem quitterToolStripMenuItem;
        private System.Windows.Forms.TextBox txtFiltre;
        private System.Windows.Forms.ToolStripMenuItem sTAGEToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rESULTATToolStripMenuItem;
        private System.Windows.Forms.Label label6;

    }
}