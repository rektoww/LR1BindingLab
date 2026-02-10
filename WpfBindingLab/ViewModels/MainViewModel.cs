using System.Collections.ObjectModel;

namespace WpfBindingLab.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public ObservableCollection<TabItemViewModel> Tabs { get; } = new();

        public MainViewModel()
        {
            // Создаем вкладки
            Tabs.Add(new TabItemViewModel
            {
                Header = "Привязка по умолчанию",
                ViewModel = new DefaultBindingViewModel()
            });
            Tabs.Add(new TabItemViewModel
            {
                Header = "Двухсторонняя привязка",
                ViewModel = new TwoWayBindingViewModel()
            });
            Tabs.Add(new TabItemViewModel
            {
                Header = "Одноразовая привязка",
                ViewModel = new OneTimeBindingViewModel()
            });
            Tabs.Add(new TabItemViewModel
            {
                Header = "Односторонние привязки",
                ViewModel = new OneWayBindingViewModel()
            });
            Tabs.Add(new TabItemViewModel
            {
                Header = "Триггеры",
                ViewModel = new TriggersViewModel()
            });
        }
    }

    // Модель для вкладки
    public class TabItemViewModel : ViewModelBase
    {
        private string _header;
        public string Header
        {
            get => _header;
            set => SetField(ref _header, value);
        }

        private ViewModelBase _viewModel;
        public ViewModelBase ViewModel
        {
            get => _viewModel;
            set => SetField(ref _viewModel, value);
        }
    }
}