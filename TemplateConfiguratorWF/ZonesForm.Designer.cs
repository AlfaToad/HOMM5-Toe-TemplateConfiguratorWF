namespace TemplateConfigGenerator
{
    partial class ZonesForm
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
            this.listBoxZones = new System.Windows.Forms.ListBox();
            this.btnAddZone = new System.Windows.Forms.Button();
            this.btnEditZone = new System.Windows.Forms.Button();
            this.btnDeleteZone = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBoxZones
            // 
            this.listBoxZones.FormattingEnabled = true;
            this.listBoxZones.Location = new System.Drawing.Point(12, 12);
            this.listBoxZones.Name = "listBoxZones";
            this.listBoxZones.Size = new System.Drawing.Size(300, 199);
            this.listBoxZones.TabIndex = 0;
            // 
            // btnAddZone
            // 
            this.btnAddZone.Location = new System.Drawing.Point(318, 12);
            this.btnAddZone.Name = "btnAddZone";
            this.btnAddZone.Size = new System.Drawing.Size(75, 23);
            this.btnAddZone.TabIndex = 1;
            this.btnAddZone.Text = "Добавить";
            this.btnAddZone.UseVisualStyleBackColor = true;
            this.btnAddZone.Click += new System.EventHandler(this.btnAddZone_Click);
            // 
            // btnEditZone
            // 
            this.btnEditZone.Location = new System.Drawing.Point(318, 41);
            this.btnEditZone.Name = "btnEditZone";
            this.btnEditZone.Size = new System.Drawing.Size(75, 23);
            this.btnEditZone.TabIndex = 2;
            this.btnEditZone.Text = "Редактировать";
            this.btnEditZone.UseVisualStyleBackColor = true;
            this.btnEditZone.Click += new System.EventHandler(this.btnEditZone_Click);
            // 
            // btnDeleteZone
            // 
            this.btnDeleteZone.Location = new System.Drawing.Point(318, 70);
            this.btnDeleteZone.Name = "btnDeleteZone";
            this.btnDeleteZone.Size = new System.Drawing.Size(75, 23);
            this.btnDeleteZone.TabIndex = 3;
            this.btnDeleteZone.Text = "Удалить";
            this.btnDeleteZone.UseVisualStyleBackColor = true;
            this.btnDeleteZone.Click += new System.EventHandler(this.btnDeleteZone_Click);
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(237, 226);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 4;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(318, 226);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // ZonesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(405, 261);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnDeleteZone);
            this.Controls.Add(this.btnEditZone);
            this.Controls.Add(this.btnAddZone);
            this.Controls.Add(this.listBoxZones);
            this.Name = "ZonesForm";
            this.Text = "Редактирование зон";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxZones;
        private System.Windows.Forms.Button btnAddZone;
        private System.Windows.Forms.Button btnEditZone;
        private System.Windows.Forms.Button btnDeleteZone;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}