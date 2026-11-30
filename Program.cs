var builder = WebApplication.CreateBuilder(args);


builder.Logging.ClearProviders(); 
builder.Logging.AddConsole(); 
builder.Logging.AddProvider( new FileLoggerProvider($"logs/app-{DateTime.Today:MM-dd-yy}.log"));

var app = builder.Build();

app.UseMiddleware<RequestLogMiddleware>();

app.MapGet("/", () => "Hello World!");

app.Run();
