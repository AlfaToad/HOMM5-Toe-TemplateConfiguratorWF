using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace TemplateConfigGenerator
{
    public partial class StartSpellsForm : Form
    {
        public StartSpellsConfig StartSpells { get; set; }

        public StartSpellsForm(StartSpellsConfig startSpells)
        {
            InitializeComponent();
            StartSpells = startSpells ?? new StartSpellsConfig();
            LoadData();
        }

        private void LoadData()
        {
            // Загрузка глобальных заклинаний
            listBoxGlobalSpells.Items.Clear();
            if (StartSpells.GlobalSpells != null)
            {
                foreach (var spell in StartSpells.GlobalSpells)
                {
                    listBoxGlobalSpells.Items.Add(spell.ToString());
                }
            }

            // Загрузка заклинаний по игрокам
            listBoxPlayerSpells.Items.Clear();
            if (StartSpells.SpellsByPlayers != null)
            {
                foreach (var playerSpell in StartSpells.SpellsByPlayers)
                {
                    listBoxPlayerSpells.Items.Add($"{playerSpell.PlayerType}: {string.Join(", ", playerSpell.Spells)}");
                }
            }

            // Загрузка заклинаний по расам
            listBoxRaceSpells.Items.Clear();
            if (StartSpells.SpellsByRaces != null)
            {
                foreach (var raceSpell in StartSpells.SpellsByRaces)
                {
                    listBoxRaceSpells.Items.Add($"{raceSpell.CastleType}: {string.Join(", ", raceSpell.Spells)}");
                }
            }

            // Загрузка заклинаний по героям
            listBoxHeroSpells.Items.Clear();
            if (StartSpells.SpellsByHeroes != null)
            {
                foreach (var heroSpell in StartSpells.SpellsByHeroes)
                {
                    listBoxHeroSpells.Items.Add($"{heroSpell.HeroType}: {string.Join(", ", heroSpell.Spells)}");
                }
            }
        }

        private void SaveData()
        {
            // Сохранение глобальных заклинаний
            StartSpells.GlobalSpells = new List<SpellType>();
            foreach (var item in listBoxGlobalSpells.Items)
            {
                if (Enum.TryParse(item.ToString(), out SpellType spell))
                {
                    StartSpells.GlobalSpells.Add(spell);
                }
            }

            // Сохранение заклинаний по игрокам
            StartSpells.SpellsByPlayers = new List<StartSpellsByPlayer>();
            foreach (var item in listBoxPlayerSpells.Items)
            {
                var parts = item.ToString().Split(':');
                if (parts.Length == 2 && Enum.TryParse(parts[0], out PlayerType playerType))
                {
                    var spells = new List<SpellType>();
                    var spellParts = parts[1].Split(',');
                    foreach (var spellPart in spellParts)
                    {
                        if (Enum.TryParse(spellPart.Trim(), out SpellType spell))
                        {
                            spells.Add(spell);
                        }
                    }
                    StartSpells.SpellsByPlayers.Add(new StartSpellsByPlayer
                    {
                        PlayerType = playerType,
                        Spells = spells
                    });
                }
            }

            // Аналогично для рас и героев
        }

        private void btnAddGlobalSpell_Click(object sender, EventArgs e)
        {
            // Диалог выбора заклинания
        }

        private void btnRemoveGlobalSpell_Click(object sender, EventArgs e)
        {
            if (listBoxGlobalSpells.SelectedIndex >= 0)
            {
                listBoxGlobalSpells.Items.RemoveAt(listBoxGlobalSpells.SelectedIndex);
            }
        }

        private void btnAddPlayerSpell_Click(object sender, EventArgs e)
        {
            // Диалог добавления заклинания для игрока
        }

        private void btnRemovePlayerSpell_Click(object sender, EventArgs e)
        {
            if (listBoxPlayerSpells.SelectedIndex >= 0)
            {
                listBoxPlayerSpells.Items.RemoveAt(listBoxPlayerSpells.SelectedIndex);
            }
        }

        private void btnAddRaceSpell_Click(object sender, EventArgs e)
        {
            // Диалог добавления заклинания для расы
        }

        private void btnRemoveRaceSpell_Click(object sender, EventArgs e)
        {
            if (listBoxRaceSpells.SelectedIndex >= 0)
            {
                listBoxRaceSpells.Items.RemoveAt(listBoxRaceSpells.SelectedIndex);
            }
        }

        private void btnAddHeroSpell_Click(object sender, EventArgs e)
        {
            // Диалог добавления заклинания для героя
        }

        private void btnRemoveHeroSpell_Click(object sender, EventArgs e)
        {
            if (listBoxHeroSpells.SelectedIndex >= 0)
            {
                listBoxHeroSpells.Items.RemoveAt(listBoxHeroSpells.SelectedIndex);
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