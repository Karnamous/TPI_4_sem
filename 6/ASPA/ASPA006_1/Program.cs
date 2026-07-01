using DAL_Celebrity;
using DAL_Celebrity_MSSQL;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);


builder.Configuration.AddJsonFile("Celebrities.config.json");
builder.Services.Configure<CelebritiesConfig>(builder.Configuration.GetSection("Celebrities"));


builder.Services.AddScoped<IRepository, Repository>((IServiceProvider p) => {
    var config = p.GetRequiredService<IOptions<CelebritiesConfig>>().Value;
    return new Repository(config.ConnectionString);
});

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var config = services.GetRequiredService<IOptions<CelebritiesConfig>>().Value;

    DAL_Celebrity_MSSQL.Init init = new DAL_Celebrity_MSSQL.Init(config.ConnectionString);
    DAL_Celebrity_MSSQL.Init.Execute(delete: true, create: true);
}

app.UseDefaultFiles();
app.UseStaticFiles();

// --- Группа API для Знаменитостей (Celebrities) ---
var celebs = app.MapGroup("/api/Celebrities");

// GET /api/Celebrities
celebs.MapGet("/", (IRepository repo) => repo.GetAllCelebrities());

// GET /api/Celebrities/{id}
celebs.MapGet("/{id:int:min(1)}", (IRepository repo, int id) => repo.GetCelebrityById(id));

// GET /api/Celebrities/Lifeevents/{id} 
celebs.MapGet("/Lifeevents/{id:int:min(1)}", (IRepository repo, int id) => repo.GetLifeeventsByCelebrityId(id));

// DELETE /api/Celebrities/{id}
celebs.MapDelete("/{id:int:min(1)}", (IRepository repo, int id) => repo.DelCelebrity(id));

// POST /api/Celebrities
celebs.MapPost("/", (IRepository repo, Celebrity c) => repo.AddCelebrity(c));

// PUT /api/Celebrities/{id}
celebs.MapPut("/{id:int:min(1)}", (IRepository repo, int id, Celebrity c) => repo.UpdCelebrity(id, c));

// GET /api/Celebrities/photo/{fname}
celebs.MapGet("/photo/{fname}", (IOptions<CelebritiesConfig> config, string fname) => {
    var path = Path.Combine(config.Value.PhotosFolder, fname);
    if (!File.Exists(path)) return Results.NotFound();
    return Results.File(path, "image/jpeg");
});


// --- Группа API для Событий (Lifeevents) ---
var events = app.MapGroup("/api/Lifeevents");

// GET /api/Lifeevents
events.MapGet("/", (IRepository repo) => repo.GetAllLifeevents());

// GET /api/Lifeevents/{id}
events.MapGet("/{id:int:min(1)}", (IRepository repo, int id) => repo.GetLifeevetById(id));

// GET /api/Lifeevents/Celebrities/{id}
events.MapGet("/Celebrities/{id:int:min(1)}", (IRepository repo, int id) => repo.GetLifeeventsByCelebrityId(id));

// DELETE /api/Lifeevents/{id}
events.MapDelete("/{id:int:min(1)}", (IRepository repo, int id) => repo.DelLifeevent(id));

// POST /api/Lifeevents
events.MapPost("/", (IRepository repo, Lifeevent l) => repo.AddLifeevent(l));

// PUT /api/Lifeevents/{id}
events.MapPut("/{id:int:min(1)}", (IRepository repo, int id, Lifeevent l) => repo.UpdLifeevent(id, l));

app.Run();