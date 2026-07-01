using DAL004;
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddSingleton<IRepository>(Repository.Create("StaticFiles"));

var app = builder.Build();


app.Map("/Celebrities/Error", (HttpContext ctx, IRepository repository) => {
    Exception? ex = ctx.Features.Get<IExceptionHandlerFeature>()?.Error;
    IResult rc = Results.Problem(detail: "Panic", instance: app.Environment.EnvironmentName, title: "ASPA004", statusCode: 500);

    if (ex != null)
    {
        if (ex is DeleteByIdException) rc = Results.NotFound(ex.Message);

        if (ex is FileNotFoundException) rc = Results.Problem(title: "ASPA00", detail: ex.Message, instance: app.Environment.EnvironmentName, statusCode: 500);
        if (ex is FoundByIdException) rc = Results.NotFound(ex.Message); // 404
        if (ex is BadHttpRequestException) rc = Results.BadRequest(ex.Message); // 400
        if (ex is SaveException) rc = Results.Problem(title: "ASPA004/SaveChanges", detail: ex.Message, instance: app.Environment.EnvironmentName, statusCode: 500);
        if (ex is AddCelebrityException) rc = Results.Problem(title: "ASPA004/addCelebrity", detail: ex.Message, instance: app.Environment.EnvironmentName, statusCode: 500);
    }
    return rc;
});

app.UseExceptionHandler("/Celebrities/Error");

app.MapGet("/Celebrities/{id:int}", (int id, IRepository repository) => {
    var celebrity = repository.getCelebrityById(id);
    if (celebrity == null) throw new FoundByIdException($"/Celebrities, Celebrity Id = {id}");
    return Results.Ok(celebrity);
});


app.MapPost("/Celebrities", (Celebrity celebrity, IRepository repository) => {
    int? id = repository.addCelebrity(celebrity);
    if (id == null) throw new AddCelebrityException("Error adding celebrity");
    repository.SaveChanges();
    return Results.Ok(celebrity);
});


app.MapDelete("/Celebrities/{id:int}", (int id, IRepository repository) => {
    if (!repository.delCelebrityById(id))
        throw new DeleteByIdException($"DELETE /Celebrities error, Id = {id}");

    repository.SaveChanges();
    return Results.Ok($"Celebrity with Id = {id} deleted");
});

app.Run();

public class DeleteByIdException : Exception
{
    public DeleteByIdException(string message) : base($"Delete by Id:{message}") { }
}

public class FoundByIdException : Exception
{
    public FoundByIdException(string message) : base($"Found by Id: {message}") { }
}

public class SaveException : Exception
{
    public SaveException(string message) : base($"SaveChanges error: {message}") { }
}

public class AddCelebrityException : Exception
{
    public AddCelebrityException(string message) : base($"AddCelebrityException error: {message}") { }
}