using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace WpfBindingLab.ViewModels
{
    public class TriggersViewModel : ViewModelBase
    {
        public bool IsInputEmpty => string.IsNullOrEmpty(UserInput);
        public bool IsInputTooShort => UserInput?.Length > 0 && UserInput.Length < 3;
        public bool IsInputGood => UserInput?.Length >= 3 && UserInput.Length < 6;
        public bool IsInputExcellent => UserInput?.Length >= 6;
        // 1. Для DataTrigger - статус валидации
        private string _userInput = "";
        public string UserInput
        {
            get => _userInput;
            set
            {
                if (SetField(ref _userInput, value))
                {
                    // Уведомляем об изменении зависимых свойств
                    OnPropertyChanged(nameof(IsInputEmpty));
                    OnPropertyChanged(nameof(IsInputTooShort));
                    OnPropertyChanged(nameof(IsInputGood));
                    OnPropertyChanged(nameof(IsInputExcellent));
                }
            }
        }

        // 2. Для MultiDataTrigger - несколько условий
        private bool _isAdmin = false;
        public bool IsAdmin
        {
            get => _isAdmin;
            set => SetField(ref _isAdmin, value);
        }

        private bool _isActive = true;
        public bool IsActive
        {
            get => _isActive;
            set => SetField(ref _isActive, value);
        }

        // 3. Для PropertyTrigger демонстрации (свойство самого элемента)

        // 4. Счётчик для анимации
        private int _clickCount = 0;
        public int ClickCount
        {
            get => _clickCount;
            set => SetField(ref _clickCount, value);
        }

        // 5. Цвет для динамического изменения
        private Brush _statusColor = Brushes.LightGray;
        public Brush StatusColor
        {
            get => _statusColor;
            set => SetField(ref _statusColor, value);
        }

        // Команды
        public void ToggleAdmin()
        {
            IsAdmin = !IsAdmin;
        }

        public void ToggleActive()
        {
            IsActive = !IsActive;
        }

        public void IncrementClick()
        {
            ClickCount++;
            UpdateStatusColor();
        }

        public void ResetAll()
        {
            UserInput = "";
            IsAdmin = false;
            IsActive = true;
            ClickCount = 0;
            StatusColor = Brushes.LightGray;
        }

        private void UpdateStatusColor()
        {
            if (ClickCount > 10)
                StatusColor = Brushes.Red;
            else if (ClickCount > 5)
                StatusColor = Brushes.Orange;
            else if (ClickCount > 0)
                StatusColor = Brushes.LightGreen;
            else
                StatusColor = Brushes.LightGray;
        }
    }
}