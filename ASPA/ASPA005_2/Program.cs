using DAL004;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Validation;

var builder = WebApplication.CreateBuilder(args);
var repository = Repository.Create("StaticFiles");
builder.Services.AddSingleton<IRepository>(repository);

var app = builder.Build();


app.Map("/Celebrities/Error", (HttpContext ctx) =>
{
    var exceptionFeature = ctx.Features.Get<IExceptionHandlerFeature>();
    var ex = exceptionFeature?.Error;

    if (ex != null)
    {
        if (ex is SurnameValidationException || ex is SurnameDuplicateException)
        {
            return Results.Json($"Value:{ex.Message}", statusCode: 409);
        }


        if (ex is FoundByIdException) return Results.NotFound(ex.Message);
        if (ex is UpdateException) return Results.NotFound(ex.Message);
        if (ex is DeleteByIdException) return Results.NotFound(ex.Message);
    }

    return Results.Problem(detail: "Panic", statusCode: 500);
});

app.UseExceptionHandler("/Celebrities/Error");

Validation.SurnameFilter.repository = repository;
Validation.PhotoExistFilter.repository = repository;
Validation.PutValidationFilter.repository = repository;
Validation.DeleteValidationFilter.repository = repository;


RouteGroupBuilder api = app.MapGroup("/Celebrities");

api.MapGet("/{id:int}", (int id, IRepository repo) => {
    var celeb = repo.getCelebrityById(id);
    if (celeb == null) throw new FoundByIdException($"/Celebrities, Celebrity Id = {id}");
    return Results.Ok(celeb);
});


api.MapPost("/", (Celebrity celebrity, IRepository repo) => {
    int? id = repo.addCelebrity(celebrity);
    if (id == null) throw new AddCelebrityException("POST error, id == null");
    repo.SaveChanges();
    return Results.Ok(new Celebrity((int)id, celebrity.Firstname, celebrity.Surname, celebrity.PhotoPath));
})
.AddEndpointFilter<Validation.SurnameFilter>()    
.AddEndpointFilter<Validation.PhotoExistFilter>();

api.MapDelete("/{id:int}", (int id, IRepository repo) => {
    if (!repo.delCelebrityById(id))
        throw new DeleteByIdException($"DELETE /Celebrities error, Id = {id}");
    repo.SaveChanges();
    return Results.Ok($"Celebrity with Id = {id} deleted");
})
.AddEndpointFilter<Validation.DeleteValidationFilter>(); 

api.MapPut("/{id:int}", (int id, Celebrity celebrity, IRepository repo) => {
    int? newId = repo.updCelebrityById(id, celebrity);
    if (newId == null) throw new UpdateException($"Id={id}");
    repo.SaveChanges();
    return Results.Ok(new Celebrity((int)newId, celebrity.Firstname, celebrity.Surname, celebrity.PhotoPath));
})
.AddEndpointFilter<Validation.PutValidationFilter>(); 
app.Run();



namespace Validation
{
    public class SurnameFilter : IEndpointFilter
    {
        public static IRepository? repository;
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var celebrity = context.GetArgument<Celebrity>(0);
            if (celebrity == null) return Results.BadRequest();


            if (string.IsNullOrWhiteSpace(celebrity.Surname) || celebrity.Surname.Length < 2)
                throw new SurnameValidationException("POST /Celebrities error, Surname is wrong");

            var existing = repository?.getCelebritiesBySurname(celebrity.Surname);
            if (existing != null && existing.Length > 0)
                throw new SurnameDuplicateException("POST /Celebrities error, Surname is doubled");

            return await next(context);
        }
    }

    public class PhotoExistFilter : IEndpointFilter
    {
        public static IRepository? repository;
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var celebrity = context.GetArgument<Celebrity>(0);
            if (celebrity != null && repository != null)
            {
                string fileName = Path.GetFileName(celebrity.PhotoPath);
                string fullPath = Path.Combine(repository.BasePath, fileName);

                if (!File.Exists(fullPath))
                {
                    context.HttpContext.Response.Headers.Add("X-Celebrity", $"NotFound={fileName}");
                }
            }
            return await next(context);
        }
    }

    public class PutValidationFilter : IEndpointFilter
    {
        public static IRepository? repository;
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            int id = context.GetArgument<int>(0);
            if (id <= 0) return Results.BadRequest("Invalid ID for Update");
            return await next(context);
        }
    }

    public class DeleteValidationFilter : IEndpointFilter
    {
        public static IRepository? repository;
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            int id = context.GetArgument<int>(0);
            if (id <= 0) return Results.BadRequest("Invalid ID for Delete");
            return await next(context);
        }
    }


    public class SurnameValidationException : Exception { public SurnameValidationException(string m) : base(m) { } }
    public class SurnameDuplicateException : Exception { public SurnameDuplicateException(string m) : base(m) { } }
}

public class DeleteByIdException : Exception { public DeleteByIdException(string m) : base(m) { } }
public class FoundByIdException : Exception { public FoundByIdException(string m) : base(m) { } }
public class UpdateException : Exception { public UpdateException(string m) : base(m) { } }
public class AddCelebrityException : Exception { public AddCelebrityException(string m) : base(m) { } }