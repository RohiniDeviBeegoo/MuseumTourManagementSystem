using MuseumTourManagement.Core.DataStructures;
using MuseumTourManagement.Core.Models;
using MuseumTourManagement.Data;
using System.Globalization;

namespace MuseumTourManagement.Forms
{
    //Staff form to add, update, cancel and remove tours, built with Windows Forms (Microsoft, no date a)
    public partial class AdminForm : Form
    {
        private readonly TourManager _manager;

        private Guide[] _guides = new Guide[0];

        private int _selectedTourId = 0;

        public AdminForm(TourManager manager)
        {
            InitializeComponent();
            FormStyle.GreyWhenDisabled(btnAdd);
            FormStyle.GreyWhenDisabled(btnUpdate);
            FormStyle.GreyWhenDisabled(btnCancelTour);
            FormStyle.GreyWhenDisabled(btnRemove);
            _manager = manager;
            tabAdmin.SelectedIndexChanged += tabAdmin_SelectedIndexChanged;
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            dgvTours.Columns.Add("colId", "ID");
            dgvTours.Columns.Add("colTitle", "Title");
            dgvTours.Columns.Add("colStart", "Start");
            dgvTours.Columns.Add("colGuide", "Guide");
            dgvTours.Columns.Add("colStatus", "Status");
            //ID column always fits its numbers, also on scaled screens
            dgvTours.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

            dgvTours.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

            for (int i = 0; i < dgvTours.Columns.Count; i++)
            {
                dgvTours.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            LoadGuides();

            LoadGrid();
            ClearBoxes();
        }

        //Reads the guides from the database, so the Tours tab also sees guides added or changed in the Guides tab
        private void LoadGuides()
        {
            try
            {
                _guides = new GuideData().GetGuides();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the guides.\n" + ex.Message, "Admin", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            cboGuide.DisplayMember = "GuideName";
            cboGuide.ValueMember = "GuideId";
            cboGuide.DataSource = _guides;
        }

        //going back to the Tours tab reloads the guides and the grid, in case the Guides tab changed them
        private void tabAdmin_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (tabAdmin.SelectedTab == tabTours)
            {
                LoadGuides();
                LoadGrid();
                ClearBoxes();
            }
        }

        private void LoadGrid()
        {
            dgvTours.Rows.Clear();
            Tour[] tours = _manager.GetAllTours();

            for (int i = 0; i < tours.Length; i++)
            {
                Tour t = tours[i];
                dgvTours.Rows.Add(t.TourId, t.Title, t.StartTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture), GuideName(t.GuideId), t.Status);
            }

            dgvTours.ClearSelection();
        }

        private string GuideName(int guideId)
        {
            for (int i = 0; i < _guides.Length; i++)
            {
                if (_guides[i].GuideId == guideId)
                {
                    return _guides[i].GuideName;
                }
            }
            return "Guide " + guideId;
        }

        private void dgvTours_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            ShowRow(e.RowIndex);
        }

