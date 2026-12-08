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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtVisitorName = new TextBox();
            txtTour = new TextBox();
            txtEmail = new TextBox();
            txtStartTime = new TextBox();
            txtAdultsChildren = new TextBox();
            txtStudentsSeniors = new TextBox();
            txtTotalPrice = new TextBox();
            txtStatus = new TextBox();
            btnCancelBooking = new Button();
            btnBack = new Button();
            grpDetails.SuspendLayout();
            SuspendLayout();
            // 
            // lblBookingId
            // 
            lblBookingId.AutoSize = true;
            lblBookingId.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBookingId.Location = new Point(12, 18);
            lblBookingId.Name = "lblBookingId";
            lblBookingId.Size = new Size(101, 25);
            lblBookingId.TabIndex = 0;
            lblBookingId.Text = "Booking ID";
            // 
            // txtBookingId
            // 
            txtBookingId.Location = new Point(119, 19);
            txtBookingId.MaxLength = 9;
            txtBookingId.Name = "txtBookingId";
            txtBookingId.PlaceholderText = "12";
            txtBookingId.Size = new Size(125, 27);
            txtBookingId.TabIndex = 1;
            // 
            // btnFind
            // 
            btnFind.Location = new Point(259, 18);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(94, 29);
            btnFind.TabIndex = 2;
            btnFind.Text = "Find";
            btnFind.UseVisualStyleBackColor = true;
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
            grpDetails.Location = new Point(21, 69);
            grpDetails.Name = "grpDetails";
            grpDetails.Size = new Size(580, 280);
            grpDetails.TabIndex = 3;
            grpDetails.TabStop = false;
            grpDetails.Text = "Booking details";

            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 23);
            label1.Name = "label1";
            label1.Size = new Size(95, 20);
            label1.TabIndex = 0;
            label1.Text = "Visitor Name";

            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(313, 23);
            label2.Name = "label2";
            label2.Size = new Size(46, 20);
            label2.TabIndex = 1;
            label2.Text = "Email";

            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 88);
            label3.Name = "label3";
            label3.Size = new Size(38, 20);
            label3.TabIndex = 2;
            label3.Text = "Tour";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(313, 88);
            label4.Name = "label4";
            label4.Size = new Size(74, 20);
            label4.TabIndex = 3;
            label4.Text = "Start time";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(17, 155);
            label5.Name = "label5";
            label5.Size = new Size(120, 20);
            label5.TabIndex = 4;
            label5.Text = "Adults / Children";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(313, 155);
            label6.Name = "label6";
            label6.Size = new Size(128, 20);
            label6.TabIndex = 5;
            label6.Text = "Students / Seniors";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(17, 214);
            label7.Name = "label7";
            label7.Size = new Size(79, 20);
            label7.TabIndex = 6;
            label7.Text = "Total price";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(313, 214);
            label8.Name = "label8";
            label8.Size = new Size(49, 20);
            label8.TabIndex = 7;
            label8.Text = "Status";

            // 
            // txtVisitorName
            // 
            txtVisitorName.Location = new Point(17, 46);
            txtVisitorName.Name = "txtVisitorName";
            txtVisitorName.ReadOnly = true;
            txtVisitorName.Size = new Size(250, 27);
            txtVisitorName.TabIndex = 8;
            txtVisitorName.TabStop = false;
            // 
            // txtTour
            // 
            txtTour.Location = new Point(17, 111);
            txtTour.Name = "txtTour";
            txtTour.ReadOnly = true;
            txtTour.Size = new Size(250, 27);
            txtTour.TabIndex = 9;
            txtTour.TabStop = false;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(313, 46);
            txtEmail.Name = "txtEmail";
            txtEmail.ReadOnly = true;
            txtEmail.Size = new Size(250, 27);
            txtEmail.TabIndex = 10;
            txtEmail.TabStop = false;
            // 
            // txtStartTime
            // 
            txtStartTime.Location = new Point(313, 111);
            txtStartTime.Name = "txtStartTime";
            txtStartTime.ReadOnly = true;
            txtStartTime.Size = new Size(250, 27);
            txtStartTime.TabIndex = 11;
            txtStartTime.TabStop = false;
            // 
            // txtAdultsChildren
            // 
            txtAdultsChildren.Location = new Point(17, 178);
            txtAdultsChildren.Name = "txtAdultsChildren";
            txtAdultsChildren.ReadOnly = true;
            txtAdultsChildren.Size = new Size(250, 27);
            txtAdultsChildren.TabIndex = 12;
            txtAdultsChildren.TabStop = false;
            // 
            // txtStudentsSeniors
            // 
            txtStudentsSeniors.Location = new Point(313, 178);
            txtStudentsSeniors.Name = "txtStudentsSeniors";
            txtStudentsSeniors.ReadOnly = true;
            txtStudentsSeniors.Size = new Size(250, 27);
            txtStudentsSeniors.TabIndex = 13;
            txtStudentsSeniors.TabStop = false;
            // 
            // txtTotalPrice
            // 
            txtTotalPrice.Location = new Point(17, 237);
            txtTotalPrice.Name = "txtTotalPrice";
            txtTotalPrice.ReadOnly = true;
            txtTotalPrice.Size = new Size(250, 27);
            txtTotalPrice.TabIndex = 14;
            txtTotalPrice.TabStop = false;
            // 
            // txtStatus
            // 
            txtStatus.Location = new Point(313, 237);
            txtStatus.Name = "txtStatus";
            txtStatus.ReadOnly = true;
            txtStatus.Size = new Size(250, 27);
            txtStatus.TabIndex = 15;
            txtStatus.TabStop = false;
            // 
            // btnCancelBooking
            // 
            btnCancelBooking.Enabled = false;
            btnCancelBooking.Location = new Point(362, 367);
            btnCancelBooking.Name = "btnCancelBooking";
            btnCancelBooking.Size = new Size(130, 29);
            btnCancelBooking.TabIndex = 4;
            btnCancelBooking.Text = "Cancel booking";
            btnCancelBooking.UseVisualStyleBackColor = true;
            btnCancelBooking.Click += btnCancelBooking_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(507, 367);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 5;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // ManageBookingsForm
            // 
            AcceptButton = btnFind;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnBack;
            ClientSize = new Size(622, 423);
            Controls.Add(btnBack);
            Controls.Add(btnCancelBooking);
            Controls.Add(grpDetails);
            Controls.Add(btnFind);
            Controls.Add(txtBookingId);
            Controls.Add(lblBookingId);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ManageBookingsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Manage bookings";
            grpDetails.ResumeLayout(false);
            grpDetails.PerformLayout();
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
    }
}