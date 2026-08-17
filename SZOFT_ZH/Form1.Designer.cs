namespace SZOFT_ZH
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            playerButton = new Button();
            teamButton = new Button();
            matchButton = new Button();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Location = new Point(109, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(693, 454);
            panel1.TabIndex = 0;
            // 
            // playerButton
            // 
            playerButton.Location = new Point(12, 12);
            playerButton.Name = "playerButton";
            playerButton.Size = new Size(91, 42);
            playerButton.TabIndex = 1;
            playerButton.Text = "Players";
            playerButton.UseVisualStyleBackColor = true;
            playerButton.Click += playerButton_Click;
            // 
            // teamButton
            // 
            teamButton.Location = new Point(12, 60);
            teamButton.Name = "teamButton";
            teamButton.Size = new Size(91, 42);
            teamButton.TabIndex = 2;
            teamButton.Text = "Teams";
            teamButton.UseVisualStyleBackColor = true;
            teamButton.Click += teamButton_Click;
            // 
            // matchButton
            // 
            matchButton.Location = new Point(12, 108);
            matchButton.Name = "matchButton";
            matchButton.Size = new Size(91, 42);
            matchButton.TabIndex = 3;
            matchButton.Text = "Matches";
            matchButton.UseVisualStyleBackColor = true;
            matchButton.Click += matchButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(matchButton);
            Controls.Add(teamButton);
            Controls.Add(playerButton);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing_1;
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button playerButton;
        private Button teamButton;
        private Button matchButton;
    }
}