        private void dgvTours_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down || e.KeyCode == Keys.PageUp || e.KeyCode == Keys.PageDown || e.KeyCode == Keys.Home || e.KeyCode == Keys.End || e.KeyCode == Keys.Enter)
            {
                if (dgvTours.CurrentRow != null)
                {
                    ShowRow(dgvTours.CurrentRow.Index);
                }
            }
        }

        private void ShowRow(int rowIndex)
        {
            int id = Convert.ToInt32(dgvTours.Rows[rowIndex].Cells[0].Value);

            try
            {
                FillBoxes(_manager.GetTour(id));
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void FillBoxes(Tour t)
        {
            _selectedTourId = t.TourId;

            txtTourId.Text = t.TourId.ToString();
            txtTitle.Text = t.Title;
            txtTheme.Text = t.Theme;
            txtLanguage.Text = t.Language;
            dtpStart.Value = t.StartTime;
            nudDuration.Value = t.DurationMinutes;
            cboGuide.SelectedValue = t.GuideId;
            nudCapacity.Value = t.Capacity;
            lblBooked.Text = "Booked: " + t.BookedCount;
            nudPrice.Value = t.Price;
            chkStepFree.Checked = t.StepFree;
            txtStatus.Text = t.Status;

            SetButtons();
        }

        private void ClearBoxes()
        {
            _selectedTourId = 0;

            txtTourId.Text = "(new)";
            txtTitle.Text = "";
            txtTheme.Text = "";
            txtLanguage.Text = "";
            dtpStart.Value = DateTime.Today.AddDays(1).AddHours(10);
            nudDuration.Value = 60;
            cboGuide.SelectedIndex = -1;
            nudCapacity.Value = 20;
            lblBooked.Text = "Booked: 0";
            nudPrice.Value = 10;
            chkStepFree.Checked = false;
            txtStatus.Text = "";

            dgvTours.ClearSelection();
            SetButtons();
            txtTitle.Focus();
        }

        private void SetButtons()
        {
            bool picked = _selectedTourId != 0;

            btnAdd.Enabled = !picked;
            btnUpdate.Enabled = picked;
            btnCancelTour.Enabled = picked && txtStatus.Text == "Scheduled";
            btnRemove.Enabled = picked;
        }

        private Tour? ReadBoxes()
        {
            if (cboGuide.SelectedIndex < 0)
            {
                MessageBox.Show("Choose a guide", "Admin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboGuide.Focus();
                return null;
            }

            DateTime v = dtpStart.Value;

            Tour t = new Tour();
            t.TourId = _selectedTourId;
            t.Title = txtTitle.Text.Trim();
            t.Theme = txtTheme.Text.Trim();
            t.Language = txtLanguage.Text.Trim();
            t.StartTime = new DateTime(v.Year, v.Month, v.Day, v.Hour, v.Minute, 0);
            t.DurationMinutes = (int)nudDuration.Value;
            t.GuideId = Convert.ToInt32(cboGuide.SelectedValue);
            t.Capacity = (int)nudCapacity.Value;
            t.Price = Math.Round(nudPrice.Value, 2, MidpointRounding.AwayFromZero);
            t.StepFree = chkStepFree.Checked;

            return t;
        }

        //Add tour button
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Tour? t = ReadBoxes();
            if (t == null)
            {
                return;
            }

            try
            {
                _manager.AddTour(t, DateTime.Now);
                LoadGrid();
                ClearBoxes();
                MessageBox.Show("Tour added with ID " + t.TourId, "Admin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        //Update button
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedTourId == 0)
            {
                return;
            }

            Tour? t = ReadBoxes();
            if (t == null)
            {
                return;
            }

            try
            {
                _manager.UpdateTour(t, DateTime.Now);
                LoadGrid();
                FillBoxes(_manager.GetTour(t.TourId));
                MessageBox.Show("Tour updated", "Admin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        //Cancel tour button
        private void btnCancelTour_Click(object sender, EventArgs e)
        {
            int id = _selectedTourId;
            if (id == 0)
            {
                return;
            }

            DialogResult answer = MessageBox.Show("Cancel tour " + id + " (" + txtTitle.Text + ")?\nThis cannot be undone.", "Admin", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _manager.CancelTour(id, DateTime.Now);
                LoadGrid();
                FillBoxes(_manager.GetTour(id));
                MessageBox.Show("Tour cancelled", "Admin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        //Remove button
        private void btnRemove_Click(object sender, EventArgs e)
        {
            int id = _selectedTourId;
            if (id == 0)
            {
                return;
            }

            DialogResult answer = MessageBox.Show("Remove tour " + id + " (" + txtTitle.Text + ") for good?\nThis cannot be undone.", "Admin", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _manager.RemoveTour(id);
                LoadGrid();
                ClearBoxes();
                MessageBox.Show("Tour removed", "Admin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        //Clear button
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearBoxes();
        }

        //Back button
        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        //Esc closes the Admin form from any tab (the Back button on Tours tab is hidden on the other tabs)
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ShowError(Exception ex)
        {
            if (ex is ArgumentException || ex is InvalidOperationException || ex is KeyNotFoundException)
            {
                MessageBox.Show(ex.Message, "Admin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Database problem: " + ex.Message, "Admin", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}