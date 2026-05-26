namespace GymSystem
{
    partial class editMember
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
            panel1 = new Panel();
            M = new RadioButton();
            F = new RadioButton();
            joinDateP = new DateTimePicker();
            dateOfBirthP = new DateTimePicker();
            addressTb = new TextBox();
            nameTb = new TextBox();
            lastNameTb = new TextBox();
            phoneNumberTb = new TextBox();
            label9 = new Label();
            editBtn = new Button();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.CadetBlue;
            panel1.Location = new Point(653, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(176, 754);
            panel1.TabIndex = 39;
            // 
            // M
            // 
            M.AutoSize = true;
            M.Font = new Font("Segoe UI", 11F);
            M.Location = new Point(312, 323);
            M.Name = "M";
            M.Size = new Size(50, 29);
            M.TabIndex = 38;
            M.TabStop = true;
            M.Text = "M";
            M.UseVisualStyleBackColor = true;
            // 
            // F
            // 
            F.AutoSize = true;
            F.Font = new Font("Segoe UI", 11F);
            F.Location = new Point(472, 323);
            F.Name = "F";
            F.Size = new Size(42, 29);
            F.TabIndex = 37;
            F.TabStop = true;
            F.Text = "F";
            F.UseVisualStyleBackColor = true;
            // 
            // joinDateP
            // 
            joinDateP.Location = new Point(312, 426);
            joinDateP.Name = "joinDateP";
            joinDateP.Size = new Size(250, 27);
            joinDateP.TabIndex = 35;
            // 
            // dateOfBirthP
            // 
            dateOfBirthP.Location = new Point(311, 271);
            dateOfBirthP.Name = "dateOfBirthP";
            dateOfBirthP.Size = new Size(250, 27);
            dateOfBirthP.TabIndex = 34;
            // 
            // addressTb
            // 
            addressTb.Font = new Font("Segoe UI", 11F);
            addressTb.Location = new Point(311, 494);
            addressTb.Name = "addressTb";
            addressTb.PlaceholderText = "Type member address...";
            addressTb.Size = new Size(298, 32);
            addressTb.TabIndex = 33;
            // 
            // nameTb
            // 
            nameTb.Font = new Font("Segoe UI", 11F);
            nameTb.Location = new Point(312, 172);
            nameTb.Name = "nameTb";
            nameTb.PlaceholderText = "Type member name...";
            nameTb.Size = new Size(298, 32);
            nameTb.TabIndex = 32;
            // 
            // lastNameTb
            // 
            lastNameTb.Font = new Font("Segoe UI", 11F);
            lastNameTb.Location = new Point(312, 222);
            lastNameTb.Name = "lastNameTb";
            lastNameTb.PlaceholderText = "Type member last name...";
            lastNameTb.Size = new Size(298, 32);
            lastNameTb.TabIndex = 31;
            // 
            // phoneNumberTb
            // 
            phoneNumberTb.Font = new Font("Segoe UI", 11F);
            phoneNumberTb.Location = new Point(311, 368);
            phoneNumberTb.Name = "phoneNumberTb";
            phoneNumberTb.PlaceholderText = "Type phone number...";
            phoneNumberTb.Size = new Size(299, 32);
            phoneNumberTb.TabIndex = 30;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 14F);
            label9.Location = new Point(161, 489);
            label9.Name = "label9";
            label9.Size = new Size(98, 32);
            label9.TabIndex = 29;
            label9.Text = "Address";
            // 
            // editBtn
            // 
            editBtn.Location = new Point(343, 625);
            editBtn.Name = "editBtn";
            editBtn.Size = new Size(122, 47);
            editBtn.TabIndex = 27;
            editBtn.Text = "Edit";
            editBtn.UseVisualStyleBackColor = true;
            editBtn.Click += editBtn_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 14F);
            label7.Location = new Point(146, 422);
            label7.Name = "label7";
            label7.Size = new Size(114, 32);
            label7.TabIndex = 26;
            label7.Text = "Join Date";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14F);
            label6.Location = new Point(83, 363);
            label6.Name = "label6";
            label6.Size = new Size(177, 32);
            label6.TabIndex = 25;
            label6.Text = "Phone Number";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14F);
            label5.Location = new Point(168, 315);
            label5.Name = "label5";
            label5.Size = new Size(92, 32);
            label5.TabIndex = 24;
            label5.Text = "Gender";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14F);
            label4.Location = new Point(110, 266);
            label4.Name = "label4";
            label4.Size = new Size(150, 32);
            label4.TabIndex = 23;
            label4.Text = "Date of Birth";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14F);
            label3.Location = new Point(134, 216);
            label3.Name = "label3";
            label3.Size = new Size(126, 32);
            label3.TabIndex = 22;
            label3.Text = "Last Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(135, 167);
            label2.Name = "label2";
            label2.Size = new Size(125, 32);
            label2.TabIndex = 21;
            label2.Text = "First name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.CadetBlue;
            label1.Font = new Font("Segoe UI", 18F);
            label1.ForeColor = SystemColors.HighlightText;
            label1.Location = new Point(311, 26);
            label1.Name = "label1";
            label1.Padding = new Padding(3);
            label1.Size = new Size(195, 47);
            label1.TabIndex = 20;
            label1.Text = "Edit Member";
            // 
            // editMember
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(829, 704);
            Controls.Add(panel1);
            Controls.Add(M);
            Controls.Add(F);
            Controls.Add(joinDateP);
            Controls.Add(dateOfBirthP);
            Controls.Add(addressTb);
            Controls.Add(nameTb);
            Controls.Add(lastNameTb);
            Controls.Add(phoneNumberTb);
            Controls.Add(label9);
            Controls.Add(editBtn);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "editMember";
            Text = "editMember";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private RadioButton M;
        private RadioButton F;
        private DateTimePicker joinDateP;
        private DateTimePicker dateOfBirthP;
        private TextBox addressTb;
        private TextBox nameTb;
        private TextBox lastNameTb;
        private TextBox phoneNumberTb;
        private Label label9;
        private Button editBtn;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}