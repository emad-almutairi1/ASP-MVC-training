using System.Linq.Expressions;

namespace WebApplication2mvc.Repository.Base
{
    public interface IRepository<T> where T : class
    {
        T FindId(int id);

        T SelectOne(Expression<Func<T, bool>> match);
        IEnumerable<T> FindAll();

        Task<T> FindIdAsync(int id);

        IEnumerable<T> FindAll(params string[] agers);
        Task<IEnumerable<T>> FindIdAsync(params string[] agers);

        Task<IEnumerable<T>> FindAllAsync();

        void AddOne(T myItem);
        void UpdateOne(T myItem);
        void DeleteOne(T myItem);
        void AddList(IEnumerable<T> myList);
        void UpdateList(IEnumerable<T> myList);
        void DeleteList(IEnumerable<T> myList);



    }
}
