using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace TemplateConfigGenerator
{
    public partial class ArmyMultipliersForm : Form
    {
        public Dictionary<string, double> Multipliers { get; set; }

        public ArmyMultipliersForm(Dictionary<string, double> multipliers)
        {
            InitializeComponent();
            Multipliers = multipliers ?? new Dictionary<string, double>();
            LoadMultipliers();
        }

        private void LoadMultipliers()
        {
            dataGridViewMultipliers.Rows.Clear();

            // Стандартные фракции
            string[] factions = { "Humans", "Inferno", "Necropolis", "Elves", "Liga", "Mages", "Dwarfs", "Horde" };

            foreach (var faction in factions)
            {
                double value = Multipliers.ContainsKey(faction) ? Multipliers[faction] : 1.0;
                dataGridViewMultipliers.Rows.Add(faction, value);
            }
        }

        private void SaveMultipliers()
        {
            Multipliers.Clear();
            foreach (DataGridViewRow row in dataGridViewMultipliers.Rows)
            {
                if (row.Cells[0].Value != null && row.Cells[1].Value != null)
                {
                    string faction = row.Cells[0].Value.ToString();
                    double multiplier = Convert.ToDouble(row.Cells[1].Value);
                    Multipliers[faction] = multiplier;
                }
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            SaveMultipliers();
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