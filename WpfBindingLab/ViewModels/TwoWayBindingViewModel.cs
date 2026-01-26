using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfBindingLab.ViewModels
{
    public class TwoWayBindingViewModel : ViewModelBase
    {
        private string _spiderText = "Я - Человек-паук";
        public string SpiderText
        {
            get => _spiderText;
            set => SetField(ref _spiderText, value);
        }
    }
}
