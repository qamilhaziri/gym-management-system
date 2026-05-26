using MySql.Data.MySqlClient;

namespace GymSystem
{
    public partial class loginForm : Form
    {
        private string connStr = "Server=localhost;Database=gymsystem;Uid=root;Pwd=;";

       
        public loginForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string email = emailTb.Text;
            string password = pwTB.Text;

            try
            {
                MySqlConnection conn = new MySqlConnection(connStr);

                conn.Open();

                string Query = "Select * from users where email = @email and password = @password";

                MySqlCommand cmd = new MySqlCommand(Query, conn);

                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@password", password);

                MySqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    MessageBox.Show("Welcome");


                    dashboard dash = new dashboard();
                    dash.Show();

                    this.Hide();

                }
                else
                {
                    MessageBox.Show("The data is incorrect.Please try again !");
                }

                conn.Close();
            }catch (Exception ex) 
                {
                MessageBox.Show("Error during sign in");
                }
        }
    }
}
