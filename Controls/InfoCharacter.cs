using Project.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;

namespace Project.Forms
{
    public partial class InfoCharacter : UserControl
    {
        public string name;
        public int lvl, mana, maxmana, hp, maxhp, gold, experience;
        private Player player;
        public void Health_ProgressBar(int hp)
        {
            if (hp > 50)
            {
                StatusHealth.ForeColor = Color.Green;
            }
            else if (hp < 50 && hp > 25)
            {
                StatusHealth.ForeColor = Color.Orange;
            }
            else
            {
                StatusHealth.ForeColor = Color.Red;
            }
            StatusHealth.Value = hp;
        }
        public InfoCharacter(Player player)
        {
            InitializeComponent();
            this.player = player;
            lvl = player.Level;
            mana = player.Mana;
            maxmana = player.MaxMana;
            hp = player.Health;
            maxhp = player.MaxHealth;
            gold = player.Gold;
            experience = player.Experience;
            ShowCurrentMana.Text = $"{mana}/{maxmana}";
            Health_ProgressBar(hp);
            CurrentLvL.Text = $"{lvl}/{player.LevelCup}";

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void InfoButton_Click(object sender, EventArgs e)
        {

            MessageBox.Show($"Имя: {player.Name}\nУровень: {player.Level}\nОпыт: {player.Experience}/{player.LevelCup}\nЗдоровье: {player.Health}/{player.MaxHealth}\nМана: {player.Mana}/{player.MaxMana}\nЗолото: {player.Gold}\n\nСила: {player.Strength}\nВыносливость: {player.Endurance}\nЛовкость: {player.Agility}\nИнтеллект: {player.Intelligence}\nШанс крита: {player.CriticalChance}%", "Информация о персонаже", MessageBoxButtons.OK);
        }
    }
}
