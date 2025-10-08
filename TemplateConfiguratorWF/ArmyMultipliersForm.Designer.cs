namespace TemplateConfigGenerator
{
    partial class ArmyMultipliersForm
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
            this.dataGridViewMultipliers = new System.Windows.Forms.DataGridView();
            this.FactionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MultiplierColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMultipliers)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewMultipliers
            // 
            this.dataGridViewMultipliers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewMultipliers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.FactionColumn,
            this.MultiplierColumn});
            this.dataGridViewMultipliers.Location = new System.Drawing.Point(12, 12);
            this.dataGridViewMultipliers.Name = "dataGridViewMultipliers";
            this.dataGridViewMultipliers.Size = new System.Drawing.Size(300, 200);
            this.dataGridViewMultipliers.TabIndex = 0;
            // 
            // FactionColumn
            // 
            this.FactionColumn.HeaderText = "Фракция";
            this.FactionColumn.Name = "FactionColumn";
            this.FactionColumn.ReadOnly = true;
            this.FactionColumn.Width = 150;
            // 
            // MultiplierColumn
            // 
            this.MultiplierColumn.HeaderText = "Множитель";
            this.MultiplierColumn.Name = "MultiplierColumn";
            this.MultiplierColumn.Width = 120;
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(156, 226);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 1;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(237, 226);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // ArmyMultipliersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(324, 261);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.dataGridViewMultipliers);
            this.Name = "ArmyMultipliersForm";
            this.Text = "Множители армии по фракциям";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMultipliers)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewMultipliers;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.DataGridViewTextBoxColumn FactionColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn MultiplierColumn;
    }
}