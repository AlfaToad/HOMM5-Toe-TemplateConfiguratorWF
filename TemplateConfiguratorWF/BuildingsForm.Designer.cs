namespace TemplateConfigGenerator
{
    partial class BuildingsForm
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
            this.listBoxBuildings = new System.Windows.Forms.ListBox();
            this.btnAddBuilding = new System.Windows.Forms.Button();
            this.btnEditBuilding = new System.Windows.Forms.Button();
            this.btnDeleteBuilding = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBoxBuildings
            // 
            this.listBoxBuildings.FormattingEnabled = true;
            this.listBoxBuildings.Location = new System.Drawing.Point(12, 12);
            this.listBoxBuildings.Name = "listBoxBuildings";
            this.listBoxBuildings.Size = new System.Drawing.Size(300, 199);
            this.listBoxBuildings.TabIndex = 0;
            // 
            // btnAddBuilding
            // 
            this.btnAddBuilding.Location = new System.Drawing.Point(318, 12);
            this.btnAddBuilding.Name = "btnAddBuilding";
            this.btnAddBuilding.Size = new System.Drawing.Size(75, 23);
            this.btnAddBuilding.TabIndex = 1;
            this.btnAddBuilding.Text = "Добавить";
            this.btnAddBuilding.UseVisualStyleBackColor = true;
            this.btnAddBuilding.Click += new System.EventHandler(this.btnAddBuilding_Click);
            // 
            // btnEditBuilding
            // 
            this.btnEditBuilding.Location = new System.Drawing.Point(318, 41);
            this.btnEditBuilding.Name = "btnEditBuilding";
            this.btnEditBuilding.Size = new System.Drawing.Size(75, 23);
            this.btnEditBuilding.TabIndex = 2;
            this.btnEditBuilding.Text = "Редактировать";
            this.btnEditBuilding.UseVisualStyleBackColor = true;
            this.btnEditBuilding.Click += new System.EventHandler(this.btnEditBuilding_Click);
            // 
            // btnDeleteBuilding
            // 
            this.btnDeleteBuilding.Location = new System.Drawing.Point(318, 70);
            this.btnDeleteBuilding.Name = "btnDeleteBuilding";
            this.btnDeleteBuilding.Size = new System.Drawing.Size(75, 23);
            this.btnDeleteBuilding.TabIndex = 3;
            this.btnDeleteBuilding.Text = "Удалить";
            this.btnDeleteBuilding.UseVisualStyleBackColor = true;
            this.btnDeleteBuilding.Click += new System.EventHandler(this.btnDeleteBuilding_Click);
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
            // BuildingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(405, 261);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnDeleteBuilding);
            this.Controls.Add(this.btnEditBuilding);
            this.Controls.Add(this.btnAddBuilding);
            this.Controls.Add(this.listBoxBuildings);
            this.Name = "BuildingsForm";
            this.Text = "Редактирование зданий";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxBuildings;
        private System.Windows.Forms.Button btnAddBuilding;
        private System.Windows.Forms.Button btnEditBuilding;
        private System.Windows.Forms.Button btnDeleteBuilding;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}