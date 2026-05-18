namespace GymSystem
{
    partial class suspendMember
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
            button4 = new Button();
            textBox5 = new TextBox();
            dataGridView1 = new DataGridView();
            groupBox1 = new GroupBox();
            label3 = new Label();
            dateTimePicker1 = new DateTimePicker();
            button2 = new Button();
            textBox4 = new TextBox();
            textBox1 = new TextBox();
            label2 = new Label();
            label1 = new Label();
            label4 = new Label();
            dateTimePicker2 = new DateTimePicker();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.CadetBlue;
            panel1.Controls.Add(button4);
            panel1.Controls.Add(textBox5);
            panel1.Location = new Point(693, 405);
            panel1.Name = "panel1";
            panel1.Size = new Size(358, 85);
            panel1.TabIndex = 7;
            // 
            // button4
            // 
            button4.Location = new Point(221, 21);
            button4.Name = "button4";
            button4.Size = new Size(94, 37);
            button4.TabIndex = 1;
            button4.Text = "Search";
            button4.UseVisualStyleBackColor = true;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(46, 26);
            textBox5.Name = "textBox5";
            textBox5.PlaceholderText = "Name...";
            textBox5.Size = new Size(169, 27);
            textBox5.TabIndex = 2;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(136, 506);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(915, 239);
            dataGridView1.TabIndex = 6;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.CadetBlue;
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(dateTimePicker2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(dateTimePicker1);
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(textBox4);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 11F);
            groupBox1.ForeColor = SystemColors.HighlightText;
            groupBox1.Location = new Point(136, 19);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(915, 380);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Suspend Member";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 256);
            label3.Name = "label3";
            label3.Size = new Size(128, 25);
            label3.TabIndex = 11;
            label3.Text = "Suspend Date";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(233, 250);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(289, 32);
            dateTimePicker1.TabIndex = 10;
            // 
            // button2
            // 
            button2.ForeColor = SystemColors.ControlText;
            button2.Location = new Point(705, 125);
            button2.Name = "button2";
            button2.Size = new Size(94, 44);
            button2.TabIndex = 2;
            button2.Text = "Suspend";
            button2.UseVisualStyleBackColor = true;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(233, 159);
            textBox4.Multiline = true;
            textBox4.Name = "textBox4";
            textBox4.PlaceholderText = "Description...";
            textBox4.Size = new Size(216, 64);
            textBox4.TabIndex = 9;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(233, 99);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Name...";
            textBox1.Size = new Size(216, 32);
            textBox1.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13F);
            label2.ForeColor = SystemColors.HighlightText;
            label2.Location = new Point(22, 158);
            label2.Name = "label2";
            label2.Size = new Size(122, 30);
            label2.TabIndex = 1;
            label2.Text = "Description";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13F);
            label1.ForeColor = SystemColors.HighlightText;
            label1.Location = new Point(22, 101);
            label1.Name = "label1";
            label1.Size = new Size(122, 30);
            label1.TabIndex = 0;
            label1.Text = "Member Id";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 312);
            label4.Name = "label4";
            label4.Size = new Size(201, 25);
            label4.TabIndex = 13;
            label4.Text = "Presumed Termination";
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(233, 306);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(289, 32);
            dateTimePicker2.TabIndex = 12;
            // 
            // suspendMember
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1234, 757);
            Controls.Add(panel1);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox1);
            Name = "suspendMember";
            Text = "suspendMember";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button4;
        private TextBox textBox5;
        private DataGridView dataGridView1;
        private GroupBox groupBox1;
        private Label label3;
        private DateTimePicker dateTimePicker1;
        private Button button2;
        private TextBox textBox4;
        private TextBox textBox1;
        private Label label2;
        private Label label1;
        private Label label4;
        private DateTimePicker dateTimePicker2;
    }
}