using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MovieTicketBookingSystem
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void Home_Load(object sender, EventArgs e)
        {
            LoadMovies();
        }

        // Load movies from database
        private void LoadMovies()
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(
                    "server=localhost;user id=root;password=;database=movie_booking");

                conn.Open();

                string query = "SELECT id, title, time, type, price FROM movies";
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvMovies.DataSource = dt;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Select movie from grid
        private void dgvMovies_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                lblSelectedMovie.Text =
                    dgvMovies.Rows[e.RowIndex].Cells["title"].Value.ToString();
            }
        }

        // Book ticket
        private void btnBook_Click(object sender, EventArgs e)
        {
            if (dgvMovies.CurrentRow != null)
            {
                string movieId = dgvMovies.CurrentRow.Cells["id"].Value.ToString();

                SeatSelection seat = new SeatSelection();
                seat.SelectedMovieId = movieId;
                seat.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Please select a movie first");
            }
        }
    }
}