using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Globalization;
using MuseumTourManagement.Core.DataStructures;
using MuseumTourManagement.Core.Models;
using MuseumTourManagement.Data;
using MuseumTourManagement.Agent;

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

        //the AI assistant, or null when there is no API key
        private MuseumAgent? _agent;

        public ToursForm(TourManager tourManager)
        {
            InitializeComponent();

            //disabled buttons turn grey (Flat buttons keep their colour otherwise)
            FormStyle.GreyWhenDisabled(btnBookThisTour);
            FormStyle.GreyWhenDisabled(btnAsk);

            //the rows must stay in the same order as _shownTours (merge sort by start time), and the route in stop order
            FormStyle.NoHeaderSort(dgvTours);
            FormStyle.NoHeaderSort(dgvStops);

            //Tab moves on to the next field instead of the next cell (the same as the Admin tabs)
            dgvTours.StandardTab = true;
            dgvStops.StandardTab = true;

            //the route is only a list to read, so its rows are never highlighted
            dgvStops.SelectionChanged += (sender, e) => dgvStops.ClearSelection();

            _tourManager = tourManager;
            btnSearch.Click += btnSearch_Click;
            btnClear.Click += btnClear_Click;
            dgvTours.SelectionChanged += dgvTours_SelectionChanged;
            btnBookThisTour.Click += btnBookThisTour_Click;
            btnBack.Click += btnBack_Click;
            btnAsk.Click += btnAsk_Click;
            txtQuestion.Enter += txtQuestion_Enter;
            txtQuestion.Leave += txtQuestion_Leave;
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

            //one assistant per opening of the form, so it knows today's date
            try
            {
                _agent = new MuseumAgent(_tourManager, () => DateTime.Now);
            }
            catch (InvalidOperationException)
            {
                //no GEMINI_API_KEY on this computer: the rest of the form still works
                _agent = null;
                txtAnswer.Text = "Assistant not available";
                btnAsk.Enabled = false;
            }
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

        //while the cursor is in the question box, Enter asks the assistant instead of searching
        private void txtQuestion_Enter(object? sender, EventArgs e)
        {
            AcceptButton = btnAsk;
        }

        //when the cursor leaves the question box, Enter searches the tours again
        private void txtQuestion_Leave(object? sender, EventArgs e)
        {
            AcceptButton = btnSearch;
        }


        //Ask: sends the question to the assistant and shows its reply
        private async void btnAsk_Click(object? sender, EventArgs e)
        {
            if (_agent == null)
            {
                return;
            }
            string question = txtQuestion.Text.Trim();
            if(question == "")
            {
                MessageBox.Show("Please type a question.", "Tours", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuestion.Focus();
                return;
            }

            //stop a second click while the assistant is answering
            btnAsk.Enabled = false;
            txtAnswer.Text = "Thinking...";
            try
            {
                string answer = await _agent.AskAsync(question);
                //the form may have been closed while waiting
                if (!IsDisposed)
                {
                    //Gemini uses Markdown and \n; the TextBox needs plain text and Windows line breaks
                    txtAnswer.Text = answer.Replace("**", "").Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
                }
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnAsk.Enabled = true;
                }
            }
        }

        //Back: closes the form and returns to the main menu
        private void btnBack_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}