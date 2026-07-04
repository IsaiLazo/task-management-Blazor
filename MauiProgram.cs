using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using GestionTareasNativo.Data;
using System.IO;

namespace GestionTareasNativo;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
			});

		builder.Services.AddMauiBlazorWebView();

		// 1. Definimos el nombre del archivo de la base de datos
        string nombreBaseDatos = "tareas.db";

        // 2. Obtenemos la ruta protegida y local del dispositivo móvil (Android/iOS/Windows)
        string rutaLocal = FileSystem.AppDataDirectory;

        // 3. Combinamos ambos para obtener la ruta completa absoluta
        string rutaCompleta = Path.Combine(rutaLocal, nombreBaseDatos);

        // 4. Inyectamos nuestro DbContext configurado para usar SQLite en esa ruta nativa
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite($"Data Source={rutaCompleta}"));

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
