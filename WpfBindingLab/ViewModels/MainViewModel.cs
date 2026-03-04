using System.Collections.ObjectModel;

namespace WpfBindingLab.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public ObservableCollection<TabItemViewModel> Tabs { get; } = new();

        public MainViewModel()
        {
            InitializeTabs();
        }

        private void InitializeTabs()
        {
            Tabs.Clear();

            Tabs.Add(new TabItemViewModel
            {
                LocKey = "Tab_DefaultBinding",
                Header = Localization.GetString("Tab_DefaultBinding"),
                ViewModel = new DefaultBindingViewModel()
            });
            Tabs.Add(new TabItemViewModel
            {
                LocKey = "Tab_TwoWayBinding",
                Header = Localization.GetString("Tab_TwoWayBinding"),
                ViewModel = new TwoWayBindingViewModel()
            });
            Tabs.Add(new TabItemViewModel
            {
                LocKey = "Tab_OneTimeBinding",
                Header = Localization.GetString("Tab_OneTimeBinding"),
                ViewModel = new OneTimeBindingViewModel()
            });
            Tabs.Add(new TabItemViewModel
            {
                LocKey = "Tab_OneWayBinding",
                Header = Localization.GetString("Tab_OneWayBinding"),
                ViewModel = new OneWayBindingViewModel()
            });
            Tabs.Add(new TabItemViewModel
            {
                LocKey = "Tab_Triggers",
                Header = Localization.GetString("Tab_Triggers"),
                ViewModel = new TriggersViewModel()
            });
        }

        public void RefreshLocalization()
        {
            InitializeTabs();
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

        private string _locKey;
        public string LocKey
        {
            get => _locKey;
            set => SetField(ref _locKey, value);
        }

        private ViewModelBase _viewModel;
        public ViewModelBase ViewModel
        {
            get => _viewModel;
            set => SetField(ref _viewModel, value);
        }
    }
}