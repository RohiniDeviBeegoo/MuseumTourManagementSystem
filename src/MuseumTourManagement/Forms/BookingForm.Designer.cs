namespace MuseumTourManagement.Forms
{
    partial class BookingForm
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
            label1 = new Label();
            cboTour = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            lblPlacesLeft = new Label();
            lblBookingId = new Label();
            label4 = new Label();
            txtVisitorName = new TextBox();
            label5 = new Label();
            txtVisitorEmail = new TextBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            lblAdultPrice = new Label();
            nudAdults = new NumericUpDown();
            label9 = new Label();
            label10 = new Label();
            lblChildPrice = new Label();
            nudChildren = new NumericUpDown();
            label11 = new Label();
            lblStudentPrice = new Label();
            nudStudents = new NumericUpDown();
            label12 = new Label();
            lblSeniorPrice = new Label();
            nudSeniors = new NumericUpDown();
            label13 = new Label();
            lblTotalPlaces = new Label();
            label14 = new Label();
            lblTotalPrice = new Label();
            btnConfirm = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)nudAdults).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudChildren).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStudents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSeniors).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(44, 40);
            label1.Name = "label1";
            label1.Size = new Size(38, 20);
            label1.TabIndex = 0;
            label1.Text = "Tour";
            // 
            // cboTour
            // 
            cboTour.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTour.FormattingEnabled = true;
            cboTour.Location = new Point(127, 37);
            cboTour.Name = "cboTour";
            cboTour.Size = new Size(288, 28);
            cboTour.TabIndex = 1;
            cboTour.SelectedIndexChanged += cboTour_SelectedIndexChanged_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(44, 115);
            label2.Name = "label2";
            label2.Size = new Size(79, 20);
            label2.TabIndex = 2;
            label2.Text = "Places left:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(362, 115);
            label3.Name = "label3";
            label3.Size = new Size(86, 20);
            label3.TabIndex = 3;
            label3.Text = "Booking ID:";
            // 
            // lblPlacesLeft
            // 
            lblPlacesLeft.AutoSize = true;
            lblPlacesLeft.Location = new Point(129, 115);
            lblPlacesLeft.Name = "lblPlacesLeft";
            lblPlacesLeft.Size = new Size(15, 20);
            lblPlacesLeft.TabIndex = 4;
            lblPlacesLeft.Text = "-";
            // 
            // lblBookingId
            // 
            lblBookingId.AutoSize = true;
            lblBookingId.Location = new Point(454, 115);
            lblBookingId.Name = "lblBookingId";
            lblBookingId.Size = new Size(96, 20);
            lblBookingId.TabIndex = 5;
            lblBookingId.Text = "(after saving)";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(44, 166);
            label4.Name = "label4";
            label4.Size = new Size(92, 20);
            label4.TabIndex = 6;
            label4.Text = "Visitor name";
            // 
            // txtVisitorName
            // 
            txtVisitorName.Location = new Point(162, 166);
            txtVisitorName.MaxLength = 100;
            txtVisitorName.Name = "txtVisitorName";
            txtVisitorName.Size = new Size(327, 27);
            txtVisitorName.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(44, 222);
            label5.Name = "label5";
            label5.Size = new Size(46, 20);
            label5.TabIndex = 8;
            label5.Text = "Email";
            // 
            // txtVisitorEmail
            // 
            txtVisitorEmail.Location = new Point(162, 223);
            txtVisitorEmail.MaxLength = 100;
            txtVisitorEmail.Name = "txtVisitorEmail";
            txtVisitorEmail.Size = new Size(327, 27);
            txtVisitorEmail.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(49, 289);
            label6.Name = "label6";
            label6.Size = new Size(48, 20);
            label6.TabIndex = 10;
            label6.Text = "Ticket";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(165, 289);
            label7.Name = "label7";
            label7.Size = new Size(76, 20);
            label7.TabIndex = 11;
            label7.Text = "Price each";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(327, 289);
            label8.Name = "label8";
            label8.Size = new Size(63, 20);
            label8.TabIndex = 12;
            label8.Text = "Number";
            // 
            // lblAdultPrice
            // 
            lblAdultPrice.AutoSize = true;
            lblAdultPrice.Location = new Point(165, 333);
            lblAdultPrice.Name = "lblAdultPrice";
            lblAdultPrice.Size = new Size(44, 20);
            lblAdultPrice.TabIndex = 14;
            lblAdultPrice.Text = "£0.00";
            // 
            // nudAdults
            // 
            nudAdults.Location = new Point(327, 331);
            nudAdults.Name = "nudAdults";
            nudAdults.Size = new Size(150, 27);
            nudAdults.TabIndex = 16;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(49, 333);
            label9.Name = "label9";
            label9.Size = new Size(45, 20);
            label9.TabIndex = 17;
            label9.Text = "Adult";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(49, 379);
            label10.Name = "label10";
            label10.Size = new Size(43, 20);
            label10.TabIndex = 18;
            label10.Text = "Child";
            // 
            // lblChildPrice
            // 
            lblChildPrice.AutoSize = true;
            lblChildPrice.Location = new Point(165, 379);
            lblChildPrice.Name = "lblChildPrice";
            lblChildPrice.Size = new Size(44, 20);
            lblChildPrice.TabIndex = 19;
            lblChildPrice.Text = "£0.00";
            // 
            // nudChildren
            // 
            nudChildren.Location = new Point(327, 377);
            nudChildren.Name = "nudChildren";
            nudChildren.Size = new Size(150, 27);
            nudChildren.TabIndex = 20;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(49, 427);
            label11.Name = "label11";
            label11.Size = new Size(60, 20);
            label11.TabIndex = 21;
            label11.Text = "Student";
            // 
            // lblStudentPrice
            // 
            lblStudentPrice.AutoSize = true;
            lblStudentPrice.Location = new Point(165, 427);
            lblStudentPrice.Name = "lblStudentPrice";
            lblStudentPrice.Size = new Size(44, 20);
            lblStudentPrice.TabIndex = 22;
            lblStudentPrice.Text = "£0.00";
            // 
            // nudStudents
            // 
            nudStudents.Location = new Point(327, 420);
            nudStudents.Name = "nudStudents";
            nudStudents.Size = new Size(150, 27);
            nudStudents.TabIndex = 23;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(49, 471);
            label12.Name = "label12";
            label12.Size = new Size(51, 20);
            label12.TabIndex = 24;
            label12.Text = "Senior";
            // 
            // lblSeniorPrice
            // 
            lblSeniorPrice.AutoSize = true;
            lblSeniorPrice.Location = new Point(166, 471);
            lblSeniorPrice.Name = "lblSeniorPrice";
            lblSeniorPrice.Size = new Size(44, 20);
            lblSeniorPrice.TabIndex = 25;
            lblSeniorPrice.Text = "£0.00";
            // 
            // nudSeniors
            // 
            nudSeniors.Location = new Point(327, 469);
            nudSeniors.Name = "nudSeniors";
            nudSeniors.Size = new Size(150, 27);
            nudSeniors.TabIndex = 26;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(49, 531);
            label13.Name = "label13";
            label13.Size = new Size(91, 20);
            label13.TabIndex = 27;
            label13.Text = "Total places:";
            // 
            // lblTotalPlaces
            // 
            lblTotalPlaces.AutoSize = true;
            lblTotalPlaces.Location = new Point(166, 531);
            lblTotalPlaces.Name = "lblTotalPlaces";
            lblTotalPlaces.Size = new Size(17, 20);
            lblTotalPlaces.TabIndex = 28;
            lblTotalPlaces.Text = "0";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(327, 531);
            label14.Name = "label14";
            label14.Size = new Size(82, 20);
            label14.TabIndex = 29;
            label14.Text = "Total price:";
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.AutoSize = true;
            lblTotalPrice.Location = new Point(433, 531);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(44, 20);
            lblTotalPrice.TabIndex = 30;
            lblTotalPrice.Text = "£0.00";
            // 
            // btnConfirm
            // 
            btnConfirm.Location = new Point(319, 583);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(158, 32);
            btnConfirm.TabIndex = 31;
            btnConfirm.Text = "Confirm booking";
            btnConfirm.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(502, 585);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 32;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // BookingForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(802, 713);
            Controls.Add(btnCancel);
            Controls.Add(btnConfirm);
            Controls.Add(lblTotalPrice);
            Controls.Add(label14);
            Controls.Add(lblTotalPlaces);
            Controls.Add(label13);
            Controls.Add(nudSeniors);
            Controls.Add(lblSeniorPrice);
            Controls.Add(label12);
            Controls.Add(nudStudents);
            Controls.Add(lblStudentPrice);
            Controls.Add(label11);
            Controls.Add(nudChildren);
            Controls.Add(lblChildPrice);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(nudAdults);
            Controls.Add(lblAdultPrice);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(txtVisitorEmail);
            Controls.Add(label5);
            Controls.Add(txtVisitorName);
            Controls.Add(label4);
            Controls.Add(lblBookingId);
            Controls.Add(lblPlacesLeft);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(cboTour);
            Controls.Add(label1);
            Name = "BookingForm";
            Text = "Book a tour";
            Load += BookingForm_Load;
            ((System.ComponentModel.ISupportInitialize)nudAdults).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudChildren).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStudents).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSeniors).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cboTour;
        private Label label2;
        private Label label3;
        private Label lblPlacesLeft;
        private Label lblBookingId;
        private Label label4;
        private TextBox txtVisitorName;
        private Label label5;
        private TextBox txtVisitorEmail;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label lblAdultPrice;
        private NumericUpDown nudAdults;
        private Label label9;
        private Label label10;
        private Label lblChildPrice;
        private NumericUpDown nudChildren;
        private Label label11;
        private Label lblStudentPrice;
        private NumericUpDown nudStudents;
        private Label label12;
        private Label lblSeniorPrice;
        private NumericUpDown nudSeniors;
        private Label label13;
        private Label lblTotalPlaces;
        private Label label14;
        private Label lblTotalPrice;
        private Button btnConfirm;
        private Button btnCancel;
    }
}