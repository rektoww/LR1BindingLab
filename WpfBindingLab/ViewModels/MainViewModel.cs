using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace WpfBindingLab.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<TabItemViewModel> _tabs = new();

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
    public partial class TabItemViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _header = "";

        [ObservableProperty]
        private ObservableObject _viewModel = null!;
    }
}