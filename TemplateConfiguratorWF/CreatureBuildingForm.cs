using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace TemplateConfigGenerator
{
    public partial class CreatureBuildingForm : Form
    {
        public CreatureBuildingConfig CreatureBuilding { get; set; }

        public CreatureBuildingForm(CreatureBuildingConfig creatureBuilding)
        {
            InitializeComponent();
            CreatureBuilding = creatureBuilding ?? new CreatureBuildingConfig();
            LoadData();
        }

        private void LoadData()
        {
            // Загрузка тиров
            listBoxTiers.Items.Clear();
            if (CreatureBuilding.TiersPool != null)
            {
                foreach (var tier in CreatureBuilding.TiersPool)
                {
                    listBoxTiers.Items.Add(tier.ToString());
                }
            }

            // Загрузка настроек
            chkNoGrades.Checked = CreatureBuilding.NoGrades ?? false;
            chkGrades.Checked = CreatureBuilding.Grades ?? false;
            chkNeutrals.Checked = CreatureBuilding.Neutrals ?? false;
            chkIsDwelling.Checked = CreatureBuilding.IsDwelling ?? false;

            // Загрузка множителей
            numCostMultiplier.Value = (decimal)(CreatureBuilding.CostMultiplier ?? 1.0);
            numResourcesMultiplier.Value = (decimal)(CreatureBuilding.ResourcesMultiplier ?? 1.0);
            numGrowMultiplier.Value = (decimal)(CreatureBuilding.GrowMultiplier ?? 1.0);

            // Загрузка существ
            listBoxCreatures.Items.Clear();
            if (CreatureBuilding.CreatureIds != null)
            {
                foreach (var creature in CreatureBuilding.CreatureIds)
                {
                    listBoxCreatures.Items.Add(creature);
                }
            }
        }

        private void SaveData()
        {
            // Сохранение тиров
            CreatureBuilding.TiersPool = new List<long>();
            foreach (var item in listBoxTiers.Items)
            {
                if (long.TryParse(item.ToString(), out long tier))
                {
                    CreatureBuilding.TiersPool.Add(tier);
                }
            }

            // Сохранение настроек
            CreatureBuilding.NoGrades = chkNoGrades.Checked;
            CreatureBuilding.Grades = chkGrades.Checked;
            CreatureBuilding.Neutrals = chkNeutrals.Checked;
            CreatureBuilding.IsDwelling = chkIsDwelling.Checked;

            // Сохранение множителей
            CreatureBuilding.CostMultiplier = (double)numCostMultiplier.Value;
            CreatureBuilding.ResourcesMultiplier = (double)numResourcesMultiplier.Value;
            CreatureBuilding.GrowMultiplier = (double)numGrowMultiplier.Value;

            // Сохранение существ
            CreatureBuilding.CreatureIds = new List<string>();
            foreach (var item in listBoxCreatures.Items)
            {
                CreatureBuilding.CreatureIds.Add(item.ToString());
            }
        }

        private void btnAddTier_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtTier.Text, out int tier))
            {
                listBoxTiers.Items.Add(tier);
                txtTier.Clear();
            }
        }

        private void btnRemoveTier_Click(object sender, EventArgs e)
        {
            if (listBoxTiers.SelectedIndex >= 0)
            {
                listBoxTiers.Items.RemoveAt(listBoxTiers.SelectedIndex);
            }
        }

        private void btnAddCreature_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtCreatureId.Text))
            {
                listBoxCreatures.Items.Add(txtCreatureId.Text);
                txtCreatureId.Clear();
            }
        }

        private void btnRemoveCreature_Click(object sender, EventArgs e)
        {
            if (listBoxCreatures.SelectedIndex >= 0)
            {
                listBoxCreatures.Items.RemoveAt(listBoxCreatures.SelectedIndex);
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