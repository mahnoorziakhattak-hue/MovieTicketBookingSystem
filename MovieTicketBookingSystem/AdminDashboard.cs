using System;
using System.Windows.Forms;

namespace MovieTicketBookingSystem
{
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();

            btn1.Click += btn1_Click;
            btn2.Click += btn2_Click;
        }

        private void btnAddMovie_Click(object sender, EventArgs e)
        {
            AddMovie form = new AddMovie();
            form.Show();
        }

        private void btnViewBookings_Click(object sender, EventArgs e)
        {
            ViewBookings form = new ViewBookings();
            form.Show();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            AddMovie form = new AddMovie();
            form.Show();
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            ViewBookings form = new ViewBookings();
            form.Show();
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {

        }
    }
}