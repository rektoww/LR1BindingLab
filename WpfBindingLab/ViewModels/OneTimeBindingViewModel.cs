using CodingSeb.Localization;

namespace WpfBindingLab.ViewModels
{
    public class OneTimeBindingViewModel : ViewModelBase
    {
        private string _message = Loc.Tr("Vm.OneTime.Initial");
        public string Message
        {
            get => _message;
            set => SetField(ref _message, value);
        }
    }
}