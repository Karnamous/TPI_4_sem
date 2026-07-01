using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.AddFilter("Microsoft.AspNetCore.Diagnostics", LogLevel.None);

var app = builder.Build();

app.UseExceptionHandler("/error");

app.MapGet("/", () => "Start");

//Пользовательское исключение
app.MapGet("/test1", () => {
    throw new Exception("-- Exception Test --");
});

// Деление на ноль
app.MapGet("/test2", () => {
    int x = 0, y = 5;
    int z = y / x; 
    return "test2";
});

//Выход за пределы массива
app.MapGet("/test3", () => {
    int[] x = new int[3] { 1, 2, 3 };
    int y = x[3]; 
    return "test3";
});

app.Map("/error", async (HttpContext context, ILogger<Program> logger) => {
    var exObj = context.Features.Get<IExceptionHandlerFeature>();
    logger.LogError(exObj?.Error, "ExceptionHandler caught error");
    context.Response.ContentType = "text/html; charset=utf-8";
    await context.Response.WriteAsync("<h1>Oops!</h1>");
});

app.Run(); ;
