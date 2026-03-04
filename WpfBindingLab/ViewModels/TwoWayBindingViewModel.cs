using CodingSeb.Localization;

namespace WpfBindingLab.ViewModels
{
    public class TwoWayBindingViewModel : ViewModelBase
    {
        private string _spiderText = Loc.Tr("Vm.TwoWay.SpiderText");
        public string SpiderText
        {
            get => _spiderText;
            set => SetField(ref _spiderText, value);
        }
    }
}
