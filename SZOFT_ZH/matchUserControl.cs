using ClosedXML.Excel;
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
    public partial class matchUserControl : UserControl
    {
        ProszcorvContext context = new ProszcorvContext();
        public matchUserControl()
        {
            InitializeComponent();
        }

        private void matchUserControl_Load(object sender, EventArgs e)
        {
            matchBindingSource.DataSource = context.Matches.ToList();
            teamBindingSource.DataSource = context.Teams.ToList();
        }

        private void matchBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            if (matchBindingSource.Current == null) return;
            var selectedMatch = (Match)matchBindingSource.Current;
            winnerBindingSource.DataSource = GetWinnerData(selectedMatch);
        }

        private List<Winner> GetWinnerData(Match selectedMatch)
        {
            if (string.IsNullOrEmpty(selectedMatch.Score)) return new List<Winner>();
            var pontok = selectedMatch.Score.Split('-');
            if (pontok.Length != 2) return new List<Winner>();

            int p1 = int.Parse(pontok[0].Trim());
            int p2 = int.Parse(pontok[1].Trim());

            int? winningTeamId = null;

            if (p1 > p2) winningTeamId = selectedMatch.Team1Fk;
            else if (p2 > p1) winningTeamId = selectedMatch.Team2Fk;

            if (winningTeamId != null)
            {
                var data = from x in context.Teams
                           where x.TeamSk == winningTeamId
                           select new Winner
                           {
                               Team = x.TeamCode,
                               Region = x.Region,
                               Score = selectedMatch.Score,
                               Stage = selectedMatch.Stage
                           };
                return data.ToList();
            }
            return new List<Winner>();
        }

        private void dataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = false;
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel Workbook|*.xlsx";
            sfd.FileName = "Matches_Export.xlsx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("Meccsek");

                        var headers = worksheet.Range("A1:D1");
                        headers.Style.Font.Bold = true;
                        headers.Style.Fill.BackgroundColor = XLColor.LightGray;

                        worksheet.Cell(1, 1).Value = "ID";
                        worksheet.Cell(1, 2).Value = "Dátum";
                        worksheet.Cell(1, 3).Value = "Szakasz";
                        worksheet.Cell(1, 4).Value = "Eredmény";

                        var list = context.Matches.ToList();
                        for (int i = 0; i < list.Count; i++)
                        {
                            worksheet.Cell(i + 2, 1).Value = list[i].MatchSk;
                            worksheet.Cell(i + 2, 2).Value = list[i].MatchDate.ToString();
                            worksheet.Cell(i + 2, 3).Value = list[i].Stage;
                            worksheet.Cell(i + 2, 4).Value = list[i].Score;
                        }

                        worksheet.Columns().AdjustToContents();
                        workbook.SaveAs(sfd.FileName);
                    }
                    MessageBox.Show("Kész!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hiba: " + ex.Message);
                }
            }
        }
    }
}
