namespace GymSystem
{
    partial class dashboard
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            searchMemberBtn = new Button();
            suspendMemberBtn = new Button();
            equipmentBtn = new Button();
            logoutBtn = new Button();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            newMemberBtn = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // searchMemberBtn
            // 
            searchMemberBtn.Font = new Font("Segoe UI", 11F);
            searchMemberBtn.Location = new Point(365, 212);
            searchMemberBtn.Name = "searchMemberBtn";
            searchMemberBtn.Size = new Size(159, 55);
            searchMemberBtn.TabIndex = 1;
            searchMemberBtn.Text = "Search Member";
            searchMemberBtn.UseVisualStyleBackColor = true;
            searchMemberBtn.Click += searchMemberBtn_Click;
            // 
            // suspendMemberBtn
            // 
            suspendMemberBtn.Font = new Font("Segoe UI", 10F);
            suspendMemberBtn.Location = new Point(116, 343);
            suspendMemberBtn.Name = "suspendMemberBtn";
            suspendMemberBtn.Size = new Size(159, 55);
            suspendMemberBtn.TabIndex = 2;
            suspendMemberBtn.Text = "Suspend Member";
            suspendMemberBtn.UseVisualStyleBackColor = true;
            suspendMemberBtn.Click += suspendMemberBtn_Click;
            // 
            // equipmentBtn
            // 
            equipmentBtn.Font = new Font("Segoe UI", 11F);
            equipmentBtn.Location = new Point(365, 343);
            equipmentBtn.Name = "equipmentBtn";
            equipmentBtn.Size = new Size(159, 55);
            equipmentBtn.TabIndex = 3;
            equipmentBtn.Text = "Equipment";
            equipmentBtn.UseVisualStyleBackColor = true;
            equipmentBtn.Click += equipmentBtn_Click;
            // 
            // logoutBtn
            // 
            logoutBtn.Location = new Point(240, 458);
            logoutBtn.Name = "logoutBtn";
            logoutBtn.Size = new Size(159, 55);
            logoutBtn.TabIndex = 4;
            logoutBtn.Text = "Log out";
            logoutBtn.UseVisualStyleBackColor = true;
            logoutBtn.Click += logout_click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.CadetBlue;
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(681, -3);
            panel1.Name = "panel1";
            panel1.Size = new Size(521, 683);
            panel1.TabIndex = 5;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.isometric_sport_gym_equipment_3d_render_28315_5534_removebg_preview;
            pictureBox1.Location = new Point(3, 74);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(522, 523);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.CadetBlue;
            label1.Font = new Font("Segoe UI", 22F);
            label1.ForeColor = SystemColors.HighlightText;
            label1.Location = new Point(205, 19);
            label1.Name = "label1";
            label1.Padding = new Padding(3);
            label1.Size = new Size(243, 56);
            label1.TabIndex = 6;
            label1.Text = "DASHBOARD";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.CadetBlue;
            label2.ForeColor = SystemColors.HighlightText;
            label2.Location = new Point(44, 640);
            label2.Name = "label2";
            label2.Padding = new Padding(0, 4, 0, 4);
            label2.Size = new Size(592, 28);
            label2.TabIndex = 7;
            label2.Text = "Track yout fitness journey, manage members, and grow your gym efficiently in one place";
            // 
            // newMemberBtn
            // 
            newMemberBtn.Font = new Font("Segoe UI", 11F);
            newMemberBtn.Location = new Point(116, 212);
            newMemberBtn.Name = "newMemberBtn";
            newMemberBtn.Size = new Size(159, 55);
            newMemberBtn.TabIndex = 8;
            newMemberBtn.Text = "New Member";
            newMemberBtn.UseVisualStyleBackColor = true;
            newMemberBtn.Click += newMember_Click;
            // 
            // dashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(1201, 680);
            Controls.Add(newMemberBtn);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(logoutBtn);
            Controls.Add(equipmentBtn);
            Controls.Add(suspendMemberBtn);
            Controls.Add(searchMemberBtn);
            Name = "dashboard";
            Text = "Dashboard";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button searchMemberBtn;
        private Button suspendMemberBtn;
        private Button equipmentBtn;
        private Button logoutBtn;
        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Button newMemberBtn;
    }
}