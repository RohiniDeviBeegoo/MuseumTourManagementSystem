using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using MuseumTourManagement.Core.Models;
using MuseumTourManagement.Data;

namespace MuseumTourManagement.Forms
{
    // The guides tab of AdminForm: staff add, update and remove guides
    public partial class GuidesTab : UserControl
    {
        // Made when the tab loads, not here: the Designer also creates this control, and it has no database
        private GuideData? _guideData;
        // The guides shown in dgvGuides, in the same order as the rows
        private Guide[] _shownGuides = new Guide[0];

        public GuidesTab()
        {
            InitializeComponent();
            Load += GuidesTab_Load;
            dgvGuides.CellClick += dgvGuides_CellClick;
            dgvGuides.KeyUp += dgvGuides_KeyUp;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnRemove.Click += btnRemove_Click;
            btnClear.Click += btnClear_Click;
            btnBack.Click += btnBack_Click;
            // Disabled buttons turn grey (Flat buttons keep their colour otherwise)
            FormStyle.GreyWhenDisabled(btnAdd);
            FormStyle.GreyWhenDisabled(btnUpdate);
            FormStyle.GreyWhenDisabled(btnRemove);
            // Clicking a header must not sort the rows: rows are matched to guides by position
            FormStyle.NoHeaderSort(dgvGuides);
        }

        // When the tab opens: read every guide from the database
        private void GuidesTab_Load(object? sender, EventArgs e)
        {
            // In the Designer there is no database, so do nothing
            if (DesignMode)
            {
                return;
            }
            _guideData = new GuideData();
            LoadGuides(0);

            // The grid selects its first row when the tab first appears, so clear it again once the tab is on screen
            BeginInvoke(new Action(() =>
            {
                dgvGuides.CurrentCell = null;
                dgvGuides.ClearSelection();
                ClearBoxes();
            }));
        }

        // Reads every guide, shows them in the grid, then selects the given guide (0 = none)
        private void LoadGuides(int selectId)
        {
            if (_guideData == null)
            {
                return;
            }
            dgvGuides.Rows.Clear();
            try
            {
                _shownGuides = _guideData.GetGuides();
            }
            catch (Exception)
            {
                // For example the database cannot be reached
                _shownGuides = new Guide[0];
                MessageBox.Show("The guides could not be loaded. Please try again.", "Guides", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            foreach (Guide ex in _shownGuides)
            {
                dgvGuides.Rows.Add(ex.GuideId, ex.GuideName, ex.GuideLanguages, ex.Phone);
            }

            // Select the guide that was just added or updated, otherwise nothing
            for (int i = 0; i < _shownGuides.Length; i++)
            {
                if (_shownGuides[i].GuideId == selectId)
                {
                    dgvGuides.CurrentCell = dgvGuides.Rows[i].Cells[0];
                    ShowSelectedGuide();
                    return;
                }
            }
            dgvGuides.ClearSelection();
            ClearBoxes();
        }

        // The guide on the selected row, or null if no row is selected
        private Guide? SelectedGuide()
        {
            if (dgvGuides.SelectedRows.Count == 0)
            {
                return null;
            }
            int index = dgvGuides.SelectedRows[0].Index;
            if (index < 0 || index >= _shownGuides.Length)
            {
                return null;
            }
            return _shownGuides[index];
        }
        
        // A row was clicked (a header click has row -1 and is ignored)
        private void dgvGuides_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            ShowSelectedGuide();
        }
        
        // Arrow keys, Page Up/Down, Home, End and Enter move through the rows
        private void dgvGuides_KeyUp(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down || e.KeyCode == Keys.PageUp || e.KeyCode == Keys.PageDown || e.KeyCode == Keys.Home || e.KeyCode == Keys.End || e.KeyCode == Keys.Enter)
            {
                ShowSelectedGuide();
            }
        }

