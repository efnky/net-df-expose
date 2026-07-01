var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/", () => "net-df-expose (EXPOSE 8080 + ASPNETCORE_URLS=8080, HIGH confidence)");
app.Run();
