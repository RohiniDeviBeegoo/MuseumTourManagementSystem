using MuseumTourManagement.Core.DataStructures;
using MuseumTourManagement.Core.Models;
using System.Globalization;

namespace MuseumTourManagement.Forms
{
    //Form to find a booking by its ID and cancel it, built with Windows Forms (Microsoft, no date a)
    public partial class ManageBookingsForm : Form
    {
        private readonly TourManager _manager;

        private Booking? _booking;

        public ManageBookingsForm(TourManager manager)
        {
            InitializeComponent();
            FormStyle.GreyWhenDisabled(btnCancelBooking);
            _manager = manager;
        }

        //Find Button
        private void btnFind_Click(object sender, EventArgs e)
        {
            ClearDetails();

            if (!int.TryParse(txtBookingId.Text.Trim(), out int bookingId) || bookingId < 1)
            {
                MessageBox.Show("Enter a booking ID that is a whole number above 0.", "Manage bookings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBookingId.Focus();

                return;
            }

            try
            {
                _booking = _manager.GetBooking(bookingId);
                ShowDetails(_booking);
            }
            catch (KeyNotFoundException)
            {
                MessageBox.Show("Booking not found", "Manage bookings", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not look up the booking.\n" + ex.Message, "Manage bookings", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Cancel Booking Button
        private void btnCancelBooking_Click(object sender, EventArgs e)
        {
            if (_booking == null)
            {
                return;
            }

            DialogResult answer = MessageBox.Show("Cancel booking " +_booking.BookingId + " for " + _booking.VisitorName + "?", "Manage bookings", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _manager.CancelBooking(_booking.BookingId, DateTime.Now);

                _booking = _manager.GetBooking(_booking.BookingId);
                ShowDetails(_booking);

                MessageBox.Show("Booking cancelled", "Manage bookings", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Manage bookings", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not cancel the booking.\n" + ex.Message, "Manage bookings", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Back Button
        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        //Helper (put a booking into the boxes)
        private void ShowDetails(Booking b)
        {
            Tour t = _manager.GetTour(b.TourId);

            txtVisitorName.Text = b.VisitorName;
            txtEmail.Text = b.VisitorEmail;
            txtTour.Text = t.Title;
            txtStartTime.Text = t.StartTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            txtAdultsChildren.Text = b.Adults + " / " + b.Children;
            txtStudentsSeniors.Text = b.Students + " / " + b.Seniors;
            txtTotalPrice.Text = "£" + b.TotalPrice.ToString("0.00", CultureInfo.InvariantCulture);

            if (t.Status == "Cancelled")
            {
                txtStatus.Text = b.Status + " (tour cancelled)";
            }
            else
            {
                txtStatus.Text = b.Status;
            }

            btnCancelBooking.Enabled = b.Status == "Confirmed";
        }

        private void ClearDetails()
        {
            _booking = null;
            txtVisitorName.Text = "";
            txtEmail.Text = "";
            txtTour.Text = "";
            txtStartTime.Text = "";
            txtAdultsChildren.Text = "";
            txtStudentsSeniors.Text = "";
            txtTotalPrice.Text = "";
            txtStatus.Text = "";
            btnCancelBooking.Enabled = false;
        }
    }
}