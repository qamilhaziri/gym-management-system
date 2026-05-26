namespace GymSystem
{
    partial class loginForm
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
            button1 = new Button();
            emailTb = new TextBox();
            pwTB = new TextBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(272, 287);
            button1.Name = "button1";
            button1.Size = new Size(138, 50);
            button1.TabIndex = 0;
            button1.Text = "Sign in";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // emailTb
            // 
            emailTb.Font = new Font("Segoe UI", 12F);
            emailTb.Location = new Point(205, 173);
            emailTb.Name = "emailTb";
            emailTb.PlaceholderText = "Email";
            emailTb.Size = new Size(293, 34);
            emailTb.TabIndex = 1;
            // 
            // pwTB
            // 
            pwTB.Font = new Font("Segoe UI", 12F);
            pwTB.Location = new Point(205, 230);
            pwTB.Name = "pwTB";
            pwTB.PasswordChar = '*';
            pwTB.PlaceholderText = "Password";
            pwTB.Size = new Size(293, 34);
            pwTB.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ScrollBar;
            label1.Font = new Font("Segoe UI", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlText;
            label1.Location = new Point(239, 24);
            label1.Name = "label1";
            label1.Size = new Size(220, 62);
            label1.TabIndex = 3;
            label1.Text = "Welcome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ScrollBar;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(209, 105);
            label2.Name = "label2";
            label2.Padding = new Padding(2);
            label2.Size = new Size(289, 29);
            label2.TabIndex = 4;
            label2.Text = "Enter the requested information.";
            // 
            // loginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.blue_home_gym_with_black_and_yellow_fitness_equipment;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(680, 381);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pwTB);
            Controls.Add(emailTb);
            Controls.Add(button1);
            Name = "loginForm";
            Text = "Gym System";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox emailTb;
        private TextBox pwTB;
        private Label label1;
        private Label label2;
    }
}
