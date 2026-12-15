namespace MuseumTourManagement.Forms
{
    partial class ManageBookingsForm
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
            lblBookingId = new Label();
            txtBookingId = new TextBox();
            btnFind = new Button();
            grpDetails = new GroupBox();
            txtStatus = new TextBox();
            txtTotalPrice = new TextBox();
            txtStudentsSeniors = new TextBox();
            txtAdultsChildren = new TextBox();
            txtStartTime = new TextBox();
            txtEmail = new TextBox();
            txtTour = new TextBox();
            txtVisitorName = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnCancelBooking = new Button();
            btnBack = new Button();
            pnlHeader = new Panel();
            lblHeader = new Label();
            pnlAccent = new Panel();
            grpDetails.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // lblBookingId
            // 
            lblBookingId.AutoSize = true;
            lblBookingId.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBookingId.ForeColor = Color.FromArgb(43, 43, 43);
            lblBookingId.Location = new Point(26, 88);
            lblBookingId.Name = "lblBookingId";
            lblBookingId.Size = new Size(101, 25);
            lblBookingId.TabIndex = 0;
            lblBookingId.Text = "Booking ID";
            // 
            // txtBookingId
            // 
            txtBookingId.BorderStyle = BorderStyle.FixedSingle;
            txtBookingId.Location = new Point(136, 86);
            txtBookingId.MaxLength = 9;
            txtBookingId.Name = "txtBookingId";
            txtBookingId.PlaceholderText = "12";
            txtBookingId.Size = new Size(140, 30);
            txtBookingId.TabIndex = 1;
            // 
            // btnFind
            // 
            btnFind.BackColor = Color.FromArgb(31, 58, 95);
            btnFind.Cursor = Cursors.Hand;
            btnFind.FlatAppearance.BorderSize = 0;
            btnFind.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 85, 133);
            btnFind.FlatStyle = FlatStyle.Flat;
            btnFind.Font = new Font("Segoe UI Semibold", 10F);
            btnFind.ForeColor = Color.White;
            btnFind.Location = new Point(293, 85);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(106, 33);
            btnFind.TabIndex = 2;
            btnFind.Text = "Find";
            btnFind.UseVisualStyleBackColor = false;
            btnFind.Click += btnFind_Click;
            // 
            // grpDetails
            // 
            grpDetails.Controls.Add(txtStatus);
            grpDetails.Controls.Add(txtTotalPrice);
            grpDetails.Controls.Add(txtStudentsSeniors);
            grpDetails.Controls.Add(txtAdultsChildren);
            grpDetails.Controls.Add(txtStartTime);
            grpDetails.Controls.Add(txtEmail);
            grpDetails.Controls.Add(txtTour);
            grpDetails.Controls.Add(txtVisitorName);
            grpDetails.Controls.Add(label8);
            grpDetails.Controls.Add(label7);
            grpDetails.Controls.Add(label6);
            grpDetails.Controls.Add(label5);
            grpDetails.Controls.Add(label4);
            grpDetails.Controls.Add(label3);
            grpDetails.Controls.Add(label2);
            grpDetails.Controls.Add(label1);
            grpDetails.Font = new Font("Segoe UI Semibold", 10F);
            grpDetails.ForeColor = Color.FromArgb(31, 58, 95);
            grpDetails.Location = new Point(26, 143);
            grpDetails.Name = "grpDetails";
            grpDetails.Size = new Size(652, 322);
            grpDetails.TabIndex = 3;
            grpDetails.TabStop = false;
            grpDetails.Text = "Booking details";
            // 
            // txtStatus
            // 
            txtStatus.BackColor = Color.FromArgb(243, 238, 227);
            txtStatus.BorderStyle = BorderStyle.FixedSingle;
            txtStatus.Font = new Font("Segoe UI", 10F);
            txtStatus.Location = new Point(352, 273);
            txtStatus.Name = "txtStatus";
            txtStatus.ReadOnly = true;
            txtStatus.Size = new Size(281, 30);
            txtStatus.TabIndex = 15;
            txtStatus.TabStop = false;
            // 
            // txtTotalPrice
            // 
            txtTotalPrice.BackColor = Color.FromArgb(243, 238, 227);
            txtTotalPrice.BorderStyle = BorderStyle.FixedSingle;
            txtTotalPrice.Font = new Font("Segoe UI", 10F);
            txtTotalPrice.Location = new Point(19, 273);
            txtTotalPrice.Name = "txtTotalPrice";
            txtTotalPrice.ReadOnly = true;
            txtTotalPrice.Size = new Size(281, 30);
            txtTotalPrice.TabIndex = 14;
            txtTotalPrice.TabStop = false;
            // 
            // txtStudentsSeniors
            // 
            txtStudentsSeniors.BackColor = Color.FromArgb(243, 238, 227);
            txtStudentsSeniors.BorderStyle = BorderStyle.FixedSingle;
            txtStudentsSeniors.Font = new Font("Segoe UI", 10F);
            txtStudentsSeniors.Location = new Point(352, 205);
            txtStudentsSeniors.Name = "txtStudentsSeniors";
            txtStudentsSeniors.ReadOnly = true;
            txtStudentsSeniors.Size = new Size(281, 30);
            txtStudentsSeniors.TabIndex = 13;
            txtStudentsSeniors.TabStop = false;
            // 
            // txtAdultsChildren
            // 
            txtAdultsChildren.BackColor = Color.FromArgb(243, 238, 227);
            txtAdultsChildren.BorderStyle = BorderStyle.FixedSingle;
            txtAdultsChildren.Font = new Font("Segoe UI", 10F);
            txtAdultsChildren.Location = new Point(19, 205);
            txtAdultsChildren.Name = "txtAdultsChildren";
            txtAdultsChildren.ReadOnly = true;
            txtAdultsChildren.Size = new Size(281, 30);
            txtAdultsChildren.TabIndex = 12;
            txtAdultsChildren.TabStop = false;
            // 
            // txtStartTime
            // 
            txtStartTime.BackColor = Color.FromArgb(243, 238, 227);
            txtStartTime.BorderStyle = BorderStyle.FixedSingle;
            txtStartTime.Font = new Font("Segoe UI", 10F);
            txtStartTime.Location = new Point(352, 128);
            txtStartTime.Name = "txtStartTime";
            txtStartTime.ReadOnly = true;
            txtStartTime.Size = new Size(281, 30);
            txtStartTime.TabIndex = 11;
            txtStartTime.TabStop = false;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(243, 238, 227);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(352, 53);
            txtEmail.Name = "txtEmail";
            txtEmail.ReadOnly = true;
            txtEmail.Size = new Size(281, 30);
            txtEmail.TabIndex = 10;
            txtEmail.TabStop = false;
            // 
            // txtTour
            // 
            txtTour.BackColor = Color.FromArgb(243, 238, 227);
            txtTour.BorderStyle = BorderStyle.FixedSingle;
            txtTour.Font = new Font("Segoe UI", 10F);
            txtTour.Location = new Point(19, 128);
            txtTour.Name = "txtTour";
            txtTour.ReadOnly = true;
            txtTour.Size = new Size(281, 30);
            txtTour.TabIndex = 9;
            txtTour.TabStop = false;
            // 
            // txtVisitorName
            // 
            txtVisitorName.BackColor = Color.FromArgb(243, 238, 227);
            txtVisitorName.BorderStyle = BorderStyle.FixedSingle;
            txtVisitorName.Font = new Font("Segoe UI", 10F);
            txtVisitorName.Location = new Point(19, 53);
            txtVisitorName.Name = "txtVisitorName";
            txtVisitorName.ReadOnly = true;
            txtVisitorName.Size = new Size(281, 30);
            txtVisitorName.TabIndex = 8;
            txtVisitorName.TabStop = false;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F);
            label8.ForeColor = Color.FromArgb(43, 43, 43);
            label8.Location = new Point(352, 246);
            label8.Name = "label8";
            label8.Size = new Size(56, 23);
            label8.TabIndex = 7;
            label8.Text = "Status";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F);
            label7.ForeColor = Color.FromArgb(43, 43, 43);
            label7.Location = new Point(19, 246);
            label7.Name = "label7";
            label7.Size = new Size(88, 23);
            label7.TabIndex = 6;
            label7.Text = "Total price";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.ForeColor = Color.FromArgb(43, 43, 43);
            label6.Location = new Point(352, 178);
            label6.Name = "label6";
            label6.Size = new Size(148, 23);
            label6.TabIndex = 5;
            label6.Text = "Students / Seniors";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.ForeColor = Color.FromArgb(43, 43, 43);
            label5.Location = new Point(19, 178);
            label5.Name = "label5";
            label5.Size = new Size(139, 23);
            label5.TabIndex = 4;
            label5.Text = "Adults / Children";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.ForeColor = Color.FromArgb(43, 43, 43);
            label4.Location = new Point(352, 101);
            label4.Name = "label4";
            label4.Size = new Size(84, 23);
            label4.TabIndex = 3;
            label4.Text = "Start time";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = Color.FromArgb(43, 43, 43);
            label3.Location = new Point(19, 101);
            label3.Name = "label3";
            label3.Size = new Size(43, 23);
            label3.TabIndex = 2;
            label3.Text = "Tour";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = Color.FromArgb(43, 43, 43);
            label2.Location = new Point(352, 26);
            label2.Name = "label2";
            label2.Size = new Size(51, 23);
            label2.TabIndex = 1;
            label2.Text = "Email";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.ForeColor = Color.FromArgb(43, 43, 43);
            label1.Location = new Point(19, 26);
            label1.Name = "label1";
            label1.Size = new Size(106, 23);
            label1.TabIndex = 0;
            label1.Text = "Visitor name";
            // 
            // btnCancelBooking
            // 
            btnCancelBooking.BackColor = Color.FromArgb(162, 59, 42);
            btnCancelBooking.Cursor = Cursors.Hand;
            btnCancelBooking.Enabled = false;
            btnCancelBooking.FlatAppearance.BorderSize = 0;
            btnCancelBooking.FlatAppearance.MouseOverBackColor = Color.FromArgb(138, 48, 34);
            btnCancelBooking.FlatStyle = FlatStyle.Flat;
            btnCancelBooking.Font = new Font("Segoe UI Semibold", 10F);
            btnCancelBooking.ForeColor = Color.White;
            btnCancelBooking.Location = new Point(409, 486);
            btnCancelBooking.Name = "btnCancelBooking";
            btnCancelBooking.Size = new Size(146, 33);
            btnCancelBooking.TabIndex = 4;
            btnCancelBooking.Text = "Cancel booking";
            btnCancelBooking.UseVisualStyleBackColor = false;
            btnCancelBooking.Click += btnCancelBooking_Click;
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
            btnBack.Location = new Point(572, 486);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(106, 33);
            btnBack.TabIndex = 5;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(31, 58, 95);
            pnlHeader.Controls.Add(lblHeader);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(700, 60);
            pnlHeader.TabIndex = 6;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.BackColor = Color.Transparent;
            lblHeader.Font = new Font("Georgia", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(208, 12);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(285, 35);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Manage bookings";
            // 
            // pnlAccent
            // 
            pnlAccent.BackColor = Color.FromArgb(201, 162, 39);
            pnlAccent.Dock = DockStyle.Top;
            pnlAccent.Location = new Point(0, 60);
            pnlAccent.Name = "pnlAccent";
            pnlAccent.Size = new Size(700, 3);
            pnlAccent.TabIndex = 7;
            // 
            // ManageBookingsForm
            // 
            AcceptButton = btnFind;
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 240);
            CancelButton = btnBack;
            ClientSize = new Size(700, 549);
            Controls.Add(pnlAccent);
            Controls.Add(pnlHeader);
            Controls.Add(btnBack);
            Controls.Add(btnCancelBooking);
            Controls.Add(grpDetails);
            Controls.Add(btnFind);
            Controls.Add(txtBookingId);
            Controls.Add(lblBookingId);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ManageBookingsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Manage bookings";
            grpDetails.ResumeLayout(false);
            grpDetails.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBookingId;
        private TextBox txtBookingId;
        private Button btnFind;
        private GroupBox grpDetails;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtStatus;
        private TextBox txtTotalPrice;
        private TextBox txtStudentsSeniors;
        private TextBox txtAdultsChildren;
        private TextBox txtStartTime;
        private TextBox txtEmail;
        private TextBox txtTour;
        private TextBox txtVisitorName;
        private Button btnCancelBooking;
        private Button btnBack;
        private Panel pnlHeader;
        private Label lblHeader;
        private Panel pnlAccent;
    }
}