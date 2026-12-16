namespace MuseumTourManagement.Forms
{
    partial class ExhibitsTab
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            lblAllExhibits = new Label();
            dgvExhibits = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colType = new DataGridViewTextBoxColumn();
            colRoom = new DataGridViewTextBoxColumn();
            colOnDisplay = new DataGridViewTextBoxColumn();
            lblExhibitId = new Label();
            lblName = new Label();
            lblType = new Label();
            lblArtist = new Label();
            lblPeriod = new Label();
            lblOrigin = new Label();
            lblTheme = new Label();
            lblRoom = new Label();
            lblDescription = new Label();
            lblDetails = new Label();
            txtName = new TextBox();
            txtArtist = new TextBox();
            txtPeriod = new TextBox();
            txtOrigin = new TextBox();
            txtTheme = new TextBox();
            txtRoom = new TextBox();
            txtExhibitId = new TextBox();
            txtDescription = new TextBox();
            cboType = new ComboBox();
            chkOnDisplay = new CheckBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnRemove = new Button();
            btnClear = new Button();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvExhibits).BeginInit();
            SuspendLayout();
            // 
            // lblAllExhibits
            // 
            lblAllExhibits.AutoSize = true;
            lblAllExhibits.Location = new Point(17, 17);
            lblAllExhibits.Name = "lblAllExhibits";
            lblAllExhibits.Size = new Size(93, 23);
            lblAllExhibits.TabIndex = 0;
            lblAllExhibits.Text = "All exhibits";
            // 
            // dgvExhibits
            // 
            dgvExhibits.AllowUserToAddRows = false;
            dgvExhibits.AllowUserToDeleteRows = false;
            dgvExhibits.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(243, 238, 227);
            dgvExhibits.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvExhibits.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvExhibits.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvExhibits.BackgroundColor = Color.White;
            dgvExhibits.BorderStyle = BorderStyle.None;
            dgvExhibits.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvExhibits.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 10F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvExhibits.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvExhibits.ColumnHeadersHeight = 36;
            dgvExhibits.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvExhibits.Columns.AddRange(new DataGridViewColumn[] { colId, colName, colType, colRoom, colOnDisplay });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI Semibold", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(43, 43, 43);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(220, 230, 242);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvExhibits.DefaultCellStyle = dataGridViewCellStyle3;
            dgvExhibits.EnableHeadersVisualStyles = false;
            dgvExhibits.GridColor = Color.FromArgb(226, 218, 203);
            dgvExhibits.Location = new Point(17, 46);
            dgvExhibits.MultiSelect = false;
            dgvExhibits.Name = "dgvExhibits";
            dgvExhibits.ReadOnly = true;
            dgvExhibits.RowHeadersVisible = false;
            dgvExhibits.RowHeadersWidth = 51;
            dgvExhibits.RowTemplate.Height = 30;
            dgvExhibits.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExhibits.Size = new Size(529, 380);
            dgvExhibits.TabIndex = 1;
            // 
            // colId
            // 
            colId.FillWeight = 35F;
            colId.HeaderText = "ID";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colName
            // 
            colName.FillWeight = 200F;
            colName.HeaderText = "Name";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colType
            // 
            colType.FillWeight = 90F;
            colType.HeaderText = "Type";
            colType.MinimumWidth = 6;
            colType.Name = "colType";
            colType.ReadOnly = true;
            // 
            // colRoom
            // 
            colRoom.FillWeight = 110F;
            colRoom.HeaderText = "Room";
            colRoom.MinimumWidth = 6;
            colRoom.Name = "colRoom";
            colRoom.ReadOnly = true;
            // 
            // colOnDisplay
            // 
            colOnDisplay.FillWeight = 60F;
            colOnDisplay.HeaderText = "Shown";
            colOnDisplay.MinimumWidth = 6;
            colOnDisplay.Name = "colOnDisplay";
            colOnDisplay.ReadOnly = true;
            // 
            // lblExhibitId
            // 
            lblExhibitId.Location = new Point(585, 52);
            lblExhibitId.Name = "lblExhibitId";
            lblExhibitId.Size = new Size(191, 26);
            lblExhibitId.TabIndex = 2;
            lblExhibitId.Text = "Exhibit ID";
            lblExhibitId.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblName
            // 
            lblName.Location = new Point(585, 98);
            lblName.Name = "lblName";
            lblName.Size = new Size(191, 26);
            lblName.TabIndex = 3;
            lblName.Text = "Name";
            lblName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblType
            // 
            lblType.Location = new Point(585, 144);
            lblType.Name = "lblType";
            lblType.Size = new Size(191, 26);
            lblType.TabIndex = 4;
            lblType.Text = "Type";
            lblType.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblArtist
            // 
            lblArtist.Location = new Point(585, 190);
            lblArtist.Name = "lblArtist";
            lblArtist.Size = new Size(191, 26);
            lblArtist.TabIndex = 5;
            lblArtist.Text = "Artist or maker";
            lblArtist.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblPeriod
            // 
            lblPeriod.Location = new Point(585, 236);
            lblPeriod.Name = "lblPeriod";
            lblPeriod.Size = new Size(191, 26);
            lblPeriod.TabIndex = 6;
            lblPeriod.Text = "Period";
            lblPeriod.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblOrigin
            // 
            lblOrigin.Location = new Point(585, 282);
            lblOrigin.Name = "lblOrigin";
            lblOrigin.Size = new Size(191, 26);
            lblOrigin.TabIndex = 7;
            lblOrigin.Text = "Origin";
            lblOrigin.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTheme
            // 
            lblTheme.Location = new Point(585, 328);
            lblTheme.Name = "lblTheme";
            lblTheme.Size = new Size(191, 26);
            lblTheme.TabIndex = 8;
            lblTheme.Text = "Theme";
            lblTheme.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblRoom
            // 
            lblRoom.Location = new Point(585, 374);
            lblRoom.Name = "lblRoom";
            lblRoom.Size = new Size(191, 26);
            lblRoom.TabIndex = 9;
            lblRoom.Text = "Room";
            lblRoom.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDescription
            // 
            lblDescription.Location = new Point(585, 420);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(191, 26);
            lblDescription.TabIndex = 10;
            lblDescription.Text = "Description";
            lblDescription.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetails
            // 
            lblDetails.AutoSize = true;
            lblDetails.Font = new Font("Segoe UI Semibold", 11F);
            lblDetails.Location = new Point(630, 17);
            lblDetails.Name = "lblDetails";
            lblDetails.Size = new Size(135, 25);
            lblDetails.TabIndex = 11;
            lblDetails.Text = "Exhibit Details";
            lblDetails.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Location = new Point(788, 98);
            txtName.MaxLength = 100;
            txtName.Name = "txtName";
            txtName.Size = new Size(281, 30);
            txtName.TabIndex = 12;
            // 
            // txtArtist
            // 
            txtArtist.BorderStyle = BorderStyle.FixedSingle;
            txtArtist.Location = new Point(788, 190);
            txtArtist.MaxLength = 100;
            txtArtist.Name = "txtArtist";
            txtArtist.Size = new Size(281, 30);
            txtArtist.TabIndex = 13;
            // 
            // txtPeriod
            // 
            txtPeriod.BorderStyle = BorderStyle.FixedSingle;
            txtPeriod.Location = new Point(788, 236);
            txtPeriod.MaxLength = 50;
            txtPeriod.Name = "txtPeriod";
            txtPeriod.Size = new Size(281, 30);
            txtPeriod.TabIndex = 14;
            // 
            // txtOrigin
            // 
            txtOrigin.BorderStyle = BorderStyle.FixedSingle;
            txtOrigin.Location = new Point(788, 282);
            txtOrigin.MaxLength = 50;
            txtOrigin.Name = "txtOrigin";
            txtOrigin.Size = new Size(281, 30);
            txtOrigin.TabIndex = 15;
            // 
            // txtTheme
            // 
            txtTheme.BorderStyle = BorderStyle.FixedSingle;
            txtTheme.Location = new Point(788, 328);
            txtTheme.MaxLength = 50;
            txtTheme.Name = "txtTheme";
            txtTheme.Size = new Size(281, 30);
            txtTheme.TabIndex = 16;
            // 
            // txtRoom
            // 
            txtRoom.BorderStyle = BorderStyle.FixedSingle;
            txtRoom.Location = new Point(788, 374);
            txtRoom.MaxLength = 20;
            txtRoom.Name = "txtRoom";
            txtRoom.Size = new Size(281, 30);
            txtRoom.TabIndex = 17;
            // 
            // txtExhibitId
            // 
            txtExhibitId.BackColor = Color.FromArgb(243, 238, 227);
            txtExhibitId.BorderStyle = BorderStyle.FixedSingle;
            txtExhibitId.Location = new Point(788, 52);
            txtExhibitId.MaxLength = 20;
            txtExhibitId.Name = "txtExhibitId";
            txtExhibitId.ReadOnly = true;
            txtExhibitId.Size = new Size(134, 30);
            txtExhibitId.TabIndex = 18;
            txtExhibitId.TabStop = false;
            // 
            // txtDescription
            // 
            txtDescription.BackColor = Color.White;
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Location = new Point(788, 420);
            txtDescription.MaxLength = 600;
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(281, 80);
            txtDescription.TabIndex = 19;
            // 
            // cboType
            // 
            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboType.FlatStyle = FlatStyle.Flat;
            cboType.FormattingEnabled = true;
            cboType.Items.AddRange(new object[] { "Painting", "Artifact", "Sculpture", "Other" });
            cboType.Location = new Point(788, 144);
            cboType.Name = "cboType";
            cboType.Size = new Size(281, 31);
            cboType.TabIndex = 20;
            // 
            // chkOnDisplay
            // 
            chkOnDisplay.AutoSize = true;
            chkOnDisplay.Checked = true;
            chkOnDisplay.CheckState = CheckState.Checked;
            chkOnDisplay.Location = new Point(788, 512);
            chkOnDisplay.Name = "chkOnDisplay";
            chkOnDisplay.Size = new Size(113, 27);
            chkOnDisplay.TabIndex = 21;
            chkOnDisplay.Text = "On display";
            chkOnDisplay.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(31, 58, 95);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 85, 133);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI Semibold", 10F);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(17, 460);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 22;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(31, 58, 95);
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 85, 133);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI Semibold", 10F);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(17, 523);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 23;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.FromArgb(162, 59, 42);
            btnRemove.Cursor = Cursors.Hand;
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.FlatAppearance.MouseOverBackColor = Color.FromArgb(138, 48, 34);
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Font = new Font("Segoe UI Semibold", 10F);
            btnRemove.ForeColor = Color.White;
            btnRemove.Location = new Point(208, 523);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(112, 34);
            btnRemove.TabIndex = 24;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.White;
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(31, 58, 95);
            btnClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 238, 227);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI Semibold", 10F);
            btnClear.ForeColor = Color.FromArgb(31, 58, 95);
            btnClear.Location = new Point(399, 460);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 25;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.White;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(31, 58, 95);
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 238, 227);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI Semibold", 10F);
            btnBack.ForeColor = Color.FromArgb(31, 58, 95);
            btnBack.Location = new Point(399, 523);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 26;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // ExhibitsTab
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            BackColor = Color.FromArgb(250, 247, 240);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(btnRemove);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(chkOnDisplay);
            Controls.Add(cboType);
            Controls.Add(txtDescription);
            Controls.Add(txtExhibitId);
            Controls.Add(txtRoom);
            Controls.Add(txtTheme);
            Controls.Add(txtOrigin);
            Controls.Add(txtPeriod);
            Controls.Add(txtArtist);
            Controls.Add(txtName);
            Controls.Add(lblDetails);
            Controls.Add(lblDescription);
            Controls.Add(lblRoom);
            Controls.Add(lblTheme);
            Controls.Add(lblOrigin);
            Controls.Add(lblPeriod);
            Controls.Add(lblArtist);
            Controls.Add(lblType);
            Controls.Add(lblName);
            Controls.Add(lblExhibitId);
            Controls.Add(dgvExhibits);
            Controls.Add(lblAllExhibits);
            Font = new Font("Segoe UI Semibold", 10F);
            ForeColor = Color.FromArgb(43, 43, 43);
            Name = "ExhibitsTab";
            Size = new Size(1072, 625);
            Load += ExhibitsTab_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvExhibits).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAllExhibits;
        private DataGridView dgvExhibits;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colType;
        private DataGridViewTextBoxColumn colRoom;
        private DataGridViewTextBoxColumn colOnDisplay;
        private Label lblExhibitId;
        private Label lblName;
        private Label lblType;
        private Label lblArtist;
        private Label lblPeriod;
        private Label lblOrigin;
        private Label lblTheme;
        private Label lblRoom;
        private Label lblDescription;
        private Label lblDetails;
        private TextBox txtName;
        private TextBox txtArtist;
        private TextBox txtPeriod;
        private TextBox txtOrigin;
        private TextBox txtTheme;
        private TextBox txtRoom;
        private TextBox txtExhibitId;
        private TextBox txtDescription;
        private ComboBox cboType;
        private CheckBox chkOnDisplay;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnRemove;
        private Button btnClear;
        private Button btnBack;
    }
}
