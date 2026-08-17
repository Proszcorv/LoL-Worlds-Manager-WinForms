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
    public partial class PlayerAddForm : Form
    {
        ProszcorvContext context = new ProszcorvContext();
        public Player CreatedPlayer { get; set; }

        public PlayerAddForm()
        {
            InitializeComponent();
            teamBindingSource.DataSource = context.Teams.ToList();
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            bool ok = true;

            errorProvider1.Clear();

            if (string.IsNullOrEmpty(textBox1.Text))
            {
                errorProvider1.SetError(textBox1, "Hiányzik!");
                ok = false;
            }

            if (string.IsNullOrEmpty(textBox2.Text))
            {
                errorProvider1.SetError(textBox2, "Hiányzik!");
                ok = false;
            }

            if (!ok)
            {
                this.DialogResult = DialogResult.None;
                return;
            }

            CreatedPlayer = new Player
                {
                    Ign = textBox1.Text,
                    Role = textBox2.Text,
                    TeamFk = (int)comboBox1.SelectedValue
                };
            }



        }
    }

