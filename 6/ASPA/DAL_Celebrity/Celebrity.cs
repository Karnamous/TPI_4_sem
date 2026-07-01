using System;
using System.Collections.Generic;

namespace DAL_Celebrity
{
    // 1. Интерфейсы
    public interface IRepository<T1, T2> : IMix<T1, T2>, ICelebrity<T1>, ILifeevent<T2> { }

    public interface IMix<T1, T2>
    {
        List<T2> GetLifeeventsByCelebrityId(int celebrityId);
        T1? GetCelebrityByLifeeventId(int lifeeventId);
    }

    public interface ICelebrity<T> : IDisposable
    {
        List<T> GetAllCelebrities();
        T? GetCelebrityById(int Id);
        bool DelCelebrity(int id);
        bool AddCelebrity(T celebrity);
        bool UpdCelebrity(int id, T celebrity);
        int GetCelebrityIdByName(string name);
    }

    public interface ILifeevent<T> : IDisposable
    {
        List<T> GetAllLifeevents();
        T? GetLifeevetById(int Id);
        bool DelLifeevent(int id);
        bool AddLifeevent(T lifeevent);
        bool UpdLifeevent(int id, T lifeevent);
    }


    public interface IRepository : IRepository<Celebrity, Lifeevent> { }


    public class Celebrity
    {
        public Celebrity()
        {
            this.FullName = string.Empty;
            this.Nationality = string.Empty;
        }

        public int Id { get; set; }
        public string FullName { get; set; }
        public string Nationality { get; set; }
        public string? ReqPhotoPath { get; set; }

        public virtual bool Update(Celebrity celebrity)
        {
            if (!string.IsNullOrEmpty(celebrity.FullName)) this.FullName = celebrity.FullName;
            if (!string.IsNullOrEmpty(celebrity.Nationality)) this.Nationality = celebrity.Nationality;
            if (!string.IsNullOrEmpty(celebrity.ReqPhotoPath)) this.ReqPhotoPath = celebrity.ReqPhotoPath;
            return true;
        }
    }


    public class Lifeevent
    {
        public Lifeevent()
        {
            this.Description = string.Empty;
        }

        public int Id { get; set; }
        public int CelebrityId { get; set; }
        public DateTime? Date { get; set; }
        public string Description { get; set; }
        public string? ReqPhotoPath { get; set; }

        public virtual bool Update(Lifeevent lifeevent)
        {
            if (lifeevent.CelebrityId > 0) this.CelebrityId = lifeevent.CelebrityId;
            if (lifeevent.Date.HasValue && !lifeevent.Date.Equals(new DateTime())) this.Date = lifeevent.Date;
            if (!string.IsNullOrEmpty(lifeevent.Description)) this.Description = lifeevent.Description;
            if (!string.IsNullOrEmpty(lifeevent.ReqPhotoPath)) this.ReqPhotoPath = lifeevent.ReqPhotoPath;
            return true;
        }
    }
} 