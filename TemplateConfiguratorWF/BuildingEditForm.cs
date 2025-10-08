using System;
using System.Windows.Forms;

namespace TemplateConfigGenerator
{
    public partial class BuildingEditForm : Form
    {
        public CustomBuildingConfig Building { get; set; }

        public BuildingEditForm(CustomBuildingConfig building)
        {
            InitializeComponent();
            Building = building ?? new CustomBuildingConfig();
            LoadData();
        }

        private void LoadData()
        {
            numId.Value = Building.Id;
            numValue.Value = Building.Value ?? 0;
            numGuardStrength.Value = Building.GuardStrenght ?? 0;
            cmbBuildingTexture.SelectedIndex = (int)Building.BuildingTexture;
            cmbRoadType.SelectedIndex = (int)Building.RoadType;
            cmbInteractionMessage.SelectedIndex = (int)Building.InteractionMessageType;
        }

        private void SaveData()
        {
            Building.Id = (int)numId.Value;
            Building.Value = (long)numValue.Value;
            Building.GuardStrenght = (long)numGuardStrength.Value;
            Building.BuildingTexture = (BuildingTextureConfig)cmbBuildingTexture.SelectedIndex;
            Building.RoadType = (RoadType)cmbRoadType.SelectedIndex;
            Building.InteractionMessageType = (BuildingInteractionMessage)cmbInteractionMessage.SelectedIndex;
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

        private void btnEditCreatureBuilding_Click(object sender, EventArgs e)
        {
            CreatureBuildingForm form = new CreatureBuildingForm(Building.CreatureBuilding);
            if (form.ShowDialog() == DialogResult.OK)
            {
                Building.CreatureBuilding = form.CreatureBuilding;
            }
        }

        private void btnEditPandoraBox_Click(object sender, EventArgs e)
        {
            PandoraBoxForm form = new PandoraBoxForm(Building.PandoraBox);
            if (form.ShowDialog() == DialogResult.OK)
            {
                Building.PandoraBox = form.PandoraBox;
            }
        }

        private void btnEditResourceGiver_Click(object sender, EventArgs e)
        {
            ResourceBuildingForm form = new ResourceBuildingForm(Building.ResourceGiver);
            if (form.ShowDialog() == DialogResult.OK)
            {
                Building.ResourceGiver = form.ResourceBuilding;
            }
        }
    }
}