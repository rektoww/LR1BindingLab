using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;

namespace WpfBindingLab.ViewModels
{
    public partial class OneTimeBindingViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _message = "Начальное значение (загружено один раз) (Community Toolkit)";

        [RelayCommand]
        public void ChangeValue()
        {
            Message = $"Я был Питером Паркером в: {DateTime.Now:T} (Community Toolkit)";
        }

        [RelayCommand]
        public void RequestViewUpdate()
        {
            // логика в View
        }
    }
}