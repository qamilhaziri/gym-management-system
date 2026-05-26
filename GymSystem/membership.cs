using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Numerics;
using System.Text;
using System.Windows.Forms;

namespace GymSystem
{
    public partial class membership : Form
    {
        BigInteger id;

        string connStr = "Server=localhost;Database=gymsystem;UID=root;pwd=";
        public membership(BigInteger id)
        {
            InitializeComponent();

            this.id = id;
        }

        private void save_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connStr);

                conn.Open();

                string query = "INSERT INTO membership( memberId, startDate, terminationDate, otherInfo, cost) VALUES (@memberId,@startDate,@terminationDate,@otherInfo,@cost)";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@memberId",id);
                cmd.Parameters.AddWithValue("@startDate", startDate.Value);
                cmd.Parameters.AddWithValue("@terminationDate",terminationDate.Value);
                cmd.Parameters.AddWithValue("@otherInfo",otherInfo.Text);
                cmd.Parameters.AddWithValue("@cost", cost.Value);
             
                cmd.ExecuteNonQuery();

                MessageBox.Show("New membership is added successfully");

                conn.Close();


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while creating !");

            }
        }
    }
}
