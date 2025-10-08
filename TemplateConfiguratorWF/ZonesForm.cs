using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace TemplateConfigGenerator
{
    public partial class ZonesForm : Form
    {
        public List<ZoneGenerationConfig> Zones { get; set; }

        public ZonesForm(List<ZoneGenerationConfig> zones)
        {
            InitializeComponent();
            Zones = zones ?? new List<ZoneGenerationConfig>();
            LoadZones();
        }

        private void LoadZones()
        {
            listBoxZones.Items.Clear();
            foreach (var zone in Zones)
            {
                listBoxZones.Items.Add($"Zone {zone.ZoneId} - {zone.TerrainType}");
            }
        }

        private void btnAddZone_Click(object sender, EventArgs e)
        {
            ZoneEditForm editForm = new ZoneEditForm(new ZoneGenerationConfig());
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                Zones.Add(editForm.Zone);
                LoadZones();
            }
        }

        private void btnEditZone_Click(object sender, EventArgs e)
        {
            if (listBoxZones.SelectedIndex >= 0)
            {
                ZoneEditForm editForm = new ZoneEditForm(Zones[listBoxZones.SelectedIndex]);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    Zones[listBoxZones.SelectedIndex] = editForm.Zone;
                    LoadZones();
                }
            }
        }

        private void btnDeleteZone_Click(object sender, EventArgs e)
        {
            if (listBoxZones.SelectedIndex >= 0)
            {
                Zones.RemoveAt(listBoxZones.SelectedIndex);
                LoadZones();
            }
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