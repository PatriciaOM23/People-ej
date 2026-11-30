using Microsoft.Extensions.Logging;
using People.Data;
using Microsoft.EntityFrameworkCore;

namespace People;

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
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});
        // Ruta a la base de datos
        string dbPath = FileAccessHelper.GetLocalFilePath("people.db3");
        //Cadena de conexión a la base de datos
        var connectionString = $"Data Source={dbPath}";
        //Registro del DbContext y uso de Sqlite
        builder.Services.AddDbContext<PeopleDbContext>(options =>
        options.UseSqlite(connectionString));
#if DEBUG
        builder.Logging.AddDebug();
#endif
        //Crea una única instancia para toda la aplicación
        builder.Services.AddSingleton<PersonRepository>();
        return builder.Build();
        // TODO: Add statements for adding PersonRepository as a singleton

       
	}
}
