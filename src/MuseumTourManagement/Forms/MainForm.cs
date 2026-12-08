using MuseumTourManagement.Core.DataStructures;
using MuseumTourManagement.Forms;

namespace MuseumTourManagement;

public partial class MainForm : Form
{
    private readonly TourManager _manager;

    public MainForm(TourManager manager)
    {
        InitializeComponent();
        _manager = manager;
    }

    //Manage bookings button
    private void btnManageBookings_Click(object sender, EventArgs e)
    {
        using (ManageBookingsForm form = new ManageBookingsForm(_manager))
        {
            form.ShowDialog(this);
        }
    }

    //Admin Button
    private void btnAdmin_Click(object sender, EventArgs e)
    {
        using (AdminForm form = new AdminForm(_manager))
        {
            form.ShowDialog(this);
        }
    }

    //Exit button
    private void btnExit_Click(object sender, EventArgs e)
    {
        Close();
    }
}