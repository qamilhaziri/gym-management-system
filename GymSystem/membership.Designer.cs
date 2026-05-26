namespace GymSystem
{
    partial class membership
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
            terminationDate = new DateTimePicker();
            startDate = new DateTimePicker();
            save = new Button();
            label7 = new Label();
            label4 = new Label();
            label1 = new Label();
            label2 = new Label();
            otherInfo = new TextBox();
            label3 = new Label();
            cost = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)cost).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.CadetBlue;
            panel1.Location = new Point(597, -6);
            panel1.Name = "panel1";
            panel1.Size = new Size(176, 754);
            panel1.TabIndex = 37;
            // 
            // terminationDate
            // 
            terminationDate.Location = new Point(255, 329);
            terminationDate.Name = "terminationDate";
            terminationDate.Size = new Size(250, 27);
            terminationDate.TabIndex = 34;
            // 
            // startDate
            // 
            startDate.Location = new Point(255, 264);
            startDate.Name = "startDate";
            startDate.Size = new Size(250, 27);
            startDate.TabIndex = 33;
            // 
            // save
            // 
            save.Location = new Point(287, 618);
            save.Name = "save";
            save.Size = new Size(122, 47);
            save.TabIndex = 27;
            save.Text = "Save";
            save.UseVisualStyleBackColor = true;
            save.Click += save_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 14F);
            label7.Location = new Point(51, 324);
            label7.Name = "label7";
            label7.Size = new Size(198, 32);
            label7.TabIndex = 26;
            label7.Text = "Termination Date";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14F);
            label4.Location = new Point(54, 259);
            label4.Name = "label4";
            label4.Size = new Size(119, 32);
            label4.TabIndex = 23;
            label4.Text = "Start Date";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.CadetBlue;
            label1.Font = new Font("Segoe UI", 18F);
            label1.ForeColor = SystemColors.HighlightText;
            label1.Location = new Point(255, 19);
            label1.Name = "label1";
            label1.Padding = new Padding(3);
            label1.Size = new Size(260, 47);
            label1.TabIndex = 20;
            label1.Text = "New Membership";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(54, 387);
            label2.Name = "label2";
            label2.Size = new Size(124, 32);
            label2.TabIndex = 38;
            label2.Text = "Other info";
            // 
            // otherInfo
            // 
            otherInfo.Location = new Point(255, 392);
            otherInfo.Multiline = true;
            otherInfo.Name = "otherInfo";
            otherInfo.Size = new Size(250, 60);
            otherInfo.TabIndex = 39;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14F);
            label3.Location = new Point(54, 491);
            label3.Name = "label3";
            label3.Size = new Size(61, 32);
            label3.TabIndex = 40;
            label3.Text = "Cost";
            // 
            // cost
            // 
            cost.Location = new Point(259, 498);
            cost.Name = "cost";
            cost.Size = new Size(150, 27);
            cost.TabIndex = 41;
            // 
            // membership
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 743);
            Controls.Add(cost);
            Controls.Add(label3);
            Controls.Add(otherInfo);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(terminationDate);
            Controls.Add(startDate);
            Controls.Add(save);
            Controls.Add(label7);
            Controls.Add(label4);
            Controls.Add(label1);
            Name = "membership";
            Text = "membership";
            ((System.ComponentModel.ISupportInitialize)cost).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private DateTimePicker terminationDate;
        private DateTimePicker startDate;
        private Button save;
        private Label label7;
        private Label label4;
        private Label label1;
        private Label label2;
        private TextBox otherInfo;
        private Label label3;
        private NumericUpDown cost;
    }
}