using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfBindingLab.ViewModels
{
    public class OneTimeBindingViewModel : ViewModelBase
    {
        private string _message = "Изначальное значение";
        public string Message
        {
            get => _message;
            set => SetField(ref _message, value);
        }
    }
}