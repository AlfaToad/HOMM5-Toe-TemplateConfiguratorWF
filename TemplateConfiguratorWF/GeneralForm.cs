using System;
using System.Windows.Forms;

namespace TemplateConfigGenerator
{
    public partial class GeneralForm : Form
    {
        public TemplateGenerationConfig Config { get; set; }

        public GeneralForm(TemplateGenerationConfig config)
        {
            InitializeComponent();
            Config = config;
            LoadData();
        }

        private void LoadData()
        {
            txtTemplateName.Text = Config.TemplateName ?? "";
            numBaseArmyMultiplier.Value = Config.BaseArmyMultiplier.HasValue ? (decimal)Config.BaseArmyMultiplier.Value : 1.0m;

            if (Config.GeneralData != null)
            {
                numMine1Guard.Value = Config.GeneralData.Mine1LevelGuardLevel ?? 0;
                numMine2Guard.Value = Config.GeneralData.Mine2LevelGuardLevel ?? 0;
                numGoldMineGuard.Value = Config.GeneralData.MineGoldGuardLevel ?? 0;
            }
        }

        private void SaveData()
        {
            Config.TemplateName = txtTemplateName.Text;
            Config.BaseArmyMultiplier = (double)numBaseArmyMultiplier.Value;

            if (Config.GeneralData == null)
                Config.GeneralData = new GeneralData();

            Config.GeneralData.Mine1LevelGuardLevel = (int)numMine1Guard.Value;
            Config.GeneralData.Mine2LevelGuardLevel = (int)numMine2Guard.Value;
            Config.GeneralData.MineGoldGuardLevel = (int)numGoldMineGuard.Value;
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

        private void btnEditArmyMultipliers_Click(object sender, EventArgs e)
        {
            ArmyMultipliersForm form = new ArmyMultipliersForm(Config.ArmyMultipliers);
            if (form.ShowDialog() == DialogResult.OK)
            {
                Config.ArmyMultipliers = form.Multipliers;
            }
        }

        private void btnEditBans_Click(object sender, EventArgs e)
        {
            BansForm form = new BansForm(Config.EntitiesBanConfig);
            if (form.ShowDialog() == DialogResult.OK)
            {
                Config.EntitiesBanConfig = form.Bans;
            }
        }

        private void btnEditScriptFeatures_Click(object sender, EventArgs e)
        {
            ScriptFeaturesForm form = new ScriptFeaturesForm(Config.ScriptFeaturesConfig);
            if (form.ShowDialog() == DialogResult.OK)
            {
                Config.ScriptFeaturesConfig = form.ScriptFeatures;
            }
        }

        private void btnEditStartSpells_Click(object sender, EventArgs e)
        {
            StartSpellsForm form = new StartSpellsForm(Config.StartSpellsConfig);
            if (form.ShowDialog() == DialogResult.OK)
            {
                Config.StartSpellsConfig = form.StartSpells;
            }
        }

        private void btnEditZoneRandomization_Click(object sender, EventArgs e)
        {
            ZoneRandomizationForm form = new ZoneRandomizationForm(Config.ZoneRandomizationConfig);
            if (form.ShowDialog() == DialogResult.OK)
            {
                Config.ZoneRandomizationConfig = form.ZoneRandomization;
            }
        }
    }
}