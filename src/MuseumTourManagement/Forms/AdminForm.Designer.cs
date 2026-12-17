namespace MuseumTourManagement.Forms
{
    partial class AdminForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            tabAdmin = new TabControl();
            tabTours = new TabPage();
            lblDetails = new Label();
            btnBack = new Button();
            btnCancelTour = new Button();
            btnClear = new Button();
            btnUpdate = new Button();
            btnRemove = new Button();
            btnAdd = new Button();
            chkStepFree = new CheckBox();
            nudPrice = new NumericUpDown();
            nudCapacity = new NumericUpDown();
            cboGuide = new ComboBox();
            nudDuration = new NumericUpDown();
            dtpStart = new DateTimePicker();
            txtStatus = new TextBox();
            txtLanguage = new TextBox();
            txtTheme = new TextBox();
            txtTitle = new TextBox();
            txtTourId = new TextBox();
            lblStatus = new Label();
            lblPrice = new Label();
            lblBooked = new Label();
            lblCapacity = new Label();
            lblGuide = new Label();
            lblDuration = new Label();
            lblStart = new Label();
            lblLanguage = new Label();
            lblTheme = new Label();
            lblTitle = new Label();
            lblTourId = new Label();
            dgvTours = new DataGridView();
            lblAllTours = new Label();
            tabExhibits = new TabPage();
            ucExhibits = new ExhibitsTab();
            tabGuides = new TabPage();
            ucGuides = new GuidesTab();
            pnlHeader = new Panel();
            lblHeader = new Label();
            pnlAccent = new Panel();
            tabAdmin.SuspendLayout();
            tabTours.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCapacity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDuration).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTours).BeginInit();
            tabExhibits.SuspendLayout();
            tabGuides.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // tabAdmin
            // 
            tabAdmin.Controls.Add(tabTours);
            tabAdmin.Controls.Add(tabExhibits);
            tabAdmin.Controls.Add(tabGuides);
            tabAdmin.Font = new Font("Segoe UI Semibold", 10F);
            tabAdmin.Location = new Point(12, 75);
            tabAdmin.Name = "tabAdmin";
            tabAdmin.SelectedIndex = 0;
            tabAdmin.Size = new Size(1080, 661);
            tabAdmin.TabIndex = 0;
            // 
            // tabTours
            // 
            tabTours.BackColor = Color.FromArgb(250, 247, 240);
            tabTours.Controls.Add(lblDetails);
            tabTours.Controls.Add(btnBack);
            tabTours.Controls.Add(btnCancelTour);
            tabTours.Controls.Add(btnClear);
            tabTours.Controls.Add(btnUpdate);
            tabTours.Controls.Add(btnRemove);
            tabTours.Controls.Add(btnAdd);
            tabTours.Controls.Add(chkStepFree);
            tabTours.Controls.Add(nudPrice);
            tabTours.Controls.Add(nudCapacity);
            tabTours.Controls.Add(cboGuide);
            tabTours.Controls.Add(nudDuration);
            tabTours.Controls.Add(dtpStart);
            tabTours.Controls.Add(txtStatus);
            tabTours.Controls.Add(txtLanguage);
            tabTours.Controls.Add(txtTheme);
            tabTours.Controls.Add(txtTitle);
            tabTours.Controls.Add(txtTourId);
            tabTours.Controls.Add(lblStatus);
            tabTours.Controls.Add(lblPrice);
            tabTours.Controls.Add(lblBooked);
            tabTours.Controls.Add(lblCapacity);
            tabTours.Controls.Add(lblGuide);
            tabTours.Controls.Add(lblDuration);
            tabTours.Controls.Add(lblStart);
            tabTours.Controls.Add(lblLanguage);
            tabTours.Controls.Add(lblTheme);
            tabTours.Controls.Add(lblTitle);
            tabTours.Controls.Add(lblTourId);
            tabTours.Controls.Add(dgvTours);
            tabTours.Controls.Add(lblAllTours);
            tabTours.Location = new Point(4, 32);
            tabTours.Name = "tabTours";
            tabTours.Padding = new Padding(3);
            tabTours.Size = new Size(1072, 625);
            tabTours.TabIndex = 0;
            tabTours.Text = "Tours";
            // 
            // lblDetails
            // 
            lblDetails.AutoSize = true;
            lblDetails.Font = new Font("Segoe UI Semibold", 11F);
            lblDetails.ForeColor = Color.FromArgb(43, 43, 43);
            lblDetails.Location = new Point(630, 17);
            lblDetails.Name = "lblDetails";
            lblDetails.Size = new Size(121, 25);
            lblDetails.TabIndex = 29;
            lblDetails.Text = "Tours Details";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.White;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(31, 58, 95);
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 238, 227);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.ForeColor = Color.FromArgb(31, 58, 95);
            btnBack.Location = new Point(399, 523);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 15;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnCancelTour
            // 
            btnCancelTour.BackColor = Color.FromArgb(162, 59, 42);
            btnCancelTour.Cursor = Cursors.Hand;
            btnCancelTour.FlatAppearance.BorderSize = 0;
            btnCancelTour.FlatAppearance.MouseOverBackColor = Color.FromArgb(138, 48, 34);
            btnCancelTour.FlatStyle = FlatStyle.Flat;
            btnCancelTour.ForeColor = Color.White;
            btnCancelTour.Location = new Point(208, 460);
            btnCancelTour.Name = "btnCancelTour";
            btnCancelTour.Size = new Size(112, 34);
            btnCancelTour.TabIndex = 11;
            btnCancelTour.Text = "Cancel tour";
            btnCancelTour.UseVisualStyleBackColor = false;
            btnCancelTour.Click += btnCancelTour_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.White;
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(31, 58, 95);
            btnClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 238, 227);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.ForeColor = Color.FromArgb(31, 58, 95);
            btnClear.Location = new Point(399, 460);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 12;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(31, 58, 95);
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 85, 133);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(17, 523);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.FromArgb(162, 59, 42);
            btnRemove.Cursor = Cursors.Hand;
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.FlatAppearance.MouseOverBackColor = Color.FromArgb(138, 48, 34);
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.ForeColor = Color.White;
            btnRemove.Location = new Point(208, 523);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(112, 34);
            btnRemove.TabIndex = 14;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(31, 58, 95);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 85, 133);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(17, 460);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // chkStepFree
            // 
            chkStepFree.AutoSize = true;
            chkStepFree.ForeColor = Color.FromArgb(43, 43, 43);
            chkStepFree.Location = new Point(788, 466);
            chkStepFree.Name = "chkStepFree";
            chkStepFree.Size = new Size(156, 27);
            chkStepFree.TabIndex = 9;
            chkStepFree.Text = "Step-free access";
            chkStepFree.UseVisualStyleBackColor = true;
            // 
            // nudPrice
            // 
            nudPrice.BorderStyle = BorderStyle.FixedSingle;
            nudPrice.DecimalPlaces = 2;
            nudPrice.Increment = new decimal(new int[] { 50, 0, 0, 131072 });
            nudPrice.Location = new Point(788, 374);
            nudPrice.Maximum = new decimal(new int[] { 999999, 0, 0, 131072 });
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(169, 30);
            nudPrice.TabIndex = 7;
            nudPrice.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // nudCapacity
            // 
            nudCapacity.BorderStyle = BorderStyle.FixedSingle;
            nudCapacity.Location = new Point(788, 328);
            nudCapacity.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudCapacity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCapacity.Name = "nudCapacity";
            nudCapacity.Size = new Size(169, 30);
            nudCapacity.TabIndex = 6;
            nudCapacity.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // cboGuide
            // 
            cboGuide.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGuide.FlatStyle = FlatStyle.Flat;
            cboGuide.FormattingEnabled = true;
            cboGuide.Location = new Point(788, 420);
            cboGuide.Name = "cboGuide";
            cboGuide.Size = new Size(281, 31);
            cboGuide.TabIndex = 8;
            // 
            // nudDuration
            // 
            nudDuration.BorderStyle = BorderStyle.FixedSingle;
            nudDuration.Location = new Point(788, 282);
            nudDuration.Maximum = new decimal(new int[] { 1440, 0, 0, 0 });
            nudDuration.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDuration.Name = "nudDuration";
            nudDuration.Size = new Size(169, 30);
            nudDuration.TabIndex = 5;
            nudDuration.Value = new decimal(new int[] { 60, 0, 0, 0 });
            // 
            // dtpStart
            // 
            dtpStart.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpStart.Format = DateTimePickerFormat.Custom;
            dtpStart.Location = new Point(788, 236);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(281, 30);
            dtpStart.TabIndex = 4;
            // 
            // txtStatus
            // 
            txtStatus.BackColor = Color.FromArgb(243, 238, 227);
            txtStatus.BorderStyle = BorderStyle.FixedSingle;
            txtStatus.Location = new Point(788, 512);
            txtStatus.Name = "txtStatus";
            txtStatus.ReadOnly = true;
            txtStatus.Size = new Size(134, 30);
            txtStatus.TabIndex = 18;
            txtStatus.TabStop = false;
            // 
            // txtLanguage
            // 
            txtLanguage.BorderStyle = BorderStyle.FixedSingle;
            txtLanguage.Location = new Point(788, 190);
            txtLanguage.MaxLength = 30;
            txtLanguage.Name = "txtLanguage";
            txtLanguage.Size = new Size(281, 30);
            txtLanguage.TabIndex = 3;
            // 
            // txtTheme
            // 
            txtTheme.BorderStyle = BorderStyle.FixedSingle;
            txtTheme.Location = new Point(788, 144);
            txtTheme.MaxLength = 50;
            txtTheme.Name = "txtTheme";
            txtTheme.Size = new Size(281, 30);
            txtTheme.TabIndex = 2;
            // 
            // txtTitle
            // 
            txtTitle.BorderStyle = BorderStyle.FixedSingle;
            txtTitle.Location = new Point(788, 98);
            txtTitle.MaxLength = 100;
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(281, 30);
            txtTitle.TabIndex = 1;
            // 
            // txtTourId
            // 
            txtTourId.BackColor = Color.FromArgb(243, 238, 227);
            txtTourId.BorderStyle = BorderStyle.FixedSingle;
            txtTourId.Location = new Point(788, 52);
            txtTourId.Name = "txtTourId";
            txtTourId.ReadOnly = true;
            txtTourId.Size = new Size(134, 30);
            txtTourId.TabIndex = 14;
            txtTourId.TabStop = false;
            // 
            // lblStatus
            // 
            lblStatus.ForeColor = Color.FromArgb(43, 43, 43);
            lblStatus.Location = new Point(585, 512);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(191, 26);
            lblStatus.TabIndex = 13;
            lblStatus.Text = "Status";
            lblStatus.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblPrice
            // 
            lblPrice.ForeColor = Color.FromArgb(43, 43, 43);
            lblPrice.Location = new Point(585, 374);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(191, 26);
            lblPrice.TabIndex = 11;
            lblPrice.Text = "Price(£)";
            lblPrice.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblBooked
            // 
            lblBooked.AutoSize = true;
            lblBooked.ForeColor = Color.FromArgb(43, 43, 43);
            lblBooked.Location = new Point(963, 331);
            lblBooked.Name = "lblBooked";
            lblBooked.Size = new Size(86, 23);
            lblBooked.TabIndex = 10;
            lblBooked.Text = "Booked: 0";
            // 
            // lblCapacity
            // 
            lblCapacity.ForeColor = Color.FromArgb(43, 43, 43);
            lblCapacity.Location = new Point(585, 328);
            lblCapacity.Name = "lblCapacity";
            lblCapacity.Size = new Size(191, 26);
            lblCapacity.TabIndex = 9;
            lblCapacity.Text = "Capacity";
            lblCapacity.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblGuide
            // 
            lblGuide.ForeColor = Color.FromArgb(43, 43, 43);
            lblGuide.Location = new Point(585, 420);
            lblGuide.Name = "lblGuide";
            lblGuide.Size = new Size(191, 26);
            lblGuide.TabIndex = 8;
            lblGuide.Text = "Guide";
            lblGuide.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDuration
            // 
            lblDuration.ForeColor = Color.FromArgb(43, 43, 43);
            lblDuration.Location = new Point(585, 282);
            lblDuration.Name = "lblDuration";
            lblDuration.Size = new Size(191, 26);
            lblDuration.TabIndex = 7;
            lblDuration.Text = "Duration(min)";
            lblDuration.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblStart
            // 
            lblStart.ForeColor = Color.FromArgb(43, 43, 43);
            lblStart.Location = new Point(585, 236);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(191, 26);
            lblStart.TabIndex = 6;
            lblStart.Text = "Start";
            lblStart.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblLanguage
            // 
            lblLanguage.ForeColor = Color.FromArgb(43, 43, 43);
            lblLanguage.Location = new Point(585, 190);
            lblLanguage.Name = "lblLanguage";
            lblLanguage.Size = new Size(191, 26);
            lblLanguage.TabIndex = 5;
            lblLanguage.Text = "Language";
            lblLanguage.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTheme
            // 
            lblTheme.ForeColor = Color.FromArgb(43, 43, 43);
            lblTheme.Location = new Point(585, 144);
            lblTheme.Name = "lblTheme";
            lblTheme.Size = new Size(191, 26);
            lblTheme.TabIndex = 4;
            lblTheme.Text = "Theme";
            lblTheme.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTitle
            // 
            lblTitle.ForeColor = Color.FromArgb(43, 43, 43);
            lblTitle.Location = new Point(585, 98);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(191, 26);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "Title";
            lblTitle.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTourId
            // 
            lblTourId.ForeColor = Color.FromArgb(43, 43, 43);
            lblTourId.Location = new Point(585, 52);
            lblTourId.Name = "lblTourId";
            lblTourId.Size = new Size(191, 26);
            lblTourId.TabIndex = 2;
            lblTourId.Text = "Tour ID";
            lblTourId.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dgvTours
            // 
            dgvTours.AllowUserToAddRows = false;
            dgvTours.AllowUserToDeleteRows = false;
            dgvTours.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(243, 238, 227);
            dgvTours.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvTours.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTours.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvTours.BackgroundColor = Color.White;
            dgvTours.BorderStyle = BorderStyle.None;
            dgvTours.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTours.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 10F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvTours.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvTours.ColumnHeadersHeight = 36;
            dgvTours.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI Semibold", 10F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.Padding = new Padding(0, 3, 0, 3);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(220, 230, 242);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvTours.DefaultCellStyle = dataGridViewCellStyle3;
            dgvTours.EnableHeadersVisualStyles = false;
            dgvTours.GridColor = Color.FromArgb(226, 218, 203);
            dgvTours.Location = new Point(17, 46);
            dgvTours.MultiSelect = false;
            dgvTours.Name = "dgvTours";
            dgvTours.ReadOnly = true;
            dgvTours.RowHeadersVisible = false;
            dgvTours.RowHeadersWidth = 51;
            dgvTours.RowTemplate.Height = 30;
            dgvTours.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTours.Size = new Size(529, 380);
            dgvTours.StandardTab = true;
            dgvTours.TabIndex = 0;
            dgvTours.CellClick += dgvTours_CellClick;
            dgvTours.KeyUp += dgvTours_KeyUp;
            // 
            // lblAllTours
            // 
            lblAllTours.AutoSize = true;
            lblAllTours.ForeColor = Color.FromArgb(43, 43, 43);
            lblAllTours.Location = new Point(17, 17);
            lblAllTours.Name = "lblAllTours";
            lblAllTours.Size = new Size(181, 23);
            lblAllTours.TabIndex = 0;
            lblAllTours.Text = "All tours, in time order";
            // 
            // tabExhibits
            // 
            tabExhibits.BackColor = Color.FromArgb(250, 247, 240);
            tabExhibits.Controls.Add(ucExhibits);
            tabExhibits.Location = new Point(4, 32);
            tabExhibits.Name = "tabExhibits";
            tabExhibits.Size = new Size(1072, 625);
            tabExhibits.TabIndex = 1;
            tabExhibits.Text = "Exhibits";
            // 
            // ucExhibits
            // 
            ucExhibits.BackColor = Color.FromArgb(250, 247, 240);
            ucExhibits.Dock = DockStyle.Fill;
            ucExhibits.ForeColor = Color.FromArgb(43, 43, 43);
            ucExhibits.Location = new Point(0, 0);
            ucExhibits.Name = "ucExhibits";
            ucExhibits.Size = new Size(1072, 625);
            ucExhibits.TabIndex = 0;
            // 
            // tabGuides
            // 
            tabGuides.BackColor = Color.FromArgb(250, 247, 240);
            tabGuides.Controls.Add(ucGuides);
            tabGuides.Location = new Point(4, 32);
            tabGuides.Name = "tabGuides";
            tabGuides.Size = new Size(1072, 625);
            tabGuides.TabIndex = 2;
            tabGuides.Text = "Guides";
            // 
            // ucGuides
            // 
            ucGuides.BackColor = Color.FromArgb(250, 247, 240);
            ucGuides.Dock = DockStyle.Fill;
            ucGuides.ForeColor = Color.FromArgb(43, 43, 43);
            ucGuides.Location = new Point(0, 0);
            ucGuides.Name = "ucGuides";
            ucGuides.Size = new Size(1072, 625);
            ucGuides.TabIndex = 0;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(31, 58, 95);
            pnlHeader.Controls.Add(lblHeader);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1105, 60);
            pnlHeader.TabIndex = 1;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.BackColor = Color.Transparent;
            lblHeader.Font = new Font("Georgia", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(492, 12);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(120, 35);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Admin";
            // 
            // pnlAccent
            // 
            pnlAccent.BackColor = Color.FromArgb(201, 162, 39);
            pnlAccent.Dock = DockStyle.Top;
            pnlAccent.Location = new Point(0, 60);
            pnlAccent.Name = "pnlAccent";
            pnlAccent.Size = new Size(1105, 3);
            pnlAccent.TabIndex = 2;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 240);
            CancelButton = btnBack;
            ClientSize = new Size(1105, 745);
            Controls.Add(pnlAccent);
            Controls.Add(pnlHeader);
            Controls.Add(tabAdmin);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Admin";
            Load += AdminForm_Load;
            tabAdmin.ResumeLayout(false);
            tabTours.ResumeLayout(false);
            tabTours.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCapacity).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDuration).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTours).EndInit();
            tabExhibits.ResumeLayout(false);
            tabGuides.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabAdmin;
        private TabPage tabTours;
        private Label lblAllTours;
        private DataGridView dgvTours;
        private Label lblTitle;
        private Label lblTourId;
        private Label lblStatus;
        private Label lblPrice;
        private Label lblBooked;
        private Label lblCapacity;
        private Label lblGuide;
        private Label lblDuration;
        private Label lblStart;
        private Label lblLanguage;
        private Label lblTheme;
        private TextBox txtStatus;
        private TextBox txtLanguage;
        private TextBox txtTheme;
        private TextBox txtTitle;
        private TextBox txtTourId;
        private DateTimePicker dtpStart;
        private NumericUpDown nudDuration;
        private ComboBox cboGuide;
        private NumericUpDown nudPrice;
        private NumericUpDown nudCapacity;
        private CheckBox chkStepFree;
        private Button btnUpdate;
        private Button btnAdd;
        private Button btnCancelTour;
        private Button btnRemove;
        private Button btnClear;
        private Button btnBack;
        private Label lblDetails;
        private Panel pnlHeader;
        private Label lblHeader;
        private Panel pnlAccent;
        private TabPage tabExhibits;
        private ExhibitsTab ucExhibits;
        private TabPage tabGuides;
        private GuidesTab ucGuides;
    }
}