namespace LibraryBookTracker
{
    public partial class FormDashboard : Form
    {
        public FormDashboard()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnManageBooks_Click(object sender, EventArgs e)
        {
            new FormManageBooks().Show();
        }

        private void btnBorrowBook_Click(object sender, EventArgs e)
        {
            new FormBorrowBook().Show();
        }

        private void btnReturnBook_Click(object sender, EventArgs e)
        {
            new FormReturnBook().Show();
        }

        private void btnTrackOverdue_Click(object sender, EventArgs e)
        {
            new FormTrackOverdue().Show();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            new FormReports().Show();
        }

        private void btnNotifications_Click(object sender, EventArgs e)
        {
            new FormNotifications().Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
