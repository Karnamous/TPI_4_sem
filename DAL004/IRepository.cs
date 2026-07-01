using DAL004;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

public interface IRepository : IDisposable
{
    string BasePath { get; }    // полный директорий для JSON и фотографий
    Celebrity[] getAllCelebrities();    // получить весь список знаменитостей
    Celebrity? getCelebrityById(int id);    // получить знаменитость по Id
    Celebrity[] getCelebritiesBySurname(string surname);    // получить знаменитость по фамилии
    string? getPhotoPathById(int id);    // получить путь для GET-запроса к фотографии
    int? addCelebrity(Celebrity celebrity);    // добавить знаменитость, =Id новой знаменитости
    bool delCelebrityById(int id);    // удалить знаменитость по Id, =true - успех
    int? updCelebrityById(int id, Celebrity celebrity);    // изменить знаменитость по Id, =Id - новый Id - успех
    int SaveChanges();    // сохранить изменения в JSON, =количество изменений
}