namespace MuseumTourManagement.Forms
{
    partial class ToursForm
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
            label1 = new Label();
            dtpDay = new DateTimePicker();
            label2 = new Label();
            cboTheme = new ComboBox();
            label3 = new Label();
            cboLanguage = new ComboBox();
            label4 = new Label();
            txtMaxPrice = new TextBox();
            chkStepFree = new CheckBox();
            btnSearch = new Button();
            btnClear = new Button();
            dgvTours = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewTextBoxColumn();
            Column9 = new DataGridViewTextBoxColumn();
            label5 = new Label();
            dgvStops = new DataGridView();
            Column10 = new DataGridViewTextBoxColumn();
            Column11 = new DataGridViewTextBoxColumn();
            Column12 = new DataGridViewTextBoxColumn();
            btnBookThisTour = new Button();
            btnBack = new Button();
            grpAssisstant = new GroupBox();
            btnAsk = new Button();
            txtAnswer = new TextBox();
            txtQuestion = new TextBox();
            pnlHeader = new Panel();
            lblHeader = new Label();
            pnlAccent = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvTours).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvStops).BeginInit();
            grpAssisstant.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 95);
            label1.Name = "label1";
            label1.Size = new Size(39, 23);
            label1.TabIndex = 0;
            label1.Text = "Day";
            // 
            // dtpDay
            // 
            dtpDay.Checked = false;
            dtpDay.Format = DateTimePickerFormat.Short;
            dtpDay.Location = new Point(85, 89);
            dtpDay.Name = "dtpDay";
            dtpDay.ShowCheckBox = true;
            dtpDay.Size = new Size(281, 30);
            dtpDay.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(403, 94);
            label2.Name = "label2";
            label2.Size = new Size(62, 23);
            label2.TabIndex = 2;
            label2.Text = "Theme";
            // 
            // cboTheme
            // 
            cboTheme.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTheme.FormattingEnabled = true;
            cboTheme.Location = new Point(470, 86);
            cboTheme.Name = "cboTheme";
            cboTheme.Size = new Size(169, 31);
            cboTheme.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(683, 94);
            label3.Name = "label3";
            label3.Size = new Size(85, 23);
            label3.TabIndex = 4;
            label3.Text = "Language";
            // 
            // cboLanguage
            // 
            cboLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLanguage.FormattingEnabled = true;
            cboLanguage.Location = new Point(773, 85);
            cboLanguage.Name = "cboLanguage";
            cboLanguage.Size = new Size(169, 31);
            cboLanguage.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 171);
            label4.Name = "label4";
            label4.Size = new Size(108, 23);
            label4.TabIndex = 6;
            label4.Text = "Max price (£)";
            // 
            // txtMaxPrice
            // 
            txtMaxPrice.BorderStyle = BorderStyle.FixedSingle;
            txtMaxPrice.Location = new Point(133, 168);
            txtMaxPrice.MaxLength = 7;
            txtMaxPrice.Name = "txtMaxPrice";
            txtMaxPrice.Size = new Size(140, 30);
            txtMaxPrice.TabIndex = 7;
            // 
            // chkStepFree
            // 
            chkStepFree.AutoSize = true;
            chkStepFree.Location = new Point(332, 173);
            chkStepFree.Name = "chkStepFree";
            chkStepFree.Size = new Size(138, 27);
            chkStepFree.TabIndex = 8;
            chkStepFree.Text = "Step-free only";
            chkStepFree.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(31, 58, 95);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 85, 133);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI Semibold", 10F);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(518, 170);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(130, 36);
            btnSearch.TabIndex = 9;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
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
            btnClear.Location = new Point(661, 170);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(130, 36);
            btnClear.TabIndex = 10;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // dgvTours
            // 
            dgvTours.AllowUserToAddRows = false;
            dgvTours.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(243, 238, 227);
            dgvTours.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvTours.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTours.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvTours.BackgroundColor = Color.White;
            dgvTours.BorderStyle = BorderStyle.None;
            dgvTours.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTours.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvTours.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvTours.ColumnHeadersHeight = 36;
            dgvTours.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTours.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7, Column8, Column9 });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(43, 43, 43);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(220, 230, 242);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvTours.DefaultCellStyle = dataGridViewCellStyle3;
            dgvTours.EnableHeadersVisualStyles = false;
            dgvTours.GridColor = Color.FromArgb(226, 218, 203);
            dgvTours.Location = new Point(22, 227);
            dgvTours.MultiSelect = false;
            dgvTours.Name = "dgvTours";
            dgvTours.ReadOnly = true;
            dgvTours.RowHeadersVisible = false;
            dgvTours.RowHeadersWidth = 51;
            dgvTours.RowTemplate.Height = 30;
            dgvTours.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTours.Size = new Size(1192, 230);
            dgvTours.TabIndex = 11;
            // 
            // Column1
            // 
            Column1.FillWeight = 170F;
            Column1.HeaderText = "Start";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.FillWeight = 200F;
            Column2.HeaderText = "Title";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.FillWeight = 110F;
            Column3.HeaderText = "Theme";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.FillWeight = 60F;
            Column4.HeaderText = "Mins";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            // 
            // Column5
            // 
            Column5.FillWeight = 90F;
            Column5.HeaderText = "Language";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            // 
            // Column6
            // 
            Column6.FillWeight = 75F;
            Column6.HeaderText = "Step-free";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            // 
            // Column7
            // 
            Column7.FillWeight = 85F;
            Column7.HeaderText = "Places left";
            Column7.MinimumWidth = 6;
            Column7.Name = "Column7";
            Column7.ReadOnly = true;
            // 
            // Column8
            // 
            Column8.FillWeight = 70F;
            Column8.HeaderText = "Price";
            Column8.MinimumWidth = 6;
            Column8.Name = "Column8";
            Column8.ReadOnly = true;
            // 
            // Column9
            // 
            Column9.FillWeight = 130F;
            Column9.HeaderText = "Guide";
            Column9.MinimumWidth = 6;
            Column9.Name = "Column9";
            Column9.ReadOnly = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 11F);
            label5.ForeColor = Color.FromArgb(31, 58, 95);
            label5.Location = new Point(22, 475);
            label5.Name = "label5";
            label5.Size = new Size(234, 25);
            label5.TabIndex = 12;
            label5.Text = "Route of the selected tour";
            // 
            // dgvStops
            // 
            dgvStops.AllowUserToAddRows = false;
            dgvStops.AllowUserToDeleteRows = false;
            dgvStops.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvStops.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStops.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvStops.BackgroundColor = Color.White;
            dgvStops.BorderStyle = BorderStyle.None;
            dgvStops.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvStops.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvStops.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvStops.ColumnHeadersHeight = 36;
            dgvStops.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStops.Columns.AddRange(new DataGridViewColumn[] { Column10, Column11, Column12 });
            dgvStops.DefaultCellStyle = dataGridViewCellStyle3;
            dgvStops.EnableHeadersVisualStyles = false;
            dgvStops.GridColor = Color.FromArgb(226, 218, 203);
            dgvStops.Location = new Point(22, 503);
            dgvStops.MultiSelect = false;
            dgvStops.Name = "dgvStops";
            dgvStops.ReadOnly = true;
            dgvStops.RowHeadersVisible = false;
            dgvStops.RowHeadersWidth = 51;
            dgvStops.RowTemplate.Height = 30;
            dgvStops.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStops.Size = new Size(945, 184);
            dgvStops.TabIndex = 13;
            // 
            // Column10
            // 
            Column10.HeaderText = "Stop";
            Column10.MinimumWidth = 6;
            Column10.Name = "Column10";
            Column10.ReadOnly = true;
            // 
            // Column11
            // 
            Column11.HeaderText = "Exhibit";
            Column11.MinimumWidth = 6;
            Column11.Name = "Column11";
            Column11.ReadOnly = true;
            // 
            // Column12
            // 
            Column12.HeaderText = "Room";
            Column12.MinimumWidth = 6;
            Column12.Name = "Column12";
            Column12.ReadOnly = true;
            // 
            // btnBookThisTour
            // 
            btnBookThisTour.BackColor = Color.FromArgb(31, 58, 95);
            btnBookThisTour.Cursor = Cursors.Hand;
            btnBookThisTour.Enabled = false;
            btnBookThisTour.FlatAppearance.BorderSize = 0;
            btnBookThisTour.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 85, 133);
            btnBookThisTour.FlatStyle = FlatStyle.Flat;
            btnBookThisTour.Font = new Font("Segoe UI Semibold", 10F);
            btnBookThisTour.ForeColor = Color.White;
            btnBookThisTour.Location = new Point(1084, 538);
            btnBookThisTour.Name = "btnBookThisTour";
            btnBookThisTour.Size = new Size(130, 36);
            btnBookThisTour.TabIndex = 14;
            btnBookThisTour.Text = "Book this tour";
            btnBookThisTour.UseVisualStyleBackColor = false;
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
            btnBack.Location = new Point(1084, 607);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(130, 36);
            btnBack.TabIndex = 15;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // grpAssisstant
            // 
            grpAssisstant.Controls.Add(btnAsk);
            grpAssisstant.Controls.Add(txtAnswer);
            grpAssisstant.Controls.Add(txtQuestion);
            grpAssisstant.Font = new Font("Segoe UI Semibold", 10F);
            grpAssisstant.ForeColor = Color.FromArgb(31, 58, 95);
            grpAssisstant.Location = new Point(22, 711);
            grpAssisstant.Name = "grpAssisstant";
            grpAssisstant.Size = new Size(1192, 230);
            grpAssisstant.TabIndex = 16;
            grpAssisstant.TabStop = false;
            grpAssisstant.Text = "Ask the assistant";
            // 
            // btnAsk
            // 
            btnAsk.BackColor = Color.FromArgb(31, 58, 95);
            btnAsk.Cursor = Cursors.Hand;
            btnAsk.FlatAppearance.BorderSize = 0;
            btnAsk.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 85, 133);
            btnAsk.FlatStyle = FlatStyle.Flat;
            btnAsk.Font = new Font("Segoe UI Semibold", 10F);
            btnAsk.ForeColor = Color.White;
            btnAsk.Location = new Point(1024, 32);
            btnAsk.Name = "btnAsk";
            btnAsk.Size = new Size(130, 36);
            btnAsk.TabIndex = 2;
            btnAsk.Text = "Ask";
            btnAsk.UseVisualStyleBackColor = false;
            // 
            // txtAnswer
            // 
            txtAnswer.BackColor = Color.FromArgb(243, 238, 227);
            txtAnswer.BorderStyle = BorderStyle.FixedSingle;
            txtAnswer.Location = new Point(17, 80);
            txtAnswer.Multiline = true;
            txtAnswer.Name = "txtAnswer";
            txtAnswer.ReadOnly = true;
            txtAnswer.ScrollBars = ScrollBars.Vertical;
            txtAnswer.Size = new Size(1153, 132);
            txtAnswer.TabIndex = 1;
            // 
            // txtQuestion
            // 
            txtQuestion.BorderStyle = BorderStyle.FixedSingle;
            txtQuestion.Location = new Point(17, 34);
            txtQuestion.MaxLength = 300;
            txtQuestion.Name = "txtQuestion";
            txtQuestion.PlaceholderText = "Which tours are on 28 June?";
            txtQuestion.Size = new Size(990, 30);
            txtQuestion.TabIndex = 0;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(31, 58, 95);
            pnlHeader.Controls.Add(lblHeader);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1236, 60);
            pnlHeader.TabIndex = 17;
            // 
            // lblHeader
            // 
            lblHeader.Dock = DockStyle.Fill;
            lblHeader.Font = new Font("Georgia", 18F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(0, 0);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(1236, 60);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Tours";
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlAccent
            // 
            pnlAccent.BackColor = Color.FromArgb(201, 162, 39);
            pnlAccent.Dock = DockStyle.Top;
            pnlAccent.Location = new Point(0, 60);
            pnlAccent.Name = "pnlAccent";
            pnlAccent.Size = new Size(1236, 3);
            pnlAccent.TabIndex = 18;
            // 
            // ToursForm
            // 
            AcceptButton = btnSearch;
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 240);
            CancelButton = btnBack;
            ClientSize = new Size(1236, 963);
            Controls.Add(pnlAccent);
            Controls.Add(pnlHeader);
            Controls.Add(grpAssisstant);
            Controls.Add(btnBack);
            Controls.Add(btnBookThisTour);
            Controls.Add(dgvStops);
            Controls.Add(label5);
            Controls.Add(dgvTours);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(chkStepFree);
            Controls.Add(txtMaxPrice);
            Controls.Add(label4);
            Controls.Add(cboLanguage);
            Controls.Add(label3);
            Controls.Add(cboTheme);
            Controls.Add(label2);
            Controls.Add(dtpDay);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(43, 43, 43);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Name = "ToursForm";
            Text = "Tours";
            Load += ToursForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTours).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvStops).EndInit();
            grpAssisstant.ResumeLayout(false);
            grpAssisstant.PerformLayout();
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DateTimePicker dtpDay;
        private Label label2;
        private ComboBox cboTheme;
        private Label label3;
        private ComboBox cboLanguage;
        private Label label4;
        private TextBox txtMaxPrice;
        private CheckBox chkStepFree;
        private Button btnSearch;
        private Button btnClear;
        private DataGridView dgvTours;
        private Label label5;
        private DataGridView dgvStops;
        private DataGridViewTextBoxColumn Column10;
        private DataGridViewTextBoxColumn Column11;
        private DataGridViewTextBoxColumn Column12;
        private Button btnBookThisTour;
        private Button btnBack;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
        private DataGridViewTextBoxColumn Column9;
        private GroupBox grpAssisstant;
        private Button btnAsk;
        private TextBox txtAnswer;
        private TextBox txtQuestion;
        private Panel pnlHeader;
        private Label lblHeader;
        private Panel pnlAccent;
    }
}