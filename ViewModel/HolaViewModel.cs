using CommunityToolkit.Mvvm.ComponentModel;

namespace SimpsonsApp.ViewModel;

public partial class HolaViewModel: ObservableObject
{
    [ObservableProperty]
    private string name = String.Empty;
}