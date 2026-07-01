//  Построение ASP.NET Core приложения
using Microsoft.AspNetCore.Builder;

//  Работа со средой выполнения (Host)
using Microsoft.Extensions.Hosting;

//  HTTP-логирование
using Microsoft.AspNetCore.HttpLogging;


namespace ASPA001
{
    public class Program
    {
        // Точка входа в приложение
        public static void Main(string[] args)
        {
            // Создание объекта-строителя веб-приложения
            var builder = WebApplication.CreateBuilder(args);

            // Подключение сервиса HTTP-логирования в контейнер сервисов
            builder.Services.AddHttpLogging(options => { });

            // Построение  веб-приложения на основе настроек builder
            var app = builder.Build();

            // Включение промежуточного компонента  для HTTP-логирования
            app.UseHttpLogging();

            // При обращении к  URL "/" будет возвращаться строка
            app.MapGet("/", () => "Моё первое ASPA");

            // Запуск веб-приложения и HTTP-сервера
            app.Run();
        }
    }
}
