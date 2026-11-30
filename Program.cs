var builder = WebApplication.CreateBuilder(args);


builder.Logging.ClearProviders(); 
builder.Logging.AddConsole(); 
builder.Logging.AddProvider( new FileLoggerProvider($"logs/app-{DateTime.Today:MM-dd-yy}.log"));

var app = builder.Build();

app.UseMiddleware<RequestLogMiddleware>();

app.MapGet("/", () => "Hello World!");

// Health endpoint which returns status, version, and timestamp
const string appVersion = "1.0";
app.MapGet("/health", () =>
{
	var drive = new DriveInfo(AppContext.BaseDirectory);

	return Results.Ok(new
	{
		status = "Healthy",
		version = appVersion,
		timestamp = DateTimeOffset.UtcNow,
		diskFreeSpace = drive.AvailableFreeSpace
	});
});

app.Run();
