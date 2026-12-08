using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Globalization;
using MuseumTourManagement.Core.DataStructures;
using MuseumTourManagement.Core.Models;
using MuseumTourManagement.Data;

namespace MuseumTourManagement.Forms
{
    public partial class ToursForm : Form
    {
        private readonly TourManager _tourManager;
        //for the guide names and the route of each tour
        private readonly GuideData _guideData = new GuideData();
        private readonly TourStopData _tourStopData = new TourStopData();
        private readonly ExhibitData _exhibitData = new ExhibitData();
        //the tours shown in dgvTours, the same order as the rows
        private readonly List<Tour> _shownTours = new List<Tour>();
        //every guide and exhibit, read once when the form opens
        private Guide[] _guides = new Guide[0];
        private Exhibit[] _exhibits = new Exhibit[0];
        //the filters of the last search, used again after a booking
        private DateTime? _lastDay = null;
        private string? _lastTheme = null;
        private string? _lastLanguage = null;
        private bool _lastStepFree = false;
        private decimal? _lastMaxPrice = null;

        public ToursForm(TourManager tourManager)
        {
            InitializeComponent();
            //the rows must stay in the same order as _shownTours, sorted by start time with our merge sort
            foreach (DataGridViewColumn col in dgvTours.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            //the route must stay in stop order
            foreach (DataGridViewColumn col in dgvStops.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            _tourManager = tourManager;
            btnSearch.Click += btnSearch_Click;
            btnClear.Click += btnClear_Click;
            dgvTours.SelectionChanged += dgvTours_SelectionChanged;
            btnBookThisTour.Click += btnBookThisTour_Click;
            btnBack.Click += btnBack_Click;
        }

        //prices are shown in pounds with 2 decimals, the same as BookingForm
        private static string Money(decimal amount)
        {
            return "\u00A3" + Math.Round(amount, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.InvariantCulture);
        }

        //finds the guide's name from the guide ID saved in the tour
        private string GuideName(int guideId)
        {
            foreach (Guide g in _guides)
            {
                if (g.GuideId == guideId)
                {
                    return g.GuideName;
                }
            }
            return "-";
        }

        //the tour on the selected row of dgvTours, or null if no row is selected
        private Tour? SelectedTour()
        {
            if (dgvTours.SelectedRows.Count == 0)
            {
                return null;
            }
            int index = dgvTours.SelectedRows[0].Index;
            if (index < 0 || index >= _shownTours.Count)
            {
                return null;
            }
            return _shownTours[index];
        }

        //finds the exhibit with this ID, or null if it is not there
        private Exhibit? FindExhibit(int exhibitId)
        {
            foreach (Exhibit ex in _exhibits)
            {
                if (ex.ExhibitId == exhibitId)
                {
                    return ex;
                }
            }
            return null;
        }

        //puts the tours in dgvTours, one row per tour
        private void ShowTours(Tour[] tours)
        {
            dgvTours.Rows.Clear();
            _shownTours.Clear();
            foreach (Tour t in tours)
            {
                dgvTours.Rows.Add(t.StartTime.ToString("ddd dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture), t.Title, t.Theme, t.DurationMinutes, t.Language, t.StepFree ? "Yes" : "No", t.PlacesLeft, Money(t.Price), GuideName(t.GuideId));
                _shownTours.Add(t);
            }

            //a new list: show the route of the first selected row, or clear it
            ShowRoute();
        }

        //shows the route of the selected tour in dgvStops, and only allows booking when it has places left
        private void ShowRoute()
        {
            dgvStops.Rows.Clear();
            Tour? tour = SelectedTour();
            if (tour == null)
            {
                btnBookThisTour.Enabled = false;
                return;
            }
            btnBookThisTour.Enabled = tour.PlacesLeft > 0;

            try
            {
                TourStop[] stops = _tourStopData.GetTourStops(tour.TourId);
                foreach (TourStop s in stops)
                {
                    Exhibit? exhibit = FindExhibit(s.ExhibitId);
                    if (exhibit == null)
                    {
                        dgvStops.Rows.Add(s.StopOrder, "-", "-");
                    }
                    else
                    {
                        dgvStops.Rows.Add(s.StopOrder, exhibit.ExhibitName, exhibit.Room);
                    }
                }
            }
            catch (Exception)
            {
                //for example the database cannot be reached
                MessageBox.Show("The route of this tour could not be loaded. Please try again.", "Tours", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //runs the last search again with the time now, then selects the given tour if it is still in the list
        private void SearchAgain(int tourId)
        {
            ShowTours(_tourManager.FilterTours(_lastDay, _lastTheme, _lastLanguage, _lastStepFree, _lastMaxPrice, DateTime.Now));
            for (int i = 0; i < _shownTours.Count; i++)
            {
                if (_shownTours[i].TourId == tourId)
                {
                    dgvTours.CurrentCell = dgvTours.Rows[i].Cells[0];
                    break;
                }
            }
        }

        //fills cboTheme and cboLanguage with each theme and language once, with "Any" first
        private void FillDropdowns(Tour[] tours)
        {
            cboTheme.Items.Clear();
            cboLanguage.Items.Clear();
            cboTheme.Items.Add("Any");
            cboLanguage.Items.Add("Any");
            //blank themes and languages (saved as NULL, D46) are not added
            foreach (Tour t in tours)
            {
                if (t.Theme != "" && !cboTheme.Items.Contains(t.Theme))
                {
                    cboTheme.Items.Add(t.Theme);
                }
                if (t.Language != "" && !cboLanguage.Items.Contains(t.Language))
                {
                    cboLanguage.Items.Add(t.Language);
                }
            }
            cboTheme.SelectedIndex = 0;
            cboLanguage.SelectedIndex = 0;
        }

        //when the form opens: read the guides and exhibits, then show every tour that has not started
        private void ToursForm_Load(object sender, EventArgs e)
        {
            try
            {
                _guides = _guideData.GetGuides();
                _exhibits = _exhibitData.GetExhibits();
            }
            catch (Exception)
            {
                //for example the database cannot be reached
                MessageBox.Show("The guide and exhibit details could not be loaded. Please try again.", "Tours", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //an earlier day cannot be chosen
            dtpDay.MinDate = DateTime.Today;
            Tour[] tours = _tourManager.FilterTours(null, null, null, false, null, DateTime.Now);
            FillDropdowns(tours);
            ShowTours(tours);
        }

        //Search: reads the filters, checks the max price, then shows the matching tours
        private void btnSearch_Click(object? sender, EventArgs e)
        {
            //each filter stays null when it is not used
            DateTime? day = null;
            if (dtpDay.Checked)
            {
                day = dtpDay.Value.Date;
            }

            string? theme = null;
            if (cboTheme.SelectedIndex > 0)
            {
                theme = cboTheme.Text;
            }

            string? language = null;
            if (cboLanguage.SelectedIndex > 0)
            {
                language = cboLanguage.Text;
            }

            decimal? maxPrice = null;
            string priceText = txtMaxPrice.Text.Trim();
            if (priceText != "")
            {
                decimal price;
                if (!decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out price) || price < 0 || price > 9999.99m)
                {
                    MessageBox.Show("Please enter a price between 0 and 9999.99.", "Tours", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaxPrice.Focus();
                    return;
                }
                maxPrice = price;
            }

            //remember the filters, so the same search can run again after a booking
            _lastDay = day;
            _lastTheme = theme;
            _lastLanguage = language;
            _lastStepFree = chkStepFree.Checked;
            _lastMaxPrice = maxPrice;

            Tour[] tours = _tourManager.FilterTours(day, theme, language, chkStepFree.Checked, maxPrice, DateTime.Now);
            ShowTours(tours);
            if (tours.Length == 0)
            {
                MessageBox.Show("No tours match your search.", "Tours", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        //Clear: puts every filter back and shows all upcoming tours again
        private void btnClear_Click(object? sender, EventArgs e)
        {
            dtpDay.Checked = false;
            cboTheme.SelectedIndex = 0;
            cboLanguage.SelectedIndex = 0;
            txtMaxPrice.Text = "";
            chkStepFree.Checked = false;
            _lastDay = null;
            _lastTheme = null;
            _lastLanguage = null;
            _lastStepFree = false;
            _lastMaxPrice = null;

            ShowTours(_tourManager.FilterTours(null, null, null, false, null, DateTime.Now));
        }

        //a different tour row was selected: show its route
        private void dgvTours_SelectionChanged(object? sender, EventArgs e)
        {
            ShowRoute();
        }

        //Book this tour: opens BookingForm with the selected tour already chosen
        private void btnBookThisTour_Click(object? sender, EventArgs e)
        {
            Tour? tour = SelectedTour();
            if (tour == null)
            {
                return;
            }
            //the list may be old: a tour that has started can no longer be booked
            if (tour.StartTime <= DateTime.Now)
            {
                MessageBox.Show("This tour has already started. Please choose another tour.", "Tours", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SearchAgain(0);
                return;
            }
            using (BookingForm form = new BookingForm(_tourManager, tour.TourId))
            {
                form.ShowDialog(this);
            }
            //search again with the time now, so places left are new and started tours drop off
            SearchAgain(tour.TourId);
        }

        //Back: closes the form and returns to the main menu
        private void btnBack_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}