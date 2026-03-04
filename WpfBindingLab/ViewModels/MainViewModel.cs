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
                HeaderTextId = "Tabs.Default",
                ViewModel = new DefaultBindingViewModel()
            });
            Tabs.Add(new TabItemViewModel
            {
                HeaderTextId = "Tabs.TwoWay",
                ViewModel = new TwoWayBindingViewModel()
            });
            Tabs.Add(new TabItemViewModel
            {
                HeaderTextId = "Tabs.OneTime",
                ViewModel = new OneTimeBindingViewModel()
            });
            Tabs.Add(new TabItemViewModel
            {
                HeaderTextId = "Tabs.OneWay",
                ViewModel = new OneWayBindingViewModel()
            });
            Tabs.Add(new TabItemViewModel
            {
                HeaderTextId = "Tabs.Triggers",
                ViewModel = new TriggersViewModel()
            });
        }
    }

    // Модель для вкладки
    public class TabItemViewModel : ViewModelBase
    {
        private string _headerTextId;
        public string HeaderTextId
        {
            get => _headerTextId;
            set => SetField(ref _headerTextId, value);
        }

        private ViewModelBase _viewModel;
        public ViewModelBase ViewModel
        {
            get => _viewModel;
            set => SetField(ref _viewModel, value);
        }
    }
}