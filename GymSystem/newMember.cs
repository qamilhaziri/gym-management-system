using Google.Protobuf.WellKnownTypes;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GymSystem
{
    public partial class newMember : Form
    {

        string connStr = "Server=localhost;Database=gymsystem;Uid=root;Pwd=";

        public newMember()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connStr);

                conn.Open();

                string query = "INSERT INTO member( firstName, lastName, gender, phoneNumber, dateOfBirth, joinDate, address) VALUES (@firstName,@lastName,@gender,@phone,@dateOfBirth,@joinDate,@address)";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@firstName", firstNameTB.Text);
                cmd.Parameters.AddWithValue("@lastName", lastNameTB.Text);
                cmd.Parameters.AddWithValue("@dateOfBirth", dateOfBirthDTP.Value.Date);
                cmd.Parameters.AddWithValue("@gender", maleRB.Checked ? "M" : "F");
                cmd.Parameters.AddWithValue("@phone", phoneTB.Text);
                cmd.Parameters.AddWithValue("@joinDate", joinDateDTP.Value.Date);
                cmd.Parameters.AddWithValue("@address", addressTB.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("New member is added successfully");

                conn.Close();

                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while creating !");

            }

        }
    }
}
