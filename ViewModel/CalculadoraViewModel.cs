using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace SimpsonsApp.ViewModel;

public partial class CalculadoraViewModel : ObservableObject
{
    [ObservableProperty] private double numberOne = 0;
    [ObservableProperty]  private double numberTwo = 0;

    [RelayCommand]
    private async Task SumAsync()
    {
        await Task.Delay(500);
        double result = NumberOne + NumberTwo;
        await Application.Current.MainPage.DisplayAlert("Resultado", $"La suma es: {result}", "OK");
    }
    [RelayCommand]
    private async Task SubtractAsync()
    {
        await Task.Delay(500);
        double result = NumberOne - NumberTwo;
        await Application.Current.MainPage.DisplayAlert("Resultado", $"La resta es: {result}", "OK");
    }
    [RelayCommand]
    private async Task MultiplyAsync()
    {
        await Task.Delay(500);
        double result = NumberOne * NumberTwo;
        await Application.Current.MainPage.DisplayAlert("Resultado", $"La multiplicación es: {result}", "OK");
    }
[RelayCommand]
    private async Task DivideAsync()
    {
        await Task.Delay(500);
        if(NumberTwo == 0)
        {
            await Application.Current.MainPage.DisplayAlert("Error", "No se puede dividir entre cero", "OK");
            return;
        }
        double result = NumberOne / NumberTwo;
        await Application.Current.MainPage.DisplayAlert("Resultado", $"La multiplicación es: {result}", "OK");
    }
}