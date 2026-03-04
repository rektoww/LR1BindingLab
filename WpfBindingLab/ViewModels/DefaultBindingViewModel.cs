using CodingSeb.Localization;

namespace WpfBindingLab.ViewModels
{
    public class DefaultBindingViewModel : ViewModelBase
    {
        private string _peterParkerText = Loc.Tr("Vm.Default.PeterParkerText");
        public string PeterParkerText
        {
            get => _peterParkerText;
            set => SetField(ref _peterParkerText, value);
        }
    }
}
