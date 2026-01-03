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
            this.MenMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.MenInsc = new System.Windows.Forms.ToolStripMenuItem();
            this.MenPoint = new System.Windows.Forms.ToolStripMenuItem();
            this.MenEtu = new System.Windows.Forms.ToolStripMenuItem();
            this.label4 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.MenEcolage = new System.Windows.Forms.ToolStripMenuItem();
            this.MenExam = new System.Windows.Forms.ToolStripMenuItem();
            this.fileSystemWatcher1 = new System.IO.FileSystemWatcher();
            this.Mat = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.Coeff = new System.Windows.Forms.TextBox();
            this.Code = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabMatiere = new System.Windows.Forms.TabPage();
            this.dgvMatiere = new System.Windows.Forms.DataGridView();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabMatiere.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatiere)).BeginInit();
            this.SuspendLayout();
            // 
            // MenMenu
            // 
            this.MenMenu.Name = "MenMenu";
            this.MenMenu.Size = new System.Drawing.Size(68, 22);
            this.MenMenu.Text = "MENU";
            this.MenMenu.Click += new System.EventHandler(this.MenMenu_Click);
            // 
            // MenInsc
            // 
            this.MenInsc.Name = "MenInsc";
            this.MenInsc.Size = new System.Drawing.Size(124, 22);
            this.MenInsc.Text = "INSCRIPTION";
            this.MenInsc.Click += new System.EventHandler(this.MenMat_Click);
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
            this.label4.Location = new System.Drawing.Point(218, 266);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(84, 18);
            this.label4.TabIndex = 91;
            this.label4.Text = "Coefficient :";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenMenu,
            this.MenEcolage,
            this.MenExam,
            this.MenInsc,
            this.MenPoint,
            this.MenEtu});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(780, 26);
            this.menuStrip1.TabIndex = 90;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // MenEcolage
            // 
            this.MenEcolage.Name = "MenEcolage";
            this.MenEcolage.Size = new System.Drawing.Size(97, 22);
            this.MenEcolage.Text = "ECOLAGE";
            this.MenEcolage.Click += new System.EventHandler(this.MenEcolage_Click);
            // 
            // MenExam
            // 
            this.MenExam.Name = "MenExam";
            this.MenExam.Size = new System.Drawing.Size(89, 22);
            this.MenExam.Text = "EXAMEN";
            this.MenExam.Click += new System.EventHandler(this.MenExam_Click);
            // 
            // fileSystemWatcher1
            // 
            this.fileSystemWatcher1.EnableRaisingEvents = true;
            this.fileSystemWatcher1.SynchronizingObject = this;
            // 
            // Mat
            // 
            this.Mat.Font = new System.Drawing.Font("Baskerville Old Face", 11.25F);
            this.Mat.Location = new System.Drawing.Point(375, 217);
            this.Mat.Name = "Mat";
            this.Mat.Size = new System.Drawing.Size(175, 25);
            this.Mat.TabIndex = 89;
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label7.Location = new System.Drawing.Point(218, 164);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(102, 18);
            this.label7.TabIndex = 88;
            this.label7.Text = "Code matière :";
            // 
            // Coeff
            // 
            this.Coeff.Font = new System.Drawing.Font("Baskerville Old Face", 11.25F);
            this.Coeff.Location = new System.Drawing.Point(375, 266);
            this.Coeff.Name = "Coeff";
            this.Coeff.Size = new System.Drawing.Size(175, 25);
            this.Coeff.TabIndex = 82;
            // 
            // Code
            // 
            this.Code.Font = new System.Drawing.Font("Baskerville Old Face", 11.25F);
            this.Code.Location = new System.Drawing.Point(375, 164);
            this.Code.Name = "Code";
            this.Code.Size = new System.Drawing.Size(175, 25);
            this.Code.TabIndex = 81;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label2.Location = new System.Drawing.Point(218, 219);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 18);
            this.label2.TabIndex = 78;
            this.label2.Text = "Matière :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Baskerville Old Face", 15.75F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(162, 89);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(441, 24);
            this.label1.TabIndex = 77;
            this.label1.Text = "--- INFORMATION SUR LES MATIERES ---";
            // 
            // btnAjouter
            // 
            this.btnAjouter.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.btnAjouter.Location = new System.Drawing.Point(192, 378);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(149, 23);
            this.btnAjouter.TabIndex = 92;
            this.btnAjouter.Text = "AJOUTER";
            this.btnAjouter.UseVisualStyleBackColor = true;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // btnModifier
            // 
            this.btnModifier.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.btnModifier.Location = new System.Drawing.Point(401, 378);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(149, 23);
            this.btnModifier.TabIndex = 93;
            this.btnModifier.Text = "MODIFIER";
            this.btnModifier.UseVisualStyleBackColor = true;
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabMatiere);
            this.tabControl1.Location = new System.Drawing.Point(93, 434);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(535, 197);
            this.tabControl1.TabIndex = 94;
            // 
            // tabMatiere
            // 
            this.tabMatiere.Controls.Add(this.dgvMatiere);
            this.tabMatiere.Location = new System.Drawing.Point(4, 22);
            this.tabMatiere.Name = "tabMatiere";
            this.tabMatiere.Padding = new System.Windows.Forms.Padding(3);
            this.tabMatiere.Size = new System.Drawing.Size(527, 171);
            this.tabMatiere.TabIndex = 0;
            this.tabMatiere.Text = "MATIÈRE";
            this.tabMatiere.UseVisualStyleBackColor = true;
            // 
            // dgvMatiere
            // 
            this.dgvMatiere.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMatiere.Location = new System.Drawing.Point(6, 15);
            this.dgvMatiere.Name = "dgvMatiere";
            this.dgvMatiere.Size = new System.Drawing.Size(500, 150);
            this.dgvMatiere.TabIndex = 0;
            this.dgvMatiere.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMatiere_CellClick);
            // 
            // Matiere
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(780, 643);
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
            this.Name = "Matiere";
            this.Text = "Matiere";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabMatiere.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatiere)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStripMenuItem MenMenu;
        private System.Windows.Forms.ToolStripMenuItem MenInsc;
        private System.Windows.Forms.ToolStripMenuItem MenPoint;
        private System.Windows.Forms.ToolStripMenuItem MenEtu;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem MenEcolage;
        private System.Windows.Forms.ToolStripMenuItem MenExam;
        private System.IO.FileSystemWatcher fileSystemWatcher1;
        private System.Windows.Forms.TextBox Mat;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox Coeff;
        private System.Windows.Forms.TextBox Code;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabMatiere;
        private System.Windows.Forms.DataGridView dgvMatiere;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnAjouter;
    }
}