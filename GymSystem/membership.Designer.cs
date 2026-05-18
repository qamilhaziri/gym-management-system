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
            dateTimePicker2 = new DateTimePicker();
            dateTimePicker1 = new DateTimePicker();
            button1 = new Button();
            label7 = new Label();
            label4 = new Label();
            label1 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            label3 = new Label();
            numericUpDown1 = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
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
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(255, 329);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(250, 27);
            dateTimePicker2.TabIndex = 34;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(255, 264);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(250, 27);
            dateTimePicker1.TabIndex = 33;
            // 
            // button1
            // 
            button1.Location = new Point(287, 618);
            button1.Name = "button1";
            button1.Size = new Size(122, 47);
            button1.TabIndex = 27;
            button1.Text = "Save";
            button1.UseVisualStyleBackColor = true;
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
            // textBox1
            // 
            textBox1.Location = new Point(255, 392);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(250, 60);
            textBox1.TabIndex = 39;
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
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(259, 498);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(150, 27);
            numericUpDown1.TabIndex = 41;
            // 
            // membership
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 743);
            Controls.Add(numericUpDown1);
            Controls.Add(label3);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(dateTimePicker2);
            Controls.Add(dateTimePicker1);
            Controls.Add(button1);
            Controls.Add(label7);
            Controls.Add(label4);
            Controls.Add(label1);
            Name = "membership";
            Text = "membership";
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private DateTimePicker dateTimePicker2;
        private DateTimePicker dateTimePicker1;
        private Button button1;
        private Label label7;
        private Label label4;
        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private Label label3;
        private NumericUpDown numericUpDown1;
    }
}