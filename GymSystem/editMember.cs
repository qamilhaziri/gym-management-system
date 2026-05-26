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

    public partial class editMember : Form
    {

        BigInteger id;
        string connStr = "Server=localhost;Database=gymsystem;UID=root;pwd=";
        searchMember searchMember;
        public editMember(BigInteger id, string firstName,
            string lastName,
            string gender,
            string phoneNumber,
            DateTime dateOfBirth,
            DateTime joinDate,
            string address,
            searchMember searchMember)
        {
            InitializeComponent();

            this.id = id;
            nameTb.Text = firstName;
            lastNameTb.Text = lastName;
            phoneNumberTb.Text = phoneNumber;
            dateOfBirthP.Value = dateOfBirth;
            joinDateP.Value = joinDate;
            addressTb.Text = address;

            if (gender == "M")
                M.Checked = true;
            else
                F.Checked = true;

            this.searchMember = searchMember;

        }

        private void editBtn_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connStr);
                conn.Open();
                string sql = "UPDATE member SET firstName=@name,lastName=@lastName,gender=@gender,phoneNumber=@phoneNumber,dateOfBirth=@date,joinDate=@joinDate,address=@address WHERE memberId=@id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", nameTb.Text);
                cmd.Parameters.AddWithValue("@lastName", lastNameTb.Text);
                cmd.Parameters.AddWithValue("@gender", M.Checked ? "M" : "F");
                cmd.Parameters.AddWithValue("@phoneNumber", phoneNumberTb.Text);
                cmd.Parameters.AddWithValue("@date", dateOfBirthP.Value);
                cmd.Parameters.AddWithValue("@joinDate", joinDateP.Value);
                cmd.Parameters.AddWithValue("@address", addressTb.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Edited successfully !");
                conn.Close();

                searchMember.listMembers();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
