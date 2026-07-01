using DAL004;
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

Repository.JSONFileName = "Celebrities.json";

using (IRepository repository = Repository.Create("Celebrities"))
{
    app.UseExceptionHandler("/Celebrities/Error");
    app.MapGet("/Celebrities", () =>
        repository.getAllCelebrities()
    );
    app.MapGet("/Celebrities/{id:int}", (int id) =>
    {
        Celebrity? celebrity = repository.getCelebrityById(id);

        if (celebrity == null)
            throw new FoundByIdException($"Celebrity Id = {id} not found");

        return celebrity;
    });


    app.MapPost("/Celebrities", (Celebrity celebrity) =>
    {

        string fullPhotoPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            celebrity.PhotoPath.TrimStart('/')
        );

        if (!File.Exists(fullPhotoPath))
            throw new FileNotFoundException($"Could not find file '{fullPhotoPath}'");

        int? id = repository.addCelebrity(celebrity);

        if (id == null)
            throw new Exception("id == null");

        if (repository.SaveChanges() <= 0)
            throw new Exception("SaveChanges() <= 0");

        return new Celebrity((int)id,
                             celebrity.Firstname,
                             celebrity.Surname,
                             celebrity.PhotoPath);
    });

    app.MapFallback((HttpContext ctx) =>
        Results.NotFound(new { error = $"Path {ctx.Request.Path} not supported" })
    );

    app.Map("/Celebrities/Error", (HttpContext ctx) =>
    {
        Exception? ex = ctx.Features.Get<IExceptionHandlerFeature>()?.Error;

        IResult rc;

        if (ex == null)
        {
            rc = Results.Problem(
                title: "ASPA004",
                detail: "Unknown error",
                instance: app.Environment.EnvironmentName,
                statusCode: 500);
        }
        else if (ex is FoundByIdException)
        {
            rc = Results.NotFound(ex.Message);
        }
        else if (ex is BadHttpRequestException)
        {
            rc = Results.BadRequest(ex.Message);
        }
        else if (ex is SaveException)
        {
            rc = Results.Problem(
                title: "ASPA004/SaveChanges",
                detail: ex.Message,
                instance: app.Environment.EnvironmentName,
                statusCode: 500);
        }
        else if (ex is AddCelebrityException)
        {
            rc = Results.Problem(
                title: "ASPA004/addCelebrity",
                detail: ex.Message,
                instance: app.Environment.EnvironmentName,
                statusCode: 500);
        }
        else
        {
            rc = Results.Problem(
                title: "ASPA004",
                detail: $"{ex.GetType().Name}: {ex.Message}",
                instance: app.Environment.EnvironmentName,
                statusCode: 500);
        }

        return rc;
    });

    app.Run();
}

public class FoundByIdException : Exception
{
    public FoundByIdException(string message)
        : base($"Found by Id error: {message}") { }
}

public class SaveException : Exception
{
    public SaveException(string message)
        : base($"SaveChanges error: {message}") { }
}

public class AddCelebrityException : Exception
{
    public AddCelebrityException(string message)
        : base($"AddCelebrity error: {message}") { }
}