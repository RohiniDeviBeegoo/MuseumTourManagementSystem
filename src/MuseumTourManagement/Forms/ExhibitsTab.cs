using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using MuseumTourManagement.Core.Models;
using MuseumTourManagement.Data;

namespace MuseumTourManagement.Forms
{
    //the Exhibits tab of AdminForm: staff add, update and remove exhibits
    public partial class ExhibitsTab : UserControl
    {
        //made when the tab loads, not here: the Designer also creates this control, and it has no database
        private ExhibitData? _exhibitData;
        //the exhibits shown in dgvExhibits, in the same order as the rows
        private Exhibit[] _shownExhibits = new Exhibit[0];

        public ExhibitsTab()
        {
            InitializeComponent();
            Load += ExhibitsTab_Load;
            dgvExhibits.SelectionChanged += dgvExhibits_SelectionChanged;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnRemove.Click += btnRemove_Click;
            btnClear.Click += btnClear_Click;
            btnBack.Click += btnBack_Click;

            //disabled buttons turn grey (Flat buttons keep their colour otherwise)
            FormStyle.GreyWhenDisabled(btnAdd);
            FormStyle.GreyWhenDisabled(btnUpdate);
            FormStyle.GreyWhenDisabled(btnRemove);

            //clicking a column header must not re-order the rows
            FormStyle.NoHeaderSort(dgvExhibits);
        }

        //when the tab opens: read every exhibit from the database
        private void ExhibitsTab_Load(object? sender, EventArgs e)
        {
            //in the Designer there is no database, so do nothing
            if (DesignMode)
            {
                return;
            }
            _exhibitData = new ExhibitData();
            LoadExhibits(0);

            //the grid selects its first row when the tab first appears, so clear it again once the tab is on screen
            BeginInvoke(new Action(() =>
            {
                dgvExhibits.CurrentCell = null;
                dgvExhibits.ClearSelection();
                ClearBoxes();
            }));
        }

