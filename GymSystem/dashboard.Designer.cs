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
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            button1 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 11F);
            button2.Location = new Point(365, 212);
            button2.Name = "button2";
            button2.Size = new Size(159, 55);
            button2.TabIndex = 1;
            button2.Text = "Search Member";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 10F);
            button3.Location = new Point(116, 343);
            button3.Name = "button3";
            button3.Size = new Size(159, 55);
            button3.TabIndex = 2;
            button3.Text = "Suspend Member";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Font = new Font("Segoe UI", 11F);
            button4.Location = new Point(365, 343);
            button4.Name = "button4";
            button4.Size = new Size(159, 55);
            button4.TabIndex = 3;
            button4.Text = "Equipment";
            button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Location = new Point(245, 464);
            button5.Name = "button5";
            button5.Size = new Size(159, 55);
            button5.TabIndex = 4;
            button5.Text = "Log out";
            button5.UseVisualStyleBackColor = true;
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
            // button1
            // 
            button1.Font = new Font("Segoe UI", 11F);
            button1.Location = new Point(116, 212);
            button1.Name = "button1";
            button1.Size = new Size(159, 55);
            button1.TabIndex = 8;
            button1.Text = "New Member";
            button1.UseVisualStyleBackColor = true;
            // 
            // dashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(1201, 680);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Name = "dashboard";
            Text = "Dashboard";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Button button1;
    }
}