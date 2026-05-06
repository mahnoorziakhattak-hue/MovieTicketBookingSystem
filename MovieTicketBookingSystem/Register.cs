using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MovieTicketBookingSystem
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Check empty fields
            if (txtUsername.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            try
            {
                MySqlConnection conn = new MySqlConnection(
                    "server=localhost;user id=root;password=;database=movie_booking");

                conn.Open();

                string query = "INSERT INTO users(name, password, role) VALUES(@n,@p,'user')";
                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@n", txtUsername.Text);
                cmd.Parameters.AddWithValue("@p", txtPassword.Text);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Registered Successfully!");

                this.Close(); // close register form
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void Register_Load(object sender, EventArgs e)
        {

        }
    }
}