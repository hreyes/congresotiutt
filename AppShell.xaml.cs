namespace SimpsonsApp;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		RegisterRoutes();
	}

	
		private static void RegisterRoutes()
		{
			var routes = new Dictionary<string, Type>
			{
				{ nameof(CharacterPage), typeof(CharacterPage) }
			};

			foreach (var route in routes)
			{
				Routing.RegisterRoute(route.Key, route.Value);
			}
	}
}
