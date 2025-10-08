using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Xml.Linq;

namespace TemplateConfigGenerator
{
    public partial class PandoraBoxForm : Form
    {
        public PandoraBoxConfig PandoraBox { get; set; }

        public PandoraBoxForm(PandoraBoxConfig pandoraBox)
        {
            InitializeComponent();
            PandoraBox = pandoraBox ?? new PandoraBoxConfig();
            LoadData();
        }

        private void LoadData()
        {
            // Загрузка золота
            listBoxGold.Items.Clear();
            if (PandoraBox.GoldAmount != null)
            {
                foreach (var gold in PandoraBox.GoldAmount)
                {
                    listBoxGold.Items.Add(gold.ToString());
                }
            }

            // Загрузка опыта
            listBoxExp.Items.Clear();
            if (PandoraBox.ExpAmount != null)
            {
                foreach (var exp in PandoraBox.ExpAmount)
                {
                    listBoxExp.Items.Add(exp.ToString());
                }
            }

            // Загрузка ресурсов
            listBoxResources.Items.Clear();
            if (PandoraBox.Resources != null)
            {
                foreach (var resource in PandoraBox.Resources)
                {
                    string resourceStr = $"Дерево: {resource.Wood}, Руда: {resource.Ore}, Ртуть: {resource.Mercury}, Сера: {resource.Sulfur}, Кристалы: {resource.Crystals}, Самоцветы: {resource.Gems}, Золото: {resource.Gold}";
                    listBoxResources.Items.Add(resourceStr);
                }
            }
        }

        private void SaveData()
        {
            // Сохранение золота
            PandoraBox.GoldAmount = new List<long>();
            foreach (var item in listBoxGold.Items)
            {
                if (long.TryParse(item.ToString(), out long gold))
                {
                    PandoraBox.GoldAmount.Add(gold);
                }
            }

            // Сохранение опыта
            PandoraBox.ExpAmount = new List<long>();
            foreach (var item in listBoxExp.Items)
            {
                if (long.TryParse(item.ToString(), out long exp))
                {
                    PandoraBox.ExpAmount.Add(exp);
                }
            }

            // Сохранение ресурсов
            PandoraBox.Resources = new List<ResourcesConfig>();
            foreach (var item in listBoxResources.Items)
            {
                // Парсинг строки ресурсов (упрощенная реализация)
                var resources = new ResourcesConfig();
                PandoraBox.Resources.Add(resources);
            }
        }

        private void btnAddGold_Click(object sender, EventArgs e)
        {
            if (long.TryParse(txtGold.Text, out long gold))
            {
                listBoxGold.Items.Add(gold);
                txtGold.Clear();
            }
        }

        private void btnRemoveGold_Click(object sender, EventArgs e)
        {
            if (listBoxGold.SelectedIndex >= 0)
            {
                listBoxGold.Items.RemoveAt(listBoxGold.SelectedIndex);
            }
        }

        private void btnAddExp_Click(object sender, EventArgs e)
        {
            if (long.TryParse(txtExp.Text, out long exp))
            {
                listBoxExp.Items.Add(exp);
                txtExp.Clear();
            }
        }

        private void btnRemoveExp_Click(object sender, EventArgs e)
        {
            if (listBoxExp.SelectedIndex >= 0)
            {
                listBoxExp.Items.RemoveAt(listBoxExp.SelectedIndex);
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

        private void btnEditArtifacts_Click(object sender, EventArgs e)
        {
            PandoraArtifactsForm form = new PandoraArtifactsForm(PandoraBox.Artifacts);
            if (form.ShowDialog() == DialogResult.OK)
            {
                PandoraBox.Artifacts = form.Artifacts;
            }
        }

        private void btnEditCreatures_Click(object sender, EventArgs e)
        {
            PandoraCreaturesForm form = new PandoraCreaturesForm(PandoraBox.PandoraCreatureConfig);
            if (form.ShowDialog() == DialogResult.OK)
            {
                PandoraBox.PandoraCreatureConfig = form.Creatures;
            }
        }

        private void btnEditSpells_Click(object sender, EventArgs e)
        {
            PandoraSpellsForm form = new PandoraSpellsForm(PandoraBox.Spells);
            if (form.ShowDialog() == DialogResult.OK)
            {
                PandoraBox.Spells = form.Spells;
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