using System.Text.Json;

namespace DAL003;

public class Repository : IRepository
{
    
    public static string JSONFileName { get; set; } = "Celebrities.json";

    public string BasePath { get; private set; }
    private List<Celebrity> _data;

   
    private Repository(string directoryName)
    {
    
        BasePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, directoryName);
        string fullJsonPath = Path.Combine(BasePath, JSONFileName);
        if (File.Exists(fullJsonPath))
        {
            string jsonString = File.ReadAllText(fullJsonPath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                IncludeFields = true
            };
            _data = JsonSerializer.Deserialize<List<Celebrity>>(jsonString, options) ?? new List<Celebrity>();
        }
        else
        {
            Console.WriteLine("DEBUG: JSON file NOT FOUND!");
            _data = new List<Celebrity>();
        }
    }
    public static IRepository Create(string directoryName) => new Repository(directoryName);

    public Celebrity[] getAllCelebrities() => _data.ToArray();

    public Celebrity? getCelebrityById(int id) => _data.FirstOrDefault(c => c.Id == id);

    public Celebrity[] getCelebritiesBySurname(string Surname) =>
        _data.Where(c => c.Surname.Equals(Surname, StringComparison.OrdinalIgnoreCase)).ToArray();

    public string? getPhotoPathById(int id) => getCelebrityById(id)?.PhotoPath;

    public void Dispose()
    {
        _data?.Clear();
    }
}