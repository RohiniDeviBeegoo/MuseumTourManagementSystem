using System;
using System.Collections.Generic;
using System.Drawing;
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
        //the exhibit whose details are in the boxes, or null when adding a new one (the same idea as _selectedTourId on the Tours tab)
        private Exhibit? _selected;
        //the grid's highlight colours from the Designer, shown only while an exhibit is shown
        private readonly Color _highlightBack;
        private readonly Color _highlightFore;

        public ExhibitsTab()
        {
            InitializeComponent();
            _highlightBack = dgvExhibits.DefaultCellStyle.SelectionBackColor;
            _highlightFore = dgvExhibits.DefaultCellStyle.SelectionForeColor;
            Load += ExhibitsTab_Load;
            //like the Tours tab: the details are shown when staff click a row or move with the keys,
            //not when the grid selects a row by itself
            dgvExhibits.CellClick += dgvExhibits_CellClick;
            dgvExhibits.KeyUp += dgvExhibits_KeyUp;
            dgvExhibits.ColumnHeaderMouseClick += dgvExhibits_ColumnHeaderMouseClick;
            dgvExhibits.ColumnHeaderMouseDoubleClick += dgvExhibits_ColumnHeaderMouseClick;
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

            //Tab moves on to the next field instead of the next cell (the same as the Tours tab)
            dgvExhibits.StandardTab = true;

            //Tab goes down the details in the order they are shown; the ID box is read-only, so Tab skips it
            dgvExhibits.TabIndex = 0;
            txtExhibitId.TabStop = false;
            txtName.TabIndex = 1;
            cboType.TabIndex = 2;
            txtArtist.TabIndex = 3;
            txtPeriod.TabIndex = 4;
            txtOrigin.TabIndex = 5;
            txtTheme.TabIndex = 6;
            txtRoom.TabIndex = 7;
            txtDescription.TabIndex = 8;
            chkOnDisplay.TabIndex = 9;
            btnAdd.TabIndex = 10;
            btnClear.TabIndex = 11;
            btnUpdate.TabIndex = 12;
            btnRemove.TabIndex = 13;
            btnBack.TabIndex = 14;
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

            //the grid highlights its first row when the tab first appears, so clear it again once the tab is on screen
            BeginInvoke(new Action(() =>
            {
                dgvExhibits.CurrentCell = null;
                dgvExhibits.ClearSelection();
            }));
        }

        //reads every exhibit, shows them in the grid, then shows the given exhibit (0 = none)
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

            //show the exhibit that was just added or updated, otherwise nothing
            for (int i = 0; i < _shownExhibits.Length; i++)
            {
                if (_shownExhibits[i].ExhibitId == selectId)
                {
                    dgvExhibits.CurrentCell = dgvExhibits.Rows[i].Cells[0];
                    ShowRow(i);
                    return;
                }
            }
            ClearBoxes();
        }

        //a row was clicked (row -1 is the header, so it is ignored)
        private void dgvExhibits_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            ShowRow(e.RowIndex);
        }

        //the keys that move to another row show that row's details
        private void dgvExhibits_KeyUp(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down || e.KeyCode == Keys.PageUp || e.KeyCode == Keys.PageDown || e.KeyCode == Keys.Home || e.KeyCode == Keys.End)
            {
                if (dgvExhibits.CurrentRow != null)
                {
                    ShowRow(dgvExhibits.CurrentRow.Index);
                }
            }
        }

        //a header click gives the grid focus, and it then highlights row 1 by itself;
        //when no exhibit is shown, remove that highlight once the click has finished
        private void dgvExhibits_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (_selected != null)
            {
                return;
            }
            BeginInvoke(new Action(() =>
            {
                dgvExhibits.CurrentCell = null;
                dgvExhibits.ClearSelection();
            }));
        }

        //shows the details of the exhibit on this row, and allows Update and Remove instead of Add
        private void ShowRow(int rowIndex)
        {
            //the rows are in the same order as _shownExhibits (header clicks cannot re-order them)
            if (rowIndex < 0 || rowIndex >= _shownExhibits.Length)
            {
                return;
            }
            Exhibit ex = _shownExhibits[rowIndex];
            _selected = ex;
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

        //empties every box and the grid's selection, ready to add a new exhibit
        private void ClearBoxes()
        {
            _selected = null;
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
            //CurrentCell too, otherwise the grid highlights the old row again when it next gets focus
            dgvExhibits.CurrentCell = null;
            dgvExhibits.ClearSelection();
            SetEditing(false);
        }

        //editing = an exhibit is shown: Update and Remove are allowed, Add is not (the same as the Tours tab)
        private void SetEditing(bool editing)
        {
            btnAdd.Enabled = !editing;
            btnUpdate.Enabled = editing;
            btnRemove.Enabled = editing;

            //the grid highlights row 1 by itself when it gets focus (for example a header click);
            //with no exhibit shown, the highlight uses the normal row colours, so it cannot be seen
            dgvExhibits.DefaultCellStyle.SelectionBackColor = editing ? _highlightBack : dgvExhibits.DefaultCellStyle.BackColor;
            dgvExhibits.DefaultCellStyle.SelectionForeColor = editing ? _highlightFore : dgvExhibits.DefaultCellStyle.ForeColor;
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

        //Update: saves the changes to the exhibit shown in the boxes
        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            Exhibit? selected = _selected;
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

        //Remove: deletes the exhibit shown in the boxes after asking, unless it is still a stop on a tour
        private void btnRemove_Click(object? sender, EventArgs e)
        {
            Exhibit? selected = _selected;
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