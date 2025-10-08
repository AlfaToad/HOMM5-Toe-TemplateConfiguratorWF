using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace TemplateConfigGenerator
{
    public partial class BuildingsForm : Form
    {
        public List<CustomBuildingConfig> Buildings { get; set; }

        public BuildingsForm(List<CustomBuildingConfig> buildings)
        {
            InitializeComponent();
            Buildings = buildings ?? new List<CustomBuildingConfig>();
            LoadBuildings();
        }

        private void LoadBuildings()
        {
            listBoxBuildings.Items.Clear();
            foreach (var building in Buildings)
            {
                listBoxBuildings.Items.Add($"Building {building.Id} - {building.BuildingTexture}");
            }
        }

        private void btnAddBuilding_Click(object sender, EventArgs e)
        {
            BuildingEditForm editForm = new BuildingEditForm(new CustomBuildingConfig { Id = GetNextBuildingId() });
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                Buildings.Add(editForm.Building);
                LoadBuildings();
            }
        }

        private void btnEditBuilding_Click(object sender, EventArgs e)
        {
            if (listBoxBuildings.SelectedIndex >= 0)
            {
                BuildingEditForm editForm = new BuildingEditForm(Buildings[listBoxBuildings.SelectedIndex]);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    Buildings[listBoxBuildings.SelectedIndex] = editForm.Building;
                    LoadBuildings();
                }
            }
        }

        private void btnDeleteBuilding_Click(object sender, EventArgs e)
        {
            if (listBoxBuildings.SelectedIndex >= 0)
            {
                Buildings.RemoveAt(listBoxBuildings.SelectedIndex);
                LoadBuildings();
            }
        }

        private int GetNextBuildingId()
        {
            int maxId = 0;
            foreach (var building in Buildings)
            {
                if (building.Id > maxId)
                    maxId = building.Id;
            }
            return maxId + 1;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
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