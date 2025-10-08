namespace TemplateConfigGenerator
{
    partial class BansForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageHeroes = new System.Windows.Forms.TabPage();
            this.btnRemoveHeroBan = new System.Windows.Forms.Button();
            this.btnAddHeroBan = new System.Windows.Forms.Button();
            this.listBoxBannedHeroes = new System.Windows.Forms.ListBox();
            this.tabPageSpells = new System.Windows.Forms.TabPage();
            this.btnRemoveSpellBan = new System.Windows.Forms.Button();
            this.btnAddSpellBan = new System.Windows.Forms.Button();
            this.listBoxBannedSpells = new System.Windows.Forms.ListBox();
            this.tabPageArtifacts = new System.Windows.Forms.TabPage();
            this.btnRemoveArtifactBan = new System.Windows.Forms.Button();
            this.btnAddArtifactBan = new System.Windows.Forms.Button();
            this.listBoxBannedArtifacts = new System.Windows.Forms.ListBox();
            this.tabPageOther = new System.Windows.Forms.TabPage();
            this.checkBoxBanMaradeur = new System.Windows.Forms.CheckBox();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPageHeroes.SuspendLayout();
            this.tabPageSpells.SuspendLayout();
            this.tabPageArtifacts.SuspendLayout();
            this.tabPageOther.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageHeroes);
            this.tabControl1.Controls.Add(this.tabPageSpells);
            this.tabControl1.Controls.Add(this.tabPageArtifacts);
            this.tabControl1.Controls.Add(this.tabPageOther);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(400, 250);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPageHeroes
            // 
            this.tabPageHeroes.Controls.Add(this.btnRemoveHeroBan);
            this.tabPageHeroes.Controls.Add(this.btnAddHeroBan);
            this.tabPageHeroes.Controls.Add(this.listBoxBannedHeroes);
            this.tabPageHeroes.Location = new System.Drawing.Point(4, 22);
            this.tabPageHeroes.Name = "tabPageHeroes";
            this.tabPageHeroes.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageHeroes.Size = new System.Drawing.Size(392, 224);
            this.tabPageHeroes.TabIndex = 0;
            this.tabPageHeroes.Text = "Герои";
            this.tabPageHeroes.UseVisualStyleBackColor = true;
            // 
            // btnRemoveHeroBan
            // 
            this.btnRemoveHeroBan.Location = new System.Drawing.Point(311, 41);
            this.btnRemoveHeroBan.Name = "btnRemoveHeroBan";
            this.btnRemoveHeroBan.Size = new System.Drawing.Size(75, 23);
            this.btnRemoveHeroBan.TabIndex = 2;
            this.btnRemoveHeroBan.Text = "Удалить";
            this.btnRemoveHeroBan.UseVisualStyleBackColor = true;
            this.btnRemoveHeroBan.Click += new System.EventHandler(this.btnRemoveHeroBan_Click);
            // 
            // btnAddHeroBan
            // 
            this.btnAddHeroBan.Location = new System.Drawing.Point(311, 12);
            this.btnAddHeroBan.Name = "btnAddHeroBan";
            this.btnAddHeroBan.Size = new System.Drawing.Size(75, 23);
            this.btnAddHeroBan.TabIndex = 1;
            this.btnAddHeroBan.Text = "Добавить";
            this.btnAddHeroBan.UseVisualStyleBackColor = true;
            this.btnAddHeroBan.Click += new System.EventHandler(this.btnAddHeroBan_Click);
            // 
            // listBoxBannedHeroes
            // 
            this.listBoxBannedHeroes.FormattingEnabled = true;
            this.listBoxBannedHeroes.Location = new System.Drawing.Point(6, 6);
            this.listBoxBannedHeroes.Name = "listBoxBannedHeroes";
            this.listBoxBannedHeroes.Size = new System.Drawing.Size(299, 212);
            this.listBoxBannedHeroes.TabIndex = 0;
            // 
            // tabPageSpells
            // 
            this.tabPageSpells.Controls.Add(this.btnRemoveSpellBan);
            this.tabPageSpells.Controls.Add(this.btnAddSpellBan);
            this.tabPageSpells.Controls.Add(this.listBoxBannedSpells);
            this.tabPageSpells.Location = new System.Drawing.Point(4, 22);
            this.tabPageSpells.Name = "tabPageSpells";
            this.tabPageSpells.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageSpells.Size = new System.Drawing.Size(392, 224);
            this.tabPageSpells.TabIndex = 1;
            this.tabPageSpells.Text = "Заклинания";
            this.tabPageSpells.UseVisualStyleBackColor = true;
            // 
            // btnRemoveSpellBan
            // 
            this.btnRemoveSpellBan.Location = new System.Drawing.Point(311, 41);
            this.btnRemoveSpellBan.Name = "btnRemoveSpellBan";
            this.btnRemoveSpellBan.Size = new System.Drawing.Size(75, 23);
            this.btnRemoveSpellBan.TabIndex = 5;
            this.btnRemoveSpellBan.Text = "Удалить";
            this.btnRemoveSpellBan.UseVisualStyleBackColor = true;
            this.btnRemoveSpellBan.Click += new System.EventHandler(this.btnRemoveSpellBan_Click);
            // 
            // btnAddSpellBan
            // 
            this.btnAddSpellBan.Location = new System.Drawing.Point(311, 12);
            this.btnAddSpellBan.Name = "btnAddSpellBan";
            this.btnAddSpellBan.Size = new System.Drawing.Size(75, 23);
            this.btnAddSpellBan.TabIndex = 4;
            this.btnAddSpellBan.Text = "Добавить";
            this.btnAddSpellBan.UseVisualStyleBackColor = true;
            this.btnAddSpellBan.Click += new System.EventHandler(this.btnAddSpellBan_Click);
            // 
            // listBoxBannedSpells
            // 
            this.listBoxBannedSpells.FormattingEnabled = true;
            this.listBoxBannedSpells.Location = new System.Drawing.Point(6, 6);
            this.listBoxBannedSpells.Name = "listBoxBannedSpells";
            this.listBoxBannedSpells.Size = new System.Drawing.Size(299, 212);
            this.listBoxBannedSpells.TabIndex = 3;
            // 
            // tabPageArtifacts
            // 
            this.tabPageArtifacts.Controls.Add(this.btnRemoveArtifactBan);
            this.tabPageArtifacts.Controls.Add(this.btnAddArtifactBan);
            this.tabPageArtifacts.Controls.Add(this.listBoxBannedArtifacts);
            this.tabPageArtifacts.Location = new System.Drawing.Point(4, 22);
            this.tabPageArtifacts.Name = "tabPageArtifacts";
            this.tabPageArtifacts.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageArtifacts.Size = new System.Drawing.Size(392, 224);
            this.tabPageArtifacts.TabIndex = 2;
            this.tabPageArtifacts.Text = "Артефакты";
            this.tabPageArtifacts.UseVisualStyleBackColor = true;
            // 
            // btnRemoveArtifactBan
            // 
            this.btnRemoveArtifactBan.Location = new System.Drawing.Point(311, 41);
            this.btnRemoveArtifactBan.Name = "btnRemoveArtifactBan";
            this.btnRemoveArtifactBan.Size = new System.Drawing.Size(75, 23);
            this.btnRemoveArtifactBan.TabIndex = 8;
            this.btnRemoveArtifactBan.Text = "Удалить";
            this.btnRemoveArtifactBan.UseVisualStyleBackColor = true;
            this.btnRemoveArtifactBan.Click += new System.EventHandler(this.btnRemoveArtifactBan_Click);
            // 
            // btnAddArtifactBan
            // 
            this.btnAddArtifactBan.Location = new System.Drawing.Point(311, 12);
            this.btnAddArtifactBan.Name = "btnAddArtifactBan";
            this.btnAddArtifactBan.Size = new System.Drawing.Size(75, 23);
            this.btnAddArtifactBan.TabIndex = 7;
            this.btnAddArtifactBan.Text = "Добавить";
            this.btnAddArtifactBan.UseVisualStyleBackColor = true;
            this.btnAddArtifactBan.Click += new System.EventHandler(this.btnAddArtifactBan_Click);
            // 
            // listBoxBannedArtifacts
            // 
            this.listBoxBannedArtifacts.FormattingEnabled = true;
            this.listBoxBannedArtifacts.Location = new System.Drawing.Point(6, 6);
            this.listBoxBannedArtifacts.Name = "listBoxBannedArtifacts";
            this.listBoxBannedArtifacts.Size = new System.Drawing.Size(299, 212);
            this.listBoxBannedArtifacts.TabIndex = 6;
            // 
            // tabPageOther
            // 
            this.tabPageOther.Controls.Add(this.checkBoxBanMaradeur);
            this.tabPageOther.Location = new System.Drawing.Point(4, 22);
            this.tabPageOther.Name = "tabPageOther";
            this.tabPageOther.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageOther.Size = new System.Drawing.Size(392, 224);
            this.tabPageOther.TabIndex = 3;
            this.tabPageOther.Text = "Прочее";
            this.tabPageOther.UseVisualStyleBackColor = true;
            // 
            // checkBoxBanMaradeur
            // 
            this.checkBoxBanMaradeur.AutoSize = true;
            this.checkBoxBanMaradeur.Location = new System.Drawing.Point(6, 6);
            this.checkBoxBanMaradeur.Name = "checkBoxBanMaradeur";
            this.checkBoxBanMaradeur.Size = new System.Drawing.Size(118, 17);
            this.checkBoxBanMaradeur.TabIndex = 0;
            this.checkBoxBanMaradeur.Text = "Забанить мародерство";
            this.checkBoxBanMaradeur.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(256, 268);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 1;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(337, 268);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // BansForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(424, 303);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.tabControl1);
            this.Name = "BansForm";
            this.Text = "Управление банами";
            this.tabControl1.ResumeLayout(false);
            this.tabPageHeroes.ResumeLayout(false);
            this.tabPageSpells.ResumeLayout(false);
            this.tabPageArtifacts.ResumeLayout(false);
            this.tabPageOther.ResumeLayout(false);
            this.tabPageOther.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageHeroes;
        private System.Windows.Forms.TabPage tabPageSpells;
        private System.Windows.Forms.TabPage tabPageArtifacts;
        private System.Windows.Forms.TabPage tabPageOther;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.ListBox listBoxBannedHeroes;
        private System.Windows.Forms.Button btnRemoveHeroBan;
        private System.Windows.Forms.Button btnAddHeroBan;
        private System.Windows.Forms.Button btnRemoveSpellBan;
        private System.Windows.Forms.Button btnAddSpellBan;
        private System.Windows.Forms.ListBox listBoxBannedSpells;
        private System.Windows.Forms.Button btnRemoveArtifactBan;
        private System.Windows.Forms.Button btnAddArtifactBan;
        private System.Windows.Forms.ListBox listBoxBannedArtifacts;
        private System.Windows.Forms.CheckBox checkBoxBanMaradeur;
    }
}