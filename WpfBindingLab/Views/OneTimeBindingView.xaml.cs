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
using CodingSeb.Localization;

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
            vm.Message = string.Format(Loc.Tr("Vm.OneTime.WasPeterAt"), DateTime.Now);

            // Показываем что произошло
            MessageBox.Show(
                string.Format(Loc.Tr("Msg.OneTime.ValueChanged.Body"), vm.Message),
                Loc.Tr("Msg.OneTime.ValueChanged.Title"),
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
                string.Format(Loc.Tr("Msg.OneTime.Updated.Body"), vm.Message),
                Loc.Tr("Msg.OneTime.Updated.Title"),
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
