using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SimpsonsApp.Interfaces;
using SimpsonsApp.Models;

namespace SimpsonsApp.ViewModel;

public partial class CharactersViewModel(ISimpsonApi apiService): ObservableObject
{
    private int _pagination;

    [ObservableProperty]
    private ObservableCollection<Character> characters = new();
    [ObservableProperty]
    private Character selectedCharacter;

    [RelayCommand]
    private async Task AppearingAsync()
    {
        _pagination = 0;
        Characters?.Clear();
        await LoadMoreCharactersAsync();
    }

    [RelayCommand]
    private async Task CharacterSelectedAsync()
    {
        await Shell.Current.GoToAsync($"{nameof(CharacterPage)}?Id={SelectedCharacter.Id}");
        SelectedCharacter = null;
    }
    
    [RelayCommand]
    public async Task LoadMoreCharactersAsync()
    {

        try
        {
            _pagination += 1;
            await Get(_pagination);
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Atención", "No se pudieron cargar más personajes.", "Aceptar");
        }
    }

    private async Task Get(int pagination)
    {
        var charactersResponse = await apiService.GetCharacters(pagination);
        if (charactersResponse.Results.Count == 0)
        {
            await Application.Current.MainPage.DisplayAlert("Atención", "No hay más personajes para cargar.", "Aceptar");
            return;
        }
        else if(charactersResponse.Results != null)
        {
            if (pagination == 1)
            {
                Characters = new ObservableCollection<Character>(charactersResponse.Results);
            }
            else
            {
                foreach (var item in charactersResponse.Results)
                {
                    Characters?.Add(item);
                }
            }
        }
    }
}
