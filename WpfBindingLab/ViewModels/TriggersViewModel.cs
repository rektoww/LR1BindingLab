using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Media;

namespace WpfBindingLab.ViewModels
{
    public partial class TriggersViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _userInput = "";

        [ObservableProperty]
        private bool _isAdmin = false;

        [ObservableProperty]
        private bool _isActive = true;

        [ObservableProperty]
        private int _clickCount = 0;

        [ObservableProperty]
        private Brush _statusColor = Brushes.LightGray;

        [RelayCommand]
        public void ToggleAdmin() => IsAdmin = !IsAdmin;

        [RelayCommand]
        public void ToggleActive() => IsActive = !IsActive;

        [RelayCommand]
        public void IncrementClick()
        {
            ClickCount++;

            if (ClickCount > 10)
                StatusColor = Brushes.Red;
            else if (ClickCount > 5)
                StatusColor = Brushes.Orange;
            else if (ClickCount > 0)
                StatusColor = Brushes.LightGreen;
            else
                StatusColor = Brushes.LightGray;
        }

        [RelayCommand]
        public void ResetAll()
        {
            UserInput = "";
            IsAdmin = false;
            IsActive = true;
            ClickCount = 0;
            StatusColor = Brushes.LightGray;
        }
    }
}