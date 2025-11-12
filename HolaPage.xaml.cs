using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimpsonsApp.ViewModel;

namespace SimpsonsApp;

public partial class HolaPage : ContentPage
{
    public HolaPage(HolaViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}