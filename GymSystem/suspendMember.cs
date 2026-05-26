using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace GymSystem
{
    public partial class suspendMember : Form
    {
        string connStr = "Server=localhost;Database=gymsystem;UID=root;pwd=";
        public suspendMember()
        {
            InitializeComponent();
        }

        private void suspendMember_Load(object sender, EventArgs e)
        {
            listMembers();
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

        private void search_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connStr);

                conn.Open();

                string query = "Select * from member where firstName like @name";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", "%" + idBtn.Text + "%");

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
                idBtn.Text = dataGridView1.CurrentRow.Cells["memberId"].Value.ToString();

            }
        }

        private void suspendBtn_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connStr);

                conn.Open();

                string query = "INSERT INTO suspendmember( memberId, description, suspendDate,presumedTermination) VALUES (@memberId,@description,@suspendDate,@presumedTermination)";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@memberId", Convert.ToInt32(idBtn.Text));
                cmd.Parameters.AddWithValue("@description", descriptionBtn.Text);
                cmd.Parameters.AddWithValue("@suspendDate", suspendDate.Value);
                cmd.Parameters.AddWithValue("@presumedTermination", presumedTermination.Value);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Suspend is added successfully");

                conn.Close();

                clean();



            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while creating !");

            }
        }

        void clean()
        {
            idBtn.Clear();
            descriptionBtn.Clear();
            suspendDate.Value = DateTime.Now;
            presumedTermination.Value = DateTime.Now;


        }
    }
    }
