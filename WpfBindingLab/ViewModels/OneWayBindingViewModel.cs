using System;
using System.Windows.Media;
using WpfBindingLab.Services;

namespace WpfBindingLab.ViewModels
{
    public class OneWayBindingViewModel : ViewModelBase
    {
        private string _readOnlyText;
        private double _progressValue = 65;
        private string _statusMessage;
        private Brush _statusColor = Brushes.Green;
        private DateTime _lastUpdate;

        public OneWayBindingViewModel()
        {
            // Используем локализованные строки при инициализации
            _readOnlyText = LocalizationService.Instance["OneWay_VM_ReadOnlyText"];
            _statusMessage = LocalizationService.Instance["OneWay_VM_StatusReady"];
            _lastUpdate = DateTime.Now;

            // Подписываемся на смену языка
            LocalizationService.Instance.CultureChanged += OnCultureChanged;
        }

        private void OnCultureChanged(object sender, EventArgs e)
        {
            ReadOnlyText = LocalizationService.Instance["OneWay_VM_ReadOnlyText"];

            // Обновляем статус в зависимости от текущего состояния
            if (_statusMessage == LocalizationService.Instance["OneWay_VM_StatusReady"] ||
                _statusMessage == "Готов к работе" ||
                _statusMessage == "Ready")
            {
                StatusMessage = LocalizationService.Instance["OneWay_VM_StatusReady"];
            }
            else if (_statusMessage == LocalizationService.Instance["OneWay_VM_StatusProcessing"] ||
                     _statusMessage == "Выполняется обработка..." ||
                     _statusMessage == "Processing...")
            {
                StatusMessage = LocalizationService.Instance["OneWay_VM_StatusProcessing"];
            }
            else if (_statusMessage == LocalizationService.Instance["OneWay_VM_StatusDone"] ||
                     _statusMessage == "Работа завершена!" ||
                     _statusMessage == "Done!")
            {
                StatusMessage = LocalizationService.Instance["OneWay_VM_StatusDone"];
            }
        }

        public string ReadOnlyText
        {
            get => _readOnlyText;
            set => SetField(ref _readOnlyText, value);
        }

        public double ProgressValue
        {
            get => _progressValue;
            set => SetField(ref _progressValue, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetField(ref _statusMessage, value);
        }

        public Brush StatusColor
        {
            get => _statusColor;
            set => SetField(ref _statusColor, value);
        }

        public DateTime LastUpdate
        {
            get => _lastUpdate;
            set => SetField(ref _lastUpdate, value);
        }

        public void ChangeStatus()
        {
            StatusMessage = LocalizationService.Instance["OneWay_VM_StatusProcessing"];
            StatusColor = Brushes.Orange;
            ProgressValue = 25;

            System.Threading.Tasks.Task.Delay(1000).ContinueWith(_ =>
            {
                StatusMessage = LocalizationService.Instance["OneWay_VM_StatusDone"];
                StatusColor = Brushes.Blue;
                ProgressValue = 100;
                LastUpdate = DateTime.Now;
            }, System.Threading.Tasks.TaskScheduler.FromCurrentSynchronizationContext());
        }

        public void ResetValues()
        {
            ReadOnlyText = LocalizationService.Instance["OneWay_VM_ReadOnlyText"];
            ProgressValue = 65;
            StatusMessage = LocalizationService.Instance["OneWay_VM_StatusReady"];
            StatusColor = Brushes.Green;
            LastUpdate = DateTime.Now;
        }
    }
}