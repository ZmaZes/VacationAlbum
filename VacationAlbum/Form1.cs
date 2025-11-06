using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VacationAlbum
{
    public partial class MainWindow : Form
    {

        List<VacationDestination> vacationSpots = new List<VacationDestination>();
        bool editingMode = false;
        bool editingModeBreifed = false;
        string editingTarget = "";
        int selectedVacationSpot = 0;

        public MainWindow()
        {
            InitializeComponent();
            vacationSpots.Add(new VacationDestination("Singapore, Asia",    Properties.Resources.singapore_marina_bay,          "Spring", "Marina Bay Sands\nGardens By the Bay"));
            vacationSpots.Add(new VacationDestination("London, England",    Properties.Resources.london_tower_bridge,           "Anytime, but be sure to plan for the weather!",  "Tower Bridge\nBig Ben"));
            vacationSpots.Add(new VacationDestination("Vancouver, Canada",  Properties.Resources.vancourver_cliffwalk_capilano, "Summer", "Capilano Cliffwalk\n2010 Winter Olympics Cauldron", "Would be nice to see the Aurora Borealis there."));
            vacationSpots.Add(new VacationDestination("Paris, France",      Properties.Resources.paris,                         "Anytime, although different seasons might have distinct experiences.", "Eiffel Tower\nLouvre Museum"));
            vacationSpots.Add(new VacationDestination("Kyoto, Japan",       Properties.Resources.kyoto,                         "Summer", "Kiyomizu-dera\nArashiyama Bamboo Forest", "In general a Japan trip would be very pretty."));
            UpdateVacationDetails();
            UpdateEditingMode();
        }

        private void UpdateVacationDetails()
        {
            if (selectedVacationSpot < 0) {
                selectedVacationSpot = vacationSpots.Count();
                if (!editingMode) { selectedVacationSpot--; }
            }
            if (selectedVacationSpot > vacationSpots.Count() || (selectedVacationSpot == vacationSpots.Count() && !editingMode)) { selectedVacationSpot = 0; }

            if (selectedVacationSpot == vacationSpots.Count())
            {
                TravelImage.Image = Properties.Resources.add;
                TravelImage.Cursor = Cursors.Hand;
                PlaceNameLabel.Text = "Click to Add a New Destination";
                TimeOfYearText.Text = "";
                MustSeeText.Text = "";
                NotesText.Text = "";
                UpdateEditingMode(false);
            }
            else
            {
                VacationDestination selectedSpot = vacationSpots[selectedVacationSpot];
                TravelImage.Image = selectedSpot.Image;
                TravelImage.Cursor = Cursors.Default;
                PlaceNameLabel.Text = selectedSpot.Name;
                TimeOfYearText.Text = selectedSpot.Time;
                MustSeeText.Text = selectedSpot.Sights;
                NotesText.Text = selectedSpot.Notes;
                UpdateEditingMode();
            }
        }

        private void UpdateEditingMode(bool showEditButtonsOverride = true)
        {
            bool showEditButtons = editingMode;
            if (editingMode) {
                showEditButtons = showEditButtonsOverride;
                if (!editingModeBreifed)
                {
                    MessageBox.Show("Welcome to editing mode!\nIn editing mode, you can add, remove, or edit exiting destinations.\nTo add a new destination, go the rightmost slide and click +.\nPlease note that changes are not saved upon closing the program.", "Editing Mode", MessageBoxButtons.OK);
                    editingModeBreifed = true;
                }
            }

            if (editingMode) { EditAll.Image = Properties.Resources.editing; }
            else { EditAll.Image = Properties.Resources.edit; }

            if (showEditButtons) { DetailsLayout.ColumnStyles[1].Width = 65; }
            else { DetailsLayout.ColumnStyles[1].Width = 0; }

            TimeOfYearEdit.Visible = showEditButtons;
            MustSeeEdit.Visible = showEditButtons;
            NotesEdit.Visible = showEditButtons;
        }

        private async void PictureNext_Click(object sender, EventArgs e)
        {
            selectedVacationSpot++;
            UpdateVacationDetails();
            PictureNext.Image = Properties.Resources.page_right_pressed;
            await Task.Delay(200);
            PictureNext.Image = Properties.Resources.page_right;
        }

        private async void PictureBack_Click(object sender, EventArgs e)
        {
            selectedVacationSpot--;
            UpdateVacationDetails();
            PictureBack.Image = Properties.Resources.page_left_pressed;
            await Task.Delay(200);
            PictureBack.Image = Properties.Resources.page_left;
        }

        private void EditAll_Click(object sender, EventArgs e)
        {
            if (!editingMode || MousePosition.X - this.Left < this.Size.Width / 2) {
                
                editingMode = !editingMode;
                UpdateEditingMode();
                UpdateVacationDetails();
            }
            else
            {
                EditAll.Image = Properties.Resources.deleting;
                if (selectedVacationSpot != vacationSpots.Count() && vacationSpots.Count() > 1)
                {
                    var confirmDelete = MessageBox.Show("Are you sure you want to delete " + PlaceNameLabel.Text + " from your album?", "Deletion Confirmation", MessageBoxButtons.YesNo);
                    if (confirmDelete == DialogResult.Yes)
                    {
                        vacationSpots.RemoveAt(selectedVacationSpot);
                        selectedVacationSpot--;
                        UpdateVacationDetails();
                    }
                    UpdateVacationDetails();
                }
                else {
                         if (selectedVacationSpot == vacationSpots.Count()) { MessageBox.Show("You cannot delete an empty slide.", "Deletion Confirmation", MessageBoxButtons.OK); }
                    else if (vacationSpots.Count() <= 1)                    { MessageBox.Show("You have reached the minimum number (1) of slides. Add a new slide before deleting this one.", "Minimum Slides Reached", MessageBoxButtons.OK); }
                }
                EditAll.Image = Properties.Resources.editing;
            }
        }

        public void InputReturn(string returnString)
        {
            VacationDestination selectedSpot = vacationSpots[selectedVacationSpot];
            switch (editingTarget)
            {
                case "name":
                    selectedSpot.Name = returnString;
                    break;
                case "time":
                    selectedSpot.Time = returnString;
                    break;
                case "sights":
                    selectedSpot.Sights = returnString;
                    break;
                case "notes":
                    selectedSpot.Notes = returnString;
                    break;
                default:
                    break;
            }
            UpdateVacationDetails();
        }

        private void PlaceNameEdit_Click(object sender, EventArgs e)
        {
            editingTarget = "name";
            Input lemon = new Input(this, PlaceNameLabel.Text, "Editing Place Name");
            lemon.ShowDialog();
        }
        private void TimeOfYearEdit_Click(object sender, EventArgs e)
        {
            editingTarget = "time";
            Input lemon = new Input(this, TimeOfYearText.Text, "Editing: Best Time to Go");
            lemon.ShowDialog();
        }

        private void MustSeeEdit_Click(object sender, EventArgs e)
        {
            editingTarget = "sights";
            Input lemon = new Input(this, MustSeeText.Text, "Editing: Must See Attractions");
            lemon.ShowDialog();
        }

        private void NotesEdit_Click(object sender, EventArgs e)
        {
            editingTarget = "notes";
            Input lemon = new Input(this, NotesText.Text, "Editing: Other Notes");
            lemon.ShowDialog();
        }

        private void TravelImage_Click(object sender, EventArgs e)
        {
            if (selectedVacationSpot == vacationSpots.Count() && editingMode)
            {
                TravelImage.Image = Properties.Resources.add_pressed;
                if (openImageDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string strFileName = openImageDialog.FileName;
                        Bitmap newImage = new Bitmap(strFileName);
                        TravelImage.Image = newImage;
                        vacationSpots.Add(new VacationDestination("New Destination", newImage));
                        UpdateVacationDetails();
                        UpdateEditingMode();
                    }
                    catch
                    {
                        MessageBox.Show("There was an error importing the file.");
                    }
                }
                else
                {
                    TravelImage.Image = Properties.Resources.add;
                }
            }
        }
    }
}
