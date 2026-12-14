namespace MuseumTourManagement;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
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
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblSubtitle = new Label();
        lblVisitors = new Label();
        lblStaff = new Label();
        btnBrowseTours = new Button();
        btnBookTour = new Button();
        btnManageBookings = new Button();
        btnAdmin = new Button();
        btnExit = new Button();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblTitle.Location = new Point(49, 9);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(405, 41);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Museum Tour Management";
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblSubtitle.Location = new Point(100, 50);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(310, 25);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Guided tours: find, book and manage";
        // 
        // lblVisitors
        // 
        lblVisitors.AutoSize = true;
        lblVisitors.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblVisitors.ForeColor = Color.Gray;
        lblVisitors.Location = new Point(219, 112);
        lblVisitors.Name = "lblVisitors";
        lblVisitors.Size = new Size(65, 23);
        lblVisitors.TabIndex = 2;
        lblVisitors.Text = "Visitors";
        // 
        // lblStaff
        // 
        lblStaff.AutoSize = true;
        lblStaff.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblStaff.ForeColor = Color.Gray;
        lblStaff.Location = new Point(230, 335);
        lblStaff.Name = "lblStaff";
        lblStaff.Size = new Size(43, 23);
        lblStaff.TabIndex = 3;
        lblStaff.Text = "Staff";
        // 
        // btnBrowseTours
        // 
        btnBrowseTours.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnBrowseTours.Location = new Point(100, 138);
        btnBrowseTours.Name = "btnBrowseTours";
        btnBrowseTours.Size = new Size(300, 45);
        btnBrowseTours.TabIndex = 4;
        btnBrowseTours.Text = "Browse Tours";
        btnBrowseTours.UseVisualStyleBackColor = true;
        btnBrowseTours.Click += btnBrowseTours_Click;
        // 
        // btnBookTour
        // 
        btnBookTour.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnBookTour.Location = new Point(100, 200);
        btnBookTour.Name = "btnBookTour";
        btnBookTour.Size = new Size(300, 45);
        btnBookTour.TabIndex = 5;
        btnBookTour.Text = "Book a tour";
        btnBookTour.UseVisualStyleBackColor = true;
        btnBookTour.Click += btnBookTour_Click;
        // 
        // btnManageBookings
        // 
        btnManageBookings.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnManageBookings.Location = new Point(100, 263);
        btnManageBookings.Name = "btnManageBookings";
        btnManageBookings.Size = new Size(300, 45);
        btnManageBookings.TabIndex = 6;
        btnManageBookings.Text = "Manage bookings";
        btnManageBookings.UseVisualStyleBackColor = true;
        btnManageBookings.Click += btnManageBookings_Click;
        // 
        // btnAdmin
        // 
        btnAdmin.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnAdmin.Location = new Point(100, 361);
        btnAdmin.Name = "btnAdmin";
        btnAdmin.Size = new Size(300, 45);
        btnAdmin.TabIndex = 7;
        btnAdmin.Text = "Admin";
        btnAdmin.UseVisualStyleBackColor = true;
        btnAdmin.Click += btnAdmin_Click;
        // 
        // btnExit
        // 
        btnExit.BackColor = Color.DarkGray;
        btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnExit.Location = new Point(148, 452);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(200, 45);
        btnExit.TabIndex = 8;
        btnExit.Text = "Exit";
        btnExit.UseVisualStyleBackColor = false;
        btnExit.Click += btnExit_Click;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        CancelButton = btnExit;
        ClientSize = new Size(502, 553);
        Controls.Add(btnExit);
        Controls.Add(btnAdmin);
        Controls.Add(btnManageBookings);
        Controls.Add(btnBookTour);
        Controls.Add(btnBrowseTours);
        Controls.Add(lblStaff);
        Controls.Add(lblVisitors);
        Controls.Add(lblSubtitle);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Museum Tour Management";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label lblSubtitle;
    private Label lblVisitors;
    private Label lblStaff;
    private Button btnBrowseTours;
    private Button btnBookTour;
    private Button btnManageBookings;
    private Button btnAdmin;
    private Button btnExit;
}
