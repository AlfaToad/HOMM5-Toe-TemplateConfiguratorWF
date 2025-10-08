namespace TemplateConfigGenerator
{
    partial class CreatureBuildingForm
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
            this.tabPageTiers = new System.Windows.Forms.TabPage();
            this.btnRemoveTier = new System.Windows.Forms.Button();
            this.btnAddTier = new System.Windows.Forms.Button();
            this.txtTier = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.listBoxTiers = new System.Windows.Forms.ListBox();
            this.tabPageSettings = new System.Windows.Forms.TabPage();
            this.chkIsDwelling = new System.Windows.Forms.CheckBox();
            this.numGrowMultiplier = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.numResourcesMultiplier = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.numCostMultiplier = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.chkNeutrals = new System.Windows.Forms.CheckBox();
            this.chkGrades = new System.Windows.Forms.CheckBox();
            this.chkNoGrades = new System.Windows.Forms.CheckBox();
            this.tabPageCreatures = new System.Windows.Forms.TabPage();
            this.btnRemoveCreature = new System.Windows.Forms.Button();
            this.btnAddCreature = new System.Windows.Forms.Button();
            this.txtCreatureId = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.listBoxCreatures = new System.Windows.Forms.ListBox();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPageTiers.SuspendLayout();
            this.tabPageSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGrowMultiplier)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numResourcesMultiplier)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCostMultiplier)).BeginInit();
            this.tabPageCreatures.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageTiers);
            this.tabControl1.Controls.Add(this.tabPageSettings);
            this.tabControl1.Controls.Add(this.tabPageCreatures);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(400, 300);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPageTiers
            // 
            this.tabPageTiers.Controls.Add(this.btnRemoveTier);
            this.tabPageTiers.Controls.Add(this.btnAddTier);
            this.tabPageTiers.Controls.Add(this.txtTier);
            this.tabPageTiers.Controls.Add(this.label1);
            this.tabPageTiers.Controls.Add(this.listBoxTiers);
            this.tabPageTiers.Location = new System.Drawing.Point(4, 22);
            this.tabPageTiers.Name = "tabPageTiers";
            this.tabPageTiers.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageTiers.Size = new System.Drawing.Size(392, 274);
            this.tabPageTiers.TabIndex = 0;
            this.tabPageTiers.Text = "Тиры";
            this.tabPageTiers.UseVisualStyleBackColor = true;
            // 
            // btnRemoveTier
            // 
            this.btnRemoveTier.Location = new System.Drawing.Point(311, 41);
            this.btnRemoveTier.Name = "btnRemoveTier";
            this.btnRemoveTier.Size = new System.Drawing.Size(75, 23);
            this.btnRemoveTier.TabIndex = 4;
            this.btnRemoveTier.Text = "Удалить";
            this.btnRemoveTier.UseVisualStyleBackColor = true;
            this.btnRemoveTier.Click += new System.EventHandler(this.btnRemoveTier_Click);
            // 
            // btnAddTier
            // 
            this.btnAddTier.Location = new System.Drawing.Point(311, 12);
            this.btnAddTier.Name = "btnAddTier";
            this.btnAddTier.Size = new System.Drawing.Size(75, 23);
            this.btnAddTier.TabIndex = 3;
            this.btnAddTier.Text = "Добавить";
            this.btnAddTier.UseVisualStyleBackColor = true;
            this.btnAddTier.Click += new System.EventHandler(this.btnAddTier_Click);
            // 
            // txtTier
            // 
            this.txtTier.Location = new System.Drawing.Point(45, 14);
            this.txtTier.Name = "txtTier";
            this.txtTier.Size = new System.Drawing.Size(260, 20);
            this.txtTier.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Тир:";
            // 
            // listBoxTiers
            // 
            this.listBoxTiers.FormattingEnabled = true;
            this.listBoxTiers.Location = new System.Drawing.Point(6, 40);
            this.listBoxTiers.Name = "listBoxTiers";
            this.listBoxTiers.Size = new System.Drawing.Size(299, 225);
            this.listBoxTiers.TabIndex = 0;
            // 
            // tabPageSettings
            // 
            this.tabPageSettings.Controls.Add(this.chkIsDwelling);
            this.tabPageSettings.Controls.Add(this.numGrowMultiplier);
            this.tabPageSettings.Controls.Add(this.label4);
            this.tabPageSettings.Controls.Add(this.numResourcesMultiplier);
            this.tabPageSettings.Controls.Add(this.label3);
            this.tabPageSettings.Controls.Add(this.numCostMultiplier);
            this.tabPageSettings.Controls.Add(this.label2);
            this.tabPageSettings.Controls.Add(this.chkNeutrals);
            this.tabPageSettings.Controls.Add(this.chkGrades);
            this.tabPageSettings.Controls.Add(this.chkNoGrades);
            this.tabPageSettings.Location = new System.Drawing.Point(4, 22);
            this.tabPageSettings.Name = "tabPageSettings";
            this.tabPageSettings.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageSettings.Size = new System.Drawing.Size(392, 274);
            this.tabPageSettings.TabIndex = 1;
            this.tabPageSettings.Text = "Настройки";
            this.tabPageSettings.UseVisualStyleBackColor = true;
            // 
            // chkIsDwelling
            // 
            this.chkIsDwelling.AutoSize = true;
            this.chkIsDwelling.Location = new System.Drawing.Point(6, 87);
            this.chkIsDwelling.Name = "chkIsDwelling";
            this.chkIsDwelling.Size = new System.Drawing.Size(139, 17);
            this.chkIsDwelling.TabIndex = 9;
            this.chkIsDwelling.Text = "Является двеллингом";
            this.chkIsDwelling.UseVisualStyleBackColor = true;
            // 
            // numGrowMultiplier
            // 
            this.numGrowMultiplier.DecimalPlaces = 2;
            this.numGrowMultiplier.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numGrowMultiplier.Location = new System.Drawing.Point(136, 180);
            this.numGrowMultiplier.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numGrowMultiplier.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numGrowMultiplier.Name = "numGrowMultiplier";
            this.numGrowMultiplier.Size = new System.Drawing.Size(80, 20);
            this.numGrowMultiplier.TabIndex = 8;
            this.numGrowMultiplier.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 182);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(118, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Множитель прироста:";
            // 
            // numResourcesMultiplier
            // 
            this.numResourcesMultiplier.DecimalPlaces = 2;
            this.numResourcesMultiplier.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numResourcesMultiplier.Location = new System.Drawing.Point(136, 154);
            this.numResourcesMultiplier.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numResourcesMultiplier.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numResourcesMultiplier.Name = "numResourcesMultiplier";
            this.numResourcesMultiplier.Size = new System.Drawing.Size(80, 20);
            this.numResourcesMultiplier.TabIndex = 6;
            this.numResourcesMultiplier.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 156);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(118, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Множитель ресурсов:";
            // 
            // numCostMultiplier
            // 
            this.numCostMultiplier.DecimalPlaces = 2;
            this.numCostMultiplier.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numCostMultiplier.Location = new System.Drawing.Point(136, 128);
            this.numCostMultiplier.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numCostMultiplier.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numCostMultiplier.Name = "numCostMultiplier";
            this.numCostMultiplier.Size = new System.Drawing.Size(80, 20);
            this.numCostMultiplier.TabIndex = 4;
            this.numCostMultiplier.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 130);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(125, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Множитель стоимости:";
            // 
            // chkNeutrals
            // 
            this.chkNeutrals.AutoSize = true;
            this.chkNeutrals.Location = new System.Drawing.Point(6, 64);
            this.chkNeutrals.Name = "chkNeutrals";
            this.chkNeutrals.Size = new System.Drawing.Size(131, 17);
            this.chkNeutrals.TabIndex = 2;
            this.chkNeutrals.Text = "Включать нейтралов";
            this.chkNeutrals.UseVisualStyleBackColor = true;
            // 
            // chkGrades
            // 
            this.chkGrades.AutoSize = true;
            this.chkGrades.Location = new System.Drawing.Point(6, 41);
            this.chkGrades.Name = "chkGrades";
            this.chkGrades.Size = new System.Drawing.Size(115, 17);
            this.chkGrades.TabIndex = 1;
            this.chkGrades.Text = "Включать грейды";
            this.chkGrades.UseVisualStyleBackColor = true;
            // 
            // chkNoGrades
            // 
            this.chkNoGrades.AutoSize = true;
            this.chkNoGrades.Location = new System.Drawing.Point(6, 18);
            this.chkNoGrades.Name = "chkNoGrades";
            this.chkNoGrades.Size = new System.Drawing.Size(127, 17);
            this.chkNoGrades.TabIndex = 0;
            this.chkNoGrades.Text = "Включать негрейды";
            this.chkNoGrades.UseVisualStyleBackColor = true;
            // 
            // tabPageCreatures
            // 
            this.tabPageCreatures.Controls.Add(this.btnRemoveCreature);
            this.tabPageCreatures.Controls.Add(this.btnAddCreature);
            this.tabPageCreatures.Controls.Add(this.txtCreatureId);
            this.tabPageCreatures.Controls.Add(this.label5);
            this.tabPageCreatures.Controls.Add(this.listBoxCreatures);
            this.tabPageCreatures.Location = new System.Drawing.Point(4, 22);
            this.tabPageCreatures.Name = "tabPageCreatures";
            this.tabPageCreatures.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageCreatures.Size = new System.Drawing.Size(392, 274);
            this.tabPageCreatures.TabIndex = 2;
            this.tabPageCreatures.Text = "Существа";
            this.tabPageCreatures.UseVisualStyleBackColor = true;
            // 
            // btnRemoveCreature
            // 
            this.btnRemoveCreature.Location = new System.Drawing.Point(311, 41);
            this.btnRemoveCreature.Name = "btnRemoveCreature";
            this.btnRemoveCreature.Size = new System.Drawing.Size(75, 23);
            this.btnRemoveCreature.TabIndex = 9;
            this.btnRemoveCreature.Text = "Удалить";
            this.btnRemoveCreature.UseVisualStyleBackColor = true;
            this.btnRemoveCreature.Click += new System.EventHandler(this.btnRemoveCreature_Click);
            // 
            // btnAddCreature
            // 
            this.btnAddCreature.Location = new System.Drawing.Point(311, 12);
            this.btnAddCreature.Name = "btnAddCreature";
            this.btnAddCreature.Size = new System.Drawing.Size(75, 23);
            this.btnAddCreature.TabIndex = 8;
            this.btnAddCreature.Text = "Добавить";
            this.btnAddCreature.UseVisualStyleBackColor = true;
            this.btnAddCreature.Click += new System.EventHandler(this.btnAddCreature_Click);
            // 
            // txtCreatureId
            // 
            this.txtCreatureId.Location = new System.Drawing.Point(85, 14);
            this.txtCreatureId.Name = "txtCreatureId";
            this.txtCreatureId.Size = new System.Drawing.Size(220, 20);
            this.txtCreatureId.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 17);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(73, 13);
            this.label5.TabIndex = 6;
            this.label5.Text = "ID существа:";
            // 
            // listBoxCreatures
            // 
            this.listBoxCreatures.FormattingEnabled = true;
            this.listBoxCreatures.Location = new System.Drawing.Point(6, 40);
            this.listBoxCreatures.Name = "listBoxCreatures";
            this.listBoxCreatures.Size = new System.Drawing.Size(299, 225);
            this.listBoxCreatures.TabIndex = 5;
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
            // CreatureBuildingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(424, 353);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.tabControl1);
            this.Name = "CreatureBuildingForm";
            this.Text = "Здание существ";
            this.tabControl1.ResumeLayout(false);
            this.tabPageTiers.ResumeLayout(false);
            this.tabPageTiers.PerformLayout();
            this.tabPageSettings.ResumeLayout(false);
            this.tabPageSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGrowMultiplier)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numResourcesMultiplier)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCostMultiplier)).EndInit();
            this.tabPageCreatures.ResumeLayout(false);
            this.tabPageCreatures.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageTiers;
        private System.Windows.Forms.TabPage tabPageSettings;
        private System.Windows.Forms.TabPage tabPageCreatures;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnRemoveTier;
        private System.Windows.Forms.Button btnAddTier;
        private System.Windows.Forms.TextBox txtTier;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox listBoxTiers;
        private System.Windows.Forms.CheckBox chkNeutrals;
        private System.Windows.Forms.CheckBox chkGrades;
        private System.Windows.Forms.CheckBox chkNoGrades;
        private System.Windows.Forms.NumericUpDown numGrowMultiplier;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown numResourcesMultiplier;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numCostMultiplier;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox chkIsDwelling;
        private System.Windows.Forms.Button btnRemoveCreature;
        private System.Windows.Forms.Button btnAddCreature;
        private System.Windows.Forms.TextBox txtCreatureId;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ListBox listBoxCreatures;
    }
}