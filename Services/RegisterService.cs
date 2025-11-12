using System;
using SimpsonsApp.Interfaces;

namespace SimpsonsApp.Services;

public static class RegisterService
{
    public static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
    {
        builder.Services.AddSingleton<ISimpsonApi, SimpsonApiService>();
        return builder;
    }
}
