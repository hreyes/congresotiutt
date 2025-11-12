using SimpsonsApp.ViewModel;

namespace SimpsonsApp;

public partial class CharactersPage : ContentPage
{
	public CharactersPage(CharactersViewModel viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
	}
}
