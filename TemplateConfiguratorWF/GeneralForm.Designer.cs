namespace TemplateConfigGenerator
{
    partial class GeneralForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtTemplateName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.numBaseArmyMultiplier = new System.Windows.Forms.NumericUpDown();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.numGoldMineGuard = new System.Windows.Forms.NumericUpDown();
            this.numMine2Guard = new System.Windows.Forms.NumericUpDown();
            this.numMine1Guard = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnEditArmyMultipliers = new System.Windows.Forms.Button();
            this.btnEditBans = new System.Windows.Forms.Button();
            this.btnEditScriptFeatures = new System.Windows.Forms.Button();
            this.btnEditStartSpells = new System.Windows.Forms.Button();
            this.btnEditZoneRandomization = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numBaseArmyMultiplier)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGoldMineGuard)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMine2Guard)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMine1Guard)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Название шаблона:";
            // 
            // txtTemplateName
            // 
            this.txtTemplateName.Location = new System.Drawing.Point(124, 12);
            this.txtTemplateName.Name = "txtTemplateName";
            this.txtTemplateName.Size = new System.Drawing.Size(200, 20);
            this.txtTemplateName.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(145, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Базовый множитель армии:";
            // 
            // numBaseArmyMultiplier
            // 
            this.numBaseArmyMultiplier.DecimalPlaces = 2;
            this.numBaseArmyMultiplier.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numBaseArmyMultiplier.Location = new System.Drawing.Point(163, 39);
            this.numBaseArmyMultiplier.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numBaseArmyMultiplier.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numBaseArmyMultiplier.Name = "numBaseArmyMultiplier";
            this.numBaseArmyMultiplier.Size = new System.Drawing.Size(80, 20);
            this.numBaseArmyMultiplier.TabIndex = 3;
            this.numBaseArmyMultiplier.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.numGoldMineGuard);
            this.groupBox1.Controls.Add(this.numMine2Guard);
            this.groupBox1.Controls.Add(this.numMine1Guard);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(15, 65);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(309, 100);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Охрана шахт";
            // 
            // numGoldMineGuard
            // 
            this.numGoldMineGuard.Location = new System.Drawing.Point(200, 65);
            this.numGoldMineGuard.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numGoldMineGuard.Name = "numGoldMineGuard";
            this.numGoldMineGuard.Size = new System.Drawing.Size(80, 20);
            this.numGoldMineGuard.TabIndex = 5;
            // 
            // numMine2Guard
            // 
            this.numMine2Guard.Location = new System.Drawing.Point(200, 40);
            this.numMine2Guard.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numMine2Guard.Name = "numMine2Guard";
            this.numMine2Guard.Size = new System.Drawing.Size(80, 20);
            this.numMine2Guard.TabIndex = 4;
            // 
            // numMine1Guard
            // 
            this.numMine1Guard.Location = new System.Drawing.Point(200, 15);
            this.numMine1Guard.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numMine1Guard.Name = "numMine1Guard";
            this.numMine1Guard.Size = new System.Drawing.Size(80, 20);
            this.numMine1Guard.TabIndex = 3;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 67);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(188, 13);
            this.label5.TabIndex = 2;
            this.label5.Text = "Уровень охраны золотых шахт:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 42);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(188, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "Уровень охраны редких ресурсов:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(188, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Уровень охраны дерева/руды:";
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(168, 356);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 5;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(249, 356);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnEditArmyMultipliers
            // 
            this.btnEditArmyMultipliers.Location = new System.Drawing.Point(15, 171);
            this.btnEditArmyMultipliers.Name = "btnEditArmyMultipliers";
            this.btnEditArmyMultipliers.Size = new System.Drawing.Size(309, 23);
            this.btnEditArmyMultipliers.TabIndex = 7;
            this.btnEditArmyMultipliers.Text = "Множители армии по фракциям";
            this.btnEditArmyMultipliers.UseVisualStyleBackColor = true;
            this.btnEditArmyMultipliers.Click += new System.EventHandler(this.btnEditArmyMultipliers_Click);
            // 
            // btnEditBans
            // 
            this.btnEditBans.Location = new System.Drawing.Point(15, 200);
            this.btnEditBans.Name = "btnEditBans";
            this.btnEditBans.Size = new System.Drawing.Size(309, 23);
            this.btnEditBans.TabIndex = 8;
            this.btnEditBans.Text = "Баны героев, заклинаний и артефактов";
            this.btnEditBans.UseVisualStyleBackColor = true;
            this.btnEditBans.Click += new System.EventHandler(this.btnEditBans_Click);
            // 
            // btnEditScriptFeatures
            // 
            this.btnEditScriptFeatures.Location = new System.Drawing.Point(15, 229);
            this.btnEditScriptFeatures.Name = "btnEditScriptFeatures";
            this.btnEditScriptFeatures.Size = new System.Drawing.Size(309, 23);
            this.btnEditScriptFeatures.TabIndex = 9;
            this.btnEditScriptFeatures.Text = "Скриптовые функции";
            this.btnEditScriptFeatures.UseVisualStyleBackColor = true;
            this.btnEditScriptFeatures.Click += new System.EventHandler(this.btnEditScriptFeatures_Click);
            // 
            // btnEditStartSpells
            // 
            this.btnEditStartSpells.Location = new System.Drawing.Point(15, 258);
            this.btnEditStartSpells.Name = "btnEditStartSpells";
            this.btnEditStartSpells.Size = new System.Drawing.Size(309, 23);
            this.btnEditStartSpells.TabIndex = 10;
            this.btnEditStartSpells.Text = "Стартовые заклинания";
            this.btnEditStartSpells.UseVisualStyleBackColor = true;
            this.btnEditStartSpells.Click += new System.EventHandler(this.btnEditStartSpells_Click);
            // 
            // btnEditZoneRandomization
            // 
            this.btnEditZoneRandomization.Location = new System.Drawing.Point(15, 287);
            this.btnEditZoneRandomization.Name = "btnEditZoneRandomization";
            this.btnEditZoneRandomization.Size = new System.Drawing.Size(309, 23);
            this.btnEditZoneRandomization.TabIndex = 11;
            this.btnEditZoneRandomization.Text = "Рандомизация зон";
            this.btnEditZoneRandomization.UseVisualStyleBackColor = true;
            this.btnEditZoneRandomization.Click += new System.EventHandler(this.btnEditZoneRandomization_Click);
            // 
            // GeneralForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(336, 391);
            this.Controls.Add(this.btnEditZoneRandomization);
            this.Controls.Add(this.btnEditStartSpells);
            this.Controls.Add(this.btnEditScriptFeatures);
            this.Controls.Add(this.btnEditBans);
            this.Controls.Add(this.btnEditArmyMultipliers);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.numBaseArmyMultiplier);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtTemplateName);
            this.Controls.Add(this.label1);
            this.Name = "GeneralForm";
            this.Text = "Общие настройки";
            ((System.ComponentModel.ISupportInitialize)(this.numBaseArmyMultiplier)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGoldMineGuard)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMine2Guard)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMine1Guard)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTemplateName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numBaseArmyMultiplier;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.NumericUpDown numGoldMineGuard;
        private System.Windows.Forms.NumericUpDown numMine2Guard;
        private System.Windows.Forms.NumericUpDown numMine1Guard;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnEditArmyMultipliers;
        private System.Windows.Forms.Button btnEditBans;
        private System.Windows.Forms.Button btnEditScriptFeatures;
        private System.Windows.Forms.Button btnEditStartSpells;
        private System.Windows.Forms.Button btnEditZoneRandomization;
    }
}