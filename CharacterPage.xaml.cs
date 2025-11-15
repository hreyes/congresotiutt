using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimpsonsApp.ViewModel;

namespace SimpsonsApp;

public partial class CharacterPage : ContentPage
{
    public CharacterPage(CharacterViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}