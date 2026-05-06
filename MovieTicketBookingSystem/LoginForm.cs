using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MovieTicketBookingSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection(
            "server=localhost;user id=root;password=;database=movie_booking");

            conn.Open();

            string query = "SELECT role FROM users WHERE name=@name AND password=@pass";
            MySqlCommand cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@name", txtUsername.Text);
            cmd.Parameters.AddWithValue("@pass", txtPassword.Text);

            object role = cmd.ExecuteScalar();

            if (role != null)
            {
                MessageBox.Show("Login Successful");

                if (role.ToString() == "admin")
                {
                    AdminDashboard admin = new AdminDashboard();
                    admin.Show();
                }
                else
                {
                    Home home = new Home();
                    home.Show();
                }

                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Login");
            }

            conn.Close();
        }

        private void btnOpenRegister_Click(object sender, EventArgs e)
        {
            Register r = new Register();
            r.Show();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Register r = new Register();
            r.Show();
        }
    }
}