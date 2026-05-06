using System;
using MySql.Data.MySqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace MovieTicketBookingSystem
{
    public partial class SeatSelection : Form
    {

        public string SelectedMovieId;
        public string SelectedUserId = "1";

        MySqlConnection conn = new MySqlConnection(
"server=localhost;user id=root;password=;database=movie_booking"
);
        string selectedSeat = "";

        public SeatSelection()
        {
            InitializeComponent();
        }

        private void ResetSeats()
        {
            btnA1.BackColor = Color.White;
            btnA2.BackColor = Color.White;
            btnA3.BackColor = Color.White;

            btnB1.BackColor = Color.White;
            btnB2.BackColor = Color.White;
            btnB3.BackColor = Color.White;

            btnC1.BackColor = Color.White;
            btnC2.BackColor = Color.White;
            btnC3.BackColor = Color.White;
        }

        private void SeatSelection_Load(object sender, EventArgs e)
        {

        }

        private void btnA1_Click(object sender, EventArgs e)
        {
            ResetSeats();
            selectedSeat = "A1";
            btnA1.BackColor = Color.Green;
            lblSelectedSeat.Text = "Selected Seat: A1";
        }

        private void btnA2_Click(object sender, EventArgs e)
        {
            ResetSeats();
            selectedSeat = "A2";
            btnA2.BackColor = Color.Green;
            lblSelectedSeat.Text = "Selected Seat: A2";
        }

        private void btnA3_Click(object sender, EventArgs e)
        {
            ResetSeats();
            selectedSeat = "A3";
            btnA3.BackColor = Color.Green;
            lblSelectedSeat.Text = "Selected Seat: A3";
        }

        private void btnB1_Click(object sender, EventArgs e)
        {
            ResetSeats();
            selectedSeat = "B1";
            btnB1.BackColor = Color.Green;
            lblSelectedSeat.Text = "Selected Seat: B1";
        }

        private void btnB2_Click(object sender, EventArgs e)
        {
            ResetSeats();
            selectedSeat = "B2";
            btnB2.BackColor = Color.Green;
            lblSelectedSeat.Text = "Selected Seat: B2";
        }

        private void btnB3_Click(object sender, EventArgs e)
        {
            ResetSeats();
            selectedSeat = "B3";
            btnB3.BackColor = Color.Green;
            lblSelectedSeat.Text = "Selected Seat: B3";
        }

        private void btnC1_Click(object sender, EventArgs e)
        {
            ResetSeats();
            selectedSeat = "C1";
            btnC1.BackColor = Color.Green;
            lblSelectedSeat.Text = "Selected Seat: C1";
        }

        private void btnC2_Click(object sender, EventArgs e)
        {
            ResetSeats();
            selectedSeat = "C2";
            btnC2.BackColor = Color.Green;
            lblSelectedSeat.Text = "Selected Seat: C2";
        }

        private void btnC3_Click(object sender, EventArgs e)
        {
            ResetSeats();
            selectedSeat = "C3";
            btnC3.BackColor = Color.Green;
            lblSelectedSeat.Text = "Selected Seat: C3";
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedSeat))
            {
                MessageBox.Show("Please select a seat first!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Confirm booking for " + selectedSeat + "?",
                "Confirm Booking",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.No)
                return;

            // Lock seat
            switch (selectedSeat)
            {
                case "A1": btnA1.Enabled = false; btnA1.BackColor = Color.Red; break;
                case "A2": btnA2.Enabled = false; btnA2.BackColor = Color.Red; break;
                case "A3": btnA3.Enabled = false; btnA3.BackColor = Color.Red; break;

                case "B1": btnB1.Enabled = false; btnB1.BackColor = Color.Red; break;
                case "B2": btnB2.Enabled = false; btnB2.BackColor = Color.Red; break;
                case "B3": btnB3.Enabled = false; btnB3.BackColor = Color.Red; break;

                case "C1": btnC1.Enabled = false; btnC1.BackColor = Color.Red; break;
                case "C2": btnC2.Enabled = false; btnC2.BackColor = Color.Red; break;
                case "C3": btnC3.Enabled = false; btnC3.BackColor = Color.Red; break;
            }

            MessageBox.Show("🎬 " + selectedSeat + " booked successfully!");
            conn.Open();

            string query = "INSERT INTO bookings(user_id, movie_id, seat) VALUES (@user, @movie, @seat)";
            MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@user", SelectedUserId);
            cmd.Parameters.AddWithValue("@movie", SelectedMovieId);
            cmd.Parameters.AddWithValue("@seat", selectedSeat);

            cmd.ExecuteNonQuery();

            conn.Close();
            selectedSeat = "";
            lblSelectedSeat.Text = "Selected Seat: None";
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            selectedSeat = "";
            lblSelectedSeat.Text = "Selected Seat: None";

            btnA1.Enabled = true; btnA1.BackColor = Color.White;
            btnA2.Enabled = true; btnA2.BackColor = Color.White;
            btnA3.Enabled = true; btnA3.BackColor = Color.White;

            btnB1.Enabled = true; btnB1.BackColor = Color.White;
            btnB2.Enabled = true; btnB2.BackColor = Color.White;
            btnB3.Enabled = true; btnB3.BackColor = Color.White;

            btnC1.Enabled = true; btnC1.BackColor = Color.White;
            btnC2.Enabled = true; btnC2.BackColor = Color.White;
            btnC3.Enabled = true; btnC3.BackColor = Color.White;
        }
    }
    }

