using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Project.Controls
{
    public partial class ActionPanelControl : UserControl
    {
        public ActionPanelControl()
        {
            InitializeComponent();
        }

        private void ShopButtonOpen_Click(object sender, EventArgs e)
        {
            Forms.ShopForm shopForm = new Forms.ShopForm();
            shopForm.Show();
            
        }
    }
}