        // Shows the guide on the selected row in the boxes, and allows Update and Remove
        private void ShowSelectedGuide()
        {
            Guide? ex = SelectedGuide();
            if (ex == null)
            {
                ClearBoxes();
                return;
            }
            txtGuideId.Text = ex.GuideId.ToString(CultureInfo.InvariantCulture);
            txtGuideName.Text = ex.GuideName;
            txtLanguages.Text = ex.GuideLanguages;
            txtPhone.Text = ex.Phone;
            SetEditing(true);
        }

        // Empties every box, ready to add a new guide
        private void ClearBoxes()
        {
            txtGuideId.Text = "(new)";
            txtGuideName.Text = "";
            txtLanguages.Text = "";
            txtPhone.Text = "";
            SetEditing(false);
        }

        // Editing = a guide is selected: Update and Remove are allowed, Add is not (the same as the Tours tab)
        private void SetEditing(bool editing)
        {
            btnAdd.Enabled = !editing;
            btnUpdate.Enabled = editing;
            btnRemove.Enabled = editing;
        }

        // Reads and checks the boxes; returns null after a message if something is wrong
        private Guide? ReadBoxes()
        {
            string name = txtGuideName.Text.Trim();
            if (name == "")
            {
                MessageBox.Show("Please enter the guide's name.", "Guides", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGuideName.Focus();
                return null;
            }
            // The maximum lengths are set by MaxLength on each box, the same as the guide table
            return new Guide
            {
                GuideName = name,
                GuideLanguages = txtLanguages.Text.Trim(),
                Phone = txtPhone.Text.Trim()
            };
        }

        // Add: saves a new guide, then shows it selected in the grid
        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (_guideData == null)
            {
                return;
            }
            Guide? ex = ReadBoxes();
            if (ex == null)
            {
                return;
            }
            try
            {
                int newId = _guideData.SaveGuide(ex);
                MessageBox.Show("Guide " + newId.ToString(CultureInfo.InvariantCulture) + " was added.", "Guides", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadGuides(newId);
            }
            catch (Exception)
            {
                MessageBox.Show("The guide could not be saved. Please try again.", "Guides", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Update: saves the changes to the selected guide
        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            Guide? selected = SelectedGuide();
            if (_guideData == null || selected == null)
            {
                return;
            }
            Guide? ex = ReadBoxes();
            if (ex == null)
            {
                return;
            }
            ex.GuideId = selected.GuideId;
            try
            {
                _guideData.UpdateGuide(ex);
                MessageBox.Show("The guide was updated.", "Guides", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadGuides(ex.GuideId);
            }
            catch (KeyNotFoundException)
            {
                // Someone else removed it in the meantime
                MessageBox.Show("This guide no longer exists.", "Guides", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadGuides(0);
            }
            catch (Exception)
            {
                MessageBox.Show("The guide could not be updated. Please try again.", "Guides", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Remove: deletes the selected guide after asking, unless they still lead a tour
        private void btnRemove_Click(object? sender, EventArgs e)
        {
            Guide? selected = SelectedGuide();
            if (_guideData == null || selected == null)
            {
                return;
            }
            DialogResult answer = MessageBox.Show("Remove \"" + selected.GuideName + "\"?", "Guides", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
            {
                return;
            }
            try
            {
                _guideData.DeleteGuide(selected.GuideId);
                LoadGuides(0);
            }
            catch (InvalidOperationException)
            {
                // Error 547 in GuideData: a Tour still has this guide
                MessageBox.Show("This guide leads a tour, so it cannot be removed.", "Guides", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (KeyNotFoundException)
            {
                MessageBox.Show("This guide no longer exists.", "Guides", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadGuides(0);
            }
            catch (Exception)
            {
                MessageBox.Show("The guide could not be removed. Please try again.", "Guides", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Clear: empties the boxes, ready to add a new guide
        private void btnClear_Click(object? sender, EventArgs e)
        {
            dgvGuides.ClearSelection();
            ClearBoxes();
            txtGuideName.Focus();
        }

        // Back: a UserControl is not a window, so it closes the form it sits on (AdminForm)
        private void btnBack_Click(object? sender, EventArgs e)
        {
            ParentForm?.Close();
        }
    }
}