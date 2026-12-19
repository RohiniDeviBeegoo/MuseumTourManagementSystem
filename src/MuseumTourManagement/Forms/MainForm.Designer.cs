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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
        lblTitle = new Label();
        lblSubtitle = new Label();
        lblVisitors = new Label();
        lblStaff = new Label();
        btnBrowseTours = new Button();
        btnBookTour = new Button();
        btnManageBookings = new Button();
        btnAdmin = new Button();
        btnExit = new Button();
        pnlHeader = new Panel();
        pnlAccent = new Panel();
        pnlHeader.SuspendLayout();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Font = new Font("Georgia", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(93, 9);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(442, 35);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Museum Tour Management";
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = true;
        lblSubtitle.BackColor = Color.Transparent;
        lblSubtitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblSubtitle.ForeColor = Color.FromArgb(43, 43, 43);
        lblSubtitle.Location = new Point(165, 97);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(310, 25);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Guided tours: find, book and manage";
        // 
        // lblVisitors
        // 
        lblVisitors.AutoSize = true;
        lblVisitors.BackColor = Color.Transparent;
        lblVisitors.Font = new Font("Segoe UI Semibold", 11F);
        lblVisitors.ForeColor = Color.FromArgb(31, 58, 95);
        lblVisitors.Location = new Point(275, 174);
        lblVisitors.Name = "lblVisitors";
        lblVisitors.Size = new Size(75, 25);
        lblVisitors.TabIndex = 2;
        lblVisitors.Text = "Visitors";
        // 
        // lblStaff
        // 
        lblStaff.AutoSize = true;
        lblStaff.BackColor = Color.Transparent;
        lblStaff.Font = new Font("Segoe UI Semibold", 11F);
        lblStaff.ForeColor = Color.FromArgb(31, 58, 95);
        lblStaff.Location = new Point(290, 452);
        lblStaff.Name = "lblStaff";
        lblStaff.Size = new Size(52, 25);
        lblStaff.TabIndex = 3;
        lblStaff.Text = "Staff";
        // 
        // btnBrowseTours
        // 
        btnBrowseTours.BackColor = Color.FromArgb(31, 58, 95);
        btnBrowseTours.Cursor = Cursors.Hand;
        btnBrowseTours.FlatAppearance.BorderSize = 0;
        btnBrowseTours.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 85, 133);
        btnBrowseTours.FlatStyle = FlatStyle.Flat;
        btnBrowseTours.Font = new Font("Segoe UI Semibold", 10F);
        btnBrowseTours.ForeColor = Color.White;
        btnBrowseTours.Location = new Point(126, 207);
        btnBrowseTours.Name = "btnBrowseTours";
        btnBrowseTours.Size = new Size(376, 57);
        btnBrowseTours.TabIndex = 4;
        btnBrowseTours.Text = "Browse Tours";
        btnBrowseTours.UseVisualStyleBackColor = false;
        btnBrowseTours.Click += btnBrowseTours_Click;
        // 
        // btnBookTour
        // 
        btnBookTour.BackColor = Color.FromArgb(31, 58, 95);
        btnBookTour.Cursor = Cursors.Hand;
        btnBookTour.FlatAppearance.BorderSize = 0;
        btnBookTour.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 85, 133);
        btnBookTour.FlatStyle = FlatStyle.Flat;
        btnBookTour.Font = new Font("Segoe UI Semibold", 10F);
        btnBookTour.ForeColor = Color.White;
        btnBookTour.Location = new Point(126, 284);
        btnBookTour.Name = "btnBookTour";
        btnBookTour.Size = new Size(376, 57);
        btnBookTour.TabIndex = 5;
        btnBookTour.Text = "Book a tour";
        btnBookTour.UseVisualStyleBackColor = false;
        btnBookTour.Click += btnBookTour_Click;
        // 
        // btnManageBookings
        // 
        btnManageBookings.BackColor = Color.FromArgb(31, 58, 95);
        btnManageBookings.Cursor = Cursors.Hand;
        btnManageBookings.FlatAppearance.BorderSize = 0;
        btnManageBookings.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 85, 133);
        btnManageBookings.FlatStyle = FlatStyle.Flat;
        btnManageBookings.Font = new Font("Segoe UI Semibold", 10F);
        btnManageBookings.ForeColor = Color.White;
        btnManageBookings.Location = new Point(126, 362);
        btnManageBookings.Name = "btnManageBookings";
        btnManageBookings.Size = new Size(376, 57);
        btnManageBookings.TabIndex = 6;
        btnManageBookings.Text = "Manage bookings";
        btnManageBookings.UseVisualStyleBackColor = false;
        btnManageBookings.Click += btnManageBookings_Click;
        // 
        // btnAdmin
        // 
        btnAdmin.BackColor = Color.FromArgb(31, 58, 95);
        btnAdmin.Cursor = Cursors.Hand;
        btnAdmin.FlatAppearance.BorderSize = 0;
        btnAdmin.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 85, 133);
        btnAdmin.FlatStyle = FlatStyle.Flat;
        btnAdmin.Font = new Font("Segoe UI Semibold", 10F);
        btnAdmin.ForeColor = Color.White;
        btnAdmin.Location = new Point(126, 485);
        btnAdmin.Name = "btnAdmin";
        btnAdmin.Size = new Size(376, 57);
        btnAdmin.TabIndex = 7;
        btnAdmin.Text = "Admin";
        btnAdmin.UseVisualStyleBackColor = false;
        btnAdmin.Click += btnAdmin_Click;
        // 
        // btnExit
        // 
        btnExit.BackColor = Color.White;
        btnExit.Cursor = Cursors.Hand;
        btnExit.FlatAppearance.BorderColor = Color.FromArgb(31, 58, 95);
        btnExit.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 238, 227);
        btnExit.FlatStyle = FlatStyle.Flat;
        btnExit.Font = new Font("Segoe UI Semibold", 10F);
        btnExit.Location = new Point(186, 599);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(250, 57);
        btnExit.TabIndex = 8;
        btnExit.Text = "Exit";
        btnExit.UseVisualStyleBackColor = false;
        btnExit.Click += btnExit_Click;
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(31, 58, 95);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(628, 60);
        pnlHeader.TabIndex = 9;
        // 
        // pnlAccent
        // 
        pnlAccent.BackColor = Color.FromArgb(201, 162, 39);
        pnlAccent.Dock = DockStyle.Top;
        pnlAccent.Location = new Point(0, 60);
        pnlAccent.Name = "pnlAccent";
        pnlAccent.Size = new Size(628, 3);
        pnlAccent.TabIndex = 10;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(250, 247, 240);
        BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
        BackgroundImageLayout = ImageLayout.Stretch;
        CancelButton = btnExit;
        ClientSize = new Size(628, 723);
        Controls.Add(pnlAccent);
        Controls.Add(pnlHeader);
        Controls.Add(btnExit);
        Controls.Add(btnAdmin);
        Controls.Add(btnManageBookings);
        Controls.Add(btnBookTour);
        Controls.Add(btnBrowseTours);
        Controls.Add(lblStaff);
        Controls.Add(lblVisitors);
        Controls.Add(lblSubtitle);
        Font = new Font("Segoe UI Semibold", 11F);
        ForeColor = Color.FromArgb(31, 58, 95);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Museum Tour Management";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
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
    private Panel pnlHeader;
    private Panel pnlAccent;
}
