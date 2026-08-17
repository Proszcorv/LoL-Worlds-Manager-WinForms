namespace SZOFT_ZH
{
    partial class matchUserControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dataGridView1 = new DataGridView();
            matchSkDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn1 = new DataGridViewComboBoxColumn();
            teamBindingSource = new BindingSource(components);
            team2FkDataGridViewTextBoxColumn = new DataGridViewComboBoxColumn();
            scoreDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            stageDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            matchDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            matchBindingSource = new BindingSource(components);
            dataGridView2 = new DataGridView();
            Team = new DataGridViewTextBoxColumn();
            Region = new DataGridViewTextBoxColumn();
            scoreDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            stageDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            winnerBindingSource = new BindingSource(components);
            label1 = new Label();
            btnExport = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)teamBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)matchBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)winnerBindingSource).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { matchSkDataGridViewTextBoxColumn, dataGridViewTextBoxColumn1, team2FkDataGridViewTextBoxColumn, scoreDataGridViewTextBoxColumn, stageDataGridViewTextBoxColumn, matchDateDataGridViewTextBoxColumn });
            dataGridView1.DataSource = matchBindingSource;
            dataGridView1.Location = new Point(0, 126);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(538, 297);
            dataGridView1.TabIndex = 0;
            dataGridView1.DataError += dataGridView1_DataError;
            // 
            // matchSkDataGridViewTextBoxColumn
            // 
            matchSkDataGridViewTextBoxColumn.DataPropertyName = "MatchSk";
            matchSkDataGridViewTextBoxColumn.HeaderText = "MatchSk";
            matchSkDataGridViewTextBoxColumn.Name = "matchSkDataGridViewTextBoxColumn";
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.DataPropertyName = "Team1Fk";
            dataGridViewTextBoxColumn1.DataSource = teamBindingSource;
            dataGridViewTextBoxColumn1.DisplayMember = "TeamCode";
            dataGridViewTextBoxColumn1.HeaderText = "Team1Fk";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.Resizable = DataGridViewTriState.True;
            dataGridViewTextBoxColumn1.SortMode = DataGridViewColumnSortMode.Automatic;
            dataGridViewTextBoxColumn1.ValueMember = "TeamSk";
            // 
            // teamBindingSource
            // 
            teamBindingSource.DataSource = typeof(Models.Team);
            // 
            // team2FkDataGridViewTextBoxColumn
            // 
            team2FkDataGridViewTextBoxColumn.DataPropertyName = "Team2Fk";
            team2FkDataGridViewTextBoxColumn.DataSource = teamBindingSource;
            team2FkDataGridViewTextBoxColumn.DisplayMember = "TeamCode";
            team2FkDataGridViewTextBoxColumn.HeaderText = "Team2Fk";
            team2FkDataGridViewTextBoxColumn.Name = "team2FkDataGridViewTextBoxColumn";
            team2FkDataGridViewTextBoxColumn.Resizable = DataGridViewTriState.True;
            team2FkDataGridViewTextBoxColumn.SortMode = DataGridViewColumnSortMode.Automatic;
            team2FkDataGridViewTextBoxColumn.ValueMember = "TeamSk";
            // 
            // scoreDataGridViewTextBoxColumn
            // 
            scoreDataGridViewTextBoxColumn.DataPropertyName = "Score";
            scoreDataGridViewTextBoxColumn.HeaderText = "Score";
            scoreDataGridViewTextBoxColumn.Name = "scoreDataGridViewTextBoxColumn";
            // 
            // stageDataGridViewTextBoxColumn
            // 
            stageDataGridViewTextBoxColumn.DataPropertyName = "Stage";
            stageDataGridViewTextBoxColumn.HeaderText = "Stage";
            stageDataGridViewTextBoxColumn.Name = "stageDataGridViewTextBoxColumn";
            // 
            // matchDateDataGridViewTextBoxColumn
            // 
            matchDateDataGridViewTextBoxColumn.DataPropertyName = "MatchDate";
            matchDateDataGridViewTextBoxColumn.HeaderText = "MatchDate";
            matchDateDataGridViewTextBoxColumn.Name = "matchDateDataGridViewTextBoxColumn";
            // 
            // matchBindingSource
            // 
            matchBindingSource.DataSource = typeof(Models.Match);
            matchBindingSource.CurrentChanged += matchBindingSource_CurrentChanged;
            // 
            // dataGridView2
            // 
            dataGridView2.AutoGenerateColumns = false;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { Team, Region, scoreDataGridViewTextBoxColumn1, stageDataGridViewTextBoxColumn1 });
            dataGridView2.DataSource = winnerBindingSource;
            dataGridView2.Location = new Point(0, 40);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.Size = new Size(443, 88);
            dataGridView2.TabIndex = 1;
            // 
            // Team
            // 
            Team.DataPropertyName = "Team";
            Team.HeaderText = "Team";
            Team.Name = "Team";
            // 
            // Region
            // 
            Region.DataPropertyName = "Region";
            Region.HeaderText = "Region";
            Region.Name = "Region";
            // 
            // scoreDataGridViewTextBoxColumn1
            // 
            scoreDataGridViewTextBoxColumn1.DataPropertyName = "Score";
            scoreDataGridViewTextBoxColumn1.HeaderText = "Score";
            scoreDataGridViewTextBoxColumn1.Name = "scoreDataGridViewTextBoxColumn1";
            // 
            // stageDataGridViewTextBoxColumn1
            // 
            stageDataGridViewTextBoxColumn1.DataPropertyName = "Stage";
            stageDataGridViewTextBoxColumn1.HeaderText = "Stage";
            stageDataGridViewTextBoxColumn1.Name = "stageDataGridViewTextBoxColumn1";
            // 
            // winnerBindingSource
            // 
            winnerBindingSource.DataSource = typeof(Winner);
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(102, 37);
            label1.TabIndex = 2;
            label1.Text = "Winner";
            // 
            // btnExport
            // 
            btnExport.Location = new Point(449, 97);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(75, 23);
            btnExport.TabIndex = 3;
            btnExport.Text = "Excel";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // matchUserControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnExport);
            Controls.Add(label1);
            Controls.Add(dataGridView2);
            Controls.Add(dataGridView1);
            Name = "matchUserControl";
            Size = new Size(561, 423);
            Load += matchUserControl_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)teamBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)matchBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ((System.ComponentModel.ISupportInitialize)winnerBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn matchSkDataGridViewTextBoxColumn;
        private DataGridViewComboBoxColumn dataGridViewTextBoxColumn1;
        private BindingSource teamBindingSource;
        private DataGridViewComboBoxColumn team2FkDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn scoreDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn stageDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn matchDateDataGridViewTextBoxColumn;
        private BindingSource matchBindingSource;
        private DataGridView dataGridView2;
        private DataGridViewTextBoxColumn teamIdDataGridViewTextBoxColumn;
        private BindingSource winnerBindingSource;
        private Label label1;
        private DataGridViewTextBoxColumn Team;
        private DataGridViewTextBoxColumn Region;
        private DataGridViewTextBoxColumn scoreDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn stageDataGridViewTextBoxColumn1;
        private Button btnExport;
    }
}
