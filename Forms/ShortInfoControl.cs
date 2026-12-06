using Project.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Project.Forms
{
    public partial class ShortInfoControl : UserControl
    {
        public ShortInfoControl(Player player)
        {
           
            InitializeComponent();
            NameCharacter.Text = $"{player.Name} ● LVL: {player.Level}";

        }
    }
}
