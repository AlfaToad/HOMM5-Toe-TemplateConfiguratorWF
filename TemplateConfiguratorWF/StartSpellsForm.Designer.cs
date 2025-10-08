namespace TemplateConfigGenerator
{
    partial class StartSpellsForm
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
            this.tabPageGlobal = new System.Windows.Forms.TabPage();
            this.btnRemoveGlobalSpell = new System.Windows.Forms.Button();
            this.btnAddGlobalSpell = new System.Windows.Forms.Button();
            this.listBoxGlobalSpells = new System.Windows.Forms.ListBox();
            this.tabPagePlayers = new System.Windows.Forms.TabPage();
            this.btnRemovePlayerSpell = new System.Windows.Forms.Button();
            this.btnAddPlayerSpell = new System.Windows.Forms.Button();
            this.listBoxPlayerSpells = new System.Windows.Forms.ListBox();
            this.tabPageRaces = new System.Windows.Forms.TabPage();
            this.btnRemoveRaceSpell = new System.Windows.Forms.Button();
            this.btnAddRaceSpell = new System.Windows.Forms.Button();
            this.listBoxRaceSpells = new System.Windows.Forms.ListBox();
            this.tabPageHeroes = new System.Windows.Forms.TabPage();
            this.btnRemoveHeroSpell = new System.Windows.Forms.Button();
            this.btnAddHeroSpell = new System.Windows.Forms.Button();
            this.listBoxHeroSpells = new System.Windows.Forms.ListBox();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPageGlobal.SuspendLayout();
            this.tabPagePlayers.SuspendLayout();
            this.tabPageRaces.SuspendLayout();
            this.tabPageHeroes.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageGlobal);
            this.tabControl1.Controls.Add(this.tabPagePlayers);
            this.tabControl1.Controls.Add(this.tabPageRaces);
            this.tabControl1.Controls.Add(this.tabPageHeroes);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(500, 350);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPageGlobal
            // 
            this.tabPageGlobal.Controls.Add(this.btnRemoveGlobalSpell);
            this.tabPageGlobal.Controls.Add(this.btnAddGlobalSpell);
            this.tabPageGlobal.Controls.Add(this.listBoxGlobalSpells);
            this.tabPageGlobal.Location = new System.Drawing.Point(4, 22);
            this.tabPageGlobal.Name = "tabPageGlobal";
            this.tabPageGlobal.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageGlobal.Size = new System.Drawing.Size(492, 324);
            this.tabPageGlobal.TabIndex = 0;
            this.tabPageGlobal.Text = "Глобальные";
            this.tabPageGlobal.UseVisualStyleBackColor = true;
            // 
            // btnRemoveGlobalSpell
            // 
            this.btnRemoveGlobalSpell.Location = new System.Drawing.Point(411, 41);
            this.btnRemoveGlobalSpell.Name = "btnRemoveGlobalSpell";
            this.btnRemoveGlobalSpell.Size = new System.Drawing.Size(75, 23);
            this.btnRemoveGlobalSpell.TabIndex = 2;
            this.btnRemoveGlobalSpell.Text = "Удалить";
            this.btnRemoveGlobalSpell.UseVisualStyleBackColor = true;
            this.btnRemoveGlobalSpell.Click += new System.EventHandler(this.btnRemoveGlobalSpell_Click);
            // 
            // btnAddGlobalSpell
            // 
            this.btnAddGlobalSpell.Location = new System.Drawing.Point(411, 12);
            this.btnAddGlobalSpell.Name = "btnAddGlobalSpell";
            this.btnAddGlobalSpell.Size = new System.Drawing.Size(75, 23);
            this.btnAddGlobalSpell.TabIndex = 1;
            this.btnAddGlobalSpell.Text = "Добавить";
            this.btnAddGlobalSpell.UseVisualStyleBackColor = true;
            this.btnAddGlobalSpell.Click += new System.EventHandler(this.btnAddGlobalSpell_Click);
            // 
            // listBoxGlobalSpells
            // 
            this.listBoxGlobalSpells.FormattingEnabled = true;
            this.listBoxGlobalSpells.Location = new System.Drawing.Point(6, 6);
            this.listBoxGlobalSpells.Name = "listBoxGlobalSpells";
            this.listBoxGlobalSpells.Size = new System.Drawing.Size(399, 316);
            this.listBoxGlobalSpells.TabIndex = 0;
            // 
            // tabPagePlayers
            // 
            this.tabPagePlayers.Controls.Add(this.btnRemovePlayerSpell);
            this.tabPagePlayers.Controls.Add(this.btnAddPlayerSpell);
            this.tabPagePlayers.Controls.Add(this.listBoxPlayerSpells);
            this.tabPagePlayers.Location = new System.Drawing.Point(4, 22);
            this.tabPagePlayers.Name = "tabPagePlayers";
            this.tabPagePlayers.Padding = new System.Windows.Forms.Padding(3);
            this.tabPagePlayers.Size = new System.Drawing.Size(492, 324);
            this.tabPagePlayers.TabIndex = 1;
            this.tabPagePlayers.Text = "По игрокам";
            this.tabPagePlayers.UseVisualStyleBackColor = true;
            // 
            // btnRemovePlayerSpell
            // 
            this.btnRemovePlayerSpell.Location = new System.Drawing.Point(411, 41);
            this.btnRemovePlayerSpell.Name = "btnRemovePlayerSpell";
            this.btnRemovePlayerSpell.Size = new System.Drawing.Size(75, 23);
            this.btnRemovePlayerSpell.TabIndex = 5;
            this.btnRemovePlayerSpell.Text = "Удалить";
            this.btnRemovePlayerSpell.UseVisualStyleBackColor = true;
            this.btnRemovePlayerSpell.Click += new System.EventHandler(this.btnRemovePlayerSpell_Click);
            // 
            // btnAddPlayerSpell
            // 
            this.btnAddPlayerSpell.Location = new System.Drawing.Point(411, 12);
            this.btnAddPlayerSpell.Name = "btnAddPlayerSpell";
            this.btnAddPlayerSpell.Size = new System.Drawing.Size(75, 23);
            this.btnAddPlayerSpell.TabIndex = 4;
            this.btnAddPlayerSpell.Text = "Добавить";
            this.btnAddPlayerSpell.UseVisualStyleBackColor = true;
            this.btnAddPlayerSpell.Click += new System.EventHandler(this.btnAddPlayerSpell_Click);
            // 
            // listBoxPlayerSpells
            // 
            this.listBoxPlayerSpells.FormattingEnabled = true;
            this.listBoxPlayerSpells.Location = new System.Drawing.Point(6, 6);
            this.listBoxPlayerSpells.Name = "listBoxPlayerSpells";
            this.listBoxPlayerSpells.Size = new System.Drawing.Size(399, 316);
            this.listBoxPlayerSpells.TabIndex = 3;
            // 
            // tabPageRaces
            // 
            this.tabPageRaces.Controls.Add(this.btnRemoveRaceSpell);
            this.tabPageRaces.Controls.Add(this.btnAddRaceSpell);
            this.tabPageRaces.Controls.Add(this.listBoxRaceSpells);
            this.tabPageRaces.Location = new System.Drawing.Point(4, 22);
            this.tabPageRaces.Name = "tabPageRaces";
            this.tabPageRaces.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageRaces.Size = new System.Drawing.Size(492, 324);
            this.tabPageRaces.TabIndex = 2;
            this.tabPageRaces.Text = "По расам";
            this.tabPageRaces.UseVisualStyleBackColor = true;
            // 
            // btnRemoveRaceSpell
            // 
            this.btnRemoveRaceSpell.Location = new System.Drawing.Point(411, 41);
            this.btnRemoveRaceSpell.Name = "btnRemoveRaceSpell";
            this.btnRemoveRaceSpell.Size = new System.Drawing.Size(75, 23);
            this.btnRemoveRaceSpell.TabIndex = 8;
            this.btnRemoveRaceSpell.Text = "Удалить";
            this.btnRemoveRaceSpell.UseVisualStyleBackColor = true;
            this.btnRemoveRaceSpell.Click += new System.EventHandler(this.btnRemoveRaceSpell_Click);
            // 
            // btnAddRaceSpell
            // 
            this.btnAddRaceSpell.Location = new System.Drawing.Point(411, 12);
            this.btnAddRaceSpell.Name = "btnAddRaceSpell";
            this.btnAddRaceSpell.Size = new System.Drawing.Size(75, 23);
            this.btnAddRaceSpell.TabIndex = 7;
            this.btnAddRaceSpell.Text = "Добавить";
            this.btnAddRaceSpell.UseVisualStyleBackColor = true;
            this.btnAddRaceSpell.Click += new System.EventHandler(this.btnAddRaceSpell_Click);
            // 
            // listBoxRaceSpells
            // 
            this.listBoxRaceSpells.FormattingEnabled = true;
            this.listBoxRaceSpells.Location = new System.Drawing.Point(6, 6);
            this.listBoxRaceSpells.Name = "listBoxRaceSpells";
            this.listBoxRaceSpells.Size = new System.Drawing.Size(399, 316);
            this.listBoxRaceSpells.TabIndex = 6;
            // 
            // tabPageHeroes
            // 
            this.tabPageHeroes.Controls.Add(this.btnRemoveHeroSpell);
            this.tabPageHeroes.Controls.Add(this.btnAddHeroSpell);
            this.tabPageHeroes.Controls.Add(this.listBoxHeroSpells);
            this.tabPageHeroes.Location = new System.Drawing.Point(4, 22);
            this.tabPageHeroes.Name = "tabPageHeroes";
            this.tabPageHeroes.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageHeroes.Size = new System.Drawing.Size(492, 324);
            this.tabPageHeroes.TabIndex = 3;
            this.tabPageHeroes.Text = "По героям";
            this.tabPageHeroes.UseVisualStyleBackColor = true;
            // 
            // btnRemoveHeroSpell
            // 
            this.btnRemoveHeroSpell.Location = new System.Drawing.Point(411, 41);
            this.btnRemoveHeroSpell.Name = "btnRemoveHeroSpell";
            this.btnRemoveHeroSpell.Size = new System.Drawing.Size(75, 23);
            this.btnRemoveHeroSpell.TabIndex = 11;
            this.btnRemoveHeroSpell.Text = "Удалить";
            this.btnRemoveHeroSpell.UseVisualStyleBackColor = true;
            this.btnRemoveHeroSpell.Click += new System.EventHandler(this.btnRemoveHeroSpell_Click);
            // 
            // btnAddHeroSpell
            // 
            this.btnAddHeroSpell.Location = new System.Drawing.Point(411, 12);
            this.btnAddHeroSpell.Name = "btnAddHeroSpell";
            this.btnAddHeroSpell.Size = new System.Drawing.Size(75, 23);
            this.btnAddHeroSpell.TabIndex = 10;
            this.btnAddHeroSpell.Text = "Добавить";
            this.btnAddHeroSpell.UseVisualStyleBackColor = true;
            this.btnAddHeroSpell.Click += new System.EventHandler(this.btnAddHeroSpell_Click);
            // 
            // listBoxHeroSpells
            // 
            this.listBoxHeroSpells.FormattingEnabled = true;
            this.listBoxHeroSpells.Location = new System.Drawing.Point(6, 6);
            this.listBoxHeroSpells.Name = "listBoxHeroSpells";
            this.listBoxHeroSpells.Size = new System.Drawing.Size(399, 316);
            this.listBoxHeroSpells.TabIndex = 9;
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(356, 368);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 1;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(437, 368);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // StartSpellsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(524, 403);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.tabControl1);
            this.Name = "StartSpellsForm";
            this.Text = "Стартовые заклинания";
            this.tabControl1.ResumeLayout(false);
            this.tabPageGlobal.ResumeLayout(false);
            this.tabPagePlayers.ResumeLayout(false);
            this.tabPageRaces.ResumeLayout(false);
            this.tabPageHeroes.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageGlobal;
        private System.Windows.Forms.TabPage tabPagePlayers;
        private System.Windows.Forms.TabPage tabPageRaces;
        private System.Windows.Forms.TabPage tabPageHeroes;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnRemoveGlobalSpell;
        private System.Windows.Forms.Button btnAddGlobalSpell;
        private System.Windows.Forms.ListBox listBoxGlobalSpells;
        private System.Windows.Forms.Button btnRemovePlayerSpell;
        private System.Windows.Forms.Button btnAddPlayerSpell;
        private System.Windows.Forms.ListBox listBoxPlayerSpells;
        private System.Windows.Forms.Button btnRemoveRaceSpell;
        private System.Windows.Forms.Button btnAddRaceSpell;
        private System.Windows.Forms.ListBox listBoxRaceSpells;
        private System.Windows.Forms.Button btnRemoveHeroSpell;
        private System.Windows.Forms.Button btnAddHeroSpell;
        private System.Windows.Forms.ListBox listBoxHeroSpells;
    }
}