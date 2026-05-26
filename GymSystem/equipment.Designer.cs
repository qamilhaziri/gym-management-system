namespace GymSystem
{
    partial class equipment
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
            groupBox1 = new GroupBox();
            costNup = new NumericUpDown();
            deleteBtn = new Button();
            editBtn = new Button();
            saveBtn = new Button();
            descriptionTb = new TextBox();
            quantityNup = new NumericUpDown();
            muscleUsedTb = new TextBox();
            nameTb = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            searchBtn = new Button();
            nameSearchTb = new TextBox();
            dataGridView1 = new DataGridView();
            panel1 = new Panel();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)costNup).BeginInit();
            ((System.ComponentModel.ISupportInitialize)quantityNup).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.CadetBlue;
            groupBox1.Controls.Add(costNup);
            groupBox1.Controls.Add(deleteBtn);
            groupBox1.Controls.Add(editBtn);
            groupBox1.Controls.Add(saveBtn);
            groupBox1.Controls.Add(descriptionTb);
            groupBox1.Controls.Add(quantityNup);
            groupBox1.Controls.Add(muscleUsedTb);
            groupBox1.Controls.Add(nameTb);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 11F);
            groupBox1.ForeColor = SystemColors.HighlightText;
            groupBox1.Location = new Point(77, 32);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(915, 316);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Equipment";
            // 
            // costNup
            // 
            costNup.DecimalPlaces = 2;
            costNup.Location = new Point(233, 213);
            costNup.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            costNup.Name = "costNup";
            costNup.Size = new Size(150, 32);
            costNup.TabIndex = 12;
            // 
            // deleteBtn
            // 
            deleteBtn.ForeColor = SystemColors.ControlText;
            deleteBtn.Location = new Point(705, 196);
            deleteBtn.Name = "deleteBtn";
            deleteBtn.Size = new Size(94, 45);
            deleteBtn.TabIndex = 1;
            deleteBtn.Text = "Delete";
            deleteBtn.UseVisualStyleBackColor = true;
            deleteBtn.Click += deleteBtn_Click;
            // 
            // editBtn
            // 
            editBtn.ForeColor = SystemColors.ControlText;
            editBtn.Location = new Point(705, 125);
            editBtn.Name = "editBtn";
            editBtn.Size = new Size(94, 44);
            editBtn.TabIndex = 2;
            editBtn.Text = "Edit";
            editBtn.UseVisualStyleBackColor = true;
            editBtn.Click += editBtn_Click;
            // 
            // saveBtn
            // 
            saveBtn.ForeColor = SystemColors.ControlText;
            saveBtn.Location = new Point(705, 47);
            saveBtn.Name = "saveBtn";
            saveBtn.Size = new Size(94, 46);
            saveBtn.TabIndex = 3;
            saveBtn.Text = "Save";
            saveBtn.UseVisualStyleBackColor = true;
            saveBtn.Click += saveBtn_Click;
            // 
            // descriptionTb
            // 
            descriptionTb.Location = new Point(233, 90);
            descriptionTb.Multiline = true;
            descriptionTb.Name = "descriptionTb";
            descriptionTb.PlaceholderText = "Description...";
            descriptionTb.Size = new Size(216, 64);
            descriptionTb.TabIndex = 9;
            // 
            // quantityNup
            // 
            quantityNup.Location = new Point(233, 262);
            quantityNup.Name = "quantityNup";
            quantityNup.Size = new Size(150, 32);
            quantityNup.TabIndex = 8;
            // 
            // muscleUsedTb
            // 
            muscleUsedTb.Location = new Point(233, 167);
            muscleUsedTb.Name = "muscleUsedTb";
            muscleUsedTb.PlaceholderText = "Muscle Used...";
            muscleUsedTb.Size = new Size(216, 32);
            muscleUsedTb.TabIndex = 6;
            // 
            // nameTb
            // 
            nameTb.Location = new Point(233, 44);
            nameTb.Name = "nameTb";
            nameTb.PlaceholderText = "Name...";
            nameTb.Size = new Size(216, 32);
            nameTb.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13F);
            label5.ForeColor = SystemColors.HighlightText;
            label5.Location = new Point(22, 262);
            label5.Name = "label5";
            label5.Size = new Size(95, 30);
            label5.TabIndex = 4;
            label5.Text = "Quantity";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13F);
            label4.ForeColor = SystemColors.HighlightText;
            label4.Location = new Point(22, 211);
            label4.Name = "label4";
            label4.Size = new Size(56, 30);
            label4.TabIndex = 3;
            label4.Text = "Cost";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13F);
            label3.ForeColor = SystemColors.HighlightText;
            label3.Location = new Point(22, 167);
            label3.Name = "label3";
            label3.Size = new Size(126, 30);
            label3.TabIndex = 2;
            label3.Text = "Musle Used";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13F);
            label2.ForeColor = SystemColors.HighlightText;
            label2.Location = new Point(22, 87);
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
            label1.Location = new Point(22, 41);
            label1.Name = "label1";
            label1.Size = new Size(181, 30);
            label1.TabIndex = 0;
            label1.Text = "Equipment Name";
            // 
            // searchBtn
            // 
            searchBtn.Location = new Point(221, 21);
            searchBtn.Name = "searchBtn";
            searchBtn.Size = new Size(94, 37);
            searchBtn.TabIndex = 1;
            searchBtn.Text = "Search";
            searchBtn.UseVisualStyleBackColor = true;
            searchBtn.Click += searchBtn_Click;
            // 
            // nameSearchTb
            // 
            nameSearchTb.Location = new Point(46, 26);
            nameSearchTb.Name = "nameSearchTb";
            nameSearchTb.PlaceholderText = "Name...";
            nameSearchTb.Size = new Size(169, 27);
            nameSearchTb.TabIndex = 2;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(77, 464);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(915, 239);
            dataGridView1.TabIndex = 3;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // panel1
            // 
            panel1.BackColor = Color.CadetBlue;
            panel1.Controls.Add(searchBtn);
            panel1.Controls.Add(nameSearchTb);
            panel1.Location = new Point(634, 363);
            panel1.Name = "panel1";
            panel1.Size = new Size(358, 85);
            panel1.TabIndex = 4;
            // 
            // equipment
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1061, 715);
            Controls.Add(panel1);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox1);
            Name = "equipment";
            Text = "equipment";
            Load += equipment_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)costNup).EndInit();
            ((System.ComponentModel.ISupportInitialize)quantityNup).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private NumericUpDown quantityNup;
        private TextBox muscleUsedTb;
        private TextBox nameTb;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button deleteBtn;
        private Button editBtn;
        private Button saveBtn;
        private TextBox descriptionTb;
        private Button searchBtn;
        private TextBox nameSearchTb;
        private DataGridView dataGridView1;
        private Panel panel1;
        private NumericUpDown costNup;
    }
}