namespace SZOFT_ZH
{
    partial class playerUserControl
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
            playerSkDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            ignDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            roleDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            teamFkDataGridViewTextBoxColumn = new DataGridViewComboBoxColumn();
            teamBindingSource = new BindingSource(components);
            playerBindingSource = new BindingSource(components);
            listBox1 = new ListBox();
            textBox1 = new TextBox();
            delPlayerButton = new Button();
            addPlayerButton = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)teamBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)playerBindingSource).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { playerSkDataGridViewTextBoxColumn, ignDataGridViewTextBoxColumn, roleDataGridViewTextBoxColumn, teamFkDataGridViewTextBoxColumn });
            dataGridView1.DataSource = playerBindingSource;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(445, 478);
            dataGridView1.TabIndex = 0;
            // 
            // playerSkDataGridViewTextBoxColumn
            // 
            playerSkDataGridViewTextBoxColumn.DataPropertyName = "PlayerSk";
            playerSkDataGridViewTextBoxColumn.HeaderText = "PlayerSk";
            playerSkDataGridViewTextBoxColumn.Name = "playerSkDataGridViewTextBoxColumn";
            // 
            // ignDataGridViewTextBoxColumn
            // 
            ignDataGridViewTextBoxColumn.DataPropertyName = "Ign";
            ignDataGridViewTextBoxColumn.HeaderText = "Ign";
            ignDataGridViewTextBoxColumn.Name = "ignDataGridViewTextBoxColumn";
            // 
            // roleDataGridViewTextBoxColumn
            // 
            roleDataGridViewTextBoxColumn.DataPropertyName = "Role";
            roleDataGridViewTextBoxColumn.HeaderText = "Role";
            roleDataGridViewTextBoxColumn.Name = "roleDataGridViewTextBoxColumn";
            // 
            // teamFkDataGridViewTextBoxColumn
            // 
            teamFkDataGridViewTextBoxColumn.DataPropertyName = "TeamFk";
            teamFkDataGridViewTextBoxColumn.DataSource = teamBindingSource;
            teamFkDataGridViewTextBoxColumn.DisplayMember = "TeamCode";
            teamFkDataGridViewTextBoxColumn.HeaderText = "TeamFk";
            teamFkDataGridViewTextBoxColumn.Name = "teamFkDataGridViewTextBoxColumn";
            teamFkDataGridViewTextBoxColumn.Resizable = DataGridViewTriState.True;
            teamFkDataGridViewTextBoxColumn.SortMode = DataGridViewColumnSortMode.Automatic;
            teamFkDataGridViewTextBoxColumn.ValueMember = "TeamSk";
            // 
            // teamBindingSource
            // 
            teamBindingSource.DataSource = typeof(Models.Team);
            // 
            // playerBindingSource
            // 
            playerBindingSource.DataSource = typeof(Models.Player);
            // 
            // listBox1
            // 
            listBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            listBox1.DataSource = playerBindingSource;
            listBox1.DisplayMember = "Ign";
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(451, 74);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(188, 334);
            listBox1.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            textBox1.Location = new Point(451, 19);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(185, 23);
            textBox1.TabIndex = 2;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // delPlayerButton
            // 
            delPlayerButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            delPlayerButton.Location = new Point(451, 443);
            delPlayerButton.Name = "delPlayerButton";
            delPlayerButton.Size = new Size(87, 23);
            delPlayerButton.TabIndex = 3;
            delPlayerButton.Text = "Delete";
            delPlayerButton.UseVisualStyleBackColor = true;
            delPlayerButton.Click += delPlayerButton_Click;
            // 
            // addPlayerButton
            // 
            addPlayerButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            addPlayerButton.Location = new Point(544, 443);
            addPlayerButton.Name = "addPlayerButton";
            addPlayerButton.Size = new Size(92, 23);
            addPlayerButton.TabIndex = 4;
            addPlayerButton.Text = "Add";
            addPlayerButton.UseVisualStyleBackColor = true;
            addPlayerButton.Click += addPlayerButton_Click;
            // 
            // playerUserControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(addPlayerButton);
            Controls.Add(delPlayerButton);
            Controls.Add(textBox1);
            Controls.Add(listBox1);
            Controls.Add(dataGridView1);
            Name = "playerUserControl";
            Size = new Size(639, 478);
            Load += playerUserControl_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)teamBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)playerBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private ListBox listBox1;
        private BindingSource playerBindingSource;
        private TextBox textBox1;
        private DataGridViewTextBoxColumn playerSkDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ignDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn roleDataGridViewTextBoxColumn;
        private DataGridViewComboBoxColumn teamFkDataGridViewTextBoxColumn;
        private BindingSource teamBindingSource;
        private Button delPlayerButton;
        private Button addPlayerButton;
    }
}