        //reads every exhibit, shows them in the grid, then selects the given exhibit (0 = none)
        private void LoadExhibits(int selectId)
        {
            if (_exhibitData == null)
            {
                return;
            }
            dgvExhibits.Rows.Clear();
            try
            {
                _shownExhibits = _exhibitData.GetExhibits();
            }
            catch (Exception)
            {
                //for example the database cannot be reached
                _shownExhibits = new Exhibit[0];
                MessageBox.Show("The exhibits could not be loaded. Please try again.", "Exhibits", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            foreach (Exhibit ex in _shownExhibits)
            {
                dgvExhibits.Rows.Add(ex.ExhibitId, ex.ExhibitName, ex.Type, ex.Room, ex.OnDisplay ? "Yes" : "No");
            }

            //select the exhibit that was just added or updated, otherwise nothing
            for (int i = 0; i < _shownExhibits.Length; i++)
            {
                if (_shownExhibits[i].ExhibitId == selectId)
                {
                    dgvExhibits.CurrentCell = dgvExhibits.Rows[i].Cells[0];
                    return;
                }
            }
            dgvExhibits.ClearSelection();
            ClearBoxes();
        }

        //the exhibit on the selected row, or null if no row is selected
        private Exhibit? SelectedExhibit()
        {
            if (dgvExhibits.SelectedRows.Count == 0)
            {
                return null;
            }
            int index = dgvExhibits.SelectedRows[0].Index;
            if (index < 0 || index >= _shownExhibits.Length)
            {
                return null;
            }
            return _shownExhibits[index];
        }

        //a row was picked: show its details, and allow Update and Remove instead of Add
        private void dgvExhibits_SelectionChanged(object? sender, EventArgs e)
        {
            Exhibit? ex = SelectedExhibit();
            if (ex == null)
            {
                ClearBoxes();
                return;
            }
            txtExhibitId.Text = ex.ExhibitId.ToString(CultureInfo.InvariantCulture);
            txtName.Text = ex.ExhibitName;
            //-1 (nothing chosen) if the saved type is not one of the four in the list
            cboType.SelectedIndex = cboType.Items.IndexOf(ex.Type);
            txtArtist.Text = ex.ArtistOrMaker;
            txtPeriod.Text = ex.Period;
            txtOrigin.Text = ex.Origin;
            txtTheme.Text = ex.Theme;
            txtRoom.Text = ex.Room;
            txtDescription.Text = ex.Description;
            chkOnDisplay.Checked = ex.OnDisplay;
            SetEditing(true);
        }

        //empties every box, ready to add a new exhibit
        private void ClearBoxes()
        {
            txtExhibitId.Text = "(new)";
            txtName.Text = "";
            cboType.SelectedIndex = -1;
            txtArtist.Text = "";
            txtPeriod.Text = "";
            txtOrigin.Text = "";
            txtTheme.Text = "";
            txtRoom.Text = "";
            txtDescription.Text = "";
            chkOnDisplay.Checked = true;
            SetEditing(false);
        }

        //editing = an exhibit is selected: Update and Remove are allowed, Add is not (the same as the Tours tab)
        private void SetEditing(bool editing)
        {
            btnAdd.Enabled = !editing;
            btnUpdate.Enabled = editing;
            btnRemove.Enabled = editing;
        }

        //reads and checks the boxes; returns null after a message if something is wrong
        private Exhibit? ReadBoxes()
        {
            string name = txtName.Text.Trim();
            if (name == "")
            {
                MessageBox.Show("Please enter the exhibit's name.", "Exhibits", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return null;
            }
            if (cboType.SelectedIndex < 0)
            {
                MessageBox.Show("Please choose a type.", "Exhibits", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboType.Focus();
                return null;
            }
            //the maximum lengths are set by MaxLength on each box, the same as the Exhibit table
            return new Exhibit
            {
                ExhibitName = name,
                Type = cboType.Text,
                ArtistOrMaker = txtArtist.Text.Trim(),
                Period = txtPeriod.Text.Trim(),
                Origin = txtOrigin.Text.Trim(),
                Theme = txtTheme.Text.Trim(),
                Room = txtRoom.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                OnDisplay = chkOnDisplay.Checked
            };
        }

        //Add: saves a new exhibit, then shows it selected in the grid
        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (_exhibitData == null)
            {
                return;
            }
            Exhibit? ex = ReadBoxes();
            if (ex == null)
            {
                return;
            }
            try
            {
                int newId = _exhibitData.SaveExhibit(ex);
                MessageBox.Show("Exhibit " + newId.ToString(CultureInfo.InvariantCulture) + " was added.", "Exhibits", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadExhibits(newId);
            }
            catch (Exception)
            {
                MessageBox.Show("The exhibit could not be saved. Please try again.", "Exhibits", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Update: saves the changes to the selected exhibit
        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            Exhibit? selected = SelectedExhibit();
            if (_exhibitData == null || selected == null)
            {
                return;
            }
            Exhibit? ex = ReadBoxes();
            if (ex == null)
            {
                return;
            }
            ex.ExhibitId = selected.ExhibitId;
            try
            {
                _exhibitData.UpdateExhibit(ex);
                MessageBox.Show("The exhibit was updated.", "Exhibits", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadExhibits(ex.ExhibitId);
            }
            catch (KeyNotFoundException)
            {
                //someone else removed it in the meantime
                MessageBox.Show("This exhibit no longer exists.", "Exhibits", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadExhibits(0);
            }
            catch (Exception)
            {
                MessageBox.Show("The exhibit could not be updated. Please try again.", "Exhibits", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Remove: deletes the selected exhibit after asking, unless it is still a stop on a tour
        private void btnRemove_Click(object? sender, EventArgs e)
        {
            Exhibit? selected = SelectedExhibit();
            if (_exhibitData == null || selected == null)
            {
                return;
            }
            DialogResult answer = MessageBox.Show("Remove \"" + selected.ExhibitName + "\"?", "Exhibits", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
            {
                return;
            }
            try
            {
                _exhibitData.DeleteExhibit(selected.ExhibitId);
                LoadExhibits(0);
            }
            catch (InvalidOperationException)
            {
                //error 547 in ExhibitData: a TourStop still points at this exhibit
                MessageBox.Show("This exhibit is still a stop on a tour, so it cannot be removed.", "Exhibits", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (KeyNotFoundException)
            {
                MessageBox.Show("This exhibit no longer exists.", "Exhibits", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadExhibits(0);
            }
            catch (Exception)
            {
                MessageBox.Show("The exhibit could not be removed. Please try again.", "Exhibits", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Clear: empties the boxes, ready to add a new exhibit
        private void btnClear_Click(object? sender, EventArgs e)
        {
            dgvExhibits.ClearSelection();
            ClearBoxes();
            txtName.Focus();
        }

        //Back: a UserControl is not a window, so it closes the form it sits on (AdminForm)
        private void btnBack_Click(object? sender, EventArgs e)
        {
            ParentForm?.Close();
        }
    }
}