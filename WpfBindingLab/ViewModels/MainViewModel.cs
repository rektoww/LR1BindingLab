using System.Collections.ObjectModel;
using WpfBindingLab.Services;

namespace WpfBindingLab.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public ObservableCollection<TabItemViewModel> Tabs { get; } = new();

        public MainViewModel()
        {
            // Создаем вкладки с привязкой к локализации
            Tabs.Add(new TabItemViewModel
            {
                HeaderResourceKey = "Tabs_DefaultBinding",
                ViewModel = new DefaultBindingViewModel()
            });
            Tabs.Add(new TabItemViewModel
            {
                HeaderResourceKey = "Tabs_TwoWayBinding",
                ViewModel = new TwoWayBindingViewModel()
            });
            Tabs.Add(new TabItemViewModel
            {
                HeaderResourceKey = "Tabs_OneTimeBinding",
                ViewModel = new OneTimeBindingViewModel()
            });
            Tabs.Add(new TabItemViewModel
            {
                HeaderResourceKey = "Tabs_OneWayBindings",
                ViewModel = new OneWayBindingViewModel()
            });
            Tabs.Add(new TabItemViewModel
            {
                HeaderResourceKey = "Tabs_Triggers",
                ViewModel = new TriggersViewModel()
            });

            // Подписываемся на смену языка для обновления заголовков
            LocalizationService.Instance.CultureChanged += (s, e) =>
            {
                foreach (var tab in Tabs)
                {
                    tab.OnCultureChanged();
                }
            };
        }
    }

    public class TabItemViewModel : ViewModelBase
    {
        private string _headerResourceKey;
        public string HeaderResourceKey
        {
            get => _headerResourceKey;
            set => SetField(ref _headerResourceKey, value);
        }

        public string Header
        {
            get { return LocalizationService.Instance[HeaderResourceKey]; }
        }

        private ViewModelBase _viewModel;
        public ViewModelBase ViewModel
        {
            get => _viewModel;
            set => SetField(ref _viewModel, value);
        }

        public void OnCultureChanged()
        {
            OnPropertyChanged(nameof(Header));
        }
    }
}