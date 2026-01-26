using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfBindingLab.Views
{
    /// <summary>
    /// Логика взаимодействия для OneTimeBindingView.xaml
    /// </summary>
    public partial class OneTimeBindingView : UserControl
    {
        public OneTimeBindingView()
        {
            InitializeComponent();
        }

        private void ChangeValue_Click(object sender, RoutedEventArgs e)
        {
            // Получаем ViewModel
            var vm = (ViewModels.OneTimeBindingViewModel)DataContext;

            // Меняем значение
            vm.Message = $"Я был Питер-Паркером в: {DateTime.Now:T}";

            // Показываем что произошло
            MessageBox.Show(
                $"Значение в ViewModel изменено!\n" +
                $"Сейчас в ViewModel: {vm.Message}\n\n" +
                "Верхний TextBlock обновился\n" +
                "Нижний TextBox НЕ обновился",
                "OneTime Demo",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void UpdateTextBox_Click(object sender, RoutedEventArgs e)
        {
            // Принудительно обновляем OneTime TextBox
            var binding = OneTimeTextBox.GetBindingExpression(TextBox.TextProperty);
            binding?.UpdateTarget();

            // Показываем результат
            var vm = (ViewModels.OneTimeBindingViewModel)DataContext;
            MessageBox.Show(
                $"TextBox обновлен вручную!\n" +
                $"Теперь показывает: {vm.Message}",
                "Ручное обновление",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
