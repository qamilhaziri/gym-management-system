using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Numerics;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace GymSystem
{
    public partial class equipment : Form
    {
        string connStr = "Server=localhost;Database=gymsystem;UID=root;pwd=";
        public equipment()
        {
            InitializeComponent();


        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connStr);

                conn.Open();

                string query = "INSERT INTO equipment( name, description, muscleUsed, cost, quantity) VALUES (@name,@description,@muscleUsed,@cost,@quantity)";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@name", nameTb.Text);
                cmd.Parameters.AddWithValue("@description", descriptionTb.Text);
                cmd.Parameters.AddWithValue("@muscleUsed", muscleUsedTb.Text);
                cmd.Parameters.AddWithValue("@cost", costNup.Value);
                cmd.Parameters.AddWithValue("@quantity", quantityNup.Value);

                cmd.ExecuteNonQuery();

                MessageBox.Show("New equipment is added successfully");

                conn.Close();

                clean();
                listEquipment();


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while creating !");

            }
        }

        private void searchBtn_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connStr);

                conn.Open();

                string query = "Select * from equipment where name like @name";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", "%" + nameSearchTb.Text + "%");

                MySqlDataAdapter data = new MySqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                data.Fill(dt);

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {

            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                nameTb.Text = dataGridView1.CurrentRow.Cells["name"].Value.ToString();
                descriptionTb.Text = dataGridView1.CurrentRow.Cells["description"].Value.ToString();
                muscleUsedTb.Text = dataGridView1.CurrentRow.Cells["muscleUsed"].Value.ToString();
                costNup.Value = Convert.ToDecimal(dataGridView1.CurrentRow.Cells["cost"].Value);
                quantityNup.Value = Convert.ToDecimal(dataGridView1.CurrentRow.Cells["quantity"].Value);
            }
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {


            BigInteger id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["equipmentId"].Value);

            if (id != null)
            {

                DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete it?",
                "Caution",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
                );
                if (answer == DialogResult.Yes)
                {
                    MySqlConnection conn = new MySqlConnection(connStr);
                    conn.Open();
                    string query = "Delete from equipment where equipmentId = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("The equipment is successfully deleted");
                    conn.Close();

                    listEquipment();
                }
            }
        }



        void clean()
        {
            nameTb.Clear();
            descriptionTb.Clear();
            muscleUsedTb.Clear();
            costNup.Value = 0.00M;
            quantityNup.Value = 0.00M;

        }

        void listEquipment()
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connStr);
                conn.Open();
                string sql = "SELECT * FROM equipment";
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void equipment_Load(object sender, EventArgs e)
        {
            listEquipment();
        }

        private void editBtn_Click(object sender, EventArgs e)
        {

            try
            {
                MySqlConnection conn = new MySqlConnection(connStr);
                conn.Open();
                string sql = "UPDATE equipment SET name=@name,description=@description,muscleUsed=@muscleUsed,cost=@cost,quantity=@quantity WHERE equipmentId=@id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", dataGridView1.CurrentRow.Cells["equipmentId"]
                .Value);
                cmd.Parameters.AddWithValue("@name", nameTb.Text);
                cmd.Parameters.AddWithValue("@description", descriptionTb.Text);
                cmd.Parameters.AddWithValue("@muscleUsed", muscleUsedTb.Text);
                cmd.Parameters.AddWithValue("@cost",costNup.Value);
                cmd.Parameters.AddWithValue("@quantity", quantityNup.Value);


                cmd.ExecuteNonQuery();
                MessageBox.Show("Edited successfully !");
                conn.Close();

                listEquipment();
                clean();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
