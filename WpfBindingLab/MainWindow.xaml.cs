using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using WpfBindingLab.ViewModels;

namespace WpfBindingLab
{
    public partial class MainWindow : Window
    {
        private bool _isInitialized = false;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
            
            this.Loaded += (s, e) => 
            {
                _isInitialized = true;
            };
        }

        private void LanguageComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_isInitialized) return;

            var currentIndex = MainTabControl.SelectedIndex;

            if (LanguageComboBox.SelectedItem is not ComboBoxItem selectedItem)
                return;

            var culture = selectedItem.Tag as string;
            if (string.IsNullOrEmpty(culture))
                return;

            // 1. Меняем культуру через RESX‑локализацию
            Localization.SetLanguage(culture);

            // 2. Обновляем заголовок окна
            Title = Localization.GetString("MainWindow_Title");

            // 3. Обновляем заголовки вкладок
            if (DataContext is MainViewModel vm)
            {
                vm.RefreshLocalization();
            }

            // 4. Восстанавливаем выбранную вкладку
            if (currentIndex >= 0 && currentIndex < MainTabControl.Items.Count)
            {
                MainTabControl.SelectedIndex = currentIndex;
            }
        }
    }
}