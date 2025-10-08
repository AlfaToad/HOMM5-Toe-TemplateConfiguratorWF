namespace TemplateConfigGenerator
{
    partial class BuildingEditForm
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
            this.numId = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.numValue = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.numGuardStrength = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbBuildingTexture = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbRoadType = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbInteractionMessage = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnEditResourceGiver = new System.Windows.Forms.Button();
            this.btnEditPandoraBox = new System.Windows.Forms.Button();
            this.btnEditCreatureBuilding = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGuardStrength)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(21, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID:";
            // 
            // numId
            // 
            this.numId.Location = new System.Drawing.Point(120, 12);
            this.numId.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numId.Name = "numId";
            this.numId.Size = new System.Drawing.Size(120, 20);
            this.numId.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Value:";
            // 
            // numValue
            // 
            this.numValue.Location = new System.Drawing.Point(120, 38);
            this.numValue.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numValue.Name = "numValue";
            this.numValue.Size = new System.Drawing.Size(120, 20);
            this.numValue.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 67);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(102, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Сила охраны:";
            // 
            // numGuardStrength
            // 
            this.numGuardStrength.Location = new System.Drawing.Point(120, 64);
            this.numGuardStrength.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numGuardStrength.Name = "numGuardStrength";
            this.numGuardStrength.Size = new System.Drawing.Size(120, 20);
            this.numGuardStrength.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 93);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(102, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Текстура:";
            // 
            // cmbBuildingTexture
            // 
            this.cmbBuildingTexture.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBuildingTexture.FormattingEnabled = true;
            this.cmbBuildingTexture.Location = new System.Drawing.Point(120, 90);
            this.cmbBuildingTexture.Name = "cmbBuildingTexture";
            this.cmbBuildingTexture.Size = new System.Drawing.Size(200, 21);
            this.cmbBuildingTexture.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 120);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(102, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Тип дороги:";
            // 
            // cmbRoadType
            // 
            this.cmbRoadType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoadType.FormattingEnabled = true;
            this.cmbRoadType.Location = new System.Drawing.Point(120, 117);
            this.cmbRoadType.Name = "cmbRoadType";
            this.cmbRoadType.Size = new System.Drawing.Size(200, 21);
            this.cmbRoadType.TabIndex = 9;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 147);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(102, 13);
            this.label6.TabIndex = 10;
            this.label6.Text = "Сообщение:";
            // 
            // cmbInteractionMessage
            // 
            this.cmbInteractionMessage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInteractionMessage.FormattingEnabled = true;
            this.cmbInteractionMessage.Location = new System.Drawing.Point(120, 144);
            this.cmbInteractionMessage.Name = "cmbInteractionMessage";
            this.cmbInteractionMessage.Size = new System.Drawing.Size(200, 21);
            this.cmbInteractionMessage.TabIndex = 11;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnEditResourceGiver);
            this.groupBox1.Controls.Add(this.btnEditPandoraBox);
            this.groupBox1.Controls.Add(this.btnEditCreatureBuilding);
            this.groupBox1.Location = new System.Drawing.Point(15, 171);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(305, 100);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Тип здания";
            // 
            // btnEditResourceGiver
            // 
            this.btnEditResourceGiver.Location = new System.Drawing.Point(6, 65);
            this.btnEditResourceGiver.Name = "btnEditResourceGiver";
            this.btnEditResourceGiver.Size = new System.Drawing.Size(293, 23);
            this.btnEditResourceGiver.TabIndex = 2;
            this.btnEditResourceGiver.Text = "Ресурсное здание";
            this.btnEditResourceGiver.UseVisualStyleBackColor = true;
            this.btnEditResourceGiver.Click += new System.EventHandler(this.btnEditResourceGiver_Click);
            // 
            // btnEditPandoraBox
            // 
            this.btnEditPandoraBox.Location = new System.Drawing.Point(6, 39);
            this.btnEditPandoraBox.Name = "btnEditPandoraBox";
            this.btnEditPandoraBox.Size = new System.Drawing.Size(293, 23);
            this.btnEditPandoraBox.TabIndex = 1;
            this.btnEditPandoraBox.Text = "Ящик Пандоры";
            this.btnEditPandoraBox.UseVisualStyleBackColor = true;
            this.btnEditPandoraBox.Click += new System.EventHandler(this.btnEditPandoraBox_Click);
            // 
            // btnEditCreatureBuilding
            // 
            this.btnEditCreatureBuilding.Location = new System.Drawing.Point(6, 13);
            this.btnEditCreatureBuilding.Name = "btnEditCreatureBuilding";
            this.btnEditCreatureBuilding.Size = new System.Drawing.Size(293, 23);
            this.btnEditCreatureBuilding.TabIndex = 0;
            this.btnEditCreatureBuilding.Text = "Здание существ";
            this.btnEditCreatureBuilding.UseVisualStyleBackColor = true;
            this.btnEditCreatureBuilding.Click += new System.EventHandler(this.btnEditCreatureBuilding_Click);
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(164, 287);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 13;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(245, 287);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 14;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // BuildingEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(332, 322);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.cmbInteractionMessage);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cmbRoadType);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cmbBuildingTexture);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.numGuardStrength);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.numValue);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.numId);
            this.Controls.Add(this.label1);
            this.Name = "BuildingEditForm";
            this.Text = "Редактирование здания";
            ((System.ComponentModel.ISupportInitialize)(this.numId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGuardStrength)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numId;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numValue;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numGuardStrength;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbBuildingTexture;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbRoadType;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbInteractionMessage;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnEditResourceGiver;
        private System.Windows.Forms.Button btnEditPandoraBox;
        private System.Windows.Forms.Button btnEditCreatureBuilding;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}