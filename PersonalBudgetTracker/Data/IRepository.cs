using System.Collections.Generic;

namespace PersonalBudgetTracker.Data
{
    public interface IRepository<T>
    {
        List<T> GetAll();
        void Add(T item);
        void Update(T item);
        void Delete(int id);
    }
}
