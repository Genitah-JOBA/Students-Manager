namespace Gestion_Etudiant
{
    partial class Form1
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
            this.Stage = new System.Windows.Forms.Button();
            this.quitter = new System.Windows.Forms.Button();
            this.Etudiant = new System.Windows.Forms.Button();
            this.MenuEcolage = new System.Windows.Forms.Button();
            this.MenExam = new System.Windows.Forms.Button();
            this.MenPointage = new System.Windows.Forms.Button();
            this.MenMat = new System.Windows.Forms.Button();
            this.MenInsc = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Stage
            // 
            this.Stage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Stage.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Stage.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.Stage.Image = global::Gestion_Etudiant.Properties.Resources.stage;
            this.Stage.Location = new System.Drawing.Point(110, 438);
            this.Stage.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.Stage.Name = "Stage";
            this.Stage.Size = new System.Drawing.Size(199, 36);
            this.Stage.TabIndex = 47;
            this.Stage.Text = "STAGE";
            this.Stage.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Stage.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.Stage.UseVisualStyleBackColor = true;
            this.Stage.Click += new System.EventHandler(this.Stage_Click);
            // 
            // quitter
            // 
            this.quitter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.quitter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.quitter.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.quitter.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.quitter.Image = global::Gestion_Etudiant.Properties.Resources.fermer__1_;
            this.quitter.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.quitter.Location = new System.Drawing.Point(131, 499);
            this.quitter.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.quitter.Name = "quitter";
            this.quitter.Size = new System.Drawing.Size(163, 31);
            this.quitter.TabIndex = 46;
            this.quitter.Text = "DECONNEXION";
            this.quitter.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.quitter.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.quitter.UseVisualStyleBackColor = false;
            this.quitter.Click += new System.EventHandler(this.quitter_Click);
            // 
            // Etudiant
            // 
            this.Etudiant.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Etudiant.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Etudiant.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.Etudiant.Image = global::Gestion_Etudiant.Properties.Resources.avatar_detudiant_diplome;
            this.Etudiant.Location = new System.Drawing.Point(110, 378);
            this.Etudiant.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.Etudiant.Name = "Etudiant";
            this.Etudiant.Size = new System.Drawing.Size(199, 36);
            this.Etudiant.TabIndex = 44;
            this.Etudiant.Text = "ETUDIANT";
            this.Etudiant.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Etudiant.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.Etudiant.UseVisualStyleBackColor = true;
            this.Etudiant.Click += new System.EventHandler(this.Etudiant_Click);
            // 
            // MenuEcolage
            // 
            this.MenuEcolage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.MenuEcolage.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.MenuEcolage.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.MenuEcolage.Image = global::Gestion_Etudiant.Properties.Resources.paiement_en_especes__1_;
            this.MenuEcolage.Location = new System.Drawing.Point(110, 144);
            this.MenuEcolage.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.MenuEcolage.Name = "MenuEcolage";
            this.MenuEcolage.Size = new System.Drawing.Size(199, 36);
            this.MenuEcolage.TabIndex = 43;
            this.MenuEcolage.Text = "ECOLAGE";
            this.MenuEcolage.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.MenuEcolage.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.MenuEcolage.UseVisualStyleBackColor = true;
            this.MenuEcolage.Click += new System.EventHandler(this.MenuEcolage_Click);
            // 
            // MenExam
            // 
            this.MenExam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.MenExam.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.MenExam.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.MenExam.Image = global::Gestion_Etudiant.Properties.Resources.examen;
            this.MenExam.Location = new System.Drawing.Point(110, 261);
            this.MenExam.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.MenExam.Name = "MenExam";
            this.MenExam.Size = new System.Drawing.Size(199, 36);
            this.MenExam.TabIndex = 42;
            this.MenExam.Text = "EXAMEN";
            this.MenExam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.MenExam.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.MenExam.UseVisualStyleBackColor = true;
            this.MenExam.Click += new System.EventHandler(this.MenExam_Click);
            // 
            // MenPointage
            // 
            this.MenPointage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.MenPointage.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.MenPointage.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.MenPointage.Image = global::Gestion_Etudiant.Properties.Resources.calendrier;
            this.MenPointage.Location = new System.Drawing.Point(110, 86);
            this.MenPointage.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.MenPointage.Name = "MenPointage";
            this.MenPointage.Size = new System.Drawing.Size(199, 36);
            this.MenPointage.TabIndex = 41;
            this.MenPointage.Text = "POINTAGE";
            this.MenPointage.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.MenPointage.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.MenPointage.UseVisualStyleBackColor = true;
            this.MenPointage.Click += new System.EventHandler(this.MenPointage_Click);
            // 
            // MenMat
            // 
            this.MenMat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.MenMat.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.MenMat.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.MenMat.Image = global::Gestion_Etudiant.Properties.Resources.lecon;
            this.MenMat.Location = new System.Drawing.Point(110, 202);
            this.MenMat.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.MenMat.Name = "MenMat";
            this.MenMat.Size = new System.Drawing.Size(199, 36);
            this.MenMat.TabIndex = 40;
            this.MenMat.Text = "MATIERE";
            this.MenMat.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.MenMat.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.MenMat.UseVisualStyleBackColor = true;
            this.MenMat.Click += new System.EventHandler(this.MenMat_Click);
            // 
            // MenInsc
            // 
            this.MenInsc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.MenInsc.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.MenInsc.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.MenInsc.Image = global::Gestion_Etudiant.Properties.Resources.contracter;
            this.MenInsc.Location = new System.Drawing.Point(110, 29);
            this.MenInsc.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.MenInsc.Name = "MenInsc";
            this.MenInsc.Size = new System.Drawing.Size(199, 36);
            this.MenInsc.TabIndex = 39;
            this.MenInsc.Text = "INSCRIPTION";
            this.MenInsc.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.MenInsc.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.MenInsc.UseVisualStyleBackColor = true;
            this.MenInsc.Click += new System.EventHandler(this.MenInsc_Click);
            // 
            // button1
            // 
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Baskerville Old Face", 12F);
            this.button1.Image = global::Gestion_Etudiant.Properties.Resources.resultat_dexamen1;
            this.button1.Location = new System.Drawing.Point(110, 320);
            this.button1.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(199, 36);
            this.button1.TabIndex = 48;
            this.button1.Text = "RESULTAT";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(426, 545);
            this.ControlBox = false;
            this.Controls.Add(this.button1);
            this.Controls.Add(this.Stage);
            this.Controls.Add(this.quitter);
            this.Controls.Add(this.Etudiant);
            this.Controls.Add(this.MenuEcolage);
            this.Controls.Add(this.MenExam);
            this.Controls.Add(this.MenPointage);
            this.Controls.Add(this.MenMat);
            this.Controls.Add(this.MenInsc);
            this.Font = new System.Drawing.Font("Baskerville Old Face", 15.75F, System.Drawing.FontStyle.Bold);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.Text = "--- MENU ---";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button MenuEcolage;
        private System.Windows.Forms.Button MenExam;
        private System.Windows.Forms.Button MenPointage;
        private System.Windows.Forms.Button MenMat;
        private System.Windows.Forms.Button MenInsc;
        private System.Windows.Forms.Button Etudiant;
        private System.Windows.Forms.Button Stage;
        private System.Windows.Forms.Button quitter;
        private System.Windows.Forms.Button button1;
    }
}

