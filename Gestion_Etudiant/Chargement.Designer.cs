namespace Gestion_Etudiant
{
    partial class Chargement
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvClient = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.CliModifier = new System.Windows.Forms.Button();
            this.btnSup = new System.Windows.Forms.Button();
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.MenEcolage = new System.Windows.Forms.ToolStripMenuItem();
            this.MenExam = new System.Windows.Forms.ToolStripMenuItem();
            this.rESULTATToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MenMat = new System.Windows.Forms.ToolStripMenuItem();
            this.MenPoint = new System.Windows.Forms.ToolStripMenuItem();
            this.MenEtu = new System.Windows.Forms.ToolStripMenuItem();
            this.iNSCRIPTIONToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sTAGEToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.qUITTERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.txtFiltre = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClient)).BeginInit();
            this.menuStrip2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Font = new System.Drawing.Font("Baskerville Old Face", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(8, 106);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(727, 256);
            this.tabControl1.TabIndex = 43;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dgvClient);
            this.tabPage2.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.tabPage2.Location = new System.Drawing.Point(4, 27);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(719, 225);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "---";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvClient
            // 
            this.dgvClient.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvClient.Location = new System.Drawing.Point(6, 6);
            this.dgvClient.Name = "dgvClient";
            this.dgvClient.Size = new System.Drawing.Size(707, 213);
            this.dgvClient.TabIndex = 0;
            this.dgvClient.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvClient_CellContentClick_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Baskerville Old Face", 15.75F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(343, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(145, 24);
            this.label1.TabIndex = 42;
            this.label1.Text = "AFFICHAGE \r\n";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // CliModifier
            // 
            this.CliModifier.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold);
            this.CliModifier.Location = new System.Drawing.Point(601, 100);
            this.CliModifier.Name = "CliModifier";
            this.CliModifier.Size = new System.Drawing.Size(129, 23);
            this.CliModifier.TabIndex = 59;
            this.CliModifier.Text = "MODIFIER";
            this.CliModifier.UseVisualStyleBackColor = true;
            this.CliModifier.Click += new System.EventHandler(this.CliModifier_Click);
            // 
            // btnSup
            // 
            this.btnSup.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold);
            this.btnSup.Location = new System.Drawing.Point(446, 100);
            this.btnSup.Name = "btnSup";
            this.btnSup.Size = new System.Drawing.Size(129, 23);
            this.btnSup.TabIndex = 60;
            this.btnSup.Text = "SUPPRIMER";
            this.btnSup.UseVisualStyleBackColor = true;
            this.btnSup.Click += new System.EventHandler(this.btnSup_Click);
            // 
            // menuStrip2
            // 
            this.menuStrip2.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold);
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenEcolage,
            this.MenExam,
            this.rESULTATToolStripMenuItem,
            this.MenMat,
            this.MenPoint,
            this.MenEtu,
            this.iNSCRIPTIONToolStripMenuItem,
            this.sTAGEToolStripMenuItem,
            this.qUITTERToolStripMenuItem});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(791, 28);
            this.menuStrip2.TabIndex = 65;
            this.menuStrip2.Text = "menuStrip2";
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
            this.MenEtu.Size = new System.Drawing.Size(100, 24);
            this.MenEtu.Text = "ETUDIANT";
            this.MenEtu.Click += new System.EventHandler(this.MenEtu_Click);
            // 
            // iNSCRIPTIONToolStripMenuItem
            // 
            this.iNSCRIPTIONToolStripMenuItem.Name = "iNSCRIPTIONToolStripMenuItem";
            this.iNSCRIPTIONToolStripMenuItem.Size = new System.Drawing.Size(117, 24);
            this.iNSCRIPTIONToolStripMenuItem.Text = "INSCRIPTION";
            this.iNSCRIPTIONToolStripMenuItem.Click += new System.EventHandler(this.iNSCRIPTIONToolStripMenuItem_Click);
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
            this.txtFiltre.Location = new System.Drawing.Point(168, 99);
            this.txtFiltre.Name = "txtFiltre";
            this.txtFiltre.Size = new System.Drawing.Size(253, 26);
            this.txtFiltre.TabIndex = 66;
            this.txtFiltre.Text = "Recherche";
            this.txtFiltre.TextChanged += new System.EventHandler(this.txtFiltre_TextChanged);
            this.txtFiltre.Enter += new System.EventHandler(this.txtFiltre_Enter);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.label6.Location = new System.Drawing.Point(77, 104);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 18);
            this.label6.TabIndex = 165;
            this.label6.Text = "Recherche :";
            // 
            // Chargement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(791, 416);
            this.ControlBox = false;
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtFiltre);
            this.Controls.Add(this.menuStrip2);
            this.Controls.Add(this.btnSup);
            this.Controls.Add(this.CliModifier);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Chargement";
            this.Text = "Chargement";
            this.tabControl1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClient)).EndInit();
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dgvClient;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button CliModifier;
        private System.Windows.Forms.Button btnSup;
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem MenEcolage;
        private System.Windows.Forms.ToolStripMenuItem MenExam;
        private System.Windows.Forms.ToolStripMenuItem MenMat;
        private System.Windows.Forms.ToolStripMenuItem MenPoint;
        private System.Windows.Forms.ToolStripMenuItem MenEtu;
        private System.Windows.Forms.TextBox txtFiltre;
        private System.Windows.Forms.ToolStripMenuItem iNSCRIPTIONToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sTAGEToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem qUITTERToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rESULTATToolStripMenuItem;
        private System.Windows.Forms.Label label6;
    }
}