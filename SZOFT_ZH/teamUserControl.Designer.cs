namespace SZOFT_ZH
{
    partial class teamUserControl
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
            teamSkDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            teamCodeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            regionDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            teamBindingSource = new BindingSource(components);
            listBox1 = new ListBox();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)teamBindingSource).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { teamSkDataGridViewTextBoxColumn, teamCodeDataGridViewTextBoxColumn, regionDataGridViewTextBoxColumn });
            dataGridView1.DataSource = teamBindingSource;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(344, 459);
            dataGridView1.TabIndex = 0;
            // 
            // teamSkDataGridViewTextBoxColumn
            // 
            teamSkDataGridViewTextBoxColumn.DataPropertyName = "TeamSk";
            teamSkDataGridViewTextBoxColumn.HeaderText = "TeamSk";
            teamSkDataGridViewTextBoxColumn.Name = "teamSkDataGridViewTextBoxColumn";
            // 
            // teamCodeDataGridViewTextBoxColumn
            // 
            teamCodeDataGridViewTextBoxColumn.DataPropertyName = "TeamCode";
            teamCodeDataGridViewTextBoxColumn.HeaderText = "TeamCode";
            teamCodeDataGridViewTextBoxColumn.Name = "teamCodeDataGridViewTextBoxColumn";
            // 
            // regionDataGridViewTextBoxColumn
            // 
            regionDataGridViewTextBoxColumn.DataPropertyName = "Region";
            regionDataGridViewTextBoxColumn.HeaderText = "Region";
            regionDataGridViewTextBoxColumn.Name = "regionDataGridViewTextBoxColumn";
            // 
            // teamBindingSource
            // 
            teamBindingSource.DataSource = typeof(Models.Team);
            // 
            // listBox1
            // 
            listBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            listBox1.DataSource = teamBindingSource;
            listBox1.DisplayMember = "TeamCode";
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(350, 48);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(207, 319);
            listBox1.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            textBox1.Location = new Point(350, 19);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(207, 23);
            textBox1.TabIndex = 2;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            textBox2.DataBindings.Add(new Binding("Text", teamBindingSource, "Region", true));
            textBox2.Location = new Point(349, 427);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 3;
            // 
            // textBox3
            // 
            textBox3.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            textBox3.DataBindings.Add(new Binding("Text", teamBindingSource, "TeamCode", true));
            textBox3.Location = new Point(349, 389);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 4;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(349, 371);
            label1.Name = "label1";
            label1.Size = new Size(26, 15);
            label1.TabIndex = 5;
            label1.Text = "név";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Location = new Point(349, 415);
            label2.Name = "label2";
            label2.Size = new Size(34, 15);
            label2.TabIndex = 6;
            label2.Text = "régió";
            // 
            // teamUserControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(listBox1);
            Controls.Add(dataGridView1);
            Name = "teamUserControl";
            Size = new Size(557, 459);
            Load += teamUserControl_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)teamBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private BindingSource teamBindingSource;
        private ListBox listBox1;
        private TextBox textBox1;
        private DataGridViewTextBoxColumn teamSkDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn teamCodeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn regionDataGridViewTextBoxColumn;
        private TextBox textBox2;
        private TextBox textBox3;
        private Label label1;
        private Label label2;
    }
}
