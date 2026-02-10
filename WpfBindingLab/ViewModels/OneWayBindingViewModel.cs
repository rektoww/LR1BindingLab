using System;
using System.Windows.Media;

namespace WpfBindingLab.ViewModels
{
    public class OneWayBindingViewModel : ViewModelBase
    {
        // 1. Текст только для чтения
        private string _readOnlyText = "Этот текст можно только читать";
        public string ReadOnlyText
        {
            get => _readOnlyText;
            set => SetField(ref _readOnlyText, value);
        }

        // 2. Прогресс (только отображение)
        private double _progressValue = 65;
        public double ProgressValue
        {
            get => _progressValue;
            set => SetField(ref _progressValue, value);
        }

        // 3. Статус (может меняться из кода)
        private string _statusMessage = "Готов к работе";
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetField(ref _statusMessage, value);
        }

        // 4. Цвет статуса (зависит от значения)
        private Brush _statusColor = Brushes.Green;
        public Brush StatusColor
        {
            get => _statusColor;
            set => SetField(ref _statusColor, value);
        }

        // 5. Время последнего обновления
        private DateTime _lastUpdate = DateTime.Now;
        public DateTime LastUpdate
        {
            get => _lastUpdate;
            set => SetField(ref _lastUpdate, value);
        }

        // Метод для изменения статуса (имитация работы)
        public void ChangeStatus()
        {
            StatusMessage = "Выполняется обработка...";
            StatusColor = Brushes.Orange;
            ProgressValue = 25;

            // Через секунду "завершаем" работу
            System.Threading.Tasks.Task.Delay(1000).ContinueWith(_ =>
            {
                StatusMessage = "Работа завершена!";
                StatusColor = Brushes.Blue;
                ProgressValue = 100;
                LastUpdate = DateTime.Now;
            }, System.Threading.Tasks.TaskScheduler.FromCurrentSynchronizationContext());
        }

        // Метод для сброса
        public void ResetValues()
        {
            ReadOnlyText = "Этот текст можно только читать";
            ProgressValue = 65;
            StatusMessage = "Готов к работе";
            StatusColor = Brushes.Green;
            LastUpdate = DateTime.Now;
        }
    }
}