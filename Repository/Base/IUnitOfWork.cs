using WebApplication2mvc.Models;

namespace WebApplication2mvc.Repository.Base
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Category> Categories { get; }
        IRepository<Item> items { get; }
        IEmpRepo employees { get; }

        int ComitChnges();


    }
}
