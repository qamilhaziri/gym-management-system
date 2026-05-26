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
            search = new Button();
            searchBtn = new TextBox();
            dataGridView1 = new DataGridView();
            groupBox1 = new GroupBox();
            label4 = new Label();
            presumedTermination = new DateTimePicker();
            label3 = new Label();
            suspendDate = new DateTimePicker();
            suspendBtn = new Button();
            descriptionBtn = new TextBox();
            idBtn = new TextBox();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.CadetBlue;
            panel1.Controls.Add(search);
            panel1.Controls.Add(searchBtn);
            panel1.Location = new Point(693, 405);
            panel1.Name = "panel1";
            panel1.Size = new Size(358, 85);
            panel1.TabIndex = 7;
            // 
            // search
            // 
            search.Location = new Point(221, 21);
            search.Name = "search";
            search.Size = new Size(94, 37);
            search.TabIndex = 1;
            search.Text = "Search";
            search.UseVisualStyleBackColor = true;
            search.Click += search_Click;
            // 
            // searchBtn
            // 
            searchBtn.Location = new Point(46, 26);
            searchBtn.Name = "searchBtn";
            searchBtn.PlaceholderText = "Name...";
            searchBtn.Size = new Size(169, 27);
            searchBtn.TabIndex = 2;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(136, 506);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(915, 239);
            dataGridView1.TabIndex = 6;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.CadetBlue;
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(presumedTermination);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(suspendDate);
            groupBox1.Controls.Add(suspendBtn);
            groupBox1.Controls.Add(descriptionBtn);
            groupBox1.Controls.Add(idBtn);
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
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 312);
            label4.Name = "label4";
            label4.Size = new Size(201, 25);
            label4.TabIndex = 13;
            label4.Text = "Presumed Termination";
            // 
            // presumedTermination
            // 
            presumedTermination.Location = new Point(233, 306);
            presumedTermination.Name = "presumedTermination";
            presumedTermination.Size = new Size(289, 32);
            presumedTermination.TabIndex = 12;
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
            // suspendDate
            // 
            suspendDate.Location = new Point(233, 250);
            suspendDate.Name = "suspendDate";
            suspendDate.Size = new Size(289, 32);
            suspendDate.TabIndex = 10;
            // 
            // suspendBtn
            // 
            suspendBtn.ForeColor = SystemColors.ControlText;
            suspendBtn.Location = new Point(705, 125);
            suspendBtn.Name = "suspendBtn";
            suspendBtn.Size = new Size(94, 44);
            suspendBtn.TabIndex = 2;
            suspendBtn.Text = "Suspend";
            suspendBtn.UseVisualStyleBackColor = true;
            suspendBtn.Click += suspendBtn_Click;
            // 
            // descriptionBtn
            // 
            descriptionBtn.Location = new Point(233, 159);
            descriptionBtn.Multiline = true;
            descriptionBtn.Name = "descriptionBtn";
            descriptionBtn.PlaceholderText = "Description...";
            descriptionBtn.Size = new Size(216, 64);
            descriptionBtn.TabIndex = 9;
            // 
            // idBtn
            // 
            idBtn.Location = new Point(233, 99);
            idBtn.Name = "idBtn";
            idBtn.PlaceholderText = "Id...";
            idBtn.Size = new Size(216, 32);
            idBtn.TabIndex = 5;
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
            Load += suspendMember_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button search;
        private TextBox searchBtn;
        private DataGridView dataGridView1;
        private GroupBox groupBox1;
        private Label label3;
        private DateTimePicker suspendDate;
        private Button suspendBtn;
        private TextBox descriptionBtn;
        private TextBox idBtn;
        private Label label2;
        private Label label1;
        private Label label4;
        private DateTimePicker presumedTermination;
    }
}