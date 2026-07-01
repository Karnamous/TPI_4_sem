using System.Net.Http.Json;
using System.Text.Json;

Test test = new Test();
string baseUrl = "https://localhost:7132"; 

// --- /A -----------------------------------------------------------------------
Console.WriteLine($"-- /A -----------------------------------------------------------------------");
await test.ExecuteGET<int?>(($"{baseUrl}/A/3"), (x, y, status) => (x == 3 && y == null && status == 200) ? Test.OK : Test.NOK);
await test.ExecuteGET<int?>(($"{baseUrl}/A/-3"), (x, y, status) => (x == -3 && y == null && status == 200) ? Test.OK : Test.NOK);
await test.ExecuteGET<int?>(($"{baseUrl}/A/118"), (x, y, status) => (x == null && y == null && status == 404) ? Test.OK : Test.NOK);
await test.ExecutePOST<int?>(($"{baseUrl}/A/5"), (x, y, status) => (x == 5 && y == null && status == 200) ? Test.OK : Test.NOK);
await test.ExecutePOST<int?>(($"{baseUrl}/A/-5"), (x, y, status) => (x == null && y == null && status == 404) ? Test.OK : Test.NOK);
await test.ExecutePOST<int?>(($"{baseUrl}/A/118"), (x, y, status) => (x == null && y == null && status == 404) ? Test.OK : Test.NOK);
await test.ExecutePUT<int?>(($"{baseUrl}/A/2/3"), (x, y, status) => (x == 2 && y == 3 && status == 200) ? Test.OK : Test.NOK);
await test.ExecutePUT<int?>(($"{baseUrl}/A/0/3"), (x, y, status) => (x == null && y == null && status == 404) ? Test.OK : Test.NOK);
await test.ExecutePUT<int?>(($"{baseUrl}/A/25/-3"), (x, y, status) => (x == null && y == null && status == 404) ? Test.OK : Test.NOK);
await test.ExecutePUT<int?>(($"{baseUrl}/A/0/-3"), (x, y, status) => (x == null && y == null && status == 404) ? Test.OK : Test.NOK);
await test.ExecuteDELETE<int?>(($"{baseUrl}/A/1-99"), (x, y, status) => (x == 1 && y == 99 && status == 200) ? Test.OK : Test.NOK);
await test.ExecuteDELETE<int?>(($"{baseUrl}/A/99-1"), (x, y, status) => (x == 99 && y == 1 && status == 200) ? Test.OK : Test.NOK);
await test.ExecuteDELETE<int?>(($"{baseUrl}/A/-1-25"), (x, y, status) => (x == null && y == null && status == 404) ? Test.OK : Test.NOK);
await test.ExecuteDELETE<int?>(($"{baseUrl}/A/-1--25"), (x, y, status) => (x == null && y == null && status == 404) ? Test.OK : Test.NOK);
await test.ExecuteDELETE<int?>(($"{baseUrl}/A/25-101"), (x, y, status) => (x == null && y == null && status == 404) ? Test.OK : Test.NOK);

// --- /B -----------------------------------------------------------------------
Console.WriteLine($"-- /B -----------------------------------------------------------------------");
await test.ExecuteGET<float?>(($"{baseUrl}/B/2.5"), (x, y, status) => (x == 2.5 && y == null && status == 200) ? Test.OK : Test.NOK);
await test.ExecuteGET<float?>(($"{baseUrl}/B/2"), (x, y, status) => (x == 2.0 && y == null && status == 200) ? Test.OK : Test.NOK);
await test.ExecuteGET<float?>(($"{baseUrl}/B/2X"), (x, y, status) => (x == null && y == null && status == 404) ? Test.OK : Test.NOK);
await test.ExecutePOST<float?>(($"{baseUrl}/B/2.5/3.2"), (x, y, status) => (x == 2.5 && y == 3.2 && status == 200) ? Test.OK : Test.NOK);
await test.ExecuteDELETE<float?>(($"{baseUrl}/B/2.5-3.2"), (x, y, status) => (x == 2.5 && y == 3.2 && status == 200) ? Test.OK : Test.NOK);

// --- /C -----------------------------------------------------------------------
Console.WriteLine($"-- /C -----------------------------------------------------------------------");
await test.ExecuteGET<bool?>(($"{baseUrl}/C/2.5"), (x, y, status) => (x == null && y == null && status == 404) ? Test.OK : Test.NOK);
await test.ExecuteGET<bool?>(($"{baseUrl}/C/true"), (x, y, status) => (x == true && y == null && status == 200) ? Test.OK : Test.NOK);
await test.ExecutePOST<bool?>(($"{baseUrl}/C/true,false"), (x, y, status) => (x == true && y == false && status == 200) ? Test.OK : Test.NOK);
await test.ExecuteDELETE<bool?>(($"{baseUrl}/C/true,false"), (x, y, status) => (x == null && y == null && status == 404) ? Test.OK : Test.NOK);

