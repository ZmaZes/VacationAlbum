using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace VacationAlbum
{
    class VacationDestination
    {
        private string _Name;
        private Bitmap _Image;
        private string _Time;
        private string _Sights;
        private string _Notes;

        public VacationDestination(string Name, Bitmap Resource, string Time = "", string Attractions = "", string Notes = "")
        {
            _Name = Name;
            _Image = Resource;
            _Time = Time;
            _Sights = Attractions;
            _Notes = Notes;
        }

        public string Name { get => _Name; set => _Name = value; }
        public Bitmap Image { get => _Image; set => _Image = value; }
        public string Time { get => _Time; set => _Time = value; }
        public string Sights { get => _Sights; set => _Sights = value; }
        public string Notes { get => _Notes; set => _Notes = value; }
    }
}
