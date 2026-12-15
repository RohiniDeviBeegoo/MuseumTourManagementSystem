using System.Drawing;
using System.Windows.Forms;

namespace MuseumTourManagement.Forms
{
    //shared look for the forms (S3-52 style guide)
    internal static class FormStyle
    {
        //a Flat button keeps its colour when disabled, so turn it grey to show it cannot be clicked
        public static void GreyWhenDisabled(Button button)
        {
            //remember the colour from the Designer, to put it back when the button is enabled again
            Color normalBack = button.BackColor;
            Color greyBack = Color.FromArgb(200, 200, 200);
            button.EnabledChanged += (sender, e) =>
            {
                button.BackColor = button.Enabled ? normalBack : greyBack;
            };
            //the button may already be disabled when the form opens
            if (!button.Enabled)
            {
                button.BackColor = greyBack;
            }
        }
    }
}