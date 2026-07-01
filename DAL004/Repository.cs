using System.Text.Json;

namespace DAL004
{
    public class Repository : IRepository
    {
        public static string JSONFileName = "Celebrities.json";

        public string BasePath { get; private set; }

        private List<Celebrity> _list;
        private string _filePath;

        public Repository(string directory)
        {
            BasePath = Path.Combine(Directory.GetCurrentDirectory(), directory);

            if (!Directory.Exists(BasePath))
                Directory.CreateDirectory(BasePath);

            _filePath = Path.Combine(BasePath, JSONFileName);

            if (File.Exists(_filePath))
            {
                string json = File.ReadAllText(_filePath);
                _list = JsonSerializer.Deserialize<List<Celebrity>>(json) ?? new();
            }
            else
            {
                _list = new List<Celebrity>();
            }
        }

        public static IRepository Create(string directory)
        {
            return new Repository(directory);
        }

        // ================= GET =================

        public Celebrity[] getAllCelebrities()
        {
            return _list.ToArray();
        }

        public Celebrity? getCelebrityById(int id)
        {
            return _list.FirstOrDefault(c => c.Id == id);
        }

        public Celebrity[] getCelebritiesBySurname(string surname)
        {
            return _list
                .Where(c => c.Surname.Equals(surname, StringComparison.OrdinalIgnoreCase))
                .ToArray();
        }

        public string? getPhotoPathById(int id)
        {
            var celeb = getCelebrityById(id);
            return celeb?.PhotoPath;
        }

        // ================= ADD =================

        public int? addCelebrity(Celebrity celebrity)
        {
            int newId = _list.Count == 0 ? 1 : _list.Max(c => c.Id) + 1;
            celebrity.Id = newId;
            _list.Add(celebrity);
            return newId;
        }

        // ================= DELETE =================

        public bool delCelebrityById(int id)
        {
            var celeb = getCelebrityById(id);
            if (celeb == null)
                return false;

            _list.Remove(celeb);
            return true;
        }

        // ================= UPDATE =================

        public int? updCelebrityById(int id, Celebrity celebrity)
        {
            var old = getCelebrityById(id);
            if (old == null)
                return null;

  
            return id;
        }
        // ================= SAVE =================

        public int SaveChanges()
        {
            string json = JsonSerializer.Serialize(_list, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_filePath, json);

            return _list.Count;
        }

        public void Dispose()
        {
        }
    }
}