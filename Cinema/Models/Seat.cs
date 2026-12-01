using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Cinema.Models
{
    public class Seat : INotifyPropertyChanged
    {
        public int Row { get; set; }

        public int Number { get; set; }

        private bool isOccupied;

        public bool IsOccupied
        {
            get { return isOccupied; }
            set
            {
                isOccupied = value;
                OnPropertyChanged();
            }
        }

        private bool isSelected;

        public bool IsSelected
        {
            get { return isSelected; }
            set
            {
                isSelected = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}