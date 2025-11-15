namespace SimpsonsApp.ViewModel;

public static class ViewModelRegister
{
    public static MauiAppBuilder RegisterViewModels(this MauiAppBuilder builder)
    {
        builder.Services.AddTransient<HolaViewModel>();
        builder.Services.AddTransient<CalculadoraViewModel>();
        builder.Services.AddTransient<CharactersViewModel>();
        builder.Services.AddTransient<CharacterViewModel>();
        return builder;
    }
}
