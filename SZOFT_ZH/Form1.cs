namespace SZOFT_ZH
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void playerButton_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            playerUserControl pu = new playerUserControl();
            pu.Dock = DockStyle.Fill;
            panel1.Controls.Add(pu);
        }

        private void Form1_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                != DialogResult.Yes) e.Cancel = true;
        }

        private void teamButton_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            teamUserControl tu = new teamUserControl();
            tu.Dock = DockStyle.Fill;
            panel1.Controls.Add(tu);
        }

        private void matchButton_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            matchUserControl mu = new matchUserControl();
            mu.Dock = DockStyle.Fill;
            panel1.Controls.Add(mu);
        }
    }
}
