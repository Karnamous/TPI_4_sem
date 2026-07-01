using DAL003;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDirectoryBrowser();
var app = builder.Build();

Repository.JSONFileName = "Celebrities.json";

using (IRepository repository = Repository.Create("Celebrities"))
{
    string photosPath = Path.Combine(repository.BasePath);
    string downloadPath = repository.BasePath; 

    //ÇÀÄÀÍÈÅ 4:Ç (Ïóòü /Photo)
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(photosPath),
        RequestPath = "/Photo",
        OnPrepareResponse = ctx =>
        {
            ctx.Context.Response.Headers["Content-Disposition"] = "inline";
        }
    });
    app.UseDirectoryBrowser(new DirectoryBrowserOptions
    {
        FileProvider = new PhysicalFileProvider(photosPath),
        RequestPath = "/Photo"
    });

    //ÇÀÄÀÍÈÅ 5: (Ïóòü /Celebrities/download)
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(downloadPath),
        RequestPath = "/Celebrities/download",
        OnPrepareResponse = ctx =>
        {
            ctx.Context.Response.Headers["Content-Disposition"] = "attachment; filename=" + ctx.File.Name;
        }
    });

    app.UseDirectoryBrowser(new DirectoryBrowserOptions
    {
        FileProvider = new PhysicalFileProvider(downloadPath),
        RequestPath = "/Celebrities/download"
    });

    // ÇÀÄÀÍÈÅ 3
    app.MapGet("/Celebrities", () => repository.getAllCelebrities());
    app.MapGet("/Celebrities/{id:int}", (int id) => repository.getCelebrityById(id));
    app.MapGet("/Celebrities/BySurname/{surname}", (string surname) => repository.getCelebritiesBySurname(surname));
    app.MapGet("/Celebrities/PhotoPathById/{id:int}", (int id) => repository.getPhotoPathById(id));
    app.MapGet("/", () => "Hello World!");

    app.Run();
}