using Microsoft.EntityFrameworkCore;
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
    public partial class teamUserControl : UserControl
    {
        ProszcorvContext context = new ProszcorvContext();
        public teamUserControl()
        {
            InitializeComponent();
        }

        private void teamUserControl_Load(object sender, EventArgs e)
        {
            teamBindingSource.DataSource = context.Teams.ToList();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            var teamsFiltered = from x in context.Teams
                                where x.TeamCode!.Contains(textBox1.Text)
                                select x;

            teamBindingSource.DataSource = teamsFiltered.ToList();
        }
    }
}
