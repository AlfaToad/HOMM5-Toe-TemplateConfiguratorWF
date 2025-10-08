using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace TemplateConfigGenerator
{
    public partial class ResourceBuildingForm : Form
    {
        public ResourceBuildingConfig ResourceBuilding { get; set; }

        public ResourceBuildingForm(ResourceBuildingConfig resourceBuilding)
        {
            InitializeComponent();
            ResourceBuilding = resourceBuilding ?? new ResourceBuildingConfig();
            LoadData();
        }

        private void LoadData()
        {
            // Загрузка ресурсных конфигураций
            listBoxResources.Items.Clear();
            if (ResourceBuilding.ResourcesConfigs != null)
            {
                foreach (var resource in ResourceBuilding.ResourcesConfigs)
                {
                    string resourceStr = $"Дерево: {resource.Wood}, Руда: {resource.Ore}, Ртуть: {resource.Mercury}, Сера: {resource.Sulfur}, Кристалы: {resource.Crystals}, Самоцветы: {resource.Gems}, Золото: {resource.Gold}";
                    listBoxResources.Items.Add(resourceStr);
                }
            }
        }

        private void SaveData()
        {
            // Сохранение ресурсных конфигураций
            ResourceBuilding.ResourcesConfigs = new List<ResourcesConfig>();
            foreach (var item in listBoxResources.Items)
            {
                // Парсинг строки ресурсов (упрощенная реализация)
                var resources = new ResourcesConfig();
                ResourceBuilding.ResourcesConfigs.Add(resources);
            }
        }

        private void btnAddResource_Click(object sender, EventArgs e)
        {
            ResourcesForm form = new ResourcesForm(new ResourcesConfig());
            if (form.ShowDialog() == DialogResult.OK)
            {
                string resourceStr = $"Дерево: {form.ResourcesConfig.Wood}, Руда: {form.ResourcesConfig.Ore}, Ртуть: {form.ResourcesConfig.Mercury}, Сера: {form.ResourcesConfig.Sulfur}, Кристалы: {form.ResourcesConfig.Crystals}, Самоцветы: {form.ResourcesConfig.Gems}, Золото: {form.ResourcesConfig.Gold}";
                listBoxResources.Items.Add(resourceStr);
            }
        }

        private void btnRemoveResource_Click(object sender, EventArgs e)
        {
            if (listBoxResources.SelectedIndex >= 0)
            {
                listBoxResources.Items.RemoveAt(listBoxResources.SelectedIndex);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            SaveData();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}