// --- /D -----------------------------------------------------------------------
Console.WriteLine($"-- /D -----------------------------------------------------------------------");
await test.ExecuteGET<DateTime?>(($"{baseUrl}/D/2025-02-25"), (x, y, status) => (x == new DateTime(2025, 02, 25) && y == null && status == 200) ? Test.OK : Test.NOK);
await test.ExecuteGET<DateTime?>(($"{baseUrl}/D/2025-02-29"), (x, y, status) => (x == null && y == null && status == 404) ? Test.OK : Test.NOK);
await test.ExecuteGET<DateTime?>(($"{baseUrl}/D/2024-02-29"), (x, y, status) => (x == new DateTime(2024, 02, 29) && y == null && status == 200) ? Test.OK : Test.NOK);
await test.ExecuteGET<DateTime?>(($"{baseUrl}/D/2025-02-25T19:25"), (x, y, status) => (x == new DateTime(2025, 02, 25, 19, 25, 0) && y == null && status == 200) ? Test.OK : Test.NOK);
await test.ExecutePOST<DateTime?>(($"{baseUrl}/D/2025-02-25|2025-03-25"), (x, y, status) => (x == new DateTime(2025, 02, 25) && y == new DateTime(2025, 03, 25) && status == 200) ? Test.OK : Test.NOK);
await test.ExecutePUT<DateTime?>(($"{baseUrl}/D/2025-02-25T19:25"), (x, y, status) => (x == null && y == null && status == 404) ? Test.OK : Test.NOK);

// --- /E -----------------------------------------------------------------------
Console.WriteLine($"-- /E -----------------------------------------------------------------------");
await test.ExecuteGET<string?>(($"{baseUrl}/E/12-bis"), (x, y, status) => (x == "bis" && y == null && status == 200) ? Test.OK : Test.NOK);
await test.ExecuteGET<string?>(($"{baseUrl}/E/11-bis"), (x, y, status) => (x == null && y == null && status == 404) ? Test.OK : Test.NOK);
await test.ExecuteGET<string?>(($"{baseUrl}/E/12-777"), (x, y, status) => (x == "777" && y == null && status == 200) ? Test.OK : Test.NOK);
await test.ExecuteGET<string?>(($"{baseUrl}/E/12-"), (x, y, status) => (x == null && y == null && status == 404) ? Test.OK : Test.NOK);
await test.ExecutePUT<string?>(($"{baseUrl}/E/abcd"), (x, y, status) => (x == "abcd" && y == null && status == 200) ? Test.OK : Test.NOK);
await test.ExecutePUT<string?>(($"{baseUrl}/E/abcd123"), (x, y, status) => (x == null && y == null && status == 404) ? Test.OK : Test.NOK);
await test.ExecutePUT<string?>(($"{baseUrl}/E/a"), (x, y, status) => (x == null && y == null && status == 404) ? Test.OK : Test.NOK);
await test.ExecutePUT<string?>(($"{baseUrl}/E/123456"), (x, y, status) => (x == null && y == null && status == 404) ? Test.OK : Test.NOK);
await test.ExecutePUT<string?>(($"{baseUrl}/E/aabbccddeeffgghh"), (x, y, status) => (x == null && y == null && status == 404) ? Test.OK : Test.NOK);

// --- /F -----------------------------------------------------------------------
Console.WriteLine($"-- /F -----------------------------------------------------------------------");
await test.ExecuteGET<string?>(($"{baseUrl}/F/smw@belstu.by"), (x, y, status) => (x == "smw@belstu.by" && y == null && status == 200) ? Test.OK : Test.NOK);
await test.ExecuteGET<string?>(($"{baseUrl}/F/xxx@yyyy.by"), (x, y, status) => (x == "xxx@yyyy.by" && y == null && status == 200) ? Test.OK : Test.NOK);
await test.ExecuteGET<string?>(($"{baseUrl}/F/xxx@yyyy.ru"), (x, y, status) => (x == null && y == null && status == 404) ? Test.OK : Test.NOK);
await test.ExecuteGET<string?>(($"{baseUrl}/F/xxxyyyy.by"), (x, y, status) => (x == null && y == null && status == 404) ? Test.OK : Test.NOK);
await test.ExecuteGET<string?>(($"{baseUrl}/F/xxx@yyyy"), (x, y, status) => (x == null && y == null && status == 404) ? Test.OK : Test.NOK);

class Test
{
    class Answer<T>
    {
        public T? x { get; set; } = default;
        public T? y { get; set; } = default;
        public string message { get; set; } = null;
    }

    public static string OK = "OK ", NOK = "NOK";
    HttpClient client = new HttpClient();

    public async Task ExecuteGET<T>(string path, Func<T?, T?, int, string> result) =>
        await resultPRINT<T>("GET", path, await client.GetAsync(path), result);

    public async Task ExecutePOST<T>(string path, Func<T?, T?, int, string> result) =>
        await resultPRINT<T>("POST", path, await client.PostAsync(path, null), result);

    public async Task ExecutePUT<T>(string path, Func<T?, T?, int, string> result) =>
        await resultPRINT<T>("PUT", path, await client.PutAsync(path, null), result);

    public async Task ExecuteDELETE<T>(string path, Func<T?, T?, int, string> result) =>
        await resultPRINT<T>("DELETE", path, await client.DeleteAsync(path), result);

    async Task resultPRINT<T>(string method, string path, HttpResponseMessage rm, Func<T?, T?, int, string> result)
    {
        int status = (int)rm.StatusCode;
        try
        {
            Answer<T>? answer = await rm.Content.ReadFromJsonAsync<Answer<T>>();
            T? x = default(T); T? y = default(T);
            if (answer != null) { x = answer.x; y = answer.y; }
            string r = result(x, y, status);
            Console.WriteLine($"{r} : {method,-6} {path,-40}, status = {status}, x = {x,-15}, y = {y,-15}, m = {answer?.message}");
        }
        catch (JsonException ex)
        {
            string r = result(default(T), default(T), status);
            Console.WriteLine($"{r} : {method,-6} {path,-40}, status = {status}, x = {"null",-15}, y = {"null",-15}, m = {ex.Message.Substring(0, Math.Min(50, ex.Message.Length))}...");
        }
    }
}