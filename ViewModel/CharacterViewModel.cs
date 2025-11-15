using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SimpsonsApp.Interfaces;
using SimpsonsApp.Models;

namespace SimpsonsApp.ViewModel;
[QueryProperty(nameof(Id), "Id")]
public partial class CharacterViewModel(ISimpsonApi apiService): ObservableObject
{
    [ObservableProperty]
    private int id;
    
    [ObservableProperty]
    private Character character = new();

    [RelayCommand]
    private async Task AppearingAsync()
    {
        Character = await apiService.GetCharacter(Id);
    }
}