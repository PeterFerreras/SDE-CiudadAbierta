var builder = WebApplication.CreateBuilder(args);
if (string.IsNullOrWhiteSpace(builder.Configuration["urls"]) &&
    string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("WEBSITE_SITE_NAME")))
{
    builder.WebHost.UseUrls("http://127.0.0.1:5096");
}
var app = builder.Build();

app.MapGet("/api/avisos", () => new[]
{
    new { id = 1, titulo = "Recolección en Los Mina", detalle = "Consulta el horario y los puntos del recorrido en la sección Recolección." },
    new { id = 2, titulo = "Jornada de limpieza", detalle = "Consulta las opciones de limpieza comunitaria en la sección Servicios." }
});

app.Run();


