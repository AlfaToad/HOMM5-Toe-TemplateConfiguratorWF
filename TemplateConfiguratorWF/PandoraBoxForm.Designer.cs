namespace TemplateConfigGenerator
{
    partial class PandoraBoxForm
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
            this.tabPageGoldExp = new System.Windows.Forms.TabPage();
            this.btnRemoveExp = new System.Windows.Forms.Button();
            this.btnAddExp = new System.Windows.Forms.Button();
            this.txtExp = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.listBoxExp = new System.Windows.Forms.ListBox();
            this.btnRemoveGold = new System.Windows.Forms.Button();
            this.btnAddGold = new System.Windows.Forms.Button();
            this.txtGold = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.listBoxGold = new System.Windows.Forms.ListBox();
            this.tabPageResources = new System.Windows.Forms.TabPage();
            this.btnRemoveResource = new System.Windows.Forms.Button();
            this.btnAddResource = new System.Windows.Forms.Button();
            this.listBoxResources = new System.Windows.Forms.ListBox();
            this.tabPageOther = new System.Windows.Forms.TabPage();
            this.btnEditSpells = new System.Windows.Forms.Button();
            this.btnEditCreatures = new System.Windows.Forms.Button();
            this.btnEditArtifacts = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPageGoldExp.SuspendLayout();
            this.tabPageResources.SuspendLayout();
            this.tabPageOther.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageGoldExp);
            this.tabControl1.Controls.Add(this.tabPageResources);
            this.tabControl1.Controls.Add(this.tabPageOther);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(400, 300);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPageGoldExp
            // 
            this.tabPageGoldExp.Controls.Add(this.btnRemoveExp);
            this.tabPageGoldExp.Controls.Add(this.btnAddExp);
            this.tabPageGoldExp.Controls.Add(this.txtExp);
            this.tabPageGoldExp.Controls.Add(this.label2);
            this.tabPageGoldExp.Controls.Add(this.listBoxExp);
            this.tabPageGoldExp.Controls.Add(this.btnRemoveGold);
            this.tabPageGoldExp.Controls.Add(this.btnAddGold);
            this.tabPageGoldExp.Controls.Add(this.txtGold);
            this.tabPageGoldExp.Controls.Add(this.label1);
            this.tabPageGoldExp.Controls.Add(this.listBoxGold);
            this.tabPageGoldExp.Location = new System.Drawing.Point(4, 22);
            this.tabPageGoldExp.Name = "tabPageGoldExp";
            this.tabPageGoldExp.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageGoldExp.Size = new System.Drawing.Size(392, 274);
            this.tabPageGoldExp.TabIndex = 0;
            this.tabPageGoldExp.Text = "Золото и опыт";
            this.tabPageGoldExp.UseVisualStyleBackColor = true;
            // 
            // btnRemoveExp
            // 
            this.btnRemoveExp.Location = new System.Drawing.Point(311, 171);
            this.btnRemoveExp.Name = "btnRemoveExp";
            this.btnRemoveExp.Size = new System.Drawing.Size(75, 23);
            this.btnRemoveExp.TabIndex = 9;
            this.btnRemoveExp.Text = "Удалить";
            this.btnRemoveExp.UseVisualStyleBackColor = true;
            this.btnRemoveExp.Click += new System.EventHandler(this.btnRemoveExp_Click);
            // 
            // btnAddExp
            // 
            this.btnAddExp.Location = new System.Drawing.Point(311, 142);
            this.btnAddExp.Name = "btnAddExp";
            this.btnAddExp.Size = new System.Drawing.Size(75, 23);
            this.btnAddExp.TabIndex = 8;
            this.btnAddExp.Text = "Добавить";
            this.btnAddExp.UseVisualStyleBackColor = true;
            this.btnAddExp.Click += new System.EventHandler(this.btnAddExp_Click);
            // 
            // txtExp
            // 
            this.txtExp.Location = new System.Drawing.Point(45, 144);
            this.txtExp.Name = "txtExp";
            this.txtExp.Size = new System.Drawing.Size(260, 20);
            this.txtExp.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 147);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(33, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Опыт:";
            // 
            // listBoxExp
            // 
            this.listBoxExp.FormattingEnabled = true;
            this.listBoxExp.Location = new System.Drawing.Point(6, 170);
            this.listBoxExp.Name = "listBoxExp";
            this.listBoxExp.Size = new System.Drawing.Size(299, 95);
            this.listBoxExp.TabIndex = 5;
            // 
            // btnRemoveGold
            // 
            this.btnRemoveGold.Location = new System.Drawing.Point(311, 41);
            this.btnRemoveGold.Name = "btnRemoveGold";
            this.btnRemoveGold.Size = new System.Drawing.Size(75, 23);
            this.btnRemoveGold.TabIndex = 4;
            this.btnRemoveGold.Text = "Удалить";
            this.btnRemoveGold.UseVisualStyleBackColor = true;
            this.btnRemoveGold.Click += new System.EventHandler(this.btnRemoveGold_Click);
            // 
            // btnAddGold
            // 
            this.btnAddGold.Location = new System.Drawing.Point(311, 12);
            this.btnAddGold.Name = "btnAddGold";
            this.btnAddGold.Size = new System.Drawing.Size(75, 23);
            this.btnAddGold.TabIndex = 3;
            this.btnAddGold.Text = "Добавить";
            this.btnAddGold.UseVisualStyleBackColor = true;
            this.btnAddGold.Click += new System.EventHandler(this.btnAddGold_Click);
            // 
            // txtGold
            // 
            this.txtGold.Location = new System.Drawing.Point(45, 14);
            this.txtGold.Name = "txtGold";
            this.txtGold.Size = new System.Drawing.Size(260, 20);
            this.txtGold.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(33, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Золото:";
            // 
            // listBoxGold
            // 
            this.listBoxGold.FormattingEnabled = true;
            this.listBoxGold.Location = new System.Drawing.Point(6, 40);
            this.listBoxGold.Name = "listBoxGold";
            this.listBoxGold.Size = new System.Drawing.Size(299, 95);
            this.listBoxGold.TabIndex = 0;
            // 
            // tabPageResources
            // 
            this.tabPageResources.Controls.Add(this.btnRemoveResource);
            this.tabPageResources.Controls.Add(this.btnAddResource);
            this.tabPageResources.Controls.Add(this.listBoxResources);
            this.tabPageResources.Location = new System.Drawing.Point(4, 22);
            this.tabPageResources.Name = "tabPageResources";
            this.tabPageResources.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageResources.Size = new System.Drawing.Size(392, 274);
            this.tabPageResources.TabIndex = 1;
            this.tabPageResources.Text = "Ресурсы";
            this.tabPageResources.UseVisualStyleBackColor = true;
            // 
            // btnRemoveResource
            // 
            this.btnRemoveResource.Location = new System.Drawing.Point(311, 41);
            this.btnRemoveResource.Name = "btnRemoveResource";
            this.btnRemoveResource.Size = new System.Drawing.Size(75, 23);
            this.btnRemoveResource.TabIndex = 2;
            this.btnRemoveResource.Text = "Удалить";
            this.btnRemoveResource.UseVisualStyleBackColor = true;
            this.btnRemoveResource.Click += new System.EventHandler(this.btnRemoveResource_Click);
            // 
            // btnAddResource
            // 
            this.btnAddResource.Location = new System.Drawing.Point(311, 12);
            this.btnAddResource.Name = "btnAddResource";
            this.btnAddResource.Size = new System.Drawing.Size(75, 23);
            this.btnAddResource.TabIndex = 1;
            this.btnAddResource.Text = "Добавить";
            this.btnAddResource.UseVisualStyleBackColor = true;
            this.btnAddResource.Click += new System.EventHandler(this.btnAddResource_Click);
            // 
            // listBoxResources
            // 
            this.listBoxResources.FormattingEnabled = true;
            this.listBoxResources.Location = new System.Drawing.Point(6, 6);
            this.listBoxResources.Name = "listBoxResources";
            this.listBoxResources.Size = new System.Drawing.Size(299, 264);
            this.listBoxResources.TabIndex = 0;
            // 
            // tabPageOther
            // 
            this.tabPageOther.Controls.Add(this.btnEditSpells);
            this.tabPageOther.Controls.Add(this.btnEditCreatures);
            this.tabPageOther.Controls.Add(this.btnEditArtifacts);
            this.tabPageOther.Location = new System.Drawing.Point(4, 22);
            this.tabPageOther.Name = "tabPageOther";
            this.tabPageOther.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageOther.Size = new System.Drawing.Size(392, 274);
            this.tabPageOther.TabIndex = 2;
            this.tabPageOther.Text = "Прочее";
            this.tabPageOther.UseVisualStyleBackColor = true;
            // 
            // btnEditSpells
            // 
            this.btnEditSpells.Location = new System.Drawing.Point(6, 64);
            this.btnEditSpells.Name = "btnEditSpells";
            this.btnEditSpells.Size = new System.Drawing.Size(380, 23);
            this.btnEditSpells.TabIndex = 2;
            this.btnEditSpells.Text = "Редактировать заклинания";
            this.btnEditSpells.UseVisualStyleBackColor = true;
            this.btnEditSpells.Click += new System.EventHandler(this.btnEditSpells_Click);
            // 
            // btnEditCreatures
            // 
            this.btnEditCreatures.Location = new System.Drawing.Point(6, 35);
            this.btnEditCreatures.Name = "btnEditCreatures";
            this.btnEditCreatures.Size = new System.Drawing.Size(380, 23);
            this.btnEditCreatures.TabIndex = 1;
            this.btnEditCreatures.Text = "Редактировать существ";
            this.btnEditCreatures.UseVisualStyleBackColor = true;
            this.btnEditCreatures.Click += new System.EventHandler(this.btnEditCreatures_Click);
            // 
            // btnEditArtifacts
            // 
            this.btnEditArtifacts.Location = new System.Drawing.Point(6, 6);
            this.btnEditArtifacts.Name = "btnEditArtifacts";
            this.btnEditArtifacts.Size = new System.Drawing.Size(380, 23);
            this.btnEditArtifacts.TabIndex = 0;
            this.btnEditArtifacts.Text = "Редактировать артефакты";
            this.btnEditArtifacts.UseVisualStyleBackColor = true;
            this.btnEditArtifacts.Click += new System.EventHandler(this.btnEditArtifacts_Click);
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(256, 318);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 1;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(337, 318);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // PandoraBoxForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(424, 353);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.tabControl1);
            this.Name = "PandoraBoxForm";
            this.Text = "Ящик Пандоры";
            this.tabControl1.ResumeLayout(false);
            this.tabPageGoldExp.ResumeLayout(false);
            this.tabPageGoldExp.PerformLayout();
            this.tabPageResources.ResumeLayout(false);
            this.tabPageOther.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageGoldExp;
        private System.Windows.Forms.TabPage tabPageResources;
        private System.Windows.Forms.TabPage tabPageOther;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnRemoveGold;
        private System.Windows.Forms.Button btnAddGold;
        private System.Windows.Forms.TextBox txtGold;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox listBoxGold;
        private System.Windows.Forms.Button btnRemoveExp;
        private System.Windows.Forms.Button btnAddExp;
        private System.Windows.Forms.TextBox txtExp;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox listBoxExp;
        private System.Windows.Forms.Button btnRemoveResource;
        private System.Windows.Forms.Button btnAddResource;
        private System.Windows.Forms.ListBox listBoxResources;
        private System.Windows.Forms.Button btnEditSpells;
        private System.Windows.Forms.Button btnEditCreatures;
        private System.Windows.Forms.Button btnEditArtifacts;
    }
}