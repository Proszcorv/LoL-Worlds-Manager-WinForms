using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SZOFT_ZH.Models;

namespace SZOFT_ZH
{
    public partial class playerUserControl : UserControl
    {
        ProszcorvContext context = new ProszcorvContext();
        public playerUserControl()
        {
            InitializeComponent();
        }

        private void playerUserControl_Load(object sender, EventArgs e)
        {
            playerBindingSource.DataSource = context.Players.ToList();
            teamBindingSource.DataSource = context.Teams.ToList();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            var playersFiltered = from x in context.Players
                                  where x.Ign!.Contains(textBox1.Text)
                                  select x;
            playerBindingSource.DataSource = playersFiltered.ToList();
        }

        private void delPlayerButton_Click(object sender, EventArgs e)
        {
            if (playerBindingSource.Current == null) return;

            if (MessageBox.Show("Are you sure you want to delete?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                var selectedPlayer = playerBindingSource.Current as Player;
                context.Players.Remove(selectedPlayer);

                try
                {
                    context.SaveChanges();
                    playerBindingSource.RemoveCurrent();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error on delete: " + ex.InnerException.Message);
                }
            }
        }

        private void addPlayerButton_Click(object sender, EventArgs e)
        {
            PlayerAddForm paf = new PlayerAddForm();
            if (paf.ShowDialog() == DialogResult.OK)
            {
                context.Players.Add(paf.CreatedPlayer);
                try
                {
                    context.SaveChanges();
                    playerBindingSource.DataSource = context.Players.ToList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error on save: " + ex.InnerException.Message);
                }
            }
        }
    }
}
