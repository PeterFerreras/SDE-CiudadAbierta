var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://127.0.0.1:5096");
var app = builder.Build();

app.MapGet("/api/avisos", () => new[]
{
    new { id = 1, titulo = "Recolección en Los Mina", detalle = "Recorrido de ejemplo: lunes, miércoles y viernes a partir de las 07:00." },
    new { id = 2, titulo = "Jornada de limpieza", detalle = "Jornada comunitaria simulada en Alma Rosa." }
});

app.Run();
