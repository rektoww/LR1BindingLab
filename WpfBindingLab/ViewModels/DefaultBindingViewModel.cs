using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfBindingLab.ViewModels
{
    public class DefaultBindingViewModel : ViewModelBase
    {
        private string _peterParkerText = "Ты - Питер Паркер";
        public string PeterParkerText
        {
            get => _peterParkerText;
            set => SetField(ref _peterParkerText, value);
        }
    }
}
