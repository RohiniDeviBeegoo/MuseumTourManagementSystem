using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Globalization;
using MuseumTourManagement.Core.DataStructures;
using MuseumTourManagement.Core.Models;

namespace MuseumTourManagement.Forms
{
    public partial class BookingForm : Form
    {
        private readonly TourManager _tourManager;
        private readonly int _startTourId;
        //the tours shown in cboTour, the same order as the dropdown
        private readonly List<Tour> _bookableTours = new List<Tour>();

        //startTourId: the tour to select first (from ToursForm); 0 means none
        public BookingForm(TourManager tourManager, int startTourId = 0)
        {
            InitializeComponent();
            FormStyle.GreyWhenDisabled(btnConfirm);
            _tourManager = tourManager;
            _startTourId = startTourId;

            //every ticket box updates the totals when its number changes
            nudAdults.ValueChanged += TicketNumber_Changed;
            nudChildren.ValueChanged += TicketNumber_Changed;
            nudStudents.ValueChanged += TicketNumber_Changed;
            nudSeniors.ValueChanged += TicketNumber_Changed;

            btnConfirm.Click += btnConfirm_Click;
            btnCancel.Click += btnCancel_Click;
        }

        //the tour picked in the dropdown, or null if none is picked
        private Tour? SelectedTour()
        {
            int index = cboTour.SelectedIndex;
            if (index < 0 || index >= _bookableTours.Count)
            {
                return null;
            }
            return _bookableTours[index];
        }

        //builds a booking from what the visitor entered
        private Booking BookingFromForm(Tour tour)
        {
            Booking b = new Booking();
            b.TourId = tour.TourId;
            b.VisitorName = txtVisitorName.Text.Trim();
            b.VisitorEmail = txtVisitorEmail.Text.Trim();
            b.Adults = (int)nudAdults.Value;
            b.Children = (int)nudChildren.Value;
            b.Students = (int)nudStudents.Value;
            b.Seniors = (int)nudSeniors.Value;
            return b;
        }

        //prices are shown in pounds with 2 decimals, rounded like the database
        private static string Money(decimal amount)
        {
            return "\u00A3" + Math.Round(amount, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.InvariantCulture);
        }

        //a different tour was chosen: show its places left and the price of each ticket type
        private void cboTour_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            Tour? tour = SelectedTour();
            if (tour == null)
            {
                return;
            }

            lblPlacesLeft.Text = tour.PlacesLeft.ToString();
            lblAdultPrice.Text = Money(tour.Price);
            lblChildPrice.Text = Money(tour.Price * TourManager.ChildRate);
            lblStudentPrice.Text = Money(tour.Price * TourManager.StudentRate);
            lblSeniorPrice.Text = Money(tour.Price * TourManager.SeniorRate);
            UpdateTotals();
        }

        //one of the four ticket numbers changed
        private void TicketNumber_Changed(object? sender, EventArgs e)
        {
            UpdateTotals();
        }

        //shows the total places and the total price, worked out by TourManager
        private void UpdateTotals()
        {
            Tour? tour = SelectedTour();
            if (tour == null)
            {
                return;
            }

            Booking b = BookingFromForm(tour);
            lblTotalPlaces.Text = b.TotalPlaces.ToString();
            lblTotalPrice.Text = Money(_tourManager.CalculateTotalPrice(b, tour.Price));
        }

        //when the form opens: fill the dropdown with the tours that still have places
        private void BookingForm_Load(object sender, EventArgs e)
        {
            //FilterTours with no filters gives every scheduled tour that has not started, in time order
            Tour[] upcoming = _tourManager.FilterTours(null, null, null, false, null, DateTime.Now);

            foreach (Tour t in upcoming)
            {
                if (t.PlacesLeft > 0)
                {
                    _bookableTours.Add(t);

                    cboTour.Items.Add(t.StartTime.ToString("ddd dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture) + " - " + t.Title);
                }
            }

            if (_bookableTours.Count == 0)
            {
                MessageBox.Show("There are no tours with places left to book.", "Book a tour",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnConfirm.Enabled = false;
                return;
            }

            //select the tour chosen in ToursForm, otherwise the first one
            int index = 0;
            for (int i = 0; i < _bookableTours.Count; i++)
            {
                if (_bookableTours[i].TourId == _startTourId)
                {
                    index = i;
                    break;
                }
            }
            cboTour.SelectedIndex = index;
        }

        //saves the booking; TourManager checks every rule and SQL Server creates the booking ID
        private void btnConfirm_Click(object? sender, EventArgs e)
        {
            Tour? tour = SelectedTour();
            if (tour == null)
            {
                MessageBox.Show("Please choose a tour.", "Book a tour", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Booking b = BookingFromForm(tour);
            try
            {
                _tourManager.AddBooking(b, DateTime.Now);
            }
            catch (ArgumentException ex)
            {
                //a field is wrong, for example a blank name or an email without @
                MessageBox.Show(ex.Message, "Please check the booking", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (InvalidOperationException ex)
            {
                //the tour cannot be booked, for example it has started or has too few places left
                MessageBox.Show(ex.Message, "Booking not possible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (KeyNotFoundException)
            {
                //the tour was removed after the form was opened
                MessageBox.Show("This tour no longer exists. Please choose another tour.", "Booking not possible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (Exception)
            {
                //for example the database cannot be reached
                MessageBox.Show("Please try again.", "Book a tour", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //saved: show the new booking ID so the visitor can note it, and lock the form
            lblBookingId.Text = b.BookingId.ToString();
            lblPlacesLeft.Text = tour.PlacesLeft.ToString();
            lblTotalPrice.Text = Money(b.TotalPrice);
            LockForm();

            MessageBox.Show("Booking confirmed. Your booking ID is " + b.BookingId + ".", "Book a tour", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //closes the form without saving
        private void btnCancel_Click(object? sender, EventArgs e)
        {
            Close();
        }

        //after saving, nothing can be changed; Cancel becomes Close
        private void LockForm()
        {
            cboTour.Enabled = false;
            txtVisitorName.ReadOnly = true;
            txtVisitorEmail.ReadOnly = true;
            nudAdults.Enabled = false;
            nudChildren.Enabled = false;
            nudStudents.Enabled = false;
            nudSeniors.Enabled = false;
            btnConfirm.Enabled = false;
            btnCancel.Text = "Close";
        }
    }
}