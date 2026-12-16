namespace MuseumTourManagement.Forms
{
    partial class GuidesTab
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
            lblAllGuides = new Label();
            dgvGuides = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colLanguages = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            lblDetails = new Label();
            lblGuideId = new Label();
            txtGuideId = new TextBox();
            lblGuideName = new Label();
            txtGuideName = new TextBox();
            lblLanguages = new Label();
            txtLanguages = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            btnAdd = new Button();
            btnClear = new Button();
            btnUpdate = new Button();
            btnRemove = new Button();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvGuides).BeginInit();
            SuspendLayout();
            // 
            // lblAllGuides
            // 
            lblAllGuides.AutoSize = true;
            lblAllGuides.ForeColor = Color.FromArgb(43, 43, 43);
            lblAllGuides.Location = new Point(17, 17);
            lblAllGuides.Name = "lblAllGuides";
            lblAllGuides.Size = new Size(80, 23);
            lblAllGuides.TabIndex = 0;
            lblAllGuides.Text = "All guides";
            // 
            // dgvGuides
            // 
            dgvGuides.AllowUserToAddRows = false;
            dgvGuides.AllowUserToDeleteRows = false;
            dgvGuides.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(243, 238, 227);
            dgvGuides.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvGuides.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGuides.BackgroundColor = Color.White;
            dgvGuides.BorderStyle = BorderStyle.None;
            dgvGuides.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvGuides.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 10F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvGuides.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvGuides.ColumnHeadersHeight = 36;
            dgvGuides.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvGuides.Columns.AddRange(new DataGridViewColumn[] { colId, colName, colLanguages, colPhone });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI Semibold", 10F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(220, 230, 242);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvGuides.DefaultCellStyle = dataGridViewCellStyle3;
            dgvGuides.EnableHeadersVisualStyles = false;
            dgvGuides.GridColor = Color.FromArgb(226, 218, 203);
            dgvGuides.Location = new Point(17, 46);
            dgvGuides.MultiSelect = false;
            dgvGuides.Name = "dgvGuides";
            dgvGuides.ReadOnly = true;
            dgvGuides.RowHeadersVisible = false;
            dgvGuides.RowHeadersWidth = 51;
            dgvGuides.RowTemplate.Height = 30;
            dgvGuides.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvGuides.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGuides.Size = new Size(529, 380);
            dgvGuides.StandardTab = true;
            dgvGuides.TabIndex = 0;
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
            colName.FillWeight = 160F;
            colName.HeaderText = "Name";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colLanguages
            // 
            colLanguages.FillWeight = 150F;
            colLanguages.HeaderText = "Languages";
            colLanguages.MinimumWidth = 6;
            colLanguages.Name = "colLanguages";
            colLanguages.ReadOnly = true;
            // 
            // colPhone
            // 
            colPhone.FillWeight = 110F;
            colPhone.HeaderText = "Phone";
            colPhone.MinimumWidth = 6;
            colPhone.Name = "colPhone";
            colPhone.ReadOnly = true;
            // 
            // lblDetails
            // 
            lblDetails.AutoSize = true;
            lblDetails.Font = new Font("Segoe UI Semibold", 11F);
            lblDetails.ForeColor = Color.FromArgb(43, 43, 43);
            lblDetails.Location = new Point(630, 17);
            lblDetails.Name = "lblDetails";
            lblDetails.Size = new Size(121, 25);
            lblDetails.TabIndex = 20;
            lblDetails.Text = "Guide Details";
            // 
            // lblGuideId
            // 
            lblGuideId.ForeColor = Color.FromArgb(43, 43, 43);
            lblGuideId.Location = new Point(585, 52);
            lblGuideId.Name = "lblGuideId";
            lblGuideId.Size = new Size(191, 26);
            lblGuideId.TabIndex = 21;
            lblGuideId.Text = "Guide ID";
            lblGuideId.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtGuideId
            // 
            txtGuideId.BackColor = Color.FromArgb(243, 238, 227);
            txtGuideId.BorderStyle = BorderStyle.FixedSingle;
            txtGuideId.Location = new Point(788, 52);
            txtGuideId.Name = "txtGuideId";
            txtGuideId.ReadOnly = true;
            txtGuideId.Size = new Size(134, 30);
            txtGuideId.TabIndex = 14;
            txtGuideId.TabStop = false;
            // 
            // lblGuideName
            // 
            lblGuideName.ForeColor = Color.FromArgb(43, 43, 43);
            lblGuideName.Location = new Point(585, 98);
            lblGuideName.Name = "lblGuideName";
            lblGuideName.Size = new Size(191, 26);
            lblGuideName.TabIndex = 22;
            lblGuideName.Text = "Name";
            lblGuideName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtGuideName
            // 
            txtGuideName.BorderStyle = BorderStyle.FixedSingle;
            txtGuideName.Location = new Point(788, 98);
            txtGuideName.MaxLength = 100;
            txtGuideName.Name = "txtGuideName";
            txtGuideName.Size = new Size(281, 30);
            txtGuideName.TabIndex = 1;
            // 
            // lblLanguages
            // 
            lblLanguages.ForeColor = Color.FromArgb(43, 43, 43);
            lblLanguages.Location = new Point(585, 144);
            lblLanguages.Name = "lblLanguages";
            lblLanguages.Size = new Size(191, 26);
            lblLanguages.TabIndex = 23;
            lblLanguages.Text = "Languages";
            lblLanguages.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtLanguages
            // 
            txtLanguages.BorderStyle = BorderStyle.FixedSingle;
            txtLanguages.Location = new Point(788, 144);
            txtLanguages.MaxLength = 100;
            txtLanguages.Name = "txtLanguages";
            txtLanguages.Size = new Size(281, 30);
            txtLanguages.TabIndex = 2;
            // 
            // lblPhone
            // 
            lblPhone.ForeColor = Color.FromArgb(43, 43, 43);
            lblPhone.Location = new Point(585, 190);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(191, 26);
            lblPhone.TabIndex = 24;
            lblPhone.Text = "Phone";
            lblPhone.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtPhone
            // 
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Location = new Point(788, 190);
            txtPhone.MaxLength = 30;
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(281, 30);
            txtPhone.TabIndex = 3;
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
            btnClear.TabIndex = 11;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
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
            btnUpdate.TabIndex = 12;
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
            btnRemove.ForeColor = Color.White;
            btnRemove.Location = new Point(208, 523);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(112, 34);
            btnRemove.TabIndex = 13;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = false;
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
            // 
            // GuidesTab
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 240);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(43, 43, 43);
            Controls.Add(btnBack);
            Controls.Add(btnRemove);
            Controls.Add(btnUpdate);
            Controls.Add(btnClear);
            Controls.Add(btnAdd);
            Controls.Add(txtPhone);
            Controls.Add(lblPhone);
            Controls.Add(txtLanguages);
            Controls.Add(lblLanguages);
            Controls.Add(txtGuideName);
            Controls.Add(lblGuideName);
            Controls.Add(txtGuideId);
            Controls.Add(lblGuideId);
            Controls.Add(lblDetails);
            Controls.Add(dgvGuides);
            Controls.Add(lblAllGuides);
            Name = "GuidesTab";
            Size = new Size(1072, 625);
            ((System.ComponentModel.ISupportInitialize)dgvGuides).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAllGuides;
        private DataGridView dgvGuides;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colLanguages;
        private DataGridViewTextBoxColumn colPhone;
        private Label lblDetails;
        private Label lblGuideId;
        private TextBox txtGuideId;
        private Label lblGuideName;
        private TextBox txtGuideName;
        private Label lblLanguages;
        private TextBox txtLanguages;
        private Label lblPhone;
        private TextBox txtPhone;
        private Button btnAdd;
        private Button btnClear;
        private Button btnUpdate;
        private Button btnRemove;
        private Button btnBack;
    }
}