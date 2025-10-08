using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace TemplateConfigGenerator
{
    public partial class BansForm : Form
    {
        public EntitiesBanModel Bans { get; set; }

        public BansForm(EntitiesBanModel bans)
        {
            InitializeComponent();
            Bans = bans ?? new EntitiesBanModel();
            LoadBans();
        }

        private void LoadBans()
        {
            // Загрузка банов героев
            listBoxBannedHeroes.Items.Clear();
            if (Bans.BannedHeroes != null)
            {
                foreach (var hero in Bans.BannedHeroes)
                {
                    listBoxBannedHeroes.Items.Add(hero.ToString());
                }
            }

            // Загрузка банов заклинаний
            listBoxBannedSpells.Items.Clear();
            if (Bans.BannedSpells != null)
            {
                foreach (var spell in Bans.BannedSpells)
                {
                    listBoxBannedSpells.Items.Add(spell.ToString());
                }
            }

            // Загрузка банов артефактов
            listBoxBannedArtifacts.Items.Clear();
            if (Bans.BannedArtifacts != null)
            {
                foreach (var artifact in Bans.BannedArtifacts)
                {
                    listBoxBannedArtifacts.Items.Add(artifact.ToString());
                }
            }

            // Загрузка бана мародерства
            checkBoxBanMaradeur.Checked = Bans.BanMaradeur ?? false;
        }

        private void SaveBans()
        {
            // Сохранение банов героев
            Bans.BannedHeroes = new List<HeroType>();
            foreach (var item in listBoxBannedHeroes.Items)
            {
                if (Enum.TryParse(item.ToString(), out HeroType hero))
                {
                    Bans.BannedHeroes.Add(hero);
                }
            }

            // Сохранение банов заклинаний
            Bans.BannedSpells = new List<SpellType>();
            foreach (var item in listBoxBannedSpells.Items)
            {
                if (Enum.TryParse(item.ToString(), out SpellType spell))
                {
                    Bans.BannedSpells.Add(spell);
                }
            }

            // Сохранение банов артефактов
            Bans.BannedArtifacts = new List<ArtifactType>();
            foreach (var item in listBoxBannedArtifacts.Items)
            {
                if (Enum.TryParse(item.ToString(), out ArtifactType artifact))
                {
                    Bans.BannedArtifacts.Add(artifact);
                }
            }

            // Сохранение бана мародерства
            Bans.BanMaradeur = checkBoxBanMaradeur.Checked;
        }

        private void btnAddHeroBan_Click(object sender, EventArgs e)
        {
            // Реализация добавления бана героя
            // (можно сделать выпадающий список или диалог выбора)
        }

        private void btnAddSpellBan_Click(object sender, EventArgs e)
        {
            // Реализация добавления бана заклинания
        }

        private void btnAddArtifactBan_Click(object sender, EventArgs e)
        {
            // Реализация добавления бана артефакта
        }

        private void btnRemoveHeroBan_Click(object sender, EventArgs e)
        {
            if (listBoxBannedHeroes.SelectedIndex >= 0)
            {
                listBoxBannedHeroes.Items.RemoveAt(listBoxBannedHeroes.SelectedIndex);
            }
        }

        private void btnRemoveSpellBan_Click(object sender, EventArgs e)
        {
            if (listBoxBannedSpells.SelectedIndex >= 0)
            {
                listBoxBannedSpells.Items.RemoveAt(listBoxBannedSpells.SelectedIndex);
            }
        }

        private void btnRemoveArtifactBan_Click(object sender, EventArgs e)
        {
            if (listBoxBannedArtifacts.SelectedIndex >= 0)
            {
                listBoxBannedArtifacts.Items.RemoveAt(listBoxBannedArtifacts.SelectedIndex);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            SaveBans();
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