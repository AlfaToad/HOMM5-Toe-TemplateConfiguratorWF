using System;
using System.Windows.Forms;

namespace TemplateConfigGenerator
{
    public partial class ZoneEditForm : Form
    {
        public ZoneGenerationConfig Zone { get; set; }

        public ZoneEditForm(ZoneGenerationConfig zone)
        {
            InitializeComponent();
            Zone = zone ?? new ZoneGenerationConfig();
            LoadData();
        }

        private void LoadData()
        {
            // Основные настройки
            numZoneId.Value = Zone.ZoneId;
            cmbTerrainType.SelectedIndex = (int)Zone.TerrainType;
            numMirrorZoneId.Value = Zone.MirrorZoneId ?? 0;
            chkTown.Checked = Zone.Town ?? false;
            chkRemoveZone.Checked = Zone.RemoveZone ?? false;

            // Размер и точки
            LoadIntValueConfig(Zone.Size, numSizeMin, numSizeMax);
            LoadIntValueConfig(Zone.ShopPoints, numShopPointsMin, numShopPointsMax);
            LoadIntValueConfig(Zone.ShrinePoints, numShrinePointsMin, numShrinePointsMax);
            LoadIntValueConfig(Zone.TreasureBuildingPoints, numTreasureBuildingPointsMin, numTreasureBuildingPointsMax);

            // Плотности
            LoadIntValueConfig(Zone.UpgBuildingsDensity, numUpgBuildingsMin, numUpgBuildingsMax);
            LoadIntValueConfig(Zone.TreasureDensity, numTreasureMin, numTreasureMax);
            LoadIntValueConfig(Zone.TreasureChestDensity, numTreasureChestMin, numTreasureChestMax);
            LoadIntValueConfig(Zone.LuckMoralBuildingsDensity, numLuckMoralMin, numLuckMoralMax);
            LoadIntValueConfig(Zone.ResourceBuildingsDensity, numResourceBuildingsMin, numResourceBuildingsMax);

            // Количества
            LoadIntValueConfig(Zone.Prisons, numPrisonsMin, numPrisonsMax);
            LoadIntValueConfig(Zone.Taverns, numTavernsMin, numTavernsMax);
            LoadIntValueConfig(Zone.TradingPosts, numTradingPostsMin, numTradingPostsMax);
            LoadIntValueConfig(Zone.HillForts, numHillFortsMin, numHillFortsMax);
            LoadIntValueConfig(Zone.SpellMentors, numSpellMentorsMin, numSpellMentorsMax);

            // Координаты
            LoadIntValueConfig(Zone.ZoneStartPointX, numZoneStartXMin, numZoneStartXMax);
            LoadIntValueConfig(Zone.ZoneStartPointY, numZoneStartYMin, numZoneStartYMax);
            LoadIntValueConfig(Zone.MainTownStartPointX, numTownStartXMin, numTownStartXMax);
            LoadIntValueConfig(Zone.MainTownStartPointY, numTownStartYMin, numTownStartYMax);

            // Прочие настройки
            numMainTownRotation.Value = Zone.MainTownRotationDirection?.MinValue ?? 0;
            chkTreasureScaling.Checked = Zone.TreasureBlocksScalingFromTownDist ?? false;
            LoadIntValueConfig(Zone.DistBetweenTreasureBlocks, numDistBlocksMin, numDistBlocksMax);
            LoadIntValueConfig(Zone.TownGuardStrenght, numTownGuardMin, numTownGuardMax);
        }

        private void LoadIntValueConfig(IntValueConfig config, NumericUpDown minControl, NumericUpDown maxControl)
        {
            if (config != null)
            {
                minControl.Value = config.MinValue ?? 0;
                maxControl.Value = config.MaxValue ?? 0;
            }
        }

