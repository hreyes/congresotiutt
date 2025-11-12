using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimpsonsApp.ViewModel;

namespace SimpsonsApp;

public partial class CalculadoraPage : ContentPage
{
    public CalculadoraPage(CalculadoraViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}