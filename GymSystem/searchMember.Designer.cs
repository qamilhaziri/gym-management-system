namespace GymSystem
{
    partial class searchMember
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
            label1 = new Label();
            panel1 = new Panel();
            button3 = new Button();
            button2 = new Button();
            searchBtn = new Button();
            name = new TextBox();
            label2 = new Label();
            dataGridView1 = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.CadetBlue;
            label1.Font = new Font("Segoe UI", 18F);
            label1.ForeColor = SystemColors.HighlightText;
            label1.Location = new Point(432, 22);
            label1.Name = "label1";
            label1.Padding = new Padding(3);
            label1.Size = new Size(233, 47);
            label1.TabIndex = 0;
            label1.Text = "Search Member";
            // 
            // panel1
            // 
            panel1.BackColor = Color.CadetBlue;
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(searchBtn);
            panel1.Controls.Add(name);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(205, 112);
            panel1.Name = "panel1";
            panel1.Size = new Size(678, 231);
            panel1.TabIndex = 1;
            // 
            // button3
            // 
            button3.Location = new Point(115, 154);
            button3.Name = "button3";
            button3.Size = new Size(130, 48);
            button3.TabIndex = 4;
            button3.Text = "New membership";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Location = new Point(438, 154);
            button2.Name = "button2";
            button2.Size = new Size(130, 48);
            button2.TabIndex = 3;
            button2.Text = "Edit";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // searchBtn
            // 
            searchBtn.Location = new Point(276, 154);
            searchBtn.Name = "searchBtn";
            searchBtn.Size = new Size(130, 48);
            searchBtn.TabIndex = 2;
            searchBtn.Text = "Search";
            searchBtn.UseVisualStyleBackColor = true;
            searchBtn.Click += searchBtn_Click;
            // 
            // name
            // 
            name.Font = new Font("Segoe UI", 12F);
            name.Location = new Point(227, 79);
            name.Name = "name";
            name.PlaceholderText = "Enter member name here...";
            name.Size = new Size(274, 34);
            name.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label2.ForeColor = SystemColors.HighlightText;
            label2.Location = new Point(115, 79);
            label2.Name = "label2";
            label2.Size = new Size(81, 32);
            label2.TabIndex = 0;
            label2.Text = "Name";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(57, 365);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(995, 262);
            dataGridView1.TabIndex = 2;
            // 
            // searchMember
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1095, 649);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Controls.Add(label1);
            Name = "searchMember";
            Text = "searchMember";
            Load += searchMember_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Button searchBtn;
        private TextBox name;
        private Label label2;
        private DataGridView dataGridView1;
        private Button button2;
        private Button button3;
    }
}