        private void SaveData()
        {
            // Основные настройки
            Zone.ZoneId = (int)numZoneId.Value;
            Zone.TerrainType = (TerrainType)cmbTerrainType.SelectedIndex;
            Zone.MirrorZoneId = (int)numMirrorZoneId.Value;
            Zone.Town = chkTown.Checked;
            Zone.RemoveZone = chkRemoveZone.Checked;

            // Размер и точки
            Zone.Size = SaveIntValueConfig(numSizeMin, numSizeMax);
            Zone.ShopPoints = SaveIntValueConfig(numShopPointsMin, numShopPointsMax);
            Zone.ShrinePoints = SaveIntValueConfig(numShrinePointsMin, numShrinePointsMax);
            Zone.TreasureBuildingPoints = SaveIntValueConfig(numTreasureBuildingPointsMin, numTreasureBuildingPointsMax);

            // Плотности
            Zone.UpgBuildingsDensity = SaveIntValueConfig(numUpgBuildingsMin, numUpgBuildingsMax);
            Zone.TreasureDensity = SaveIntValueConfig(numTreasureMin, numTreasureMax);
            Zone.TreasureChestDensity = SaveIntValueConfig(numTreasureChestMin, numTreasureChestMax);
            Zone.LuckMoralBuildingsDensity = SaveIntValueConfig(numLuckMoralMin, numLuckMoralMax);
            Zone.ResourceBuildingsDensity = SaveIntValueConfig(numResourceBuildingsMin, numResourceBuildingsMax);

            // Количества
            Zone.Prisons = SaveIntValueConfig(numPrisonsMin, numPrisonsMax);
            Zone.Taverns = SaveIntValueConfig(numTavernsMin, numTavernsMax);
            Zone.TradingPosts = SaveIntValueConfig(numTradingPostsMin, numTradingPostsMax);
            Zone.HillForts = SaveIntValueConfig(numHillFortsMin, numHillFortsMax);
            Zone.SpellMentors = SaveIntValueConfig(numSpellMentorsMin, numSpellMentorsMax);

            // Координаты
            Zone.ZoneStartPointX = SaveIntValueConfig(numZoneStartXMin, numZoneStartXMax);
            Zone.ZoneStartPointY = SaveIntValueConfig(numZoneStartYMin, numZoneStartYMax);
            Zone.MainTownStartPointX = SaveIntValueConfig(numTownStartXMin, numTownStartXMax);
            Zone.MainTownStartPointY = SaveIntValueConfig(numTownStartYMin, numTownStartYMax);

            // Прочие настройки
            Zone.MainTownRotationDirection = new IntValueConfig { MinValue = (int)numMainTownRotation.Value };
            Zone.TreasureBlocksScalingFromTownDist = chkTreasureScaling.Checked;
            Zone.DistBetweenTreasureBlocks = SaveIntValueConfig(numDistBlocksMin, numDistBlocksMax);
            Zone.TownGuardStrenght = SaveIntValueConfig(numTownGuardMin, numTownGuardMax);
        }

        private IntValueConfig SaveIntValueConfig(NumericUpDown minControl, NumericUpDown maxControl)
        {
            return new IntValueConfig
            {
                MinValue = (int)minControl.Value,
                MaxValue = (int)maxControl.Value
            };
        }

        private void btnEditDwellings_Click(object sender, EventArgs e)
        {
            DwellingForm form = new DwellingForm(Zone.DwellingGenerationConfig);
            if (form.ShowDialog() == DialogResult.OK)
            {
                Zone.DwellingGenerationConfig = form.DwellingConfig;
            }
        }

        private void btnEditMines_Click(object sender, EventArgs e)
        {
            ResourcesForm form = new ResourcesForm(Zone.MineGenerationConfig);
            if (form.ShowDialog() == DialogResult.OK)
            {
                Zone.MineGenerationConfig = form.ResourcesConfig;
            }
        }

        private void btnEditAdditionalObjects_Click(object sender, EventArgs e)
        {
            AdditionalObjectsForm form = new AdditionalObjectsForm(Zone.AdditionalMapObjectConfig);
            if (form.ShowDialog() == DialogResult.OK)
            {
                Zone.AdditionalMapObjectConfig = form.AdditionalObjects;
            }
        }

        private void btnEditAbandonedMines_Click(object sender, EventArgs e)
        {
            IntValueForm form = new IntValueForm(Zone.AbandonedMines, "Заброшенные шахты");
            if (form.ShowDialog() == DialogResult.OK)
            {
                Zone.AbandonedMines = form.IntValueConfig;
            }
        }

        private void btnEditTreasureValue_Click(object sender, EventArgs e)
        {
            IntValueForm form = new IntValueForm(Zone.TreasureBlocksTotalValue, "Общая ценность сокровищ");
            if (form.ShowDialog() == DialogResult.OK)
            {
                Zone.TreasureBlocksTotalValue = form.IntValueConfig;
            }
        }

        private void btnEditDenOfThieves_Click(object sender, EventArgs e)
        {
            IntValueForm form = new IntValueForm(Zone.DenOfThieves, "Логова воров");
            if (form.ShowDialog() == DialogResult.OK)
            {
                Zone.DenOfThieves = form.IntValueConfig;
            }
        }

        private void btnEditObservatory_Click(object sender, EventArgs e)
        {
            IntValueForm form = new IntValueForm(Zone.RedwoodObservatoryDensity, "Плотность обсерваторий");
            if (form.ShowDialog() == DialogResult.OK)
            {
                Zone.RedwoodObservatoryDensity = form.IntValueConfig;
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