using System.Windows;
using System.Windows.Controls;
using WpfBindingLab.Services;

namespace WpfBindingLab.Views
{
    public partial class TriggersView : UserControl
    {
        public TriggersView()
        {
            InitializeComponent();
        }

        private void ToggleAdmin_Click(object sender, RoutedEventArgs e)
        {
            var vm = (ViewModels.TriggersViewModel)DataContext;
            vm.ToggleAdmin();
        }

        private void ToggleActive_Click(object sender, RoutedEventArgs e)
        {
            var vm = (ViewModels.TriggersViewModel)DataContext;
            vm.ToggleActive();
        }

        private void AnimatedButton_Click(object sender, RoutedEventArgs e)
        {
            var vm = (ViewModels.TriggersViewModel)DataContext;
            vm.IncrementClick();

            // Обновляем текст кнопки
            var button = (Button)sender;
            button.Content = $"Кликни меня! (счёт: {vm.ClickCount})";
        }

        private void ResetAll_Click(object sender, RoutedEventArgs e)
        {
            var vm = (ViewModels.TriggersViewModel)DataContext;
            vm.ResetAll();

            // Сброс текста анимированной кнопки
            AnimatedButton.Content = "Кликни меня! (счёт: 0)";

            string message = LocalizationService.Instance["Triggers_MessageBox_ResetMessage"];
            string caption = LocalizationService.Instance["Triggers_MessageBox_ResetCaption"];

            MessageBox.Show(message, caption, MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}