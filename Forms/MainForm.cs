using Project.Entities;
using Project.Forms;

namespace Project
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Entities.Player MainPlayer = new Entities.Player("boss",1);
            InfoCharacter info = new InfoCharacter(MainPlayer);
            ShortInfoControl shortInfoControl = new ShortInfoControl(MainPlayer);
            panel5.Controls.Add(shortInfoControl);
            panel2.Controls.Add(info);

        }
    }
}
