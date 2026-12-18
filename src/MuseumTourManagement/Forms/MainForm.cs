using MuseumTourManagement.Core.DataStructures;
using MuseumTourManagement.Forms;

namespace MuseumTourManagement;

//Main menu form built with Windows Forms in Visual Studio (Microsoft, no date a)
//Background picture (media/MainForm_Background.jpeg) was generated with the AI tool Felo (Felo, 2026)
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

    //Browse Tours button: opens ToursForm (S3-12)
    private void btnBrowseTours_Click(object sender, EventArgs e)
    {
        using (ToursForm form = new ToursForm(_manager))
        {
            form.ShowDialog(this);
        }
    }

    //Book a tour button: opens BookingForm(S3-09) with no tour picked yet
    private void btnBookTour_Click(object sender, EventArgs e)
    {
        using (BookingForm form = new BookingForm(_manager))
        {
            form.ShowDialog(this);
        }
    }
}