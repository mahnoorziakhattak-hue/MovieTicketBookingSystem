using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MovieTicketBookingSystem
{
    public partial class AddMovie : Form
    {
        public AddMovie()
        {
            InitializeComponent();
        }

        private void AddMovie_Load(object sender, EventArgs e)
        {
            // Add options in ComboBox
            cmbType.Items.Add("VIP");
            cmbType.Items.Add("Standard");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Check if fields are empty
            if (txtTitle.Text == "" || txtTime.Text == "" || cmbType.Text == "" || txtPrice.Text == "")
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            try
            {
                MySqlConnection conn = new MySqlConnection(
                "server=localhost;user id=root;password=;database=movie_booking");

                conn.Open();

                string query = "INSERT INTO movies(title,time,type,price) VALUES(@t,@time,@type,@price)";
                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@t", txtTitle.Text);
                cmd.Parameters.AddWithValue("@time", txtTime.Text);
                cmd.Parameters.AddWithValue("@type", cmbType.Text);
                cmd.Parameters.AddWithValue("@price", txtPrice.Text);

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Movie Added Successfully!");

                // Clear fields
                txtTitle.Clear();
                txtTime.Clear();
                cmbType.SelectedIndex = -1;
                txtPrice.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnAddMovie_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text == "" || txtTime.Text == "" || cmbType.Text == "" || txtPrice.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            try
            {
                MySqlConnection conn = new MySqlConnection(
                    "server=localhost;user id=root;password=;database=movie_booking");

                conn.Open();

                string query = "INSERT INTO movies(title,time,type,price) VALUES(@t,@time,@type,@price)";
                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@t", txtTitle.Text);
                cmd.Parameters.AddWithValue("@time", txtTime.Text);
                cmd.Parameters.AddWithValue("@type", cmbType.Text);
                cmd.Parameters.AddWithValue("@price", txtPrice.Text);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Movie Added Successfully!");

                txtTitle.Clear();
                txtTime.Clear();
                cmbType.SelectedIndex = -1;
                txtPrice.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}