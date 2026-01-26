using System.Windows;
using System.Windows.Controls;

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

            MessageBox.Show("Все триггеры сброшены к исходному состоянию.\n\n" +
                           "Проверьте работу каждого типа триггеров заново!",
                           "Триггеры сброшены",
                           MessageBoxButton.OK,
                           MessageBoxImage.Information);
        }
    }
}