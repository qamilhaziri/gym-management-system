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
    public partial class searchMember : Form
    {
        string connStr = "Server=localhost;Database=gymsystem;UID=root;pwd=";
        public searchMember()
        {
            InitializeComponent();
        }


        public void listMembers()
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connStr);
                conn.Open();
                string sql = "SELECT * FROM member";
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

        private void searchMember_Load(object sender, EventArgs e)
        {
            listMembers();
        }

        private void searchBtn_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connStr);

                conn.Open();

                string query = "Select * from member where firstName like @name";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", "%" + name.Text + "%");

                MySqlDataAdapter data = new MySqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                data.Fill(dt);

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            System.Numerics.BigInteger id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["memberId"].Value);



            if (id != null)
            {
                string firstName = dataGridView1.CurrentRow.Cells["firstName"].Value.ToString();
                string lastName = dataGridView1.CurrentRow.Cells["lastName"].Value.ToString();
                string gender = dataGridView1.CurrentRow.Cells["gender"].Value.ToString();
                string phoneNumber = dataGridView1.CurrentRow.Cells["phoneNumber"].Value.ToString();
                DateTime dateOfBirth = Convert.ToDateTime(dataGridView1.CurrentRow.Cells["dateOfBirth"].Value);
                DateTime joinDate = Convert.ToDateTime(dataGridView1.CurrentRow.Cells["joinDate"].Value);
                string address = dataGridView1.CurrentRow.Cells["address"].Value.ToString();

                editMember editMember = new editMember(id, firstName, lastName, gender, phoneNumber, dateOfBirth, joinDate, address, this);
                editMember.ShowDialog();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            System.Numerics.BigInteger id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["memberId"].Value);



            if (id != null)
            { 
                membership membership = new membership(id);
                membership.ShowDialog();
            }
        }
    }
}
