using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Windows.Media;

namespace WpfBindingLab.ViewModels
{
    public partial class OneWayBindingViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _readOnlyText = "Этот текст можно только читать (Community Toolkit)";

        [ObservableProperty]
        private double _progressValue = 65;

        [ObservableProperty]
        private string _statusMessage = "Готов к работе (Community Toolkit)";

        [ObservableProperty]
        private Brush _statusColor = Brushes.Green;

        [ObservableProperty]
        private DateTime _lastUpdate = DateTime.Now;

        [RelayCommand]
        public void ChangeStatus()
        {
            StatusMessage = "Выполняется обработка...";
            StatusColor = Brushes.Orange;
            ProgressValue = 25;

            System.Threading.Tasks.Task.Delay(1000).ContinueWith(_ =>
            {
                StatusMessage = "Работа завершена! (Community Toolkit)";
                StatusColor = Brushes.Blue;
                ProgressValue = 100;
                LastUpdate = DateTime.Now;
            }, System.Threading.Tasks.TaskScheduler.FromCurrentSynchronizationContext());
        }

        [RelayCommand]
        public void ResetValues()
        {
            ReadOnlyText = "Этот текст можно только читать (Community Toolkit)";
            ProgressValue = 65;
            StatusMessage = "Готов к работе (Community Toolkit)";
            StatusColor = Brushes.Green;
            LastUpdate = DateTime.Now;
        }
    }
}