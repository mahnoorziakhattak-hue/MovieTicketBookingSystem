using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MovieTicketBookingSystem
{
    public partial class ViewBookings : Form
    {
        public ViewBookings()
        {
            InitializeComponent();
        }

        private void Viewbooking_Load(object sender, EventArgs e)
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(
                    "server=localhost;user id=root;password=;database=movie_booking");

                conn.Open();

                string query = @"
        SELECT 
            b.id,
            u.name AS user,
            m.title AS movie,
            b.seat
        FROM bookings b
        JOIN users u ON b.user_id = u.id
        JOIN movies m ON b.movie_id = m.id";

                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvBookings.DataSource = dt;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void LoadBookings()
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(
                    "server=localhost;user id=root;password=;database=movie_booking");

                conn.Open();

                string query = "SELECT * FROM bookings";
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvBookings.DataSource = dt;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgvBookings_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // optional: leave empty for now
        }
    }
}