using System;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Xml;

namespace TemplateConfigGenerator
{
    public partial class Form1 : Form
    {
        private TemplateGenerationConfig currentConfig;

        public Form1()
        {
            InitializeComponent();
            currentConfig = new TemplateGenerationConfig();
            InitializeData();
        }

        private void InitializeData()
        {
            // Инициализация значений по умолчанию
            currentConfig.TemplateName = "MyTemplate";
            currentConfig.Zones = new List<ZoneGenerationConfig>();
            currentConfig.Connections = new List<ConnectionModel>();
            currentConfig.TerrainConfig = new List<TerrainConfig>();
            currentConfig.FactionTerrainConfigs = new Dictionary<string, FactionTerrainConfig>();
            currentConfig.StartBuildingConfigs = new List<StartBuildingConfig>();
            currentConfig.SpecificCastlesStartBuildings = new List<SpecificCastleBuildingConfig>();
            currentConfig.GeneralData = new GeneralData();
            currentConfig.ArmyMultipliers = new Dictionary<string, double>();
            currentConfig.ScriptFeaturesConfig = new ScriptFeaturesConfig();
            currentConfig.EntitiesBanConfig = new EntitiesBanModel();
            currentConfig.StartSpellsConfig = new StartSpellsConfig();
            currentConfig.CustomBuildingConfigs = new List<CustomBuildingConfig>();
            currentConfig.ZoneRandomizationConfig = new ZoneRandomizationConfig();
        }

        private void btnNewConfig_Click(object sender, EventArgs e)
        {
            currentConfig = new TemplateGenerationConfig();
            InitializeData();
            UpdateUI();
            MessageBox.Show("Новая конфигурация создана");
        }

        private void btnLoadConfig_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string json = File.ReadAllText(openFileDialog.FileName);
                        currentConfig = JsonConvert.DeserializeObject<TemplateGenerationConfig>(json);
                        UpdateUI();
                        MessageBox.Show("Конфигурация загружена успешно");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка загрузки: {ex.Message}");
                    }
                }
            }
        }

        private void btnSaveConfig_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string json = JsonConvert.SerializeObject(currentConfig, Newtonsoft.Json.Formatting.Indented);
                        File.WriteAllText(saveFileDialog.FileName, json);
                        MessageBox.Show("Конфигурация сохранена успешно");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка сохранения: {ex.Message}");
                    }
                }
            }
        }

        private void btnEditZones_Click(object sender, EventArgs e)
        {
            ZonesForm zonesForm = new ZonesForm(currentConfig.Zones);
            if (zonesForm.ShowDialog() == DialogResult.OK)
            {
                currentConfig.Zones = zonesForm.Zones;
            }
        }

        private void btnEditBuildings_Click(object sender, EventArgs e)
        {
            BuildingsForm buildingsForm = new BuildingsForm(currentConfig.CustomBuildingConfigs);
            if (buildingsForm.ShowDialog() == DialogResult.OK)
            {
                currentConfig.CustomBuildingConfigs = buildingsForm.Buildings;
            }
        }

        private void btnEditGeneral_Click(object sender, EventArgs e)
        {
            GeneralForm generalForm = new GeneralForm(currentConfig);
            if (generalForm.ShowDialog() == DialogResult.OK)
            {
                // Обновление общих настроек
            }
        }

        private void UpdateUI()
        {
            lblConfigName.Text = currentConfig.TemplateName;
            lblZonesCount.Text = $"Зоны: {currentConfig.Zones?.Count ?? 0}";
            lblBuildingsCount.Text = $"Здания: {currentConfig.CustomBuildingConfigs?.Count ?? 0}";
        }
    }
}