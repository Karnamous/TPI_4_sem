using DAL_Celebrity;
using System.Collections.Generic;
using System.Linq;

namespace DAL_Celebrity_MSSQL
{
    public class Repository : IRepository
    {
        Context context;
        public Repository() { this.context = new Context(); }
        public Repository(string connectionstring) { this.context = new Context(connectionstring); }
        public static IRepository Create() => new Repository();
        public static IRepository Create(string connectionstring) => new Repository(connectionstring);

        public List<Celebrity> GetAllCelebrities() => context.Celebrities.ToList();
        public Celebrity? GetCelebrityById(int Id) => context.Celebrities.Find(Id);
        public bool AddCelebrity(Celebrity celebrity) { context.Celebrities.Add(celebrity); return context.SaveChanges() > 0; }
        public bool DelCelebrity(int id)
        {
            var c = GetCelebrityById(id);
            if (c != null) { context.Celebrities.Remove(c); return context.SaveChanges() > 0; }
            return false;
        }
        public bool UpdCelebrity(int id, Celebrity celebrity)
        {
            var c = GetCelebrityById(id);
            if (c != null && c.Update(celebrity)) return context.SaveChanges() > 0;
            return false;
        }

        public List<Lifeevent> GetAllLifeevents() => context.Lifeevents.ToList();
        public Lifeevent? GetLifeevetById(int Id) => context.Lifeevents.Find(Id);
        public bool AddLifeevent(Lifeevent lifeevent) { context.Lifeevents.Add(lifeevent); return context.SaveChanges() > 0; }
        public bool DelLifeevent(int id)
        {
            var l = GetLifeevetById(id);
            if (l != null) { context.Lifeevents.Remove(l); return context.SaveChanges() > 0; }
            return false;
        }
        public bool UpdLifeevent(int id, Lifeevent lifeevent)
        {
            var l = GetLifeevetById(id);
            if (l != null && l.Update(lifeevent)) return context.SaveChanges() > 0;
            return false;
        }

        public List<Lifeevent> GetLifeeventsByCelebrityId(int celebrityId) => context.Lifeevents.Where(l => l.CelebrityId == celebrityId).ToList();
        public Celebrity? GetCelebrityByLifeeventId(int lifeeventId)
        {
            var l = GetLifeevetById(lifeeventId);
            return l != null ? GetCelebrityById(l.CelebrityId) : null;
        }
        public int GetCelebrityIdByName(string name) => context.Celebrities.FirstOrDefault(c => c.FullName.Contains(name))?.Id ?? 0;

        public void Dispose() => context.Dispose();
    }
}