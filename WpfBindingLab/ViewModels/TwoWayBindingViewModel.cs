using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;

namespace WpfBindingLab.ViewModels
{
    public partial class TwoWayBindingViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _spiderText = "Я - Человек-паук (Community Toolkit)";

        [RelayCommand]
        public void ResetText()
        {
            SpiderText = "Я - Человек-паук (Community Toolkit)";
        }

        [RelayCommand]
        public void ChangePropertyFromCode()
        {
            SpiderText = $"Изменено в {DateTime.Now:T} (Community Toolkit)";
        }
    }
}