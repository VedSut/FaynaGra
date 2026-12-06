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
        public int lvl,mana,maxmana,hp,maxhp,gold,experience;
        public void Health_ProgressBar(int hp)
        {
            if (hp > 50)
            {
                StatusHealth.ForeColor = Color.Green;
            }
            else if (hp < 50 && hp > 25)
            {
                StatusHealth.ForeColor = Color.Orange;
            } else
            {
                StatusHealth.ForeColor = Color.Red;
            }
            StatusHealth.Value = hp;
        }
        public InfoCharacter(Player player)
        {
            InitializeComponent();
            lvl = player.Level;
            mana = player.Mana;
            maxmana = player.MaxMana;
            hp = player.Health;
            maxhp = player.MaxHealth;
            gold = player.Gold;
            experience = player.Experience;
            ShowCurrentMana.Text = $"{mana}/{maxmana}";
            Health_ProgressBar(hp);
     
        }
        

    }
}
