using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace TemplateConfigGenerator
{
    public partial class ZoneRandomizationForm : Form
    {
        public ZoneRandomizationConfig ZoneRandomization { get; set; }

        public ZoneRandomizationForm(ZoneRandomizationConfig zoneRandomization)
        {
            InitializeComponent();
            ZoneRandomization = zoneRandomization ?? new ZoneRandomizationConfig();
            LoadData();
        }

        private void LoadData()
        {
            // Загрузка зон для замены
            listBoxZonesToSwap.Items.Clear();
            if (ZoneRandomization.ZonesToSwap != null)
            {
                foreach (var zoneArray in ZoneRandomization.ZonesToSwap)
                {
                    listBoxZonesToSwap.Items.Add(string.Join(", ", zoneArray.Values));
                }
            }

            // Загрузка зон для рандомизации
            listBoxZonesToRandomize.Items.Clear();
            if (ZoneRandomization.ZonesToRandomize != null)
            {
                foreach (var zoneId in ZoneRandomization.ZonesToRandomize)
                {
                    listBoxZonesToRandomize.Items.Add(zoneId.ToString());
                }
            }

            // Загрузка настройки симметричной замены
            chkSymmetricalSwap.Checked = ZoneRandomization.IsSymmetricalSwap ?? false;
        }

        private void SaveData()
        {
            // Сохранение зон для замены
            ZoneRandomization.ZonesToSwap = new List<IntArray>();
            foreach (var item in listBoxZonesToSwap.Items)
            {
                var zoneIds = item.ToString().Split(',');
                var intArray = new IntArray { Values = new List<int>() };
                foreach (var zoneId in zoneIds)
                {
                    if (int.TryParse(zoneId.Trim(), out int id))
                    {
                        intArray.Values.Add(id);
                    }
                }
                ZoneRandomization.ZonesToSwap.Add(intArray);
            }

            // Сохранение зон для рандомизации
            ZoneRandomization.ZonesToRandomize = new List<long>();
            foreach (var item in listBoxZonesToRandomize.Items)
            {
                if (long.TryParse(item.ToString(), out long zoneId))
                {
                    ZoneRandomization.ZonesToRandomize.Add(zoneId);
                }
            }

            // Сохранение настройки симметричной замены
            ZoneRandomization.IsSymmetricalSwap = chkSymmetricalSwap.Checked;
        }

        private void btnAddSwapZone_Click(object sender, EventArgs e)
        {
            string zoneIds = txtSwapZones.Text;
            if (!string.IsNullOrEmpty(zoneIds))
            {
                listBoxZonesToSwap.Items.Add(zoneIds);
                txtSwapZones.Clear();
            }
        }

        private void btnRemoveSwapZone_Click(object sender, EventArgs e)
        {
            if (listBoxZonesToSwap.SelectedIndex >= 0)
            {
                listBoxZonesToSwap.Items.RemoveAt(listBoxZonesToSwap.SelectedIndex);
            }
        }

        private void btnAddRandomizeZone_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtRandomizeZone.Text, out int zoneId))
            {
                listBoxZonesToRandomize.Items.Add(zoneId.ToString());
                txtRandomizeZone.Clear();
            }
        }

        private void btnRemoveRandomizeZone_Click(object sender, EventArgs e)
        {
            if (listBoxZonesToRandomize.SelectedIndex >= 0)
            {
                listBoxZonesToRandomize.Items.RemoveAt(listBoxZonesToRandomize.SelectedIndex);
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