using WebApplication2mvc.Data;
using WebApplication2mvc.Models;
using WebApplication2mvc.Repository.Base;

namespace WebApplication2mvc.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        public UnitOfWork(AppdbContext context)
        {
            _context = context;
            Categories = new MainRepository<Category>(_context);
            items = new MainRepository<Item>(_context);
            employees = new EmpRepo(_context);

        }
        private readonly AppdbContext _context;

        public IRepository<Category> Categories { get; private set; }

        public IRepository<Item> items { get; private set; }

        public IEmpRepo employees { get; private set; }

        public int ComitChnges()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
