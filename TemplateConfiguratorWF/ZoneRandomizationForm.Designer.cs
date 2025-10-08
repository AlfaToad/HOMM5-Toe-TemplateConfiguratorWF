namespace TemplateConfigGenerator
{
    partial class ZoneRandomizationForm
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
            this.tabPageSwap = new System.Windows.Forms.TabPage();
            this.btnRemoveSwapZone = new System.Windows.Forms.Button();
            this.btnAddSwapZone = new System.Windows.Forms.Button();
            this.txtSwapZones = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.listBoxZonesToSwap = new System.Windows.Forms.ListBox();
            this.tabPageRandomize = new System.Windows.Forms.TabPage();
            this.btnRemoveRandomizeZone = new System.Windows.Forms.Button();
            this.btnAddRandomizeZone = new System.Windows.Forms.Button();
            this.txtRandomizeZone = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.listBoxZonesToRandomize = new System.Windows.Forms.ListBox();
            this.tabPageSettings = new System.Windows.Forms.TabPage();
            this.chkSymmetricalSwap = new System.Windows.Forms.CheckBox();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPageSwap.SuspendLayout();
            this.tabPageRandomize.SuspendLayout();
            this.tabPageSettings.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageSwap);
            this.tabControl1.Controls.Add(this.tabPageRandomize);
            this.tabControl1.Controls.Add(this.tabPageSettings);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(400, 300);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPageSwap
            // 
            this.tabPageSwap.Controls.Add(this.btnRemoveSwapZone);
            this.tabPageSwap.Controls.Add(this.btnAddSwapZone);
            this.tabPageSwap.Controls.Add(this.txtSwapZones);
            this.tabPageSwap.Controls.Add(this.label1);
            this.tabPageSwap.Controls.Add(this.listBoxZonesToSwap);
            this.tabPageSwap.Location = new System.Drawing.Point(4, 22);
            this.tabPageSwap.Name = "tabPageSwap";
            this.tabPageSwap.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageSwap.Size = new System.Drawing.Size(392, 274);
            this.tabPageSwap.TabIndex = 0;
            this.tabPageSwap.Text = "Замена зон";
            this.tabPageSwap.UseVisualStyleBackColor = true;
            // 
            // btnRemoveSwapZone
            // 
            this.btnRemoveSwapZone.Location = new System.Drawing.Point(311, 41);
            this.btnRemoveSwapZone.Name = "btnRemoveSwapZone";
            this.btnRemoveSwapZone.Size = new System.Drawing.Size(75, 23);
            this.btnRemoveSwapZone.TabIndex = 4;
            this.btnRemoveSwapZone.Text = "Удалить";
            this.btnRemoveSwapZone.UseVisualStyleBackColor = true;
            this.btnRemoveSwapZone.Click += new System.EventHandler(this.btnRemoveSwapZone_Click);
            // 
            // btnAddSwapZone
            // 
            this.btnAddSwapZone.Location = new System.Drawing.Point(311, 12);
            this.btnAddSwapZone.Name = "btnAddSwapZone";
            this.btnAddSwapZone.Size = new System.Drawing.Size(75, 23);
            this.btnAddSwapZone.TabIndex = 3;
            this.btnAddSwapZone.Text = "Добавить";
            this.btnAddSwapZone.UseVisualStyleBackColor = true;
            this.btnAddSwapZone.Click += new System.EventHandler(this.btnAddSwapZone_Click);
            // 
            // txtSwapZones
            // 
            this.txtSwapZones.Location = new System.Drawing.Point(100, 14);
            this.txtSwapZones.Name = "txtSwapZones";
            this.txtSwapZones.Size = new System.Drawing.Size(205, 20);
            this.txtSwapZones.TabIndex = 2;
            this.txtSwapZones.Text = "1,2,3";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "ID зон (через ,):";
            // 
            // listBoxZonesToSwap
            // 
            this.listBoxZonesToSwap.FormattingEnabled = true;
            this.listBoxZonesToSwap.Location = new System.Drawing.Point(6, 40);
            this.listBoxZonesToSwap.Name = "listBoxZonesToSwap";
            this.listBoxZonesToSwap.Size = new System.Drawing.Size(299, 225);
            this.listBoxZonesToSwap.TabIndex = 0;
            // 
            // tabPageRandomize
            // 
            this.tabPageRandomize.Controls.Add(this.btnRemoveRandomizeZone);
            this.tabPageRandomize.Controls.Add(this.btnAddRandomizeZone);
            this.tabPageRandomize.Controls.Add(this.txtRandomizeZone);
            this.tabPageRandomize.Controls.Add(this.label2);
            this.tabPageRandomize.Controls.Add(this.listBoxZonesToRandomize);
            this.tabPageRandomize.Location = new System.Drawing.Point(4, 22);
            this.tabPageRandomize.Name = "tabPageRandomize";
            this.tabPageRandomize.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageRandomize.Size = new System.Drawing.Size(392, 274);
            this.tabPageRandomize.TabIndex = 1;
            this.tabPageRandomize.Text = "Рандомизация";
            this.tabPageRandomize.UseVisualStyleBackColor = true;
            // 
            // btnRemoveRandomizeZone
            // 
            this.btnRemoveRandomizeZone.Location = new System.Drawing.Point(311, 41);
            this.btnRemoveRandomizeZone.Name = "btnRemoveRandomizeZone";
            this.btnRemoveRandomizeZone.Size = new System.Drawing.Size(75, 23);
            this.btnRemoveRandomizeZone.TabIndex = 9;
            this.btnRemoveRandomizeZone.Text = "Удалить";
            this.btnRemoveRandomizeZone.UseVisualStyleBackColor = true;
            this.btnRemoveRandomizeZone.Click += new System.EventHandler(this.btnRemoveRandomizeZone_Click);
            // 
            // btnAddRandomizeZone
            // 
            this.btnAddRandomizeZone.Location = new System.Drawing.Point(311, 12);
            this.btnAddRandomizeZone.Name = "btnAddRandomizeZone";
            this.btnAddRandomizeZone.Size = new System.Drawing.Size(75, 23);
            this.btnAddRandomizeZone.TabIndex = 8;
            this.btnAddRandomizeZone.Text = "Добавить";
            this.btnAddRandomizeZone.UseVisualStyleBackColor = true;
            this.btnAddRandomizeZone.Click += new System.EventHandler(this.btnAddRandomizeZone_Click);
            // 
            // txtRandomizeZone
            // 
            this.txtRandomizeZone.Location = new System.Drawing.Point(100, 14);
            this.txtRandomizeZone.Name = "txtRandomizeZone";
            this.txtRandomizeZone.Size = new System.Drawing.Size(205, 20);
            this.txtRandomizeZone.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "ID зоны:";
            // 
            // listBoxZonesToRandomize
            // 
            this.listBoxZonesToRandomize.FormattingEnabled = true;
            this.listBoxZonesToRandomize.Location = new System.Drawing.Point(6, 40);
            this.listBoxZonesToRandomize.Name = "listBoxZonesToRandomize";
            this.listBoxZonesToRandomize.Size = new System.Drawing.Size(299, 225);
            this.listBoxZonesToRandomize.TabIndex = 5;
            // 
            // tabPageSettings
            // 
            this.tabPageSettings.Controls.Add(this.chkSymmetricalSwap);
            this.tabPageSettings.Location = new System.Drawing.Point(4, 22);
            this.tabPageSettings.Name = "tabPageSettings";
            this.tabPageSettings.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageSettings.Size = new System.Drawing.Size(392, 274);
            this.tabPageSettings.TabIndex = 2;
            this.tabPageSettings.Text = "Настройки";
            this.tabPageSettings.UseVisualStyleBackColor = true;
            // 
            // chkSymmetricalSwap
            // 
            this.chkSymmetricalSwap.AutoSize = true;
            this.chkSymmetricalSwap.Location = new System.Drawing.Point(6, 6);
            this.chkSymmetricalSwap.Name = "chkSymmetricalSwap";
            this.chkSymmetricalSwap.Size = new System.Drawing.Size(147, 17);
            this.chkSymmetricalSwap.TabIndex = 0;
            this.chkSymmetricalSwap.Text = "Симметричная замена";
            this.chkSymmetricalSwap.UseVisualStyleBackColor = true;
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
            // ZoneRandomizationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(424, 353);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.tabControl1);
            this.Name = "ZoneRandomizationForm";
            this.Text = "Рандомизация зон";
            this.tabControl1.ResumeLayout(false);
            this.tabPageSwap.ResumeLayout(false);
            this.tabPageSwap.PerformLayout();
            this.tabPageRandomize.ResumeLayout(false);
            this.tabPageRandomize.PerformLayout();
            this.tabPageSettings.ResumeLayout(false);
            this.tabPageSettings.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageSwap;
        private System.Windows.Forms.TabPage tabPageRandomize;
        private System.Windows.Forms.TabPage tabPageSettings;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnRemoveSwapZone;
        private System.Windows.Forms.Button btnAddSwapZone;
        private System.Windows.Forms.TextBox txtSwapZones;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox listBoxZonesToSwap;
        private System.Windows.Forms.Button btnRemoveRandomizeZone;
        private System.Windows.Forms.Button btnAddRandomizeZone;
        private System.Windows.Forms.TextBox txtRandomizeZone;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox listBoxZonesToRandomize;
        private System.Windows.Forms.CheckBox chkSymmetricalSwap;
    }
}