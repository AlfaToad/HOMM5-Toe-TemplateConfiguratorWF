using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace TemplateConfigGenerator
{
    public partial class ScriptFeaturesForm : Form
    {
        public ScriptFeaturesConfig ScriptFeatures { get; set; }

        public ScriptFeaturesForm(ScriptFeaturesConfig scriptFeatures)
        {
            InitializeComponent();
            ScriptFeatures = scriptFeatures ?? new ScriptFeaturesConfig();
            LoadData();
        }

        private void LoadData()
        {
            // Загрузка данных захвата замка
            if (ScriptFeatures.CastleCaptureProps != null)
            {
                numCastleX.Value = ScriptFeatures.CastleCaptureProps.CoordinateX;
                numCastleY.Value = ScriptFeatures.CastleCaptureProps.CoordinateY;
                numCastleSearchRadius.Value = ScriptFeatures.CastleCaptureProps.SearchRadius ?? 10;
                numEventTimer.Value = ScriptFeatures.CastleCaptureProps.EventTimer;
                chkDisableFortifications.Checked = ScriptFeatures.CastleCaptureProps.DisableFortifications ?? false;
                chkForcedFinalBattle.Checked = ScriptFeatures.CastleCaptureProps.IsForcedFinalBattle;
            }

            // Загрузка данных перестройки ГМа
            if (ScriptFeatures.GMRebuildProps != null)
            {
                numMinGMLevel.Value = ScriptFeatures.GMRebuildProps.MinimalGMLevel;
                numMinWarCriesLevel.Value = ScriptFeatures.GMRebuildProps.MinimalWarCriesLevel;

                if (ScriptFeatures.GMRebuildProps.RebuildCost != null)
                {
                    numWoodCost.Value = ScriptFeatures.GMRebuildProps.RebuildCost.Wood ?? 0;
                    numOreCost.Value = ScriptFeatures.GMRebuildProps.RebuildCost.Ore ?? 0;
                    numMercuryCost.Value = ScriptFeatures.GMRebuildProps.RebuildCost.Mercury ?? 0;
                    numSulfurCost.Value = ScriptFeatures.GMRebuildProps.RebuildCost.Sulfur ?? 0;
                    numGemsCost.Value = ScriptFeatures.GMRebuildProps.RebuildCost.Gem ?? 0;
                    numCrystalCost.Value = ScriptFeatures.GMRebuildProps.RebuildCost.Crystal ?? 0;
                    numGoldCost.Value = ScriptFeatures.GMRebuildProps.RebuildCost.Gold ?? 0;
                }
            }

            // Загрузка отключенных зданий
            listBoxDisabledBuildings.Items.Clear();
            if (ScriptFeatures.GloballyDisabledBuildingsProps?.Buildings != null)
            {
                foreach (var building in ScriptFeatures.GloballyDisabledBuildingsProps.Buildings)
                {
                    listBoxDisabledBuildings.Items.Add(building.ToString());
                }
            }

            // Загрузка финальных битв
            listBoxFinalBattles.Items.Clear();
            if (ScriptFeatures.ForcedFinalBattleProps != null)
            {
                foreach (var battle in ScriptFeatures.ForcedFinalBattleProps)
                {
                    listBoxFinalBattles.Items.Add($"Неделя {battle.Week}, День {battle.Day}");
                }
            }

            // Загрузка дополнительных замков
            listBoxAdditionalCastles.Items.Clear();
            if (ScriptFeatures.AdditionalStartCastles != null)
            {
                foreach (var castle in ScriptFeatures.AdditionalStartCastles)
                {
                    listBoxAdditionalCastles.Items.Add($"({castle.StartCoordinateX},{castle.StartCoordinateY}) -> ({castle.TargetCoordinateX},{castle.TargetCoordinateY})");
                }
            }
        }

        private void SaveData()
        {
            // Сохранение захвата замка
            if (ScriptFeatures.CastleCaptureProps == null)
                ScriptFeatures.CastleCaptureProps = new CastleCaptureModel();

            ScriptFeatures.CastleCaptureProps.CoordinateX = (long)numCastleX.Value;
            ScriptFeatures.CastleCaptureProps.CoordinateY = (long)numCastleY.Value;
            ScriptFeatures.CastleCaptureProps.SearchRadius = (int)numCastleSearchRadius.Value;
            ScriptFeatures.CastleCaptureProps.EventTimer = (long)numEventTimer.Value;
            ScriptFeatures.CastleCaptureProps.DisableFortifications = chkDisableFortifications.Checked;
            ScriptFeatures.CastleCaptureProps.IsForcedFinalBattle = chkForcedFinalBattle.Checked;

            // Сохранение перестройки ГМа
            if (ScriptFeatures.GMRebuildProps == null)
                ScriptFeatures.GMRebuildProps = new GMRebuildModel();

            ScriptFeatures.GMRebuildProps.MinimalGMLevel = (long)numMinGMLevel.Value;
            ScriptFeatures.GMRebuildProps.MinimalWarCriesLevel = (long)numMinWarCriesLevel.Value;

            if (ScriptFeatures.GMRebuildProps.RebuildCost == null)
                ScriptFeatures.GMRebuildProps.RebuildCost = new ResourcesModel();

            ScriptFeatures.GMRebuildProps.RebuildCost.Wood = (long)numWoodCost.Value;
            ScriptFeatures.GMRebuildProps.RebuildCost.Ore = (long)numOreCost.Value;
            ScriptFeatures.GMRebuildProps.RebuildCost.Mercury = (long)numMercuryCost.Value;
            ScriptFeatures.GMRebuildProps.RebuildCost.Sulfur = (long)numSulfurCost.Value;
            ScriptFeatures.GMRebuildProps.RebuildCost.Gem = (long)numGemsCost.Value;
            ScriptFeatures.GMRebuildProps.RebuildCost.Crystal = (long)numCrystalCost.Value;
            ScriptFeatures.GMRebuildProps.RebuildCost.Gold = (long)numGoldCost.Value;

            // Сохранение отключенных зданий
            if (ScriptFeatures.GloballyDisabledBuildingsProps == null)
                ScriptFeatures.GloballyDisabledBuildingsProps = new GloballyDisabledBuildingsModel();

            ScriptFeatures.GloballyDisabledBuildingsProps.Buildings = new List<BuildingType>();
            foreach (var item in listBoxDisabledBuildings.Items)
            {
                if (Enum.TryParse(item.ToString(), out BuildingType building))
                {
                    ScriptFeatures.GloballyDisabledBuildingsProps.Buildings.Add(building);
                }
            }

            // Сохранение финальных битв
            ScriptFeatures.ForcedFinalBattleProps = new List<ForcedFinalBattleModel>();
            foreach (var item in listBoxFinalBattles.Items)
            {
                var parts = item.ToString().Split(',');
                if (parts.Length == 2 &&
                    int.TryParse(parts[0].Replace("Неделя ", ""), out int week) &&
                    int.TryParse(parts[1].Replace("День ", ""), out int day))
                {
                    ScriptFeatures.ForcedFinalBattleProps.Add(new ForcedFinalBattleModel
                    {
                        Week = week,
                        Day = day
                    });
                }
            }

            // Сохранение дополнительных замков
            ScriptFeatures.AdditionalStartCastles = new List<AdditionalStartCastle>();
            foreach (var item in listBoxAdditionalCastles.Items)
            {
                // Парсинг строки формата "(X,Y) -> (X,Y)"
                // Реализация парсинга координат
            }
        }

        private void btnAddDisabledBuilding_Click(object sender, EventArgs e)
        {
            // Диалог выбора здания для бана
        }

        private void btnRemoveDisabledBuilding_Click(object sender, EventArgs e)
        {
            if (listBoxDisabledBuildings.SelectedIndex >= 0)
            {
                listBoxDisabledBuildings.Items.RemoveAt(listBoxDisabledBuildings.SelectedIndex);
            }
        }

        private void btnAddFinalBattle_Click(object sender, EventArgs e)
        {
            int week = (int)numFinalBattleWeek.Value;
            int day = (int)numFinalBattleDay.Value;
            listBoxFinalBattles.Items.Add($"Неделя {week}, День {day}");
        }

        private void btnRemoveFinalBattle_Click(object sender, EventArgs e)
        {
            if (listBoxFinalBattles.SelectedIndex >= 0)
            {
                listBoxFinalBattles.Items.RemoveAt(listBoxFinalBattles.SelectedIndex);
            }
        }

        private void btnAddAdditionalCastle_Click(object sender, EventArgs e)
        {
            long startX = (long)numStartCastleX.Value;
            long startY = (long)numStartCastleY.Value;
            long targetX = (long)numTargetCastleX.Value;
            long targetY = (long)numTargetCastleY.Value;
            listBoxAdditionalCastles.Items.Add($"({startX},{startY}) -> ({targetX},{targetY})");
        }

        private void btnRemoveAdditionalCastle_Click(object sender, EventArgs e)
        {
            if (listBoxAdditionalCastles.SelectedIndex >= 0)
            {
                listBoxAdditionalCastles.Items.RemoveAt(listBoxAdditionalCastles.SelectedIndex);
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