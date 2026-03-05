using System.Windows;
using System.Windows.Controls;
using WpfBindingLab.Services;
using WpfBindingLab.ViewModels;

namespace WpfBindingLab
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();

            // Устанавливаем выбранный язык в ComboBox
            Loaded += (s, e) =>
            {
                var currentCulture = LocalizationService.Instance.CurrentCulture.Name;
                foreach (ComboBoxItem item in LanguageComboBox.Items)
                {
                    if (item.Tag.ToString() == currentCulture)
                    {
                        LanguageComboBox.SelectedItem = item;
                        break;
                    }
                }
            };
        }

        private void LanguageComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LanguageComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                string culture = selectedItem.Tag.ToString();
                LocalizationService.Instance.SetCulture(culture);
            }
        }
    }
}