public class Celebrity
{
    public int Id { get; set; }
    public string Firstname { get; set; }
    public string Surname { get; set; }
    public string PhotoPath { get; set; }   // относительный путь к фото (например, "Photos/1.jpg")

    public Celebrity() { } // для десериализации

    public Celebrity(int id, string firstname, string surname, string photoPath)
    {
        Id = id;
        Firstname = firstname;
        Surname = surname;
        PhotoPath = photoPath;
    }
}