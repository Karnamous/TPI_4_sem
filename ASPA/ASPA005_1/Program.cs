using DAL004;
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IRepository>(Repository.Create("StaticFiles"));
var app = builder.Build();

app.Map("/Celebrities/Error", (HttpContext ctx) => {
    var exceptionFeature = ctx.Features.Get<IExceptionHandlerFeature>();
    var ex = exceptionFeature?.Error;

    IResult rc = Results.Problem(detail: "Panic", instance: app.Environment.EnvironmentName, title: "ASPA005", statusCode: 500);

    if (ex != null)
    {
        if (ex is SurnameValidationException || ex is SurnameDuplicateException)
        {
            return Results.Json($"Value:{ex.Message}", statusCode: 409);
        }

        if (ex is DeleteByIdException) rc = Results.NotFound(ex.Message);
        else if (ex is UpdateException) rc = Results.NotFound(ex.Message);
        else if (ex is FoundByIdException) rc = Results.NotFound(ex.Message);
        else if (ex is BadHttpRequestException badEx) rc = Results.Problem(detail: badEx.Message, statusCode: badEx.StatusCode);
        else if (ex is SaveException) rc = Results.Problem(title: "ASPA004/SaveChanges", detail: ex.Message, statusCode: 500);
        else if (ex is AddCelebrityException) rc = Results.Problem(title: "ASPA004/addCelebrity", detail: ex.Message, statusCode: 500);
    }
    return rc;
});

app.UseExceptionHandler("/Celebrities/Error");


app.MapGet("/Celebrities/{id:int}", (int id, IRepository repository) => {
    var celeb = repository.getCelebrityById(id);
    if (celeb == null) throw new FoundByIdException($"/Celebrities, Celebrity Id = {id}");
    return Results.Ok(celeb);
});

app.MapPost("/Celebrities", (Celebrity celebrity, IRepository repository) => {
    int? id = repository.addCelebrity(celebrity);
    if (id == null) throw new AddCelebrityException("POST /Celebrities error, id == null");
    if (repository.SaveChanges() <= 0) throw new SaveException("/Celebrities error, SaveChanges() <= 0");

    return Results.Ok(new Celebrity((int)id, celebrity.Firstname, celebrity.Surname, celebrity.PhotoPath));
})

.AddEndpointFilter(async (context, next) => {
    var celebrity = context.GetArgument<Celebrity>(0);
    if (celebrity == null) throw new BadHttpRequestException("POST /Celebrities error, celebrity is null", 500);

    if (string.IsNullOrWhiteSpace(celebrity.Surname) || celebrity.Surname.Length < 2)
        throw new SurnameValidationException("POST /Celebrities error, Surname is wrong");

    return await next(context);
})

.AddEndpointFilter(async (context, next) => {
    var celebrity = context.GetArgument<Celebrity>(0);
    if (celebrity == null) throw new BadHttpRequestException("POST /Celebrities error, celebrity is null", 500);

    var repo = context.HttpContext.RequestServices.GetRequiredService<IRepository>();
    var existing = repo.getCelebritiesBySurname(celebrity.Surname);
    if (existing != null && existing.Length > 0)
        throw new SurnameDuplicateException("POST /Celebrities error, Surname is doubled");

    return await next(context);
})

.AddEndpointFilter(async (context, next) => {
    var celebrity = context.GetArgument<Celebrity>(0);
    if (celebrity == null) throw new BadHttpRequestException("POST /Celebrities error, celebrity is null", 500);

    var repo = context.HttpContext.RequestServices.GetRequiredService<IRepository>();
    string fileName = Path.GetFileName(celebrity.PhotoPath);
    string fullPath = Path.Combine(repo.BasePath, fileName);

    if (!File.Exists(fullPath))
    {
        context.HttpContext.Response.Headers.Add("X-Celebrity", $"NotFound={fileName}");
    }

    return await next(context);
});

app.MapDelete("/Celebrities/{id:int}", (int id, IRepository repository) => {
    if (!repository.delCelebrityById(id))
        throw new DeleteByIdException($"DELETE /Celebrities error, Id = {id}");
    repository.SaveChanges();
    return Results.Ok($"Celebrity with Id = {id} deleted");
});

app.MapPut("/Celebrities/{id:int}", (int id, Celebrity celebrity, IRepository repository) => {
    int? newId = repository.updCelebrityById(id, celebrity);
    if (newId == null) throw new UpdateException($"Id={id}");
    repository.SaveChanges();
    return Results.Ok(new Celebrity((int)newId, celebrity.Firstname, celebrity.Surname, celebrity.PhotoPath));
});

app.Run();


public class DeleteByIdException : Exception { public DeleteByIdException(string message) : base(message) { } }
public class FoundByIdException : Exception { public FoundByIdException(string message) : base(message) { } }
public class SaveException : Exception { public SaveException(string message) : base(message) { } }
public class AddCelebrityException : Exception { public AddCelebrityException(string message) : base(message) { } }
public class UpdateException : Exception { public UpdateException(string message) : base(message) { } }
public class SurnameValidationException : Exception { public SurnameValidationException(string message) : base(message) { } }
public class SurnameDuplicateException : Exception { public SurnameDuplicateException(string message) : base(message) { } }