var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();


app.UseWelcomePage("/aspnetcore");


app.UseDefaultFiles(); 
app.UseStaticFiles();


app.MapGet("/aspnetcore", () => "Этот текст не отобразится");

app.Run();