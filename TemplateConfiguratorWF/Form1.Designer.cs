namespace TemplateConfigGenerator
{
    partial class Form1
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
            this.btnNewConfig = new System.Windows.Forms.Button();
            this.btnLoadConfig = new System.Windows.Forms.Button();
            this.btnSaveConfig = new System.Windows.Forms.Button();
            this.btnEditZones = new System.Windows.Forms.Button();
            this.btnEditBuildings = new System.Windows.Forms.Button();
            this.btnEditGeneral = new System.Windows.Forms.Button();
            this.lblConfigName = new System.Windows.Forms.Label();
            this.lblZonesCount = new System.Windows.Forms.Label();
            this.lblBuildingsCount = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnNewConfig
            // 
            this.btnNewConfig.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnNewConfig.Location = new System.Drawing.Point(12, 12);
            this.btnNewConfig.Name = "btnNewConfig";
            this.btnNewConfig.Size = new System.Drawing.Size(120, 30);
            this.btnNewConfig.TabIndex = 0;
            this.btnNewConfig.Text = "Новая конфигурация";
            this.btnNewConfig.UseVisualStyleBackColor = true;
            this.btnNewConfig.Click += new System.EventHandler(this.btnNewConfig_Click);
            // 
            // btnLoadConfig
            // 
            this.btnLoadConfig.Location = new System.Drawing.Point(138, 12);
            this.btnLoadConfig.Name = "btnLoadConfig";
            this.btnLoadConfig.Size = new System.Drawing.Size(120, 30);
            this.btnLoadConfig.TabIndex = 1;
            this.btnLoadConfig.Text = "Загрузить";
            this.btnLoadConfig.UseVisualStyleBackColor = true;
            this.btnLoadConfig.Click += new System.EventHandler(this.btnLoadConfig_Click);
            // 
            // btnSaveConfig
            // 
            this.btnSaveConfig.Location = new System.Drawing.Point(264, 12);
            this.btnSaveConfig.Name = "btnSaveConfig";
            this.btnSaveConfig.Size = new System.Drawing.Size(120, 30);
            this.btnSaveConfig.TabIndex = 2;
            this.btnSaveConfig.Text = "Сохранить";
            this.btnSaveConfig.UseVisualStyleBackColor = true;
            this.btnSaveConfig.Click += new System.EventHandler(this.btnSaveConfig_Click);
            // 
            // btnEditZones
            // 
            this.btnEditZones.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnEditZones.Location = new System.Drawing.Point(6, 19);
            this.btnEditZones.Name = "btnEditZones";
            this.btnEditZones.Size = new System.Drawing.Size(120, 30);
            this.btnEditZones.TabIndex = 3;
            this.btnEditZones.Text = "Редактировать зоны";
            this.btnEditZones.UseVisualStyleBackColor = true;
            this.btnEditZones.Click += new System.EventHandler(this.btnEditZones_Click);
            // 
            // btnEditBuildings
            // 
            this.btnEditBuildings.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnEditBuildings.Location = new System.Drawing.Point(132, 19);
            this.btnEditBuildings.Name = "btnEditBuildings";
            this.btnEditBuildings.Size = new System.Drawing.Size(120, 30);
            this.btnEditBuildings.TabIndex = 4;
            this.btnEditBuildings.Text = "Редактировать здания";
            this.btnEditBuildings.UseVisualStyleBackColor = true;
            this.btnEditBuildings.Click += new System.EventHandler(this.btnEditBuildings_Click);
            // 
            // btnEditGeneral
            // 
            this.btnEditGeneral.Location = new System.Drawing.Point(258, 19);
            this.btnEditGeneral.Name = "btnEditGeneral";
            this.btnEditGeneral.Size = new System.Drawing.Size(120, 30);
            this.btnEditGeneral.TabIndex = 5;
            this.btnEditGeneral.Text = "Общие настройки";
            this.btnEditGeneral.UseVisualStyleBackColor = true;
            this.btnEditGeneral.Click += new System.EventHandler(this.btnEditGeneral_Click);
            // 
            // lblConfigName
            // 
            this.lblConfigName.AutoSize = true;
            this.lblConfigName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblConfigName.Location = new System.Drawing.Point(12, 55);
            this.lblConfigName.Name = "lblConfigName";
            this.lblConfigName.Size = new System.Drawing.Size(105, 20);
            this.lblConfigName.TabIndex = 6;
            this.lblConfigName.Text = "MyTemplate";
            // 
            // lblZonesCount
            // 
            this.lblZonesCount.AutoSize = true;
            this.lblZonesCount.Location = new System.Drawing.Point(6, 16);
            this.lblZonesCount.Name = "lblZonesCount";
            this.lblZonesCount.Size = new System.Drawing.Size(46, 13);
            this.lblZonesCount.TabIndex = 7;
            this.lblZonesCount.Text = "Зоны: 0";
            // 
            // lblBuildingsCount
            // 
            this.lblBuildingsCount.AutoSize = true;
            this.lblBuildingsCount.Location = new System.Drawing.Point(6, 38);
            this.lblBuildingsCount.Name = "lblBuildingsCount";
            this.lblBuildingsCount.Size = new System.Drawing.Size(56, 13);
            this.lblBuildingsCount.TabIndex = 8;
            this.lblBuildingsCount.Text = "Здания: 0";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnEditZones);
            this.groupBox1.Controls.Add(this.btnEditBuildings);
            this.groupBox1.Controls.Add(this.btnEditGeneral);
            this.groupBox1.Location = new System.Drawing.Point(12, 88);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(390, 60);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Редактирование";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblZonesCount);
            this.groupBox2.Controls.Add(this.lblBuildingsCount);
            this.groupBox2.Location = new System.Drawing.Point(12, 154);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(390, 60);
            this.groupBox2.TabIndex = 10;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Статистика";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(414, 231);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblConfigName);
            this.Controls.Add(this.btnSaveConfig);
            this.Controls.Add(this.btnLoadConfig);
            this.Controls.Add(this.btnNewConfig);
            this.Name = "Form1";
            this.Text = "Генератор конфигураций шаблонов";
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnNewConfig;
        private System.Windows.Forms.Button btnLoadConfig;
        private System.Windows.Forms.Button btnSaveConfig;
        private System.Windows.Forms.Button btnEditZones;
        private System.Windows.Forms.Button btnEditBuildings;
        private System.Windows.Forms.Button btnEditGeneral;
        private System.Windows.Forms.Label lblConfigName;
        private System.Windows.Forms.Label lblZonesCount;
        private System.Windows.Forms.Label lblBuildingsCount;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}