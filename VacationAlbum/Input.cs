using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VacationAlbum
{
    public partial class Input : Form
    {
        public Input(MainWindow Parent, string originalText, string windowTitle)
        {
            InitializeComponent();
            ParentForm = Parent;
            OriginalText = originalText;
            InputTextBox.Text = OriginalText;
            this.Text = windowTitle;
        }

        MainWindow ParentForm;
        string OriginalText;

        private async void InputDone_Click(object sender, EventArgs e)
        {
            ParentForm.InputReturn(InputTextBox.Text);
            await Task.Delay(200);
            this.Close();
        }

        private void InputCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void InputReset_Click(object sender, EventArgs e)
        {
            InputTextBox.Text = OriginalText;
        }
    }
